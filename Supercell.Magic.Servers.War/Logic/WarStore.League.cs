namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using System.Text.Json;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.War;

    public sealed partial class WarStore
    {
        // A clan's league projection is independent of its own war map and XP settlement.
        private static void QueueLeague(DbCommand command, long league, long war = 0, long clan = 0)
        {
            // If two different matches change before Stream confirms the first, send the entire bracket.
            Query(command, @"INSERT INTO league_updates(clan, league, version, pending, war)
                SELECT clan, league, 1, 1, @p1 FROM league_clans WHERE league=@p0 AND (@p2=0 OR clan=@p2)
                ON CONFLICT(clan) DO UPDATE SET league=excluded.league, version=league_updates.version+1, pending=1,
                    war=CASE WHEN league_updates.pending=1 AND league_updates.war<>excluded.war THEN 0 ELSE excluded.war END", league, war, clan).ExecuteNonQuery();
        }

        public List<(long Clan, long Version, long League, long War)> PendingLeagueUpdates()
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var command = db.CreateCommand();
            using var rows = Query(command, "SELECT clan,version,league,war FROM league_updates WHERE pending=1").ExecuteReader();
            var updates = new List<(long, long, long, long)>();
            while (rows.Read())
                updates.Add((rows.GetInt64(0), rows.GetInt64(1), rows.GetInt64(2), rows.GetInt64(3)));
            return updates;
        }

        public void AcknowledgeLeagueUpdate(long clan, long version)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var command = db.CreateCommand();
            Query(command, "UPDATE league_updates SET pending=0 WHERE clan=@p0 AND version=@p1", clan, version).ExecuteNonQuery();
        }

        private static DbCommand Query(DbCommand command, string sql, params object[] args)
        {
            command.Parameters.Clear();
            command.CommandText = sql;
            for (int i = 0; i < args.Length; i++)
                command.Bind("@p" + i, args[i]);
            return command;
        }

        private static WarLeagueSeason LoadLeague(DbCommand command, long id)
        {
            string body = (string)Query(command, "SELECT body FROM war_leagues WHERE id=@p0", id).ExecuteScalar();
            return body == null ? null : JsonSerializer.Deserialize<WarLeagueSeason>(body);
        }

        private static List<WarDocument> Games(DbCommand command, long id)
        {
            return Read(command, "id IN (SELECT war FROM league_rounds WHERE league=@key) ORDER BY id", id);
        }

        private static void SaveLeague(DbCommand command, WarLeagueSeason league)
        {
            Query(command, "UPDATE war_leagues SET started=@p0,due=@p1,body=@p2 WHERE id=@p3",
                league.Start, league.Due, JsonSerializer.Serialize(league), league.Id).ExecuteNonQuery();
        }

        public bool JoinLeague(LogicCalendarEventWarLeague season, WarTeam team, int size, int tier, int now)
        {
            if (season == null || team == null || !season.IsSignupPossible(now) || now >= season.GetEndTime() ||
                team.ClanId == 0 || team.Members.Count < size || team.Members.Count > 50 ||
                team.Members.Any(m => m.ClanId != team.ClanId || m.AvatarId == 0 || string.IsNullOrEmpty(m.Snapshot)) ||
                team.Members.Select(m => m.AvatarId).Distinct().Count() != team.Members.Count)
                return false;

            var config = season.Save();
            int capacity = LogicJSONHelper.GetInt(config, "bracketSize");
            int day = LogicJSONHelper.GetInt(config, "warDuration") / 2;
            if (capacity is < 2 or > 8 || capacity % 2 != 0 || size <= 0 || day <= 0 || LogicJSONHelper.GetInt(config, "warAttacks") != 1)
                return false;

            return this.Write(command =>
            {
                int eventId = season.GetId();
                if (IsBusy(command, team.ClanId) || Query(command, "SELECT 1 FROM league_clans WHERE clan=@p0 AND event=@p1",
                        team.ClanId, eventId).ExecuteScalar() != null)
                    return false;

                foreach (var member in team.Members)
                    if (Query(command, "SELECT 1 FROM league_rosters WHERE player=@p0 AND event=@p1", member.AvatarId, eventId).ExecuteScalar() != null)
                        return false;

                int previous = Tier(command, team.ClanId);
                tier = WarLeagueResultUtil.GetWarLeagueDataByType(Math.Max(1, previous > 0 ? previous : tier)).GetInstanceID();
                if (season.GetWarSizes(WarLeagueResultUtil.GetWarLeagueDataByType(tier)).IndexOf(size) < 0)
                    return false;

                long id = Convert.ToInt64(Query(command, @"SELECT id FROM war_leagues WHERE event=@p0 AND size=@p1 AND tier=@p2
                    AND started=0 AND due>0 ORDER BY id LIMIT 1", eventId, size, tier).ExecuteScalar());
                WarLeagueSeason league;
                if (id == 0)
                {
                    id = (long)Query(command, @"INSERT INTO war_leagues(event,size,tier,started) VALUES(@p0,@p1,@p2,0) RETURNING id",
                        eventId, size, tier).ExecuteScalar();
                    league = new WarLeagueSeason
                    {
                        Id = id, Event = eventId, EventStart = season.GetStartTime(), Tier = tier, Capacity = capacity, Size = size, Day = day,
                        Due = season.GetStartTime() + LogicJSONHelper.GetInt(config, "signupDuration") + 1,
                        Multipliers = new[]
                        {
                            season.GetAllianceWarWinLootMultiplier(), season.GetAllianceWarDrawLootMultiplier(), season.GetAllianceWarLooseLootMultiplier(),
                            LogicJSONHelper.GetInt(config, "warWinLootMultiplierOre"), LogicJSONHelper.GetInt(config, "warDrawLootMultiplierOre"),
                            LogicJSONHelper.GetInt(config, "warLoseLootMultiplierOre")
                        }
                    };
                }
                else
                    league = LoadLeague(command, id);

                league.Teams.Add(team);
                Query(command, "INSERT INTO league_clans VALUES(@p0,@p1,@p2,1)", team.ClanId, eventId, id).ExecuteNonQuery();
                foreach (var member in team.Members)
                    Query(command, "INSERT INTO league_rosters VALUES(@p0,@p1,@p2)", member.AvatarId, eventId, id).ExecuteNonQuery();

                if (league.Teams.Count == league.Capacity)
                {
                    league.Due = now;
                    Schedule(command, league, now);
                }
                else
                    QueueLeague(command, league.Id, clan: team.ClanId);
                SaveLeague(command, league);
                return true;
            });
        }

        private static void Schedule(DbCommand command, WarLeagueSeason league, int now)
        {
            if (league.Teams.Count < 2)
            {
                league.Due = 0;
                Query(command, "UPDATE league_clans SET active=0 WHERE league=@p0", league.Id).ExecuteNonQuery();
                QueueLeague(command, league.Id);
                return;
            }
            if (league.Start == 0)
                league.Start = league.Due;
            while (league.RoundsCreated < league.Rounds && league.Due <= now)
            {
                int round = league.RoundsCreated++;
                foreach (var (first, second) in league.Matches(round))
                {
                    var war = league.Prepare(first, second, round);
                    Save(command, war);
                    Query(command, "INSERT INTO league_rounds VALUES(@p0,@p1)", league.Id, war.Id).ExecuteNonQuery();
                }
                league.Due = league.RoundsCreated == league.Rounds ? league.End : league.Start + league.RoundsCreated * league.Day;
            }
        }

        private void AdvanceLeagues(int now)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var cmd = db.CreateCommand();
            const string due = "SELECT id FROM war_leagues WHERE due>0 AND due<=@p0";
            if (Query(cmd, due, now).ExecuteScalar() == null)
                return;

            this.Write(command =>
            {
                var ids = new List<long>();
                using (var rows = Query(command, due, now).ExecuteReader())
                    while (rows.Read()) ids.Add(rows.GetInt64(0));
                foreach (long id in ids)
                {
                    var league = LoadLeague(command, id);
                    Schedule(command, league, now);
                    if (league.Start > 0 && now >= league.End)
                    {
                        var wars = Games(command, id);
                        if (wars.All(w => w.Phase == WarPhase.Ended))
                            SettleLeague(command, league, wars);
                    }
                    SaveLeague(command, league);
                }
                return true;
            });
        }

        private static void SettleLeague(DbCommand command, WarLeagueSeason league, List<WarDocument> wars)
        {
            int tier = league.Tier;
            var data = WarLeagueResultUtil.GetWarLeagueDataByType(tier);
            int count = league.Teams.Count;
            foreach (var row in league.Standings(wars))
            {
                int next = tier;
                if (WarLeagueResultUtil.ShouldPromote(tier, count, row.Rank, row.Stars, row.Destruction, data.GetNumPromotions()))
                    next++;
                else if (WarLeagueResultUtil.ShouldDemote(tier, count, row.Rank, row.Stars, row.Destruction, data.GetNumDemotions()))
                    next--;

                Query(command, @"INSERT INTO league_rankings VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11)",
                    league.Event, row.Team.ClanId, league.SeasonStart, tier, next, row.Team.Name ?? string.Empty, row.Team.Badge,
                    row.Team.Level, row.Rank, row.AttackStars, row.BonusStars, row.Destruction).ExecuteNonQuery();
                foreach (var member in row.Team.Members)
                    LeagueMedals.Credit(command, member.AvatarId, row.Medals(tier, member.AvatarId));
            }
            Query(command, "UPDATE league_clans SET active=0 WHERE league=@p0", league.Id).ExecuteNonQuery();
            league.Settled = true;
            league.Due = 0;
            QueueLeague(command, league.Id);
        }

        private static int Tier(DbCommand command, long clan)
        {
            return Convert.ToInt32(Query(command, "SELECT next_tier FROM league_rankings WHERE clan=@p0 ORDER BY season DESC LIMIT 1", clan).ExecuteScalar());
        }

        public int LeagueTier(long clan)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var command = db.CreateCommand();
            return Tier(command, clan);
        }

        public bool Bonuses(long id, long clan, long[] players, int now)
        {
            if (players == null || players.Length == 0 || players.Distinct().Count() != players.Length)
                return false;
            return this.Write(command =>
            {
                var league = LoadLeague(command, id);
                if (league == null || !league.Settled || league.Distributed.Contains(clan) ||
                    now < league.End || now >= WarLeagueMap.Header(league, now).GetBonusExpiryTime())
                    return false;

                var team = league.Teams.Find(t => t.ClanId == clan);
                if (team == null || players.Any(player => team.Members.All(m => m.AvatarId != player)))
                    return false;
                var data = WarLeagueResultUtil.GetWarLeagueDataByType(league.Tier);
                var result = new WarLeagueStanding(team, Games(command, id), league.Tier);
                if (players.Length > data.GetMinNumMedalBonuses() + result.Wins)
                    return false;
                foreach (long player in players)
                    LeagueMedals.Credit(command, player, data.GetBonusMedalReward());
                league.Distributed.Add(clan);
                SaveLeague(command, league);
                return true;
            });
        }

        public WarLeagueDataMessage LeagueData(long clan, int now = 0)
        {
            var (league, wars) = this.LeagueSnapshot(clan);
            return league == null || league.Start == 0 ? null : WarLeagueMap.Data(league, wars, now);
        }

        internal (WarLeagueSeason League, List<WarDocument> Wars) LeagueSnapshot(long clan)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var tx = db.BeginSnapshot();
            using var command = db.CreateCommand();
            command.Transaction = tx;
            var id = Query(command, "SELECT league FROM league_clans WHERE clan=@p0 ORDER BY league DESC LIMIT 1", clan).ExecuteScalar();
            if (id == null)
                return default;
            var league = LoadLeague(command, (long)id);
            return (league, Games(command, league.Id));
        }

        public WarDocument Preparation(long clan)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var command = db.CreateCommand();
            return Read(command, FOR_CLAN + " AND phase=4 ORDER BY id DESC LIMIT 1", clan).FirstOrDefault();
        }

        public WarDocument SelectWar(long clan, long player, long id)
        {
            return this.Write(command =>
            {
                var war = Read(command, "id=@key", id).SingleOrDefault();
                if (war == null || war.LeagueId == 0 || !war.Teams.Any(t => t.ClanId == clan) ||
                    Query(command, "SELECT max(league) FROM league_clans WHERE clan=@p0", clan).ExecuteScalar() is not long league || league != war.LeagueId)
                    return null;

                Query(command, "INSERT INTO league_views VALUES(@p0,@p1) ON CONFLICT(player) DO UPDATE SET war=excluded.war", player, id).ExecuteNonQuery();
                return war;
            });
        }

        public WarDocument View(long clan, long player)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var command = db.CreateCommand();
            var id = Query(command, @"SELECT war FROM league_views JOIN league_rounds USING(war)
                JOIN league_clans USING(league) JOIN clan_wars ON clan_wars.id=war
                WHERE player=@p0 AND clan=@p1 AND active=1 AND phase IN (4,5)", player, clan).ExecuteScalar();
            return id == null ? this.Find(clan) : Read(command, "id=@key", (long)id).Single();
        }
    }
}
