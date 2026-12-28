namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using System.Text.Json;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.War;

    /// <summary>Both clans share one row. A write transaction serializes cross-process checks and writes.</summary>
    public sealed partial class WarStore
    {
        private readonly string m_path;

        public WarStore(string path = null)
        {
            this.m_path = path;
            using DbConnection db = DatabaseStorage.OpenConnection(path);
            DatabaseStorage.EnsureSchema(db, nameof(WarStore), d => $@"
                CREATE TABLE IF NOT EXISTS war_leagues(id {d.Identity}, event {d.Integer}, size {d.Integer}, tier {d.Integer},
                    started {d.Integer}, due {d.Integer}, body TEXT);
                CREATE INDEX IF NOT EXISTS league_deadlines ON war_leagues(due);
                CREATE TABLE IF NOT EXISTS league_clans(clan {d.Integer}, event {d.Integer}, league {d.Integer}, active {d.Integer},
                    PRIMARY KEY(clan,event));
                CREATE TABLE IF NOT EXISTS league_rosters(player {d.Integer}, event {d.Integer}, league {d.Integer}, PRIMARY KEY(player,event));
                CREATE TABLE IF NOT EXISTS league_rounds(league {d.Integer}, war {d.Integer} PRIMARY KEY);
                CREATE INDEX IF NOT EXISTS rounds_by_league ON league_rounds(league);
                CREATE TABLE IF NOT EXISTS league_views(player {d.Integer} PRIMARY KEY, war {d.Integer});
                CREATE TABLE IF NOT EXISTS league_updates(clan {d.Integer} PRIMARY KEY, league {d.Integer} NOT NULL, version {d.Integer} NOT NULL,
                    pending {d.Integer} NOT NULL, war {d.Integer} NOT NULL);
                CREATE INDEX IF NOT EXISTS league_pending ON league_updates(pending) WHERE pending=1;
                CREATE TABLE IF NOT EXISTS clan_wars(
                    id {d.Identity}, first_clan {d.Integer} NOT NULL, second_clan {d.Integer},
                    phase {d.Integer} NOT NULL, deadline {d.Integer} NOT NULL, version {d.Integer} NOT NULL, body TEXT NOT NULL);
                CREATE INDEX IF NOT EXISTS wars_first ON clan_wars(first_clan, id);
                CREATE INDEX IF NOT EXISTS wars_second ON clan_wars(second_clan, id);
                CREATE INDEX IF NOT EXISTS wars_due ON clan_wars(phase, deadline);
                CREATE TABLE IF NOT EXISTS war_updates(war_id {d.Integer}, clan_id {d.Integer}, version {d.Integer},
                    header_only {d.Integer} NOT NULL DEFAULT 0,
                    PRIMARY KEY(war_id, clan_id));
                {d.After("delete_war_updates", "DELETE ON clan_wars", "DELETE FROM war_updates WHERE war_id=OLD.id")}
                CREATE TABLE IF NOT EXISTS war_search_removals(war_id {d.Integer} PRIMARY KEY, clan_id {d.Integer} NOT NULL);
                {d.After("remove_search_header", "DELETE ON clan_wars",
                    "INSERT INTO war_search_removals VALUES(OLD.id, OLD.first_clan) ON CONFLICT(war_id) DO UPDATE SET clan_id=excluded.clan_id",
                    "OLD.phase=2")}
                CREATE TABLE IF NOT EXISTS war_replays(war_id {d.Integer}, live_id {d.Integer}, retry_after {d.Integer}, payload TEXT NOT NULL,
                    PRIMARY KEY(war_id, live_id));
                CREATE TABLE IF NOT EXISTS war_donation_receipts(token {d.Integer} PRIMARY KEY, clan_id {d.Integer} NOT NULL,
                    donor_id {d.Integer} NOT NULL, unit_id {d.Integer} NOT NULL);
                CREATE TABLE IF NOT EXISTS war_rewards(war_id {d.Integer}, avatar_id {d.Integer}, friendly {d.Integer}, reward TEXT,
                    PRIMARY KEY(war_id, avatar_id));", DatabaseStorage.MigrateWarHeaders);
        }

        private T Write<T>(Func<DbCommand, T> action)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbTransaction transaction = db.BeginWrite("war");
            using DbCommand command = db.CreateCommand();
            command.Transaction = transaction;
            T result = action(command);
            transaction.Commit();
            return result;
        }

        private static List<WarDocument> Read(DbCommand command, string criteria, long value)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT id, version, body FROM clan_wars WHERE " + criteria;
            command.Bind("@key", value);
            using DbDataReader reader = command.ExecuteReader();
            List<WarDocument> wars = new();
            while (reader.Read())
            {
                WarDocument war = JsonSerializer.Deserialize<WarDocument>(reader.GetString(2));
                war.Id = reader.GetInt64(0);
                war.Version = reader.GetInt64(1);
                wars.Add(war);
            }
            return wars;
        }

        private static void Save(DbCommand command, WarDocument war)
        {
            command.Parameters.Clear();
            if (war.Id == 0)
            {
                command.CommandText = @"INSERT INTO clan_wars(first_clan,second_clan,phase,deadline,version,body)
                    VALUES(@first,@second,@phase,@deadline,@version,@body) RETURNING id";
            }
            else
            {
                command.CommandText = @"UPDATE clan_wars SET second_clan=@second,phase=@phase,deadline=@deadline,
                    version=@version,body=@body WHERE id=@id RETURNING id";
                command.Bind("@id", war.Id);
            }
            command.Bind("@first", war.Teams[0].ClanId);
            command.Bind("@second", (object)war.Teams.ElementAtOrDefault(1)?.ClanId ?? DBNull.Value);
            command.Bind("@phase", (int)war.Phase);
            int deadline = war.Phase == WarPhase.Preparation ? war.BattleTime : war.EndTime;
            if (war.Phase == WarPhase.Battle)
                deadline = war.Attacks.Where(a => !a.Finished).Select(a => a.StartTime + ATTACK_TIMEOUT + RESULT_GRACE).DefaultIfEmpty(deadline).Min();
            command.Bind("@deadline", deadline);
            command.Bind("@version", ++war.Version);
            command.Bind("@body", JsonSerializer.Serialize(war));
            war.Id = (long)command.ExecuteScalar();
            if (war.LeagueId != 0)
                QueueLeague(command, war.LeagueId, war.Phase == WarPhase.Preparation ? 0 : war.Id);
            foreach (WarTeam team in war.Teams)
            {
                command.Parameters.Clear();
                command.CommandText = "INSERT INTO war_updates(war_id, clan_id, version) VALUES(@war,@clan,@version) ON CONFLICT(war_id,clan_id) DO UPDATE SET version=excluded.version, header_only=0";
                command.Bind("@war", war.Id);
                command.Bind("@clan", team.ClanId);
                command.Bind("@version", war.Version);
                command.ExecuteNonQuery();
            }
        }

        private const string FOR_CLAN = "(first_clan=@key OR second_clan=@key)";

        public WarDocument Find(long clanId)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            return Read(command, FOR_CLAN + " ORDER BY (phase<>6) DESC, (phase=5) DESC, deadline DESC, id DESC LIMIT 1", clanId).FirstOrDefault();
        }

        private static bool IsBusy(DbCommand command, long clanId)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT 1 FROM clan_wars WHERE " + FOR_CLAN + " AND phase<>6 UNION ALL SELECT 1 FROM league_clans WHERE clan=@key AND active=1 LIMIT 1";
            command.Bind("@key", clanId);
            return command.ExecuteScalar() != null;
        }

        private static bool Valid(WarTeam team, bool friendly)
        {
            return team.ClanId != 0 && LogicWarData.IsValidWarSize(team.Members.Count, false, friendly)
                && team.Members.All(p => p.ClanId == team.ClanId && p.AvatarId != 0 && !string.IsNullOrEmpty(p.Snapshot))
                && team.Members.Select(p => p.AvatarId).Distinct().Count() == team.Members.Count;
        }

        public WarDocument Start(WarTeam team, int now)
        {
            if (!Valid(team, false))
                return null;

            return this.Write(command =>
            {
                if (IsBusy(command, team.ClanId))
                    return null;

                // An exact match cannot be improved. Other searches wait for the next War tick.
                WarDocument war = Searches(command).FirstOrDefault(w => Compatible(w.Teams[0], team) && Strength(w.Teams[0]) == Strength(team));
                if (war == null)
                {
                    war = new WarDocument
                    {
                        Phase = WarPhase.Searching, Teams = { team },
                        AttacksPerMember = LogicDataTables.GetGlobals().GetAllianceWarNumAttacks()
                    };
                    Save(command, war);
                }
                else
                    Match(command, war, team, now);
                return war;
            });
        }

        private static List<WarDocument> Searches(DbCommand command)
        {
            return Read(command, "phase=@key ORDER BY id", (int)WarPhase.Searching).Where(w => !w.Friendly).ToList();
        }

        private static long Strength(WarTeam team) => team.Members.Sum(p => (long)p.Strength);

        private static bool Compatible(WarTeam first, WarTeam second)
        {
            return first.Members.Count == second.Members.Count &&
                !first.Members.Select(m => m.AvatarId).Intersect(second.Members.Select(m => m.AvatarId)).Any();
        }

        private static void Match(DbCommand command, WarDocument war, WarTeam other, int now)
        {
            LogicDataTable sizes = LogicDataTables.GetTable(LogicDataType.WAR);
            LogicWarData size = Enumerable.Range(0, sizes.GetItemCount()).Select(i => (LogicWarData)sizes.GetItemAt(i))
                .First(row => row.GetTeamSize() == other.Members.Count && !row.IsDisableProduction());
            war.Teams.Add(other);
            war.Phase = WarPhase.Preparation;
            war.BattleTime = now + size.GetPreparationMinutes() * 60;
            war.EndTime = war.BattleTime + size.GetWarMinutes() * 60;
            Save(command, war);
        }

        private void MatchWaiting(int now)
        {
            this.Write(command =>
            {
                // Oldest search gets first choice. Re-read under the write lock in case a clan cancelled.
                var waiting = Searches(command);
                for (int i = 0; i < waiting.Count - 1; i++)
                {
                    WarDocument war = waiting[i];
                    WarTeam team = war.Teams[0];
                    long strength = Strength(team);
                    var other = waiting.Skip(i + 1).Where(w => Compatible(team, w.Teams[0]))
                        .MinBy(w => Math.Abs(Strength(w.Teams[0]) - strength));
                    if (other == null)
                        continue;

                    command.Parameters.Clear();
                    command.CommandText = "DELETE FROM clan_wars WHERE id=@id";
                    command.Bind("@id", other.Id);
                    command.ExecuteNonQuery();
                    waiting.Remove(other);
                    Match(command, war, other.Teams[0], now);
                }
                return true;
            });
        }

        public bool Cancel(long clanId)
        {
            return this.Write(command =>
            {
                command.CommandText = "DELETE FROM clan_wars WHERE first_clan=@clan AND phase=2";
                command.Bind("@clan", clanId);
                return command.ExecuteNonQuery() == 1;
            });
        }

        public WarDocument Challenge(WarTeam team, long opponent, long streamId, int prepIndex, int battleIndex, int attacks, int modifier)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            if (!globals.GetUseArrangedWars() || !Valid(team, true) || opponent == 0 || opponent == team.ClanId ||
                streamId == 0 || attacks is < 1 or > 2 ||
                (uint)prepIndex >= globals.GetArrangedWarPreparationDurationsMinutes().Count ||
                (uint)battleIndex >= globals.GetArrangedWarDurationsMinutes().Count)
                return null;

            return this.Write(command =>
            {
                if (IsBusy(command, team.ClanId) || IsBusy(command, opponent))
                    return null;

                WarDocument war = new WarDocument
                {
                    Friendly = true, Phase = WarPhase.Searching, Teams = { team }, InvitedClan = opponent,
                    RequestId = streamId, AttacksPerMember = attacks, ModifierId = modifier,
                    PreparationSeconds = globals.GetArrangedWarPreparationDurationsMinutes()[prepIndex] * 60,
                    BattleSeconds = globals.GetArrangedWarDurationsMinutes()[battleIndex] * 60
                };
                Save(command, war);
                return war;
            });
        }

        private static WarDocument Invitation(DbCommand command, long sender, long recipient, long streamId)
        {
            return Read(command, "first_clan=@key AND phase=2", sender)
                .SingleOrDefault(w => w.Friendly && w.InvitedClan == recipient && w.RequestId == streamId);
        }

        public WarDocument Accept(WarTeam team, long sender, long streamId, int now)
        {
            if (!Valid(team, true))
                return null;

            return this.Write(command =>
            {
                WarDocument war = Invitation(command, sender, team.ClanId, streamId);
                if (war == null || IsBusy(command, team.ClanId) || team.Members.Count != war.Teams[0].Members.Count ||
                    team.Members.Any(m => war.Member(m.AvatarId) != null))
                    return null;

                war.Teams.Add(team);
                war.Phase = WarPhase.Preparation;
                war.BattleTime = now + war.PreparationSeconds;
                war.EndTime = war.BattleTime + war.BattleSeconds;
                Save(command, war);
                return war;
            });
        }

        public bool Decline(long clanId, long sender, long streamId)
        {
            return this.Write(command =>
            {
                WarDocument war = Invitation(command, sender, clanId, streamId);
                if (war == null)
                    return false;

                command.Parameters.Clear();
                command.CommandText = "DELETE FROM clan_wars WHERE id=@id";
                command.Bind("@id", war.Id);
                return command.ExecuteNonQuery() == 1;
            });
        }

        public bool SetParticipants(long warId, WarTeam team, int now, long editorId)
        {
            return this.Change(warId, war =>
            {
                WarTeam current = war.Teams.Find(t => t.ClanId == team.ClanId);
                if (current == null || current.EditorId != editorId || current.EditingUntil <= now || !Valid(team, war.Friendly) ||
                    war.LeagueId != 0 && team.Members.Any(m => !current.LeagueRoster.Contains(m.AvatarId)) ||
                    current.Members.Count != team.Members.Count ||
                    war.Phase != WarPhase.Searching && !war.InPreparation(now) ||
                    team.Members.Any(p => war.Member(p.AvatarId) is WarParticipant other && other.ClanId != team.ClanId))
                    return false;

                var active = team.Members.Select(m => m.AvatarId).ToHashSet();
                foreach (WarTeam opponent in war.Teams.Where(t => t != current))
                    foreach (WarParticipant target in opponent.Members)
                        target.Calls.RemoveAll(caller => !active.Contains(caller));

                current.EditorId = 0;
                current.EditingUntil = 0;
                current.Locked = false;
                current.Members = team.Members.Select(m => war.Member(m.AvatarId) ?? m).ToList();
                return true;
            });
        }

        public bool Lock(long warId, long clanId, int now, long editorId)
        {
            return this.Change(warId, war =>
            {
                WarTeam team = war.Teams.Find(t => t.ClanId == clanId);
                if (team == null || editorId == 0 || team.EditingUntil > now && team.EditorId != editorId || war.Phase != WarPhase.Searching && !war.InPreparation(now))
                    return false;

                team.EditorId = editorId;
                team.EditingUntil = now + 60;
                team.Locked = true;
                return true;
            });
        }

        public bool Snapshot(long warId, long clanId, long memberId, string snapshot, int now)
        {
            return this.Change(warId, war =>
            {
                WarParticipant member = war.Member(memberId);
                if (!war.InPreparation(now) || member?.ClanId != clanId || string.IsNullOrEmpty(snapshot) ||
                    LogicDataTables.GetGlobals().GetWarBasesLockedDuringPreparation())
                    return false;

                member.Snapshot = snapshot;
                return true;
            });
        }

        public bool Note(long warId, long clanId, long editorId, long targetId, string text, int now)
        {
            return this.Change(warId, war =>
            {
                WarParticipant target = war.Member(targetId);
                if (!war.CanMarkTarget(clanId, target, now) || text == null || text.EnumerateRunes().Count() > 160)
                    return false;

                target.Notes = text;
                target.EditorId = editorId;
                return true;
            });
        }

        public bool Call(long warId, long clanId, long memberId, long targetId, bool add, int now)
        {
            return this.Change(warId, war =>
            {
                WarParticipant target = war.Member(targetId);
                if (!war.CanMarkTarget(clanId, target, now) || war.Member(memberId)?.ClanId != clanId)
                    return false;
                if (!add)
                    return target.Calls.Remove(memberId);

                LogicGlobals globals = LogicDataTables.GetGlobals();
                if (target.Calls.Contains(memberId) || target.Calls.Count >= globals.GetMaxWarCallsForTarget() ||
                    war.Teams.SelectMany(t => t.Members).Count(m => m.Calls.Contains(memberId)) >= globals.GetMaxWarCallsForPlayer())
                    return false;

                target.Calls.Add(memberId);
                return true;
            });
        }

        public bool ReserveDonation(long warId, long clanId, long donorId, long targetId, LogicCharacterData unit, long token, int now)
        {
            return this.Change(warId, war =>
            {
                WarParticipant target = war.Member(targetId);
                if (!war.InPreparation(now) || target?.ClanId != clanId || unit == null || !unit.CanBeDonated() ||
                    unit.GetVillageType() != 0 || token == 0)
                    return false;

                target.Reservations.RemoveAll(d => d.Expires <= now);
                var castle = target.Castle();
                foreach (WarDonation other in target.Reservations)
                    castle.AddDonation(other.DonorId, (LogicCharacterData)LogicDataTables.GetDataById(other.UnitId), 0);
                if (!castle.CanAddDonation(donorId, unit, war.Teams.First(t => t.ClanId == clanId).Level))
                    return false;
                target.Reservations.Add(new WarDonation { DonorId = donorId, UnitId = unit.GetGlobalID(), Token = token, Expires = now + 60 });
                return true;
            });
        }

        public bool ConfirmDonation(long warId, long clanId, long donorId, long token, int unitId, int? donatedLevel, int? timestamp = null)
        {
            return this.Write(command =>
            {
                WarDocument war = Read(command, "id=@key", warId).SingleOrDefault();
                int now = timestamp ?? Supercell.Magic.Servers.Core.Util.TimeUtil.GetTimestamp();
                if (war == null || !war.InPreparation(now))
                    return false;
                WarTeam team = war.Teams.Find(t => t.ClanId == clanId);
                if (team == null)
                    return false;
                foreach (WarParticipant target in team.Members)
                {
                    WarDonation donation = target.Reservations.Find(d => d.DonorId == donorId && d.Token == token && d.UnitId == unitId && d.Expires > now);
                    if (donation == null)
                        continue;

                    target.Reservations.Remove(donation);
                    if (donatedLevel is int level)
                    {
                        LogicCharacterData unit = (LogicCharacterData)LogicDataTables.GetDataById(unitId);
                        int bonus = LogicDataTables.GetAllianceLevel(team.Level).GetTroopDonationUpgrade();
                        donation.Level = Math.Min(unit.GetMaxDonationLevel(target.CastleLevel), level + bonus);
                        // A troop can be dismissed before Game sees our acknowledgment.
                        // Record the accepted payment and the castle in the same transaction.
                        command.Parameters.Clear();
                        command.CommandText = "INSERT INTO war_donation_receipts VALUES(@token,@clan,@donor,@unit) ON CONFLICT DO NOTHING";
                        command.Bind("@token", token);
                        command.Bind("@clan", clanId);
                        command.Bind("@donor", donorId);
                        command.Bind("@unit", unitId);
                        if (command.ExecuteNonQuery() != 1)
                            return false;
                        target.Donations.Add(donation);
                    }
                    Save(command, war);
                    return true;
                }
                return false;
            });
        }

        internal bool WasDelivered(long clanId, long donorId, long token, int unitId)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            command.CommandText = @"SELECT 1 FROM war_donation_receipts WHERE token=@token AND clan_id=@clan
                AND donor_id=@donor AND unit_id=@unit";
            command.Bind("@token", token);
            command.Bind("@clan", clanId);
            command.Bind("@donor", donorId);
            command.Bind("@unit", unitId);
            return command.ExecuteScalar() != null;
        }

        public bool RemoveDonation(long warId, long clanId, long targetId, LogicCharacterData unit, int level, int now)
        {
            return this.Change(warId, war =>
            {
                WarParticipant target = war.Member(targetId);
                if (!war.InPreparation(now) || target?.ClanId != clanId || unit == null)
                    return false;
                return target.Donations.RemoveAll(d => d.UnitId == unit.GetGlobalID() && d.Level == level) > 0;
            });
        }

        // A versioned row is acknowledged only after that clan's header and notifications
        // have been processed. A concurrent Home result supersedes an earlier pending update.
        public List<(WarDocument War, long Clan, bool HeaderOnly)> PendingUpdates()
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            command.CommandText = @"SELECT w.id, w.version, w.body, u.clan_id, u.header_only
                FROM war_updates u JOIN clan_wars w ON w.id=u.war_id ORDER BY w.id";
            using DbDataReader reader = command.ExecuteReader();
            var pending = new List<(WarDocument, long, bool)>();
            while (reader.Read())
            {
                WarDocument war = JsonSerializer.Deserialize<WarDocument>(reader.GetString(2));
                war.Id = reader.GetInt64(0);
                war.Version = reader.GetInt64(1);
                pending.Add((war, reader.GetInt64(3), reader.GetInt64(4) != 0));
            }
            return pending;
        }

        // A deleted search must still clear the clan's durable header after a service restart.
        public List<(long War, long Clan)> PendingRemovals()
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            command.CommandText = "SELECT war_id, clan_id FROM war_search_removals";
            using DbDataReader reader = command.ExecuteReader();
            var pending = new List<(long, long)>();
            while (reader.Read())
                pending.Add((reader.GetInt64(0), reader.GetInt64(1)));
            return pending;
        }

        public void AcknowledgeUpdate(long warId, long clanId, long version)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            command.CommandText = version == 0
                ? "DELETE FROM war_search_removals WHERE war_id=@war AND clan_id=@clan"
                : "DELETE FROM war_updates WHERE war_id=@war AND clan_id=@clan AND version=@version";
            command.Bind("@war", warId);
            command.Bind("@clan", clanId);
            command.Bind("@version", version);
            command.ExecuteNonQuery();
        }

        public List<WarDocument> History(long clanId)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            return Read(command, FOR_CLAN + " AND phase=6 ORDER BY deadline DESC, id DESC LIMIT 50", clanId);
        }

        public List<(long WarId, long AvatarId, WarReward Reward, bool Friendly)> PendingRewards(bool readyOnly = false)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            // Stream acknowledges the settlement after saving clan XP and confirming
            // that Game persisted every promotion. Never release loot against the old treasury level.
            // A prior settlement for either clan may still have an outstanding promotion.
            // Match time determines order because a clan can join an older search.
            command.CommandText = @"SELECT r.war_id, r.avatar_id, r.reward, r.friendly
                FROM war_rewards r JOIN clan_wars w ON w.id=r.war_id
                WHERE @ready=0 OR NOT EXISTS (
                    SELECT 1 FROM war_updates u JOIN clan_wars pending ON pending.id=u.war_id
                    WHERE u.clan_id IN (w.first_clan, w.second_clan) AND pending.phase=6
                        AND (pending.deadline, pending.id) <= (w.deadline, w.id))
                ORDER BY w.deadline, w.id, r.avatar_id";
            command.Bind("@ready", readyOnly ? 1 : 0);
            using DbDataReader reader = command.ExecuteReader();
            var pending = new List<(long, long, WarReward, bool)>();
            while (reader.Read())
                pending.Add((reader.GetInt64(0), reader.GetInt64(1), JsonSerializer.Deserialize<WarReward>(reader.GetString(2)), reader.GetInt64(3) != 0));
            return pending;
        }

        public void AcknowledgeReward(long warId, long avatarId)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            command.CommandText = "DELETE FROM war_rewards WHERE war_id=@war AND avatar_id=@avatar";
            command.Bind("@war", warId);
            command.Bind("@avatar", avatarId);
            command.ExecuteNonQuery();
        }

        private bool Change(long warId, Func<WarDocument, bool> change)
        {
            return this.Write(command =>
            {
                WarDocument war = Read(command, "id=@key", warId).SingleOrDefault();
                if (war == null || war.Phase == WarPhase.Ended || !change(war))
                    return false;

                Save(command, war);
                if (war.Phase == WarPhase.Ended)
                {
                    foreach (WarParticipant player in war.Teams.SelectMany(team => team.Members))
                    {
                        command.Parameters.Clear();
                        command.CommandText = "INSERT INTO war_rewards VALUES(@war,@avatar,@friendly,@reward)";
                        command.Bind("@war", war.Id);
                        command.Bind("@avatar", player.AvatarId);
                        command.Bind("@friendly", war.Friendly ? 1 : 0);
                        command.Bind("@reward", JsonSerializer.Serialize(player.Reward));
                        command.ExecuteNonQuery();
                    }
                }
                return true;
            });
        }

        // Reserve the target and an attack in the same transaction. A lost Home process
        // cannot keep a target busy forever or restore a spent attempt on reconnect.
        internal const int ATTACK_TIMEOUT = 300;
        private const int RESULT_GRACE = 30;
        private int? m_recoveryUntil;

        public bool BeginAttack(long warId, long clanId, long attackerId, long defenderId, long liveReplayId, int now)
        {
            return this.Change(warId, war =>
            {
                WarParticipant defender = war.Member(defenderId);
                if (war.Phase != WarPhase.Battle || now < war.BattleTime || now >= war.EndTime ||
                    war.Member(attackerId)?.ClanId != clanId || defender == null || defender.ClanId == clanId || liveReplayId == 0 ||
                    war.Attacks.Count(a => a.AttackerId == attackerId) >= war.AttacksPerMember ||
                    war.Attacks.Any(a => a.LiveReplayId == liveReplayId || a.AttackerId == attackerId && a.DefenderId == defenderId ||
                                         !a.Finished && (a.AttackerId == attackerId || a.DefenderId == defenderId)))
                    return false;

                war.Attacks.Add(new WarAttack { AttackerId = attackerId, DefenderId = defenderId, LiveReplayId = liveReplayId, StartTime = now });
                return true;
            });
        }

        public bool RevealAttack(long warId, long liveReplayId, int now)
        {
            return this.Write(command =>
            {
                WarDocument war = Read(command, "id=@key", warId).SingleOrDefault();
                WarAttack attack = war?.Attacks.FirstOrDefault(a => a.LiveReplayId == liveReplayId && !a.Finished);
                if (attack == null || now < attack.StartTime || now >= attack.StartTime + ATTACK_TIMEOUT)
                    return false;

                // Home may retry the same reveal after losing the acknowledgement.
                if (attack.RevealTime != 0)
                    return attack.RevealTime == now;
                attack.RevealTime = now;
                Save(command, war);
                return true;
            });
        }

        public bool AbortAttack(long warId, long liveReplayId)
        {
            return this.Change(warId, war => war.Attacks.RemoveAll(a => a.LiveReplayId == liveReplayId && !a.Finished) == 1);
        }

        public bool FinishAttack(long warId, long liveReplayId, int stars, int destruction, int duration, long replayId, int now, string replayJson = null)
        {
            return this.RecordFinish(warId, liveReplayId, stars, destruction, duration, replayId, now, replayJson).Recorded;
        }

        internal (bool Accepted, bool Recorded) RecordFinish(long warId, long liveReplayId, int stars, int destruction,
            int duration, long replayId, int now, string replayJson)
        {
            // The result and replay must survive Home exiting before Stream answers.
            return this.Write(command =>
            {
                WarDocument war = Read(command, "id=@key", warId).SingleOrDefault();
                WarAttack attack = war?.Attacks.FirstOrDefault(a => a.LiveReplayId == liveReplayId);
                if (attack == null)
                    return (false, false);

                // A lost acknowledgement may arrive after settlement or replay attachment.
                if (attack.Finished)
                {
                    bool duplicate = attack.FinishTime != 0 && attack.FinishTime == now &&
                        attack.Stars == stars && attack.Destruction == destruction && attack.Duration == duration;
                    return (duplicate, false);
                }

                if (war.Phase != WarPhase.Battle || now < attack.StartTime || now > attack.StartTime + ATTACK_TIMEOUT ||
                    stars is < 0 or > 3 || destruction is < 0 or > 100 || duration is < 0 or > ATTACK_TIMEOUT)
                    return (false, false);

                attack.NewStars = Math.Max(0, stars - (war.BestAttack(attack.DefenderId)?.Stars ?? 0));
                attack.Stars = stars;
                attack.Destruction = destruction;
                attack.Duration = duration;
                attack.ReplayId = replayId;
                attack.FinishTime = now;
                attack.Finished = true;
                Save(command, war);
                if (replayId == 0 && replayJson != null)
                {
                    command.Parameters.Clear();
                    command.CommandText = "INSERT INTO war_replays VALUES(@war,@live,@after,@payload)";
                    command.Bind("@war", warId);
                    command.Bind("@live", liveReplayId);
                    command.Bind("@after", now + WarReplayDelivery.REQUEST_TIMEOUT);
                    command.Bind("@payload", replayJson);
                    command.ExecuteNonQuery();
                }
                return (true, true);
            });
        }

        public List<(long WarId, long LiveReplayId, string Json)> PendingReplays(int now)
        {
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            command.CommandText = "SELECT war_id, live_id, payload FROM war_replays WHERE retry_after <= @now";
            command.Bind("@now", now);
            using DbDataReader rows = command.ExecuteReader();
            var pending = new List<(long, long, string)>();
            while (rows.Read())
                pending.Add((rows.GetInt64(0), rows.GetInt64(1), rows.GetString(2)));
            return pending;
        }

        public bool AttachReplay(long warId, long liveReplayId, long replayId)
        {
            if (replayId <= 0)
                return false;
            return this.Write(command =>
            {
                WarDocument war = Read(command, "id=@key", warId).SingleOrDefault();
                WarAttack attack = war?.Attacks.FirstOrDefault(a => a.LiveReplayId == liveReplayId);
                if (attack == null || !attack.Finished || attack.ReplayId != 0)
                    return false;

                command.Parameters.Clear();
                command.CommandText = "DELETE FROM war_replays WHERE war_id=@war AND live_id=@live";
                command.Bind("@war", warId);
                command.Bind("@live", liveReplayId);
                if (command.ExecuteNonQuery() != 1)
                    return false;

                attack.ReplayId = replayId;
                if (war.Phase == WarPhase.Ended)
                {
                    // A late link only enriches history. Never enqueue the settled clan result again.
                    command.CommandText = "UPDATE clan_wars SET body=@body WHERE id=@war";
                    command.Bind("@body", JsonSerializer.Serialize(war));
                    command.ExecuteNonQuery();
                }
                else
                    Save(command, war);
                return true;
            });
        }

        public void Advance(int now)
        {
            // On restart the first tick can run before Home reconnects. Allow its
            // outbox to replay timely completions before committing zero scores.
            this.m_recoveryUntil ??= now + RESULT_GRACE;
            using DbConnection db = DatabaseStorage.OpenConnection(this.m_path);
            using DbCommand command = db.CreateCommand();
            this.AdvanceLeagues(now);
            command.CommandText = "SELECT 1 FROM clan_wars WHERE phase=2 LIMIT 1 OFFSET 1";
            if (command.ExecuteScalar() != null)
                this.MatchWaiting(now);

            command.CommandText = "SELECT id FROM clan_wars WHERE phase IN (4,5) AND deadline<=@now";
            command.Bind("@now", now);
            List<long> due = new();
            using (DbDataReader reader = command.ExecuteReader())
                while (reader.Read())
                    due.Add(reader.GetInt64(0));

            foreach (long id in due)
            {
                this.Change(id, war =>
                {
                    if (war.Phase == WarPhase.Preparation && now >= war.BattleTime)
                        war.Phase = WarPhase.Battle;

                    if (now < this.m_recoveryUntil && war.Attacks.Any(a => !a.Finished))
                        return false;

                    foreach (WarAttack attack in war.Attacks.Where(a => !a.Finished && now >= a.StartTime + ATTACK_TIMEOUT + RESULT_GRACE))
                        attack.Finished = true;

                    if (now >= war.EndTime && war.Attacks.All(a => a.Finished))
                        war.Settle();

                    return true;
                });
            }
            if (due.Count != 0)
                this.AdvanceLeagues(now);
        }
    }
}
