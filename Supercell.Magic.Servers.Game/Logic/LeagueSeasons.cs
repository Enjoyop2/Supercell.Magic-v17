namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.League;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Titan.Util;

    internal static class LeagueSeasons
    {
        internal static LeagueAskLeagueSeasonResponseMessage Ranked(LogicClientAvatar player, int now)
        {
            const int week = 7 * LegendRules.DaySeconds;
            long start = LeagueGroupStore.Start(now);
            var response = new LeagueAskLeagueSeasonResponseMessage();
            response.SetCurrentSeason(Week(start));
            response.SetNextSeason(Week(start + week));
            response.SetPreviousSeasonId(start - week);
            response.SetValue176(LegendRules.MaxBattleCount(player.GetLeagueTier()));
            return response;

            static LeagueSeasonEntry Week(long start)
            {
                var season = new LeagueSeasonEntry();
                season.SetSeasonId(start);
                season.SetStartTime(start);
                season.SetEndTime(start + week);
                season.SetValue24(start + week);
                season.SetValue32(start + week);
                return season;
            }
        }

        internal static LegendLeagueSeasonDataMessage Legend(int now)
        {
            var date = DateTimeOffset.FromUnixTimeSeconds(now);
            var start = new DateTimeOffset(date.Year, date.Month, 1, 0, 0, 0, TimeSpan.Zero);
            var response = new LegendLeagueSeasonDataMessage();
            response.SetCurrentSeason(Month(start));
            response.SetNextSeason(Month(start.AddMonths(1)));
            response.SetPreviousSeasonId(start.AddMonths(-1).ToUnixTimeSeconds());
            return response;

            static LegendLeagueSeasonEntry Month(DateTimeOffset start)
            {
                var season = new LegendLeagueSeasonEntry();
                season.SetStartTime(start.ToUnixTimeSeconds());
                season.SetEndTime(start.AddMonths(1).ToUnixTimeSeconds());
                season.SetYear(start.Year);
                season.SetMonth(start.Month);
                return season;
            }
        }

        internal static LeagueHistoryMessage History(LogicClientAvatar avatar)
        {
            var response = new LeagueHistoryMessage();
            var entries = new LogicArrayList<LeagueHistoryEntry>();
            if (avatar.GetLeaguePreviousSeasonId() > 0)
            {
                var previous = new LeagueHistoryEntry();
                previous.SetSeasonId(avatar.GetLeaguePreviousSeasonId());
                previous.SetLeagueGroupId(avatar.GetPreviousGroupId());
                entries.Add(previous);
            }
            response.SetEntries(entries);
            return response;
        }

        internal static LegendLeagueBattleLogMessage BattleLog(long accountId, long season)
        {
            var response = new LegendLeagueBattleLogMessage();
            response.SetSeasonId(season);
            var entries = new LogicArrayList<LegendLeagueBattleLogEntry>();
            if (season >= 0 && season <= int.MaxValue)
            {
                var start = DateTimeOffset.FromUnixTimeSeconds(season);
                foreach (var match in new LegendDayStore().Results(accountId, season, start.AddMonths(1).ToUnixTimeSeconds()))
                {
                    var entry = new LegendLeagueBattleLogEntry();
                    entry.SetOpponentId(match.Opponent);
                    entry.SetStartTime(match.Started);
                    entry.SetAttackType(match.Attacking ? 1 : 0);
                    entry.SetScore(match.Score);
                    entry.SetReplayId(match.Replay);
                    entries.Add(entry);
                }
            }
            response.SetEntries(entries);
            return response;
        }
    }
}
