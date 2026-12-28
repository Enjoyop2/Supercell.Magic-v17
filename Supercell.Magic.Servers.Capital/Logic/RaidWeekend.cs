namespace Supercell.Magic.Servers.Capital.Logic
{
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Servers.Core.Capital;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.Message;

    internal static class RaidWeekend
    {
        private static int s_nextScan;

        internal static void Tick()
        {
            int now = TimeUtil.GetTimestamp();
            if (now < s_nextScan) return;
            s_nextScan = now + 30;
            SettleDue(now, null);
        }

        private static void SettleDue(int now, LogicClientAvatar requester)
        {
            var due = new List<long>();
            using (var db = DatabaseStorage.OpenConnection())
            using (var query = db.CreateCommand())
            {
                var d = DatabaseStorage.Dialect;
                query.CommandText = $"SELECT clan FROM capitals WHERE {d.JsonNumber("Raid.End", "body")} <= @now";
                query.Bind("@now", now);
                if (requester != null)
                {
                    // Membership may have changed between the attack and settlement.
                    query.CommandText += $@" AND (clan=@clan OR EXISTS
                        (SELECT 1 FROM {d.JsonArray("capitals.body", "Raid.Attacks")} a
                         WHERE {d.JsonNumber("Player", "a.value")}=@player))";
                    query.Bind("@clan", requester.IsInAlliance() ? (long)requester.GetAllianceId() : 0L);
                    query.Bind("@player", (long)requester.GetId());
                }
                using var reader = query.ExecuteReader();
                while (reader.Read()) due.Add(reader.GetInt64(0));
            }
            foreach (long id in due)
                Settle(id, now);
        }

        private static void Settle(long id, int now)
        {
            CapitalStore.Write(id, (state, command) =>
            {
                CapitalRaid.Settle(state, command, now);
                return true;
            });
        }

        internal static PiranhaMessage Handle(CapitalClan state, DbCommand command, AllianceDocument clan,
            LogicClientAvatar player, PiranhaMessage input, List<PiranhaMessage> updates)
        {
            int now = TimeUtil.GetTimestamp();
            CapitalRaid.Settle(state, command, now);
            var raid = state.Raid;
            raid?.Pending.RemoveAll(a => a.IsExpired(now));
            switch (input)
            {
                case CapitalRaidSignupMessage:
                    int start = CapitalRaid.Friday(now);
                    int end = start + (GamePlaySettings.CapitalRaidDebug ? 7 : 3) * 86400;
                    if (player.GetAllianceRole() is not (LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER or LogicAvatarAllianceRole.ELDER) ||
                        now >= end || state.History.Any(r => r.Season == start))
                        return new CapitalRaidSignupFailedMessage();
                    state.Raid ??= new CapitalRaid { Season = start, End = end };
                    if (state.Raid.Target == null) Match(state, clan, command);
                    return RaidMessages.Season(state.Raid, clan);
                case CapitalRaidVisitMessage visit:
                    if (raid?.Target == null || visit.GetRaidId() != null && (long)visit.GetRaidId() != raid.Id)
                        return new CapitalRaidVisitFailedMessage();
                    var list = new CapitalRaidMemberEntryListMessage();
                    list.SetMemberEntryList(RaidMessages.Members(raid));
                    updates.Add(list);
                    return RaidMessages.Visit(raid, clan);
                case CapitalRaidScoutDistrictMessage scout:
                    var district = scout.GetValue144();
                    if (raid?.Target == null || district == null || !raid.Target.Maps.TryGetValue(district.GetGlobalID(), out var map))
                        return new CapitalRaidScoutDistrictFailedMessage();
                    var enemy = ServerDocument.Load<AllianceDocument>(raid.Defender);
                    var reply = new CapitalRaidScoutDistrictDataMessage();
                    reply.SetValue176(now);
                    reply.SetVisitedAllianceEntry(RaidMessages.Alliance(enemy));
                    reply.SetVisitedCapitalContext(raid.Target.Context(district, enemy));
                    reply.SetVisitedClientHome(CapitalClan.Home(raid.Target.Id, map));
                    reply.SetVisitorAvatar(player);
                    return reply;
                case CapitalRaidAskHistoryMessage:
                    return RaidMessages.History(state, clan);
                case CapitalRaidAskSeasonResultsMessage:
                    return state.History.Count > 0 ? RaidMessages.Results(state.History[0], clan) : new CapitalRaidAskSeasonResultsFailedMessage();
                case CapitalRaidEndRaidDebugMessage when GamePlaySettings.CapitalRaidDebug && player.IsAllianceLeader() && raid != null:
                    raid.End = now;
                    CapitalRaid.Settle(state, command, now);
                    return null;
                case AllianceDistrictBattleReplayMessage replay:
                    return Replay(state, command, replay);
                default:
                    return null;
            }
        }

        // Request 10482 has no clan or season field. A player can leave the
        // awarding clan before opening the results screen.
        internal static PiranhaMessage AwardedResults(LogicClientAvatar player)
        {
            SettleDue(TimeUtil.GetTimestamp(), player);

            using var db = DatabaseStorage.OpenConnection();
            using var transaction = db.BeginSnapshot();
            using var command = db.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"SELECT r.clan, r.season, a.body FROM capital_results r
                LEFT JOIN capital_awards a ON a.clan=r.clan AND a.season=r.season WHERE r.player=@player";
            command.Bind("@player", (long)player.GetId());
            long id;
            int season;
            CapitalRaid raid;
            using (var row = command.ExecuteReader())
            {
                if (!row.Read()) return null;
                id = row.GetInt64(0);
                season = row.GetInt32(1);
                raid = row.IsDBNull(2) ? null : System.Text.Json.JsonSerializer.Deserialize<CapitalRaid>(row.GetString(2));
            }
            raid ??= CapitalStore.Load(command, id).History.Find(r => r.Season == season);
            if (raid == null) return new CapitalRaidAskSeasonResultsFailedMessage();
            var clan = raid.Attacker == null ? ServerCapital.Clan(id) : ServerDocument.Load<AllianceDocument>(raid.Attacker);
            return clan == null ? new CapitalRaidAskSeasonResultsFailedMessage() : RaidMessages.Results(raid, clan);
        }

        private static void Match(CapitalClan state, AllianceDocument clan, DbCommand command)
        {
            command.Parameters.Clear();
            var d = DatabaseStorage.Dialect;
            command.CommandText = $@"SELECT clan FROM capitals WHERE clan<>@id AND {d.JsonNumber("Raid.Season", "body")}=@season
                AND {d.JsonText("Raid.Target", "body")} IS NULL ORDER BY abs({d.JsonNumber("Score", "body")}-@score), clan LIMIT 1";
            command.Bind("@id", state.Id);
            command.Bind("@season", state.Raid.Season);
            command.Bind("@score", state.Score);
            if (command.ExecuteScalar() is not long id || ServerCapital.Clan(id) is not { } enemy) return;
            var other = CapitalStore.Load(command, id);
            state.Raid.Match(clan, enemy, other, DistrictSession.Defenses(other, enemy));
            other.Raid.Match(enemy, clan, state, DistrictSession.Defenses(state, clan));
            CapitalStore.Save(command, other);
        }

        private static PiranhaMessage Replay(CapitalClan state, DbCommand command, AllianceDistrictBattleReplayMessage request)
        {
            var failed = new AllianceDistrictBattleReplayFailedMessage();
            if (request.GetRaidId() == null || request.GetEntryId() == null) return failed;
            var raid = state.History.Prepend(state.Raid).FirstOrDefault(r => r?.Id == (long)request.GetRaidId());
            var attack = raid?.Attacks.Find(a => a.Replay == (long)request.GetEntryId());
            if (attack == null) return failed;
            command.Parameters.Clear();
            command.CommandText = "SELECT body FROM capital_replays WHERE id=@id AND raid=@raid";
            command.Bind("@id", attack.Replay);
            command.Bind("@raid", raid.Id);
            if (command.ExecuteScalar() is not byte[] data) return failed;
            var enemy = ServerDocument.Load<AllianceDocument>(raid.Defender);
            var reply = new AllianceDistrictBattleReplayDataMessage();
            reply.SetEntryId(attack.Replay);
            reply.SetValue176(raid.Id);
            reply.SetCapitalContext(raid.Target.Context((LogicCapitalDistrictData)LogicDataTables.GetDataById(attack.District), enemy));
            reply.SetCompressedReplayDataJSON(data);
            return reply;
        }
    }
}
