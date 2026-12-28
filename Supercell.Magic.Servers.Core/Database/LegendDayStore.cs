namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database.Document;

    /// <summary>One row spends both players' slots. The game services share this ledger with Home.</summary>
    public sealed class LegendDayStore
    {
        private readonly string m_path;

        public LegendDayStore(string path = null)
        {
            this.m_path = path;
            using var connection = DatabaseStorage.OpenConnection(path);
            DatabaseStorage.EnsureSchema(connection, nameof(LegendDayStore), d => $@"
                CREATE TABLE IF NOT EXISTS legend_matches (
                    replay {d.Integer} PRIMARY KEY, day {d.Integer} NOT NULL, started {d.Integer} NOT NULL,
                    attacker {d.Integer} NOT NULL, defender {d.Integer} NOT NULL,
                    score {d.Integer}, won {d.Integer}, delivered {d.Integer} NOT NULL DEFAULT 0,
                    UNIQUE(day, attacker, defender)
                );
                CREATE TABLE IF NOT EXISTS legend_attack_starts (
                    replay {d.Integer} PRIMARY KEY, attacker {d.Integer} NOT NULL, session {d.Integer} NOT NULL,
                    score {d.Integer} NOT NULL, wins {d.Integer} NOT NULL, losses {d.Integer} NOT NULL
                );
                CREATE TABLE IF NOT EXISTS legend_attack_tasks (
                    replay {d.Integer} PRIMARY KEY, task {d.Integer} NOT NULL, progress {d.Integer} NOT NULL
                );
                {d.After("release_legend_task", "DELETE ON legend_attack_starts",
                    "DELETE FROM legend_attack_tasks WHERE replay = OLD.replay")}
                CREATE INDEX IF NOT EXISTS legend_sessions ON legend_attack_starts(attacker, session);
                CREATE INDEX IF NOT EXISTS legend_defenses ON legend_matches(day, defender);
                CREATE INDEX IF NOT EXISTS legend_pending ON legend_matches(defender)
                    WHERE score IS NOT NULL AND delivered = 0;");
        }

        public int Attacks(long avatarId, int dayStartTimestamp)
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var command = connection.CreateCommand();
            return Count(command, avatarId, dayStartTimestamp);
        }

        private static int Count(DbCommand command, long attacker, int day)
        {
            command.CommandText = "SELECT COUNT(*) FROM legend_matches WHERE day = @day AND attacker = @attacker";
            command.Bind("@day", day);
            command.Bind("@attacker", attacker);
            return Convert.ToInt32(command.ExecuteScalar());
        }

        private static bool AboveDemotionLimit(GameDocument player)
        {
            var league = LogicDataTables.GetLeagueDataById(22);
            return !league.IsDemoteEnabled() || player.LogicClientAvatar.GetScore() > league.GetDemoteLimit();
        }

        public bool CanPlayDay(GameDocument player, int now)
        {
            if (AboveDemotionLimit(player))
                return true;

            // Losses during the day can lower the league immediately. Finish
            // today's pool, then let command 330 restore regular matchmaking.
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT 1 FROM legend_matches WHERE day = @day
                                    AND (attacker = @player OR defender = @player) LIMIT 1";
            command.Bind("@day", LegendRules.DayStart(now));
            command.Bind("@player", (long)player.Id);
            return command.ExecuteScalar() != null;
        }

        // A write transaction serializes the check and insertion even on different Game shards.
        public GameDocument Reserve(GameDocument attacker, long replayId, int now, long session = 0)
        {
            var avatar = attacker.LogicClientAvatar;
            if (avatar.GetMatchmakingType() != 1 || LegendRules.IsShielded(attacker, now) || !this.CanPlayDay(attacker, now))
                return null;

            int day = LegendRules.DayStart(now);
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            if (Count(command, attacker.Id, day) >= LegendRules.DailyLimit(avatar.GetScore()))
                return null;

            var d = DatabaseStorage.Dialect;
            command.CommandText = $@"
                SELECT json, (SELECT COUNT(*) FROM legend_matches WHERE day = @day AND defender = player.id),
                       EXISTS(SELECT 1 FROM legend_matches WHERE day = @day AND attacker = player.id)
                FROM (SELECT json, ((id_hi << 32) | (id_lo & 4294967295)) AS id FROM documents
                      WHERE bucket = 'magic-players' AND doc_key LIKE 'game-%'
                        AND COALESCE({d.JsonNumber("avatar.m_matchmakingType")},
                                     {d.JsonNumber("avatar_v17.legendLeagueState")}) = 1) AS player
                WHERE player.id <> @attacker
                  AND NOT EXISTS (SELECT 1 FROM legend_matches WHERE day = @day AND attacker = @attacker AND defender = player.id)
                ORDER BY abs(COALESCE({d.JsonNumber("avatar.m_score")}, {d.JsonNumber("score")}) - @score), player.id";
            command.Bind("@score", avatar.GetScore());
            GameDocument opponent = null;
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    var player = ServerDocument.Load<GameDocument>(reader.GetString(0));
                    var defender = player.LogicClientAvatar;
                    if (reader.GetInt32(1) == 0 && !reader.GetBoolean(2) && !AboveDemotionLimit(player))
                        continue;
                    if (reader.GetInt32(1) >= LegendRules.DailyLimit(defender.GetScore()) || LegendRules.IsShielded(player, now))
                        continue;
                    if (avatar.IsInAlliance() && avatar.GetAllianceId().Equals(defender.GetAllianceId()))
                        continue;
                    opponent = player;
                    break;
                }
            }
            if (opponent == null)
                return null;

            command.CommandText = @"INSERT INTO legend_matches(day, started, attacker, defender, replay)
                                    VALUES (@day, @now, @attacker, @defender, @replay) ON CONFLICT DO NOTHING";
            command.Bind("@now", now);
            command.Bind("@defender", (long)opponent.Id);
            command.Bind("@replay", replayId);
            if (command.ExecuteNonQuery() != 1)
                return null;

            // Home can finish after a second attack or a restart. Capture the exact
            // avatar sent into this replay in the same transaction as both slots.
            command.CommandText = @"INSERT INTO legend_attack_starts(replay, attacker, session, score, wins, losses)
                                    VALUES (@replay, @attacker, @session, @score, @wins, @losses)";
            command.Bind("@session", session);
            command.Bind("@wins", avatar.GetAttackWinCount());
            command.Bind("@losses", avatar.GetAttackLoseCount());
            command.ExecuteNonQuery();
            if (avatar.GetAllianceGamesTask() is { } task)
            {
                command.CommandText = "INSERT INTO legend_attack_tasks(replay, task, progress) VALUES (@replay, @task, @progress)";
                command.Bind("@task", task.InstanceId);
                command.Bind("@progress", avatar.GetAllianceGamesTaskProgress().GetProgress());
                command.ExecuteNonQuery();
            }
            transaction.Commit();
            return opponent;
        }

        public (long Replay, int Score, int Wins, int Losses, int? TaskId, int Progress)? AttackStart(long attacker, long session, long? replay)
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT replay, score, wins, losses, task, COALESCE(progress, 0)
                                  FROM legend_attack_starts LEFT JOIN legend_attack_tasks USING (replay)
                                  WHERE attacker=@attacker AND session=@session AND (CAST(@replay AS BIGINT) IS NULL OR replay=@replay)
                                  LIMIT 2";
            query.Bind("@attacker", attacker);
            query.Bind("@session", session);
            query.Bind("@replay", (object)replay ?? DBNull.Value);
            using var reader = query.ExecuteReader();
            if (!reader.Read())
                return null;

            var start = (reader.GetInt64(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3),
                         reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4), reader.GetInt32(5));
            // Older Home nodes omit the replay. Never guess between two pending attacks.
            return reader.Read() ? null : start;
        }

        public long? FindReplay(long attacker, long defender, int now)
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT replay FROM legend_matches WHERE attacker = @attacker AND defender = @defender
                                    AND score IS NULL AND started BETWEEN @oldest AND @now ORDER BY started DESC LIMIT 1";
            command.Bind("@attacker", attacker);
            command.Bind("@defender", defender);
            command.Bind("@now", now);
            command.Bind("@oldest", now - 300);
            return command.ExecuteScalar() as long?;
        }

        public bool Finish(long replayId, long attacker, long defender, int stars, int destruction, bool started = true)
        {
            int trophies = LegendRules.TrophyChange(stars, destruction);
            if (trophies < 0)
                return false;

            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"UPDATE legend_matches SET score = @score, won = @won
                                    WHERE replay = @replay AND attacker = @attacker AND defender = @defender AND score IS NULL";
            command.Bind("@replay", replayId);
            command.Bind("@attacker", attacker);
            command.Bind("@defender", defender);
            // At zero stars the attacker can gain trophies without taking any from the defender.
            command.Bind("@score", stars > 0 ? -trophies : 0);
            command.Bind("@won", stars == 0 ? 1 : 0);
            if (command.ExecuteNonQuery() != 1)
                return false;
            if (!started)
            {
                // Home will not send a terminal attack turn. Keep both spent slots.
                command.CommandText = "DELETE FROM legend_attack_starts WHERE replay=@replay";
                command.ExecuteNonQuery();
            }
            transaction.Commit();
            return true;
        }

        public List<(long Replay, long Defender, int Score, bool Won)> Pending()
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT replay, defender, score, won FROM legend_matches
                                    WHERE score IS NOT NULL AND delivered = 0 ORDER BY started, replay";
            using var reader = command.ExecuteReader();
            var results = new List<(long, long, int, bool)>();
            while (reader.Read())
                results.Add((reader.GetInt64(0), reader.GetInt64(1), reader.GetInt32(2), reader.GetInt64(3) != 0));
            return results;
        }

        // A disconnected attack can finish after the next login. Commit the
        // attacker's credit once, separately from the defender's receipt.
        public bool CommitAttack(GameDocument attacker, long replay)
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"INSERT INTO kv_store (db_name, kv_key, value)
                SELECT 'legend-attack-credit', CAST(replay AS TEXT), CAST(attacker AS TEXT)
                FROM legend_attack_starts WHERE replay=@replay AND attacker=@attacker ON CONFLICT DO NOTHING";
            command.Bind("@replay", replay);
            command.Bind("@attacker", (long)attacker.Id);
            if (command.ExecuteNonQuery() != 1)
                return false;
            command.CommandText = "DELETE FROM legend_attack_starts WHERE replay=@replay";
            command.ExecuteNonQuery();
            command.CommandText = @"UPDATE documents SET json=@json, cas=cas+1
                                    WHERE bucket='magic-players' AND doc_key='game-' || @attacker";
            command.Bind("@json", ServerDocument.Save(attacker));
            if (command.ExecuteNonQuery() != 1)
                return false;
            transaction.Commit();
            return true;
        }

        // The owner's new score (offline) or pending command (online) and receipt commit together.
        public bool CommitDefense(GameDocument defender, long replay, int score, bool won)
        {
            string json = ServerDocument.Save(defender);
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"UPDATE legend_matches SET delivered = 1 WHERE replay = @replay AND defender = @defender
                                    AND score = @score AND won = @won AND delivered = 0";
            command.Bind("@replay", replay);
            command.Bind("@defender", (long)defender.Id);
            command.Bind("@score", score);
            command.Bind("@won", won ? 1 : 0);
            if (command.ExecuteNonQuery() != 1)
                return false;

            command.CommandText = @"UPDATE documents SET json = @json, cas = cas + 1
                                    WHERE bucket = 'magic-players' AND doc_key = 'game-' || @defender";
            command.Bind("@json", json);
            if (command.ExecuteNonQuery() != 1)
                return false;
            transaction.Commit();
            return true;
        }
    }
}
