namespace Supercell.Magic.Servers.Stream.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Titan.Util;

    public sealed class ClanGamesStore
    {
        private readonly string m_path;

        public ClanGamesStore(string path = null)
        {
            this.m_path = path;
            using var db = DatabaseStorage.OpenConnection(path);
            DatabaseStorage.EnsureSchema(db, nameof(ClanGamesStore), d => $@"
                CREATE TABLE IF NOT EXISTS games_tasks(
                    id {d.Identity}, event {d.Integer}, clan {d.Integer}, data {d.Integer}, points {d.Integer},
                    owner {d.Integer}, start {d.Integer}, expires {d.Integer}, progress {d.Integer} DEFAULT 0, UNIQUE(event,owner));
                CREATE INDEX IF NOT EXISTS games_board ON games_tasks(event,clan);
                CREATE INDEX IF NOT EXISTS games_owner ON games_tasks(owner,clan) WHERE owner IS NOT NULL;
                CREATE TABLE IF NOT EXISTS games_finished(
                    id {d.Integer} PRIMARY KEY, event {d.Integer}, clan {d.Integer}, data {d.Integer}, points {d.Integer},
                    owner {d.Integer}, start {d.Integer}, expires {d.Integer}, progress {d.Integer});
                CREATE INDEX IF NOT EXISTS games_finished_board ON games_finished(event,clan);
                CREATE TABLE IF NOT EXISTS games_players(
                    event {d.Integer}, clan {d.Integer}, player {d.Integer}, name TEXT, started {d.Integer}, ends {d.Integer}, score {d.Integer} DEFAULT 0,
                    PRIMARY KEY(event,player));
                CREATE TABLE IF NOT EXISTS games_claims(
                    event {d.Integer}, player {d.Integer}, tier {d.Integer}, PRIMARY KEY(event,player,tier));");
        }

        private T Write<T>(int gamesId, long clan, Func<DbCommand,T> change)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var tx = db.BeginWrite("games:" + gamesId);
            using var command = db.CreateCommand();
            command.Transaction = tx;
            command.Bind("@event", gamesId);
            command.Bind("@clan", clan);
            T result = change(command);
            tx.Commit();
            return result;
        }

        private static AllianceGamesTaskEntry Read(DbDataReader row)
        {
            var data = (LogicTaskData)LogicDataTables.GetDataById(row.GetInt32(1));
            var entry = new AllianceGamesTaskEntry();
            entry.SetTask(new LogicTask
            {
                InstanceId = row.GetInt32(0), Data = data, Points = row.GetInt32(2), Duration = data.GetDurationSeconds(),
                Quantity = data.GetQuantity(), Quantity2 = data.GetQuantity2(), DataParam = data.GetData1(), DataParam2 = data.GetData2()
            });
            if (!row.IsDBNull(3))
            {
                entry.SetOwnerAvatarId(row.GetInt64(3));
                entry.SetStartTime(row.GetInt32(4));
                entry.SetExpirationTime(row.GetInt32(5));
                entry.SetProgress(row.GetInt32(6));
            }
            return entry;
        }

        private const string Columns = "SELECT id,data,points,owner,start,expires,progress FROM ";
        private const string TaskRows = Columns + "games_tasks";
        private const string OfClan = " WHERE event=@event AND clan=@clan";
        private const string Tasks = TaskRows + OfClan;
        private const string FinishedTasks = Columns + "games_finished" + OfClan;

        // The owned row is also the durable reservation notice. A retry must not
        // allocate a new instance or restart the countdown.
        public AllianceGamesTaskEntry Reservation(long clan, long player, int now)
        {
            using var db = DatabaseStorage.OpenConnection(this.m_path);
            using var command = db.CreateCommand();
            command.CommandText = TaskRows + @" WHERE owner=@player AND clan=@clan AND start<=@now AND expires>=@now
                ORDER BY id DESC LIMIT 1";
            command.Bind("@player", player);
            command.Bind("@clan", clan);
            command.Bind("@now", now);
            using var row = command.ExecuteReader();
            return row.Read() ? Read(row) : null;
        }

        // The finished tasks belong to the board. The client adds them up to get the scores of the clan and of its members.
        public AllianceGamesDataMessage Board(LogicCalendarEventAllianceGames games, long clan, int now)
        {
            if (!IsRunning(games, now))
                return new AllianceGamesDataMessage();
            return this.Write(games.GetId(), clan, command =>
            {
                var board = new AllianceGamesDataMessage();
                foreach (var entry in ReadAll(command, Tasks).Concat(Refill(command, games, now)).Concat(ReadAll(command, FinishedTasks)))
                    board.AddAllianceGamesTaskEntry(entry);
                return board;
            });
        }

        /// <summary>Adds the tasks that are missing on the board.</summary>
        public List<AllianceGamesTaskEntry> Refill(LogicCalendarEventAllianceGames games, long clan, int now)
        {
            return IsRunning(games, now) ? this.Write(games.GetId(), clan, command => Refill(command, games, now)) : new List<AllianceGamesTaskEntry>();
        }

        private static bool IsRunning(LogicCalendarEventAllianceGames games, int now)
        {
            return games != null && now >= games.GetStartTime() && now < games.GetEndTime();
        }

        private static List<AllianceGamesTaskEntry> ReadAll(DbCommand command, string select)
        {
            var entries = new List<AllianceGamesTaskEntry>();
            command.CommandText = select + " ORDER BY id";
            using var rows = command.ExecuteReader();
            while (rows.Read())
                entries.Add(Read(rows));
            return entries;
        }

        private static List<AllianceGamesTaskEntry> Refill(DbCommand command, LogicCalendarEventAllianceGames games, int now)
        {
            var added = new List<AllianceGamesTaskEntry>();
            var available = ReadAll(command, Tasks).Where(entry => !entry.IsReserved()).Select(entry => entry.GetTask().Data.GetGlobalID()).ToHashSet();
            var config = games.Save();
            int size = Math.Clamp(LogicJSONHelper.GetInt(config, "maxVisibleTasks"), 1, 32);
            if (available.Count >= size || !games.IsTaskReservationAllowed(now))
                return added;

            var candidates = ClanGamesTasks.Pool(config, available);
            while (available.Count < size && candidates.Count > 0)
            {
                int draw = Random.Shared.Next(candidates.Sum(c => c.Weight));
                var pick = candidates.First(c => (draw -= c.Weight) < 0);
                candidates.Remove(pick);
                available.Add(pick.Data);
                command.CommandText = @"INSERT INTO games_tasks(event,clan,data,points) VALUES(@event,@clan,@data,@points)
                    RETURNING id,data,points,owner,start,expires,progress";
                command.Bind("@data", pick.Data);
                command.Bind("@points", pick.Points);
                using (var row = command.ExecuteReader())
                {
                    row.Read();
                    added.Add(Read(row));
                }
                command.Parameters.RemoveAt("@data");
                command.Parameters.RemoveAt("@points");
            }
            return added;
        }

        public AllianceGamesTaskEntry Reserve(LogicCalendarEventAllianceGames games, long clan, long player, string name, int id, int now)
        {
            if (games == null || now < games.GetStartTime() || !games.IsTaskReservationAllowed(now))
                return null;
            return this.Write(games.GetId(), clan, command =>
            {
                command.Bind("@id", id);
                command.Bind("@player", player);
                command.Bind("@cap", games.GetPointsPerPlayer());
                command.Bind("@now", now);
                command.CommandText = Tasks + @" AND id=@id AND owner IS NULL
                    AND NOT EXISTS(SELECT 1 FROM games_players WHERE event=@event AND player=@player AND (clan<>@clan OR score>=@cap))
                    AND NOT EXISTS(SELECT 1 FROM games_tasks WHERE event=@event AND owner=@player AND expires>@now)";
                AllianceGamesTaskEntry entry;
                using (var row = command.ExecuteReader())
                {
                    if (!row.Read()) return null;
                    entry = Read(row);
                }
                entry.SetOwnerAvatarId(player);
                entry.SetStartTime(now);
                entry.SetExpirationTime(Math.Min(games.GetEndTime(), now + entry.GetTask().Duration));
                command.Bind("@expires", entry.GetExpirationTime());
                command.Bind("@name", name ?? string.Empty);
                command.Bind("@end", games.GetEndTime());
                command.CommandText = @"DELETE FROM games_tasks WHERE event=@event AND owner=@player AND expires<=@now;
                    UPDATE games_tasks SET owner=@player,start=@now,expires=@expires WHERE id=@id;
                    INSERT INTO games_players(event,clan,player,name,started,ends) VALUES(@event,@clan,@player,@name,@now,@end)
                    ON CONFLICT(event,player) DO UPDATE SET ends=excluded.ends,name=excluded.name";
                command.ExecuteNonQuery();
                return entry;
            });
        }

        // Only the validated Home completion callback may credit points. Consuming the row
        // and crediting the persisted task value are one operation, including on retry.
        public AllianceGamesTaskEntry Finish(LogicCalendarEventAllianceGames games, long clan, long player, int id, bool complete, int now)
        {
            if (games == null || now < games.GetStartTime() || now >= games.GetEndTime())
                return null;
            return this.Write(games.GetId(), clan, command =>
            {
                command.Bind("@id", id);
                command.Bind("@player", player);
                command.CommandText = Tasks + " AND owner=@player AND id=@id";
                AllianceGamesTaskEntry entry;
                using (var row = command.ExecuteReader())
                {
                    if (!row.Read()) return null;
                    entry = Read(row);
                }
                // LogicTaskManager checks the deadline when progress is earned.
                // Returning from battle and delivering the callback can take longer.
                command.CommandText = "DELETE FROM games_tasks WHERE id=@id";
                command.ExecuteNonQuery();
                if (complete)
                {
                    // The client celebrates the player's task with the latest time, and gives points only for enough progress.
                    entry.SetExpirationTime(now);
                    entry.SetProgress(Math.Max(entry.GetProgress(), entry.GetTask().Quantity));
                    command.Bind("@cap", games.GetPointsPerPlayer());
                    command.Bind("@points", entry.GetTask().Points);
                    command.Bind("@data", entry.GetTask().Data.GetGlobalID());
                    command.Bind("@start", entry.GetStartTime());
                    command.Bind("@now", now);
                    command.Bind("@progress", entry.GetProgress());
                    command.CommandText = @"INSERT INTO games_finished(id,event,clan,data,points,owner,start,expires,progress)
                            VALUES(@id,@event,@clan,@data,@points,@player,@start,@now,@progress);
                        UPDATE games_players SET score=CASE WHEN score+@points>@cap THEN @cap ELSE score+@points END WHERE event=@event AND clan=@clan AND player=@player";
                    command.ExecuteNonQuery();
                }
                return entry;
            });
        }

        public AllianceGamesTaskEntry Finished(int gamesId, long clan, long player, int id)
        {
            return this.Write(gamesId, clan, command =>
            {
                command.Bind("@id", id);
                command.Bind("@player", player);
                command.CommandText = FinishedTasks + " AND owner=@player AND id=@id";
                using var row = command.ExecuteReader();
                return row.Read() ? Read(row) : null;
            });
        }

        public AllianceGamesTaskEntry Progress(int gamesId, long clan, long player, int id, int progress, int expiration, int now)
        {
            return this.Write(gamesId, clan, command =>
            {
                command.Bind("@id", id);
                command.Bind("@player", player);
                command.Bind("@progress", progress);
                command.Bind("@expires", expiration);
                command.Bind("@now", now);
                // Combat has the attacker's task but the defender's calendar. Resolve
                // the event by the owned instance. A broken streak reports zero.
                command.CommandText = @"UPDATE games_tasks AS t
                    SET progress=@progress,expires=CASE
                        WHEN g.ends<=t.expires OR @expires<=t.expires THEN t.expires
                        WHEN g.ends<@expires THEN g.ends ELSE @expires END
                    FROM games_players AS g
                    WHERE t.id=@id AND t.owner=@player AND t.clan=@clan AND (@event=0 OR t.event=@event)
                        AND t.event=g.event AND t.owner=g.player AND t.clan=g.clan AND g.ends>@now
                    RETURNING id,data,points,owner,start,expires,progress";
                using var row = command.ExecuteReader();
                return row.Read() ? Read(row) : null;
            });
        }

        // Home grants the chosen items and saves the choices with the village.
        // Retain the receipt so a later score refresh cannot re-enable the personal prize.
        public bool RecordClaim(int games, long clan, long player, int tier)
        {
            return this.Write(games, clan, command =>
            {
                command.Bind("@player", player);
                command.Bind("@tier", tier);
                command.CommandText = @"INSERT INTO games_claims SELECT event,player,@tier FROM games_players
                    WHERE event=@event AND clan=@clan AND player=@player AND score>0 ON CONFLICT DO NOTHING";
                return command.ExecuteNonQuery() == 1;
            });
        }

        public int? ScoreEventEnd(int games, long clan, long player)
        {
            return this.Write<int?>(games, clan, command =>
            {
                command.Bind("@player", player);
                // Command 290 checks the joined clan but not the event id.
                command.CommandText = @"SELECT ends FROM games_players WHERE event=@event AND clan=@clan AND player=@player
                    AND event=(SELECT event FROM games_players WHERE player=@player ORDER BY started DESC LIMIT 1)
                    AND NOT EXISTS(SELECT 1 FROM games_claims WHERE event=@event AND player=@player AND tier=-1)";
                return command.ExecuteScalar() is long end ? (int)end : null;
            });
        }

        public AllianceGamesResultsMessage Results(int gamesId, long clan)
        {
            return this.Write(gamesId, clan, command =>
            {
                var result = new AllianceGamesResultsMessage();
                result.SetResultsList(new LogicArrayList<RankingEntry>());
                result.SetEventId(gamesId);
                command.CommandText = @"SELECT player,name,score FROM games_players
                    WHERE event=@event AND clan=@clan ORDER BY score DESC,player";
                using var rows = command.ExecuteReader();
                while (rows.Read())
                {
                    var entry = new RankingEntry();
                    entry.SetId(rows.GetInt64(0));
                    entry.SetName(rows.GetString(1));
                    entry.SetScore(rows.GetInt32(2));
                    entry.SetOrder(result.GetResultsList().Size() + 1);
                    result.SetValue156(result.GetValue156() + entry.GetScore());
                    result.AddRankingEntry(entry);
                }
                return result;
            });
        }
    }
}
