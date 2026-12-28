namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Data.Common;
    using System.IO;
    using Microsoft.Data.Sqlite;

    internal sealed class SqliteDialect : IDatabaseDialect
    {
        public DbConnection Open(string path, bool shortTimeout)
        {
            string file = string.IsNullOrWhiteSpace(path) ? DatabaseStorage.GetDatabasePath() : Path.GetFullPath(path);
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            var connection = new SqliteConnection(new SqliteConnectionStringBuilder
            {
                DataSource = file,
                Mode = SqliteOpenMode.ReadWriteCreate,
                DefaultTimeout = shortTimeout ? 1 : 10
            }.ToString());
            try
            {
                connection.Open();
                using var command = connection.CreateCommand();
                // The provider retries busy statements up to DefaultTimeout, including BEGIN IMMEDIATE.
                command.CommandText = $"PRAGMA busy_timeout={(shortTimeout ? 100 : 10000)}; PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
                command.ExecuteNonQuery();
                connection.CreateFunction("LOWER", (string text) => text?.ToLowerInvariant(), true);
                connection.CreateFunction("matches_name", (string name, string filter) =>
                    name?.Contains(filter, StringComparison.OrdinalIgnoreCase) == true, true);
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public DbTransaction BeginSnapshot(DbConnection connection) => ((SqliteConnection)connection).BeginTransaction(deferred: true);
        public DbTransaction BeginWrite(DbConnection connection, string scope) => ((SqliteConnection)connection).BeginTransaction(deferred: false);

        public string Integer => "INTEGER";
        public string Blob => "BLOB";
        public string Identity => "INTEGER PRIMARY KEY AUTOINCREMENT";
        public string Now => "unixepoch()";
        public string ForUpdate => "";
        public string ValidDocument => "json_valid(json)";
        public string NoticeIndex => $@"CREATE INDEX IF NOT EXISTS alliance_notices_by_expiry
            ON documents({JsonNumber("notice.expires")} DESC) WHERE bucket = 'magic-alliances' AND {ValidDocument};";

        public string After(string name, string operation, string statement, string condition = null)
        {
            string when = condition == null ? "" : "WHEN " + condition;
            return $"CREATE TRIGGER IF NOT EXISTS {name} AFTER {operation} {when} BEGIN {statement}; END;";
        }

        public string JsonText(string path, string column = "json") => $"json_extract({column}, '$.{path}')";
        public string JsonNumber(string path, string column = "json") => JsonText(path, column);
        public string JsonBoolean(string path, string column = "json") => JsonText(path, column);
        public string JsonArray(string column, string path = null) =>
            path == null ? $"json_each({column})" : $"json_each({column}, '$.{path}')";
        public string JsonSet(string column, string key, string parameter) => $"json_set({column}, '$.{key}', {parameter})";
        public string ContainsName(string expression) => $"matches_name({expression}, @query)";
        public string JsonField(string column, string parameter) => $"json_extract({column}, '$.' || {parameter})";

        // Older files have no header_only column. Seed the latest projection without replaying settlements.
        internal static void MigrateWarHeaders(DbCommand command)
        {
            command.CommandText = "SELECT 1 FROM pragma_table_info('war_updates') WHERE name='header_only'";
            if (command.ExecuteScalar() == null)
            {
                command.CommandText = @"
                    ALTER TABLE war_updates ADD COLUMN header_only INTEGER NOT NULL DEFAULT 0;
                    WITH participants AS (
                        SELECT id, first_clan AS clan_id, version, phase, deadline FROM clan_wars
                        UNION ALL
                        SELECT id, second_clan, version, phase, deadline FROM clan_wars WHERE second_clan IS NOT NULL
                    ), ranked AS (
                        SELECT id, clan_id, version, ROW_NUMBER() OVER (
                            PARTITION BY clan_id ORDER BY (phase<>6) DESC, deadline DESC, id DESC
                        ) AS priority FROM participants
                    )
                    INSERT INTO war_updates(war_id, clan_id, version, header_only)
                    SELECT id, clan_id, version, 1 FROM ranked WHERE priority=1 ON CONFLICT DO NOTHING;";
                command.ExecuteNonQuery();
            }
        }
    }
}
