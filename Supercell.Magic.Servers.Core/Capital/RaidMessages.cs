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
            entry.SetValue0(clan.Id);
            entry.SetValue8(clan.Header.GetAllianceName());
            entry.SetValue24(clan.Header.GetAllianceBadgeInfo());
            entry.SetValue28(clan.Header.GetExpLevel());
            return entry;
        }

        public static LogicArrayList<CapitalRaidMemberEntry> Members(CapitalRaid raid)
        {
            var members = new LogicArrayList<CapitalRaidMemberEntry>();
            foreach (var group in raid.Attacks.GroupBy(a => a.Player))
            {
                var member = new CapitalRaidMemberEntry();
                member.SetValue0(raid.Season);
                member.SetValue8(group.Key);
                member.SetValue16(group.First().Name);
                member.SetValue32(group.Count());
                member.SetValue36(CapitalRaid.ATTACKS);
                member.SetValue40(raid.Bonus(group.Key));
                member.SetValue44(group.Sum(a => a.Gold));
                var entries = new LogicArrayList<CapitalRaidAttackReplayEntry>();
                foreach (var attack in group)
                {
                    var entry = new CapitalRaidAttackReplayEntry();
                    entry.SetRaidId(raid.Id);
                    entry.SetStreamId(attack.Replay);
                    entry.SetReplayId(attack.Replay);
                    // CapitalRaidInfoMember::buttonClicked (0x1003C9028) shows no replay of another version.
                    int[] version = attack.ReplayVersion ?? CapitalAttack.CurrentVersion;
                    entry.SetValue32(version[0]);
                    entry.SetValue36(version[1]);
                    entry.SetValue40(version[2]);
                    entries.Add(entry);
                }
                member.SetValue48(entries);
                members.Add(member);
            }
            return members;
        }

        private static LogicArrayList<CapitalRaidSummaryEntry> Summaries(CapitalRaid raid, AllianceDocument clan)
        {
            var summaries = new LogicArrayList<CapitalRaidSummaryEntry>();
            if (raid.Target == null) return summaries;
            var entry = new CapitalRaidSummaryEntry();
            entry.SetValue0(raid.Id);
            entry.SetValue8(raid.Season);
            entry.SetValue16(Alliance(clan));
            entry.SetValue24(raid.Season);
            entry.SetValue32(Alliance(ServerDocument.Load<AllianceDocument>(raid.Defender)));
            var districts = new LogicArrayList<CapitalRaidDistrictSummaryEntry>();
            foreach (var id in raid.Target.Maps.Keys.Union(raid.Attacks.Select(a => a.District)))
            {
                var attacks = raid.Attacks.Where(a => a.District == id).ToList();
                var district = new CapitalRaidDistrictSummaryEntry();
                district.SetValue0((LogicCapitalDistrictData)LogicDataTables.GetDataById(id));
                district.SetValue12(attacks.LastOrDefault()?.Damage ?? 0);
                district.SetValue20(attacks.Count);
                district.SetValue24(attacks.Sum(a => a.Gold));
                districts.Add(district);
            }
            entry.SetValue40(districts);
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
            header.SetValue0(raid.Season);
            header.SetValue32(raid.Season);
            header.SetValue16(raid.End);
            header.SetValue24((int)War.WarPhase.Battle);
            reply.SetCapitalRaidHeaderData(header);
            reply.SetValue152(Alliance(clan));
            reply.SetValue160(Alliance(ServerDocument.Load<AllianceDocument>(raid.Defender)));
            var districts = new LogicArrayList<CapitalRaidDistrictEntry>();
            var info = raid.Target.Info();
            int now = Util.TimeUtil.GetTimestamp();
            foreach (int id in raid.Target.Maps.Keys)
            {
                var last = raid.Attacks.LastOrDefault(a => a.District == id);
                var pending = raid.Pending.Find(a => a.District == id && !a.IsExpired(now));
                var district = new CapitalRaidDistrictEntry();
                district.SetValue0((LogicCapitalDistrictData)LogicDataTables.GetDataById(id));
                district.SetValue8(pending != null ? 3 : last?.Destroyed == true ? 4 : 2);
                // CapitalMapScreen::setupAttackingRaidDistricts (0x1003326D4).
                district.SetValue12(info.GetDistrict(district.GetValue0()).GetValue16());
                district.SetValue16(last?.Damage ?? 0);
                district.SetValue20(last?.Stars ?? 0);
                district.SetValue24(raid.Attacks.Count(a => a.District == id));
                district.SetValue32(pending?.Name ?? "");
                districts.Add(district);
            }
            reply.SetCapitalRaidDistrictEntries(districts);
            var stream = new LogicArrayList<CapitalRaidStreamEntry>();
            foreach (var attack in raid.Attacks)
            {
                var entry = new CapitalRaidStreamEntry();
                entry.SetValue8(attack.Replay);
                entry.SetValue16(raid.Id);
                entry.SetValue24(attack.Player);
                entry.SetValue32(clan.Id);
                entry.SetValue40(attack.Name);
                entry.SetValue56(attack.Replay);
                entry.SetValue64((LogicCapitalDistrictData)LogicDataTables.GetDataById(attack.District));
                // CapitalRaidDistrictDetailScreen::updateContent (0x1003C48D0).
                entry.SetValue76(attack.Stars);
                entry.SetValue80(attack.Damage);
                // CapitalRaidDistrictDetailScreen::update (0x1003C4FF4) turns the replay button off for another version.
                int[] version = attack.ReplayVersion ?? CapitalAttack.CurrentVersion;
                entry.SetValue88(version[0]);
                entry.SetValue92(version[1]);
                entry.SetValue96(version[2]);
                entry.SetValue100(attack.Gold);
                entry.SetValue104(attack.Replay);
                stream.Add(entry);
            }
            reply.SetCapitalRaidStreamEntries(stream);
            return reply;
        }

        public static CapitalRaidHistoryMessage History(CapitalClan state, AllianceDocument clan)
        {
            var history = new CapitalRaidHistoryMessage();
            history.SetValue144(state.Id);
            var seasons = new LogicArrayList<CapitalRaidSeasonSummaryEntry>();
            foreach (var raid in state.History)
            {
                var entry = new CapitalRaidSeasonSummaryEntry();
                entry.SetValue0(raid.Season);
                entry.SetValue8(Alliance(clan));
                entry.SetValue16(raid.Season);
                entry.SetValue20(raid.End);
                var summary = new CapitalRaidMembersSummaryEntry();
                summary.SetValue0(raid.Attacks.Select(a => a.Player).Distinct().Count());
                summary.SetValue4(raid.Attacks.Count);
                summary.SetValue16(raid.Attacks.Sum(a => a.Gold));
                entry.SetValue24(summary);
                entry.SetValue32(Summaries(raid, clan));
                entry.SetValue40(raid.Points);
                entry.SetValue44(raid.Medals);
                seasons.Add(entry);
            }
            history.SetSeasonEntries(seasons);
            return history;
        }

        public static CapitalRaidSeasonResultsMessage Results(CapitalRaid raid, AllianceDocument clan)
        {
            var reply = new CapitalRaidSeasonResultsMessage();
            reply.SetValue144(Alliance(clan));
            reply.SetCapitalRaidSummaryEntries(Summaries(raid, clan));
            reply.SetCapitalRaidMembersList(Members(raid));
            reply.SetValue168(raid.Medals);
            reply.SetValue176(raid.PreviousScore);
            reply.SetValue180(raid.PreviousScore + raid.Points);
            return reply;
        }
    }
}
