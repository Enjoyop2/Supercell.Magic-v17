namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Core.Database.Document;

    public static class LeagueGroupStore
    {
        public static long Start(int now)
        {
            var date = DateTimeOffset.FromUnixTimeSeconds(now);
            return new DateTimeOffset(date.UtcDateTime.Date).AddDays(-((int)date.DayOfWeek + 6) % 7).ToUnixTimeSeconds();
        }

        // A retry keeps its seat even in a full group.
        public static long Join(long season, int tier, long player, int capacity)
        {
            using var connection = DatabaseStorage.OpenConnection();
            DatabaseStorage.EnsureSchema(connection, "league_seats", d => $@"
                CREATE TABLE IF NOT EXISTS league_seats (
                    season {d.Integer} NOT NULL, tier {d.Integer} NOT NULL, player {d.Integer} NOT NULL,
                    group_id {d.Integer} NOT NULL, PRIMARY KEY (season, player));
                CREATE INDEX IF NOT EXISTS league_seats_by_tier ON league_seats(season, tier);");
            using var transaction = connection.BeginWrite("league_seats");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.Bind("@season", season);
            command.Bind("@player", player);
            command.CommandText = "SELECT group_id FROM league_seats WHERE season=@season AND player=@player";
            if (command.ExecuteScalar() is long existing)
                return existing;

            command.Bind("@tier", tier);
            command.CommandText = "SELECT COUNT(*) FROM league_seats WHERE season=@season AND tier=@tier";
            long number = 1 + Convert.ToInt64(command.ExecuteScalar()) / capacity;
            long group = (season << 32) | ((long)tier << 24) | number;
            command.CommandText = "INSERT INTO league_seats(season,tier,player,group_id) VALUES(@season,@tier,@player,@group)";
            command.Bind("@group", group);
            command.ExecuteNonQuery();
            transaction.Commit();
            return group;
        }

        // Freeze ranks before the first player moves groups.
        public static (int Rank, int Size) Finish(long season, long group, long player)
        {
            _ = new LegendDayStore();
            using var connection = DatabaseStorage.OpenConnection();
            var d = DatabaseStorage.Dialect;
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.Bind("@season", season);
            command.Bind("@group", group);
            command.Bind("@oldest", DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 300);
            command.CommandText = $@"SELECT 1 FROM legend_matches JOIN documents
                ON defender=((id_hi << 32) | (id_lo & 4294967295))
                WHERE bucket='magic-players' AND doc_key LIKE 'game-%' AND day=-@season
                  AND score IS NULL AND started>=@oldest AND {d.JsonNumber("avatar.m_leagueGroupId")}=@group LIMIT 1";
            if (command.ExecuteScalar() != null)
                return (0, -1);
            command.CommandText = $@"SELECT doc_key,json FROM documents
                WHERE bucket='magic-players' AND doc_key LIKE 'game-%'
                  AND {d.JsonNumber("avatar.m_leagueGroupId")}=@group AND {d.JsonNumber("avatar.m_leagueSeasonId")}=@season
                  AND {d.JsonNumber("queuedDefense")} IS NULL AND {d.JsonText("pendingLegendCommands")} IS NOT NULL
                  AND NOT EXISTS(SELECT 1 FROM league_results WHERE season=@season AND group_id=@group)
                ORDER BY doc_key {d.ForUpdate}";
            var old = new List<(string Key, int Score)>();
            using (var reader = command.ExecuteReader())
                while (reader.Read())
                    old.Add((reader.GetString(0), ServerDocument.Load<GameDocument>(reader.GetString(1)).QueuedDefenseScore()));
            foreach (var row in old)
            {
                using var update = connection.CreateCommand();
                update.Transaction = transaction;
                update.CommandText = $@"UPDATE documents SET json={d.JsonSet("json", "queuedDefense", "@score")},cas=cas+1
                    WHERE bucket='magic-players' AND doc_key=@key";
                update.Bind("@score", row.Score);
                update.Bind("@key", row.Key);
                update.ExecuteNonQuery();
            }

            command.CommandText = $@"
                INSERT INTO league_results(season,group_id,player,place,members)
                SELECT @season, @group, (id_hi << 32) | (id_lo & 4294967295),
                       ROW_NUMBER() OVER (ORDER BY {d.JsonNumber("avatar.m_score")}
                       + COALESCE({d.JsonNumber("queuedDefense")}, 0)
                       + COALESCE((SELECT SUM(gain) FROM legend_matches m
                           JOIN league_battle_results USING (replay) JOIN legend_attack_starts s USING (replay)
                           WHERE m.day=-@season AND m.attacker=((id_hi << 32) | (id_lo & 4294967295))), 0)
                       + COALESCE((
                           SELECT SUM(score) FROM legend_matches WHERE day=-@season AND delivered=0
                           AND defender=((id_hi << 32) | (id_lo & 4294967295))), 0) DESC, id_hi, id_lo), COUNT(*) OVER ()
                FROM documents WHERE bucket='magic-players' AND doc_key LIKE 'game-%'
                  AND {d.JsonNumber("avatar.m_leagueGroupId")}=@group AND {d.JsonNumber("avatar.m_leagueSeasonId")}=@season
                  AND NOT EXISTS(SELECT 1 FROM league_results WHERE season=@season AND group_id=@group)";
            command.ExecuteNonQuery();
            // Late defenses cannot score in the next week.
            command.CommandText = @"UPDATE legend_matches SET delivered=1 WHERE day=-@season
                AND delivered=0 AND defender IN (SELECT player FROM league_results WHERE season=@season AND group_id=@group)";
            command.ExecuteNonQuery();
            command.CommandText = @"DELETE FROM legend_attack_starts WHERE replay IN (
                SELECT replay FROM legend_matches WHERE day=-@season AND score IS NULL
                AND attacker IN (SELECT player FROM league_results WHERE season=@season AND group_id=@group))";
            command.ExecuteNonQuery();
            command.CommandText = "SELECT place,members FROM league_results WHERE season=@season AND group_id=@group AND player=@player";
            command.Bind("@player", player);
            (int, int) result = default;
            using (var reader = command.ExecuteReader())
                if (reader.Read())
                    result = (reader.GetInt32(0), reader.GetInt32(1));
            transaction.Commit();
            return result;
        }
    }
}
