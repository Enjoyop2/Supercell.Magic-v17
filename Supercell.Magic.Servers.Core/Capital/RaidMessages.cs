namespace Supercell.Magic.Servers.Core.Capital
{
    using System.Linq;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Util;

    public static class RaidMessages
    {
        public static CapitalRaidAllianceEntry Alliance(AllianceDocument clan)
        {
            var entry = new CapitalRaidAllianceEntry();
            entry.SetAllianceId(clan.Id);
            entry.SetAllianceName(clan.Header.GetAllianceName());
            entry.SetAllianceBadgeInfo(clan.Header.GetAllianceBadgeInfo());
            entry.SetAllianceExpLevel(clan.Header.GetExpLevel());
            return entry;
        }

        public static LogicArrayList<CapitalRaidMemberEntry> Members(CapitalRaid raid)
        {
            var members = new LogicArrayList<CapitalRaidMemberEntry>();
            foreach (var group in raid.Attacks.GroupBy(a => a.Player))
            {
                var member = new CapitalRaidMemberEntry();
                member.SetSeasonId(raid.Season);
                member.SetAvatarId(group.Key);
                member.SetName(group.First().Name);
                member.SetAttackCount(group.Count());
                member.SetAttackLimit(CapitalRaid.ATTACKS);
                member.SetBonusAttacks(raid.Bonus(group.Key));
                member.SetTotalLooted(group.Sum(a => a.Gold));
                var entries = new LogicArrayList<CapitalRaidAttackReplayEntry>();
                foreach (var attack in group)
                {
                    var entry = new CapitalRaidAttackReplayEntry();
                    entry.SetRaidId(raid.Id);
                    entry.SetStreamId(attack.Replay);
                    entry.SetReplayId(attack.Replay);
                    int[] version = attack.ReplayVersion ?? CapitalAttack.CurrentVersion;
                    entry.SetMajorVersion(version[0]);
                    entry.SetMinorVersion(version[1]);
                    entry.SetContentVersion(version[2]);
                    entries.Add(entry);
                }
                member.SetAttacks(entries);
                members.Add(member);
            }
            return members;
        }

        private static LogicArrayList<CapitalRaidSummaryEntry> Summaries(CapitalRaid raid, AllianceDocument clan)
        {
            var summaries = new LogicArrayList<CapitalRaidSummaryEntry>();
            if (raid.Target == null) return summaries;
            var entry = new CapitalRaidSummaryEntry();
            entry.SetRaidId(raid.Id);
            entry.SetSeasonId(raid.Season);
            entry.SetAttackerAlliance(Alliance(clan));
            entry.SetValue24(raid.Season);
            entry.SetDefenderAlliance(Alliance(ServerDocument.Load<AllianceDocument>(raid.Defender)));
            var districts = new LogicArrayList<CapitalRaidDistrictSummaryEntry>();
            foreach (var id in raid.Target.Maps.Keys.Union(raid.Attacks.Select(a => a.District)))
            {
                var attacks = raid.Attacks.Where(a => a.District == id).ToList();
                var district = new CapitalRaidDistrictSummaryEntry();
                district.SetDistrict((LogicCapitalDistrictData)LogicDataTables.GetDataById(id));
                district.SetDestructionPercentage(attacks.LastOrDefault()?.Damage ?? 0);
                district.SetAttackCount(attacks.Count);
                district.SetTotalLooted(attacks.Sum(a => a.Gold));
                districts.Add(district);
            }
            entry.SetDistricts(districts);
            summaries.Add(entry);
            return summaries;
        }

        public static CapitalRaidSeasonDataMessage Season(CapitalRaid raid, AllianceDocument clan)
        {
            var reply = new CapitalRaidSeasonDataMessage();
            reply.SetSeasonId(raid.Season);
            reply.SetSummaryEntries(Summaries(raid, clan));
            return reply;
        }

        public static CapitalRaidDataMessage Visit(CapitalRaid raid, AllianceDocument clan)
        {
            var reply = new CapitalRaidDataMessage();
            var header = new CapitalRaidHeaderData();
            header.SetRaidId(raid.Id);
            header.SetSeasonId(raid.Season);
            header.SetValue32(raid.Season);
            header.SetEndTime(raid.End);
            header.SetState((int)War.WarPhase.Battle);
            reply.SetCapitalRaidHeaderData(header);
            reply.SetAttackerAlliance(Alliance(clan));
            reply.SetDefenderAlliance(Alliance(ServerDocument.Load<AllianceDocument>(raid.Defender)));
            var districts = new LogicArrayList<CapitalRaidDistrictEntry>();
            var info = raid.Target.Info();
            int now = Util.TimeUtil.GetTimestamp();
            foreach (int id in raid.Target.Maps.Keys)
            {
                var last = raid.Attacks.LastOrDefault(a => a.District == id);
                var pending = raid.Pending.Find(a => a.District == id && !a.IsExpired(now));
                var district = new CapitalRaidDistrictEntry();
                district.SetDistrict((LogicCapitalDistrictData)LogicDataTables.GetDataById(id));
                district.SetState(pending != null ? 3 : last?.Destroyed == true ? 4 : 2);
                district.SetDistrictHallLevel(info.GetDistrict(district.GetDistrict()).GetDistrictHallLevel());
                district.SetDestructionPercentage(last?.Damage ?? 0);
                district.SetStars(last?.Stars ?? 0);
                district.SetAttackCount(raid.Attacks.Count(a => a.District == id));
                district.SetAttackerName(pending?.Name ?? "");
                districts.Add(district);
            }
            reply.SetCapitalRaidDistrictEntries(districts);
            var stream = new LogicArrayList<CapitalRaidStreamEntry>();
            foreach (var attack in raid.Attacks)
            {
                var entry = new CapitalRaidStreamEntry();
                entry.SetStreamId(attack.Replay);
                entry.SetRaidId(raid.Id);
                entry.SetAttackerId(attack.Player);
                entry.SetAllianceId(clan.Id);
                entry.SetAttackerName(attack.Name);
                entry.SetReplayId(attack.Replay);
                entry.SetDistrict((LogicCapitalDistrictData)LogicDataTables.GetDataById(attack.District));
                entry.SetStars(attack.Stars);
                entry.SetDestructionPercentage(attack.Damage);
                int[] version = attack.ReplayVersion ?? CapitalAttack.CurrentVersion;
                entry.SetMajorVersion(version[0]);
                entry.SetMinorVersion(version[1]);
                entry.SetContentVersion(version[2]);
                entry.SetLoot(attack.Gold);
                entry.SetValue104(attack.Replay);
                stream.Add(entry);
            }
            reply.SetCapitalRaidStreamEntries(stream);
            return reply;
        }

        public static CapitalRaidHistoryMessage History(CapitalClan state, AllianceDocument clan)
        {
            var history = new CapitalRaidHistoryMessage();
            history.SetAllianceId(state.Id);
            var seasons = new LogicArrayList<CapitalRaidSeasonSummaryEntry>();
            foreach (var raid in state.History)
            {
                var entry = new CapitalRaidSeasonSummaryEntry();
                entry.SetSeasonId(raid.Season);
                entry.SetAlliance(Alliance(clan));
                entry.SetValue16(raid.Season);
                entry.SetEndTime(raid.End);
                var summary = new CapitalRaidMembersSummaryEntry();
                summary.SetMemberCount(raid.Attacks.Select(a => a.Player).Distinct().Count());
                summary.SetAttackCount(raid.Attacks.Count);
                summary.SetTotalLooted(raid.Attacks.Sum(a => a.Gold));
                entry.SetMembersSummary(summary);
                entry.SetRaids(Summaries(raid, clan));
                entry.SetScoreChange(raid.Points);
                entry.SetRaidMedals(raid.Medals);
                seasons.Add(entry);
            }
            history.SetSeasonEntries(seasons);
            return history;
        }

        public static CapitalRaidSeasonResultsMessage Results(CapitalRaid raid, AllianceDocument clan)
        {
            var reply = new CapitalRaidSeasonResultsMessage();
            reply.SetAlliance(Alliance(clan));
            reply.SetCapitalRaidSummaryEntries(Summaries(raid, clan));
            reply.SetCapitalRaidMembersList(Members(raid));
            reply.SetRaidMedals(raid.Medals);
            reply.SetPreviousScore(raid.PreviousScore);
            reply.SetScore(raid.PreviousScore + raid.Points);
            return reply;
        }
    }
}
