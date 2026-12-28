namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.War;

    internal static class WarLeagueMap
    {
        internal static WarLeagueHeaderData Header(WarLeagueSeason league, int now)
        {
            var tier = WarLeagueResultUtil.GetWarLeagueDataByType(league.Tier);
            var header = new WarLeagueHeaderData();
            header.SetWarLeagueId(league.Id);
            header.SetWarLeagueType(league.Tier);
            header.SetWarLeagueState(league.Settled ? 6 : now < league.Start + league.Day ? 4 : 5);
            // showBracketWars (0x1005659b8) subtracts one here, but indexes individual entries from zero.
            header.SetWarDay(league.Settled ? league.Rounds : Math.Clamp((now - league.Start) / league.Day, 0, league.Rounds));
            header.SetMaxWarDays(league.Rounds);
            header.SetValue32(league.End);
            header.SetValue36(league.Start);
            header.SetWarDuration(2 * league.Day);
            header.SetWarSize(league.Size);
            header.SetWarBracketSize(league.Teams.Count);
            header.SetValue52(1);
            header.SetValue56(tier.GetNumPromotions());
            header.SetValue60(tier.GetNumDemotions());
            // WarLeagueScreen::createBracketHeader (0x10056707c) reads a Unix timestamp for the season name.
            header.SetValue64(league.SeasonStart);
            return header;
        }

        internal static WarLeagueDataMessage Data(WarLeagueSeason league, List<WarDocument> wars, int now)
        {
            var message = new WarLeagueDataMessage();
            message.SetWarLeagueHeaderData(Header(league, now));
            foreach (var row in league.Standings(wars))
            {
                var team = row.Team;
                var clan = new WarLeagueAllianceEntry();
                clan.SetAllianceId(team.ClanId);
                clan.SetAllianceName(team.Name ?? string.Empty);
                clan.SetAllianceBadgeData(team.Badge);
                clan.SetAllianceExpLevel(team.Level);
                clan.SetValue60(league.Distributed.Contains(team.ClanId));
                if (league.Settled)
                {
                    var data = WarLeagueResultUtil.GetWarLeagueDataByType(league.Tier);
                    clan.SetValue64(data.GetBonusMedalReward());
                    clan.SetValue68(data.GetMinNumMedalBonuses() + row.Wins);
                }
                foreach (var member in team.Members)
                {
                    long player = member.AvatarId;
                    var entry = new AllianceWarMemberEntry();
                    entry.SetAllianceId(team.ClanId);
                    entry.SetAvatarId(player);
                    entry.SetHomeId(player);
                    entry.SetName(member.Name ?? string.Empty);
                    entry.SetTownHallLevel(member.TownHallLevel);
                    entry.SetSelectedForWar(row.Wars.LastOrDefault()?.Member(player) != null);
                    clan.AddAllianceWarMemberEntry(entry);
                    if (league.Settled)
                    {
                        var stats = new LogicMultiWarStats();
                        var played = row.Wars.Where(w => w.Member(player) != null).ToList();
                        Stats(stats, played, player);
                        stats.SetWarCount(played.Count);
                        stats.SetWarWins(played.Count(w => w.Teams.Any(t => t.ClanId == team.ClanId && t.Result == 1)));
                        stats.SetPersonalMedalsReward(row.Medals(league.Tier, player));
                        clan.AddLogicMultiWarStats(stats);
                    }
                }
                message.AddWarLeagueAllianceEntry(clan);
            }
            for (int day = 0; day < league.Rounds; day++)
            {
                foreach (var (first, second) in league.Matches(day))
                {
                    var war = wars.Find(w => w.Round == day && w.Teams[0].ClanId == first.ClanId);
                    var entry = new WarLeagueWarEntry();
                    entry.SetAllianceIdA(first.ClanId);
                    entry.SetAllianceIdB(second.ClanId);
                    entry.SetWarDay(day);
                    entry.SetPrepDayStartTime(league.Start + day * league.Day);
                    if (war != null)
                        SetScores(entry, war);
                    message.AddWarLeagueWarEntry(entry);
                }
            }
            return message;
        }

        private static void Stats(LogicWarStats stats, List<WarDocument> wars, long player)
        {
            var attacks = wars.SelectMany(w => w.Attacks).Where(a => a.AttackerId == player && a.Finished).ToList();
            stats.SetAvatarId(player);
            stats.SetAttacks(attacks.Count);
            stats.SetAttackStars(attacks.Sum(a => a.NewStars));
            stats.SetDestructionPct(attacks.Sum(a => a.Destruction));
            stats.SetDefenseStars(wars.Sum(w => w.BestAttack(player)?.Stars ?? 0));
        }

        private static void SetScores(WarLeagueWarEntry entry, WarDocument war)
        {
            var a = war.Score(war.Teams[0].ClanId);
            var b = war.Score(war.Teams[1].ClanId);
            entry.SetValue20(war.Phase == WarPhase.Ended ? 2 : war.Phase == WarPhase.Battle ? 1 : 0);
            entry.SetAllianceAStars(a.Stars);
            entry.SetAllianceADestructionPercentage(a.Destruction);
            entry.SetAllianceAAttacks(war.Attacks.Count(x => war.Member(x.AttackerId).ClanId == war.Teams[0].ClanId));
            entry.SetAllianceBStars(b.Stars);
            entry.SetAllianceBDestructionPercentage(b.Destruction);
            entry.SetAllianceBAttacks(war.Attacks.Count(x => war.Member(x.AttackerId).ClanId == war.Teams[1].ClanId));
            if (war.Phase == WarPhase.Ended)
            {
                var games = new List<WarDocument> { war };
                foreach (var member in war.Teams.SelectMany(t => t.Members))
                {
                    var stats = new LogicWarStats();
                    Stats(stats, games, member.AvatarId);
                    entry.AddLogicWarStats(stats);
                }
            }
        }
    }
}
