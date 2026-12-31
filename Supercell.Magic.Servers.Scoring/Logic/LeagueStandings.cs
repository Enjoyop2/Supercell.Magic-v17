namespace Supercell.Magic.Servers.Scoring.Logic
{
    using System.Linq;
    using Newtonsoft.Json.Linq;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Logic.Message.League;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    internal static class LeagueStandings
    {
        private const int UNRANKED = 100000;

        internal static LeagueLeaderboardMessage Ranked(AskForLeagueLeaderboardMessage request, LogicLong account)
        {
            string country = request.GetCountry();
            bool local = !string.IsNullOrEmpty(country);
            int townHall = request.GetTownHallLevel();
            var query = new ViewQuery
            {
                TownHallLevel = townHall > 0 ? townHall : null, // 0 asks for all of them.
                LeagueSeason = request.GetSeasonId(),
                Country = local ? country : null,
                ByLeagueTier = true,
                IncludeRankOf = account
            };
            var response = new LeagueLeaderboardMessage();
            response.SetTownHallLevel(townHall);
            response.SetLocal(local);
            response.SetSeasonId(request.GetSeasonId());
            response.SetTopPercent(UNRANKED);
            var entries = new LogicArrayList<LeagueLeaderboardEntry>();
            foreach (var row in ScoringSeason.ReadRows(query.From("players", "leaderboard_0")))
            {
                var entry = Entry(row);
                if (LogicLong.Equals(entry.GetAvatarId(), account))
                    response.SetTopPercent(TopPercent(row));
                if (entry.GetOrder() <= 200)
                    entries.Add(entry);
            }
            response.SetEntries(entries);
            return response;
        }

        // In thousandths of a percent.
        private static int TopPercent(JObject row)
        {
            long total = (long)row["total"];
            return (int)(((long)row["position"] * UNRANKED + total - 1) / total);
        }

        private static LeagueLeaderboardEntry Entry(JObject row)
        {
            var player = ScoringSeason.CreateAvatar(row);
            var entry = new LeagueLeaderboardEntry();
            entry.SetAvatarId(player.GetId());
            entry.SetName(player.GetName());
            entry.SetOrder((int)row["position"]);
            entry.SetScore(player.GetScore());
            entry.SetLeagueTier(player.GetLeagueType());
            entry.SetTownHallLevel((int)row["townHall"]);
            entry.SetAttackCount(player.GetAttackWinCount() + player.GetAttackLoseCount());
            entry.SetDefenseCount(player.GetDefenseWinCount() + player.GetDefenseLoseCount());
            entry.SetMaxBattleCount(LegendRules.MaxBattleCount(player.GetLeagueType()));
            entry.SetAllianceId(player.GetAllianceId());
            entry.SetAllianceName(player.GetAllianceName());
            entry.SetAllianceBadgeData(player.GetAllianceBadgeData());
            return entry;
        }

        internal static LegendLeagueLeaderboardMessage Legend(LogicLong account)
        {
            var response = new LegendLeagueLeaderboardMessage();
            response.SetTopPercent(UNRANKED);
            var entries = new LogicArrayList<LeagueLeaderboardEntry>();
            var query = new ViewQuery { LegendsOnly = true, IncludeRankOf = account }.From("players", "leaderboard_0");
            foreach (var row in ScoringSeason.ReadRows(query))
            {
                var entry = Entry(row);
                if (LogicLong.Equals(entry.GetAvatarId(), account))
                {
                    response.SetRank(entry.GetOrder());
                    response.SetPlayerEntry(entry);
                    response.SetTopPercent(TopPercent(row));
                }
                if (entry.GetOrder() <= 200)
                    entries.Add(entry);
            }
            response.SetEntries(entries);
            return response;
        }

        internal static LegendLeagueRankMessage Rank(LogicLong account)
        {
            var response = new LegendLeagueRankMessage();
            response.SetRank(Legend(account).GetRank());
            return response;
        }

        internal static LeagueGroupMemberEntryListMessage Group(LogicLong accountId)
        {
            var response = new LeagueGroupMemberEntryListMessage();
            var members = new LogicArrayList<LeagueGroupMemberEntry>();
            response.SetMembers(members);
            response.SetBattles(new LogicArrayList<LeagueGroupBattleEntry>());
            var viewer = ScoringSeason.ReadRows(new ViewQuery { PlayerId = accountId }.From("players", "leaderboard_0")).FirstOrDefault();
            if (viewer?["leagueId"] == null || (long)viewer["leagueId"] == 0)
                return response;

            long season = (long)viewer["leagueSeason"];
            response.SetSeasonId(season);
            response.SetMaxBattleCount(LegendRules.MaxBattleCount((int)viewer["leagueTier"]));
            var query = new ViewQuery { LeagueInstanceId = (long)viewer["leagueId"], LeagueSeason = season }.From("players", "leaderboard_0");
            foreach (var row in ScoringSeason.ReadRows(query).Take(200))
            {
                var player = ScoringSeason.CreateAvatar(row);
                var entry = new LeagueGroupMemberEntry();
                entry.SetAvatarId(player.GetId());
                entry.SetName(player.GetName());
                entry.SetScore(player.GetScore());
                entry.SetOrder(members.Size() + 1);
                entry.SetValue76(player.GetAttackWinCount());
                entry.SetValue80(player.GetAttackLoseCount());
                entry.SetValue84(player.GetDefenseWinCount());
                entry.SetValue88(player.GetDefenseLoseCount());
                entry.SetDefenseCount(player.GetDefenseWinCount() + player.GetDefenseLoseCount());
                entry.SetAllianceId(player.GetAllianceId());
                entry.SetAllianceName(player.GetAllianceName());
                entry.SetAllianceBadgeData(player.GetAllianceBadgeData());
                members.Add(entry);
            }
            return response;
        }
    }
}
