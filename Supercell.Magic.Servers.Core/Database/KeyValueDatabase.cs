namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Data.Common;
    using System.Threading.Tasks;

    public class KeyValueDatabase
    {
        private readonly string m_name;
        private readonly string m_databasePath;

        public KeyValueDatabase(string name, string databasePath = null)
        {
            this.m_name = string.IsNullOrWhiteSpace(name) ? "default" : name;
            this.m_databasePath = databasePath;

            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            {
                // Schema ensured on construction.
            }
        }

        public Task<bool> Exists(long id)
        {
            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            using (DbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT 1 FROM kv_store WHERE db_name = @db AND kv_key = @key LIMIT 1;";
                cmd.Bind("@db", this.m_name);
                cmd.Bind("@key", id.ToString());

                return Task.FromResult(cmd.ExecuteScalar() != null);
            }
        }

        public Task<bool> Delete(long id)
        {
            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            using (DbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM kv_store WHERE db_name = @db AND kv_key = @key;";
                cmd.Bind("@db", this.m_name);
                cmd.Bind("@key", id.ToString());

                return Task.FromResult(cmd.ExecuteNonQuery() > 0);
            }
        }

        public Task<bool> Set(long id, string value)
        {
            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            using (DbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO kv_store (db_name, kv_key, value)
                    VALUES (@db, @key, @value)
                    ON CONFLICT(db_name, kv_key) DO UPDATE SET value = excluded.value;";
                cmd.Bind("@db", this.m_name);
                cmd.Bind("@key", id.ToString());
                cmd.Bind("@value", value ?? string.Empty);
                cmd.ExecuteNonQuery();

                return Task.FromResult(true);
            }
        }

        public Task<StoreValue> GetSet(long id, string value)
        {
            using var conn = DatabaseStorage.OpenConnection(this.m_databasePath);
            using var tx = conn.BeginWrite();
            using var command = conn.CreateCommand();
            command.Transaction = tx;
            command.Bind("@db", this.m_name);
            command.Bind("@key", id.ToString());
            command.Bind("@value", value ?? string.Empty);

            // Lock an existing key before reading it. If a concurrent insert wins
            // the empty slot, read its value under lock on the next iteration.
            string previous;
            while (true)
            {
                command.CommandText = "SELECT value FROM kv_store WHERE db_name=@db AND kv_key=@key" + DatabaseStorage.Dialect.ForUpdate;
                previous = command.ExecuteScalar() as string;
                if (previous != null)
                {
                    command.CommandText = "UPDATE kv_store SET value=@value WHERE db_name=@db AND kv_key=@key";
                    command.ExecuteNonQuery();
                    break;
                }

                command.CommandText = "INSERT INTO kv_store VALUES(@db,@key,@value) ON CONFLICT DO NOTHING";
                if (command.ExecuteNonQuery() == 1)
                    break;
            }

            tx.Commit();
            return Task.FromResult(new StoreValue(previous));
        }

        public Task<StoreValue> Get(long id)
        {
            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            using (DbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT value FROM kv_store WHERE db_name = @db AND kv_key = @key;";
                cmd.Bind("@db", this.m_name);
                cmd.Bind("@key", id.ToString());

                object existing = cmd.ExecuteScalar();
                string value = existing != null && existing != DBNull.Value ? Convert.ToString(existing) : null;
                return Task.FromResult(new StoreValue(value));
            }
        }

        public Task<StoreValue[]> Get(StoreKey[] ids)
        {
            StoreValue[] results = new StoreValue[ids.Length];

            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            {
                for (int i = 0; i < ids.Length; i++)
                {
                    using (DbCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT value FROM kv_store WHERE db_name = @db AND kv_key = @key;";
                        cmd.Bind("@db", this.m_name);
                        cmd.Bind("@key", (string) ids[i]);

                        object existing = cmd.ExecuteScalar();
                        results[i] = existing != null && existing != DBNull.Value
                            ? new StoreValue(Convert.ToString(existing))
                            : new StoreValue(null);
                    }
                }
            }

            return Task.FromResult(results);
        }

        public Task DeleteIfEquals(long id, string value)
        {
            using (DbConnection conn = DatabaseStorage.OpenConnection(this.m_databasePath))
            using (DbCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM kv_store WHERE db_name = @db AND kv_key = @key AND value = @value;";
                cmd.Bind("@db", this.m_name);
                cmd.Bind("@key", id.ToString());
                cmd.Bind("@value", value ?? string.Empty);
                cmd.ExecuteNonQuery();
            }

            return Task.CompletedTask;
        }
    }
}
