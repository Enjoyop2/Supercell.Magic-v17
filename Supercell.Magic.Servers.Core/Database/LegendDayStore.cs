namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database.Document;

    public sealed class LegendDayStore
    {
        private readonly string m_path;

        public LegendDayStore(string path = null)
        {
            this.m_path = path;
            using var connection = DatabaseStorage.OpenConnection(path);
            DatabaseStorage.EnsureSchema(connection, "league_results", d => $@"
                CREATE TABLE IF NOT EXISTS league_results (
                    season {d.Integer} NOT NULL, group_id {d.Integer} NOT NULL, player {d.Integer} NOT NULL,
                    place {d.Integer} NOT NULL, members {d.Integer} NOT NULL, PRIMARY KEY (season, group_id, player));");
            DatabaseStorage.EnsureSchema(connection, nameof(LegendDayStore), d => $@"
                CREATE TABLE IF NOT EXISTS legend_matches (
                    replay {d.Integer} PRIMARY KEY, day {d.Integer} NOT NULL, started {d.Integer} NOT NULL,
                    attacker {d.Integer} NOT NULL, defender {d.Integer} NOT NULL,
                    score {d.Integer}, won {d.Integer}, delivered {d.Integer} NOT NULL DEFAULT 0,
                    UNIQUE(day, attacker, defender)
                );
                CREATE TABLE IF NOT EXISTS league_battle_results (
                    replay {d.Integer} PRIMARY KEY, gain {d.Integer} NOT NULL, stars {d.Integer} NOT NULL,
                    destruction {d.Integer} NOT NULL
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
            var tiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
            if (tiers?.GetItemCount() > 1)
                return player.LogicClientAvatar.GetLeagueTier() == tiers.GetItemCount() - 1;
            var league = LogicDataTables.GetLeagueDataById(22);
            return !league.IsDemoteEnabled() || player.LogicClientAvatar.GetScore() > league.GetDemoteLimit();
        }

        public bool CanPlayDay(GameDocument player, int now)
        {
            if (AboveDemotionLimit(player))
                return true;

            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT 1 FROM legend_matches WHERE day = @day
                                    AND (attacker = @player OR defender = @player) LIMIT 1";
            command.Bind("@day", LegendRules.DayStart(now));
            command.Bind("@player", (long)player.Id);
            return command.ExecuteScalar() != null;
        }

        public GameDocument Reserve(GameDocument attacker, long replayId, int now, long session = 0, bool ranked = false)
        {
            var avatar = attacker.LogicClientAvatar;
            var d = DatabaseStorage.Dialect;
            int day, limit;
            string eligible;
            if (ranked)
            {
                var tiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
                int index = avatar.GetLeagueTier();
                if (avatar.GetMatchmakingType() != 0 || avatar.GetLeagueGroupId() == null ||
                    avatar.GetLeagueSeasonId() != LeagueGroupStore.Start(now) || tiers == null ||
                    index < 1 || index >= tiers.GetItemCount() - 1)
                    return null;
                limit = ((LogicLeagueTierData)tiers.GetItemAt(index)).GetMaxBattleCount();
                // Negative starts distinguish weekly pools from Monday's daily pool.
                day = -(int)avatar.GetLeagueSeasonId();
                eligible = $@"{d.JsonNumber("avatar.m_leagueSeasonId")} = @season
                    AND {d.JsonNumber("avatar.m_leagueGroupId")} = @group
                    AND {d.JsonNumber("avatar.m_leagueTier")} = @tier";
            }
            else
            {
                if (avatar.GetMatchmakingType() != 1 || LegendRules.IsShielded(attacker, now) || !this.CanPlayDay(attacker, now))
                    return null;
                limit = LegendRules.DailyLimit(avatar.GetScore());
                day = LegendRules.DayStart(now);
                eligible = $@"COALESCE({d.JsonNumber("avatar.m_matchmakingType")}, {d.JsonNumber("avatar_v17.legendLeagueState")}) = 1";
            }
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            if (Count(command, attacker.Id, day) >= limit)
                return null;

            if (ranked)
            {
                command.Bind("@season", avatar.GetLeagueSeasonId());
                command.Bind("@group", (long)avatar.GetLeagueGroupId());
                command.Bind("@tier", avatar.GetLeagueTier());
            }
            command.CommandText = $@"
                SELECT json, (SELECT COUNT(*) FROM legend_matches WHERE day = @day AND defender = player.id),
                       EXISTS(SELECT 1 FROM legend_matches WHERE day = @day AND attacker = player.id)
                FROM (SELECT json, ((id_hi << 32) | (id_lo & 4294967295)) AS id FROM documents
                      WHERE bucket = 'magic-players' AND doc_key LIKE 'game-%'
                        AND {eligible}) AS player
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
                    if (!ranked && reader.GetInt32(1) == 0 && !reader.GetBoolean(2) && !AboveDemotionLimit(player))
                        continue;
                    if (ranked ? reader.GetInt32(1) >= limit :
                        reader.GetInt32(1) >= LegendRules.DailyLimit(defender.GetScore()) || LegendRules.IsShielded(player, now))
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

            command.CommandText = @"INSERT INTO legend_attack_starts(replay, attacker, session, score, wins, losses)
                                    VALUES (@replay, @attacker, @session, @score, @wins, @losses)";
            command.Bind("@session", session);
            command.Bind("@wins", avatar.GetAttackWinCount());
            command.Bind("@losses", avatar.GetAttackLoseCount());
            command.ExecuteNonQuery();
            if (avatar.GetAllianceGamesTask() is { } task)
            {
                command.CommandText = "INSERT INTO legend_attack_tasks(replay, task, progress) VALUES (@replay, @task, @progress)";
                command.Bind("@task", task.GetInstanceId());
                command.Bind("@progress", avatar.GetAllianceGamesTaskProgress().GetProgress());
                command.ExecuteNonQuery();
            }
            transaction.Commit();
            return opponent;
        }

        public (long Replay, int Score, int Wins, int Losses, int? TaskId, int Progress, bool Settled)? AttackStart(long attacker, long session, long? replay)
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT s.replay, s.score, wins, losses, task, COALESCE(progress, 0),
                                         EXISTS(SELECT 1 FROM league_results WHERE season=-m.day AND player=s.attacker)
                                  FROM legend_attack_starts s JOIN legend_matches m USING (replay)
                                  LEFT JOIN legend_attack_tasks USING (replay)
                                  WHERE s.attacker=@attacker AND session=@session AND (CAST(@replay AS BIGINT) IS NULL OR s.replay=@replay)
                                  LIMIT 2";
            query.Bind("@attacker", attacker);
            query.Bind("@session", session);
            query.Bind("@replay", (object)replay ?? DBNull.Value);
            using var reader = query.ExecuteReader();
            if (!reader.Read())
                return null;

            var start = (reader.GetInt64(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3),
                         reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4), reader.GetInt32(5), reader.GetBoolean(6));
            // Without a replay ID the match must be unambiguous.
            return reader.Read() ? null : start;
        }

        public IEnumerable<(long Replay, long Opponent, int Started, bool Attacking, int Score)> Results(long player, long start, long end)
        {
            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var command = connection.CreateCommand();
            command.CommandText = @"SELECT replay, attacker, defender, started, score, COALESCE(gain, -score)
                                    FROM legend_matches LEFT JOIN league_battle_results USING(replay)
                                    WHERE (attacker=@player OR defender=@player) AND score IS NOT NULL
                                      AND day>=0 AND started>=@start AND started<@end ORDER BY started DESC, replay DESC LIMIT 200";
            command.Bind("@player", player);
            command.Bind("@start", start);
            command.Bind("@end", end);
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                long attacker = reader.GetInt64(1);
                bool attacking = attacker == player;
                int score = reader.GetInt32(4);
                yield return (reader.GetInt64(0), attacking ? reader.GetInt64(2) : attacker, reader.GetInt32(3),
                              attacking, attacking ? reader.GetInt32(5) : score);
            }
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

        public bool Finish(long replayId, long attacker, long defender, int stars, int destruction, bool started = true, string replayJson = null)
        {
            int trophies = LegendRules.TrophyChange(stars, destruction);
            if (trophies < 0)
                return false;

            using var connection = DatabaseStorage.OpenConnection(this.m_path);
            using var transaction = connection.BeginWrite("legend");
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = @"UPDATE legend_matches SET score = @score + CASE WHEN day < 0 THEN @perfect ELSE 0 END, won = @won
                                    WHERE replay = @replay AND attacker = @attacker AND defender = @defender AND score IS NULL";
            command.Bind("@replay", replayId);
            command.Bind("@attacker", attacker);
            command.Bind("@defender", defender);
            // Zero stars can gain trophies without a defender loss.
            command.Bind("@score", stars > 0 ? -trophies : 0);
            command.Bind("@won", stars == 0 ? 1 : 0);
            command.Bind("@perfect", LegendRules.TrophyChange(3, 100));
            if (command.ExecuteNonQuery() != 1)
                return false;
            command.CommandText = @"INSERT INTO league_battle_results(replay, gain, stars, destruction)
                                    VALUES(@replay, @gain, @stars, @destruction)";
            command.Bind("@gain", trophies);
            command.Bind("@stars", stars);
            command.Bind("@destruction", destruction);
            command.ExecuteNonQuery();
            if (replayJson != null)
            {
                // High words from 256 are reserved for live replays.
                Helper.ZLibHelper.CompressInZLibFormat(System.Text.Encoding.UTF8.GetBytes(replayJson), out var bytes);
                var replay = new StreamDocument(replayId, new ReplayStreamEntry(bytes));
                command.CommandText = @"INSERT INTO documents(bucket,doc_key,id_hi,id_lo,json)
                    VALUES('magic-streams',@key,@hi,@lo,@json)";
                command.Bind("@key", "stream-" + replayId);
                command.Bind("@hi", replay.Id.GetHigherInt());
                command.Bind("@lo", replay.Id.GetLowerInt());
                command.Bind("@json", ServerDocument.Save(replay));
                command.ExecuteNonQuery();
            }
            if (!started)
            {
                // Keep both slots spent. No final turn follows.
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
