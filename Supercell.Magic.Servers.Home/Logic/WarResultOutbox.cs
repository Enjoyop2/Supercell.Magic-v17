namespace Supercell.Magic.Servers.Home.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.IO;
    using System.Threading.Tasks;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Home owns the outgoing IPC bytes until War accepts or rejects the result.</summary>
    internal static class WarResultOutbox
    {
        private static string Name => $"home-war-results-{ServerCore.Id}";

        public static void Enqueue(WarAttackUpdateRequestMessage result)
        {
            try
            {
                if (Persist(result))
                    Deliver(result);
            }
            catch (Exception error) when (error is DbException or IOException or UnauthorizedAccessException)
            {
                // A full disk must not crash Home during battle teardown. War can still
                // commit the result while this process retries delivery in memory.
                Logging.Warning($"Could not persist war result {result.LiveReplayId}: {error.Message}");
                WarAttackDelivery.Send(result);
            }
        }

        private static bool Persist(WarAttackUpdateRequestMessage result)
        {
            ByteStream stream = new ByteStream(1024);
            result.Encode(stream);
            string payload = Convert.ToBase64String(stream.GetByteArray(), 0, stream.GetLength());
            using (var db = DatabaseStorage.OpenConnection())
            using (var command = db.CreateCommand())
            {
                command.CommandText = "INSERT INTO kv_store(db_name,kv_key,value) VALUES(@name,@key,@payload) ON CONFLICT DO NOTHING";
                command.Bind("@name", Name);
                command.Bind("@key", $"{result.WarId}:{result.LiveReplayId}");
                command.Bind("@payload", payload);
                return command.ExecuteNonQuery() == 1;
            }
        }

        public static void Resume()
        {
            // A fresh Home has nothing to recover. Avoid creating a database on startup.
            if (DatabaseStorage.Provider == DatabaseProvider.PostgreSql || File.Exists(DatabaseStorage.GetDatabasePath()))
                _ = ResumePending();
        }

        private static async Task ResumePending()
        {
            int delayMs = 250;
            while (true)
            {
                try
                {
                    foreach (var result in Pending())
                        Deliver(result);
                    return;
                }
                catch (Exception error) when (error is DbException or IOException or UnauthorizedAccessException)
                {
                    Logging.Warning($"Could not read pending war results: {error.Message}");
                    await Task.Delay(delayMs);
                    delayMs = Math.Min(delayMs * 2, 5000);
                }
            }
        }

        private static List<WarAttackUpdateRequestMessage> Pending()
        {
            var pending = new List<WarAttackUpdateRequestMessage>();
            using (var db = DatabaseStorage.OpenConnection())
            using (var command = db.CreateCommand())
            {
                command.CommandText = "SELECT value FROM kv_store WHERE db_name=@name";
                command.Bind("@name", Name);
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    byte[] bytes = Convert.FromBase64String(reader.GetString(0));
                    var result = new WarAttackUpdateRequestMessage();
                    result.Decode(new ByteStream(bytes, bytes.Length));
                    pending.Add(result);
                }
            }

            return pending;
        }

        private static void Deliver(WarAttackUpdateRequestMessage result)
        {
            WarAttackDelivery.Send(result, _ =>
            {
                using var db = DatabaseStorage.OpenConnection();
                using var command = db.CreateCommand();
                command.CommandText = "DELETE FROM kv_store WHERE db_name=@name AND kv_key=@key";
                command.Bind("@name", Name);
                command.Bind("@key", $"{result.WarId}:{result.LiveReplayId}");
                command.ExecuteNonQuery();
            });
        }
    }
}
