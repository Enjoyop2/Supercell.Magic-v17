namespace Supercell.Magic.Servers.Stream.Logic
{
    using System.Collections.Generic;
    using System.Data.Common;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Titan.Math;

    // The native challenge JSON omits the closed flag and live replay ID. The
    // owning Stream shard serializes accepts and restores these before login.
    internal static class ChallengeReservations
    {
        // Allow for binding, a full friendly fight and result delivery. A lost
        // dispatch must not lock the post forever.
        private const int TimeoutSeconds = 10 * 60;
        private static string Name => $"challenge-reservations-{ServerCore.Id}";

        /// <summary>True while a member attacks the posted village.</summary>
        internal static bool IsClosed(StreamEntry entry) => entry switch
        {
            ChallengeStreamEntry challenge => challenge.GetClosed(),
            BuilderBaseChallengeStreamEntry challenge => challenge.GetClosed(),
            _ => false
        };

        private static void SetClosed(StreamEntry entry, bool closed)
        {
            if (entry is ChallengeStreamEntry challenge)
                challenge.SetClosed(closed);
            else if (entry is BuilderBaseChallengeStreamEntry builderBase)
                builderBase.SetClosed(closed);
        }

        internal static bool TryReserve(Alliance clan, StreamEntry entry, LogicLong challenger, int gameShard, out LogicLong attempt)
        {
            attempt = null;
            if (IsClosed(entry))
                return false;

            try
            {
                using var db = DatabaseStorage.OpenConnection();
                using var tx = db.BeginWrite();
                using var cmd = db.CreateCommand();
                cmd.Transaction = tx;

                // Reserve the live ID before dispatch so even a pre-bind abort or an
                // out-of-order Battle result identifies exactly one acceptance. Negative
                // high halves are separate from normal and war replays. Game routes on low.
                cmd.CommandText = @"INSERT INTO counters(bucket,name,value) VALUES('magic-streams','friendly-live',1)
                    ON CONFLICT(bucket,name) DO UPDATE SET value=counters.value+1 WHERE counters.value < 2147483647 RETURNING value";
                if (cmd.ExecuteScalar() is not long sequence)
                    return false;
                attempt = new LogicLong(-(int)sequence, gameShard + 1);
                cmd.CommandText = @"INSERT INTO kv_store(db_name,kv_key,value)
                    VALUES(@name,@key,@value) ON CONFLICT DO NOTHING";
                cmd.Bind("@name", Name);
                cmd.Bind("@key", ((long)entry.GetId()).ToString());
                cmd.Bind("@value", System.Text.Json.JsonSerializer.Serialize(new
                {
                    clan = (long)clan.Id, challenger = (long)challenger, attempt = (long)attempt,
                    started = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                }));
                if (cmd.ExecuteNonQuery() != 1)
                    return false;

                tx.Commit();
                SetClosed(entry, true);
                return true;
            }
            catch (DbException exception)
            {
                Logging.Warning(exception.Message);
                return false;
            }
        }

        internal static void Bind(ChallengeStreamEntry entry, LogicLong liveId)
        {
            try
            {
                using var db = DatabaseStorage.OpenConnection();
                using var cmd = db.CreateCommand();
                var d = DatabaseStorage.Dialect;
                cmd.CommandText = $@"UPDATE kv_store SET value={d.JsonSet("value", "live", "@live")}
                    WHERE db_name=@name AND kv_key=@key AND {d.JsonNumber("live", "value")} IS NULL
                    AND {d.JsonNumber("attempt", "value")}=@live";
                cmd.Bind("@name", Name);
                cmd.Bind("@key", ((long)entry.GetId()).ToString());
                cmd.Bind("@live", (long)liveId);
                if (cmd.ExecuteNonQuery() == 1)
                    entry.SetLiveReplayId(liveId);
            }
            catch (DbException exception)
            {
                // Battle's durable result can still supply a missed binding.
                Logging.Warning(exception.Message);
            }
        }

        internal static bool Owns(StreamEntry entry, LogicLong liveId)
        {
            if (!IsClosed(entry) || liveId == null)
                return false;
            if ((entry as ChallengeStreamEntry)?.GetLiveReplayId() is LogicLong bound)
                return liveId.Equals(bound);

            // The result or abort can arrive before Game's bind acknowledgment.
            using var db = DatabaseStorage.OpenConnection();
            using var cmd = db.CreateCommand();
            var d = DatabaseStorage.Dialect;
            cmd.CommandText = $"SELECT {d.JsonNumber("attempt", "value")} FROM kv_store WHERE db_name=@name AND kv_key=@key";
            cmd.Bind("@name", Name);
            cmd.Bind("@key", ((long)entry.GetId()).ToString());
            return cmd.ExecuteScalar() is long attempt && attempt == (long)liveId;
        }

        private static List<(LogicLong Id, LogicLong Clan, LogicLong Live)> Read(bool expiredOnly)
        {
            var rows = new List<(LogicLong, LogicLong, LogicLong)>();
            using var db = DatabaseStorage.OpenConnection();
            using var cmd = db.CreateCommand();
            var d = DatabaseStorage.Dialect;
            cmd.CommandText = $@"SELECT CAST(kv_key AS BIGINT),{d.JsonNumber("clan", "value")},
                    CASE WHEN @all THEN {d.JsonNumber("live", "value")} ELSE {d.JsonNumber("attempt", "value")} END
                FROM kv_store WHERE db_name=@name AND (@all OR {d.JsonNumber("started", "value")} <= {d.Now}-@timeout)";
            cmd.Bind("@name", Name);
            cmd.Bind("@all", !expiredOnly);
            cmd.Bind("@timeout", TimeoutSeconds);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                rows.Add((reader.GetInt64(0), reader.GetInt64(1), reader.IsDBNull(2) ? null : (LogicLong)reader.GetInt64(2)));
            return rows;
        }

        internal static void Restore()
        {
            foreach (var row in Read(false))
            {
                if (AllianceManager.TryGet(row.Clan, out var clan) && clan.StreamEntryList.IndexOf(row.Id) >= 0 &&
                    StreamManager.GetAllianceStream(row.Id) is StreamEntry entry)
                {
                    SetClosed(entry, true);
                    (entry as ChallengeStreamEntry)?.SetLiveReplayId(row.Live);
                }
            }
        }

        internal static void Expire(List<AllianceChallengeReportMessage> pending)
        {
            foreach (var row in Read(true))
            {
                if (!pending.Exists(result => result.StreamId.Equals(row.Id) && LogicLong.Equals(result.LiveReplayId, row.Live)))
                    Release(row.Clan, row.Id);
            }
        }

        internal static void Release(LogicLong clanId, LogicLong id)
        {
            using var db = DatabaseStorage.OpenConnection();
            Remove(db, null, id);
            if (AllianceManager.TryGet(clanId, out var clan) && StreamManager.GetAllianceStream(id) is StreamEntry entry)
            {
                SetClosed(entry, false);
                (entry as ChallengeStreamEntry)?.SetLiveReplayId(null);
                (entry as ChallengeStreamEntry)?.SetLiveViewers(0);
                clan.UpdateStreamEntry(entry);
            }
        }

        internal static void Remove(DbConnection db, DbTransaction tx, LogicLong id)
        {
            using var cmd = db.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM kv_store WHERE db_name=@name AND kv_key=@key";
            cmd.Bind("@name", Name);
            cmd.Bind("@key", ((long)id).ToString());
            cmd.ExecuteNonQuery();
        }
    }
}
