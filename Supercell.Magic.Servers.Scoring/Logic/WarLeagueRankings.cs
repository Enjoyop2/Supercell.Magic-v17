namespace Supercell.Magic.Servers.Scoring.Logic
{
    using System;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Titan.Util;

    public static class WarLeagueRankings
    {
        public static WarLeagueRankingListMessage Read(AskForWarLeagueRankingListMessage request, string path = null)
        {
            using var db = DatabaseStorage.OpenConnection(path);
            using var command = db.CreateCommand();
            command.CommandText = @"WITH standings AS (
                SELECT *, row_number() OVER (ORDER BY tier DESC, attack+bonus DESC, destruction DESC, clan) AS place
                FROM league_rankings WHERE event=(SELECT event FROM league_rankings ORDER BY season DESC LIMIT 1))
                SELECT clan,name,badge,level,position,attack,bonus,destruction,place,season FROM standings
                WHERE place<=200 OR clan=@clan ORDER BY place";
            command.Bind("@clan", request.GetAllianceId() == null ? 0L : (long)request.GetAllianceId());
            using var rows = command.ExecuteReader();
            var message = new WarLeagueRankingListMessage();
            var entries = new LogicArrayList<WarLeagueScoringEntry>();
            message.SetWarLeagueRankingList(entries);
            while (rows.Read())
            {
                var entry = new WarLeagueScoringEntry();
                entry.SetId(rows.GetInt64(0));
                entry.SetName(rows.GetString(1));
                entry.SetAllianceBadgeData(rows.GetInt32(2));
                entry.SetExpLevel(rows.GetInt32(3));
                entry.SetBracketPos(rows.GetInt32(4));
                entry.SetAttackStars(rows.GetInt32(5));
                entry.SetWinStars(rows.GetInt32(6));
                entry.SetDestructionPct(rows.GetInt32(7));
                entry.SetOrder(rows.GetInt32(8));
                entry.SetScore(entry.GetAttackStars() + entry.GetWinStars());
                if (entries.Size() == 0)
                {
                    var season = DateTimeOffset.FromUnixTimeSeconds(rows.GetInt32(9));
                    message.SetTournamentYear(season.Year);
                    message.SetTournamentMonth(season.Month);
                }
                entries.Add(entry);
            }
            return message;
        }
    }
}
