namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.IO;
    using System.Threading.Tasks;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Titan.DataStream;

    // Battle and Stream share the database. Keep the finished simulation until
    // the owning Stream shard commits the replay and replaces the challenge.
    public static class ChallengeResults
    {
        private static string Name(int shard) => $"challenge-results-{shard}";

        private static string Key(AllianceChallengeReportMessage result) =>
            $"{(long)result.AccountId}:{(long)result.StreamId}:{(long)result.LiveReplayId}";

        public static async Task SaveAsync(AllianceChallengeReportMessage result)
        {
            var bytes = new ByteStream(1024);
            bytes.WriteLong(result.AccountId);
            result.Encode(bytes);

            string name = Name(ServerManager.GetDocumentSocket(11, result.AccountId).ServerId);
            string key = Key(result);
            string payload = Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength());

            // Database writes are synchronous. Move them off the session loop and keep
            // the same attempt key across retries, including an uncertain commit.
            await Task.Yield();
            int delay = 250;
            while (true)
            {
                try
                {
                    using var db = DatabaseStorage.OpenConnection();
                    using var cmd = db.CreateCommand();
                    cmd.CommandText = "INSERT INTO kv_store(db_name,kv_key,value) VALUES(@name,@key,@value) ON CONFLICT DO NOTHING";
                    cmd.Bind("@name", name);
                    cmd.Bind("@key", key);
                    cmd.Bind("@value", payload);
                    cmd.ExecuteNonQuery();
                    return;
                }
                catch (Exception error) when (error is DbException or IOException or UnauthorizedAccessException)
                {
                    Logging.Warning($"Retrying battle {key} in {delay} ms: {error.Message}");
                    await Task.Delay(delay);
                    delay = Math.Min(delay * 2, 30000);
                }
            }
        }

        public static List<AllianceChallengeReportMessage> Pending()
        {
            using var db = DatabaseStorage.OpenConnection();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "SELECT value FROM kv_store WHERE db_name=@name";
            cmd.Bind("@name", Name(ServerCore.Id));
            using var reader = cmd.ExecuteReader();
            var results = new List<AllianceChallengeReportMessage>();
            while (reader.Read())
            {
                byte[] payload = Convert.FromBase64String(reader.GetString(0));
                var bytes = new ByteStream(payload, payload.Length);
                var result = new AllianceChallengeReportMessage { AccountId = bytes.ReadLong() };
                result.Decode(bytes);
                results.Add(result);
            }
            return results;
        }

        public static void Remove(DbConnection db, DbTransaction tx, AllianceChallengeReportMessage result)
        {
            using var cmd = db.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM kv_store WHERE db_name=@name AND kv_key=@key";
            cmd.Bind("@name", Name(ServerCore.Id));
            cmd.Bind("@key", Key(result));
            cmd.ExecuteNonQuery();
        }
    }
}
