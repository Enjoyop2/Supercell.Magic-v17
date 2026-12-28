namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using System.IO;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Servers.Core.Util;

    public static class DatabaseStorage
    {
        private static readonly HashSet<(string Database, string Module)> s_initialized = new();
        private static readonly IDatabaseDialect s_sqlite = new SqliteDialect();
        private static readonly IDatabaseDialect s_postgres = new PostgreSqlDialect();

        public static DatabaseProvider Provider
        {
            get
            {
                string provider = Environment.GetEnvironmentVariable("MAGIC_DB_PROVIDER");
                if (string.IsNullOrWhiteSpace(provider))
                    provider = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MAGIC_POSTGRES_CONNECTION"))
                        ? "postgresql" : EnvironmentSettings.DatabaseProvider;

                return provider?.Trim().ToLowerInvariant() switch
                {
                    null or "" or "sqlite" => DatabaseProvider.Sqlite,
                    "postgresql" => DatabaseProvider.PostgreSql,
                    _ => throw new InvalidOperationException("Expected database provider sqlite or postgresql.")
                };
            }
        }

        public static IDatabaseDialect Dialect => Provider == DatabaseProvider.Sqlite ? s_sqlite : s_postgres;

        public static string GetDatabasePath()
        {
            string path = Environment.GetEnvironmentVariable("MAGIC_SQLITE_PATH");
            if (string.IsNullOrWhiteSpace(path))
                path = EnvironmentSettings.SqlitePath;
            if (string.IsNullOrWhiteSpace(path))
                path = "magic.db";
            return Path.GetFullPath(path, SolutionPathHelper.FindSolutionRoot() ?? Directory.GetCurrentDirectory());
        }

        public static DbConnection OpenConnection(string customPath = null, bool shortTimeout = false)
        {
            var connection = Dialect.Open(customPath, shortTimeout);
            try
            {
                EnsureSchema(connection, "core", CoreSchema);
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public static DbTransaction BeginWrite(this DbConnection connection, string scope = null) => Dialect.BeginWrite(connection, scope);
        public static DbTransaction BeginSnapshot(this DbConnection connection) => Dialect.BeginSnapshot(connection);

        public static void Bind(this DbCommand command, string name, object value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        public static void EnsureSchema(DbConnection connection, string module, Func<IDatabaseDialect, string> schema,
            Action<DbCommand> migrate = null)
        {
            // Include Search Path so separate PostgreSQL schemas initialize independently.
            var key = (Provider == DatabaseProvider.Sqlite ? connection.DataSource : connection.ConnectionString, module);
            lock (s_initialized)
            {
                if (s_initialized.Contains(key))
                    return;

                using var transaction = connection.BeginWrite("schema");
                using var command = connection.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = schema(Dialect);
                command.ExecuteNonQuery();
                migrate?.Invoke(command);
                transaction.Commit();
                s_initialized.Add(key);
            }
        }

        public static void MigrateWarHeaders(DbCommand command)
        {
            if (Provider == DatabaseProvider.Sqlite)
                SqliteDialect.MigrateWarHeaders(command);
        }

        private static string CoreSchema(IDatabaseDialect d) => $@"
                CREATE TABLE IF NOT EXISTS league_medals(player {d.Integer} PRIMARY KEY, medals {d.Integer} NOT NULL);
                CREATE TABLE IF NOT EXISTS league_rankings(event {d.Integer}, clan {d.Integer}, season {d.Integer}, tier {d.Integer},
                    next_tier {d.Integer}, name TEXT, badge {d.Integer}, level {d.Integer}, position {d.Integer}, attack {d.Integer},
                    bonus {d.Integer}, destruction {d.Integer}, PRIMARY KEY(event,clan));
                CREATE TABLE IF NOT EXISTS capital_balances (player {d.Integer} PRIMARY KEY, spent {d.Integer} NOT NULL, medals {d.Integer} NOT NULL, earned {d.Integer} NOT NULL);
                CREATE TABLE IF NOT EXISTS capital_results (player {d.Integer} PRIMARY KEY, clan {d.Integer} NOT NULL, season {d.Integer} NOT NULL);
                CREATE INDEX IF NOT EXISTS capital_results_by_season ON capital_results(clan,season);
                CREATE TABLE IF NOT EXISTS capital_awards (clan {d.Integer} NOT NULL, season {d.Integer} NOT NULL, body TEXT NOT NULL, PRIMARY KEY(clan,season));
                {d.After("release_capital_award", "UPDATE ON capital_results",
                    "DELETE FROM capital_awards WHERE clan=OLD.clan AND season=OLD.season",
                    "NOT EXISTS (SELECT 1 FROM capital_results WHERE clan=OLD.clan AND season=OLD.season)")}
                CREATE TABLE IF NOT EXISTS capital_replays (id {d.Integer} PRIMARY KEY, raid {d.Integer} NOT NULL, body {d.Blob} NOT NULL);
                CREATE TABLE IF NOT EXISTS capitals (clan {d.Integer} PRIMARY KEY, body TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS billing_aliases (
                    alias TEXT PRIMARY KEY NOT NULL, tid TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS billing_transactions (
                    tid TEXT PRIMARY KEY NOT NULL, player {d.Integer} NOT NULL,
                    provider {d.Integer} NOT NULL, product TEXT NOT NULL
                );
                CREATE TABLE IF NOT EXISTS friendships (
                    first {d.Integer} NOT NULL, second {d.Integer} NOT NULL, requester {d.Integer},
                    PRIMARY KEY (first, second), CHECK (first < second),
                    CHECK (requester IS NULL OR requester IN (first, second))
                );
                CREATE INDEX IF NOT EXISTS friendships_by_second ON friendships(second);
                CREATE TABLE IF NOT EXISTS documents (
                    bucket TEXT NOT NULL,
                    doc_key TEXT NOT NULL,
                    id_hi {d.Integer},
                    id_lo {d.Integer},
                    json TEXT NOT NULL,
                    cas {d.Integer} NOT NULL DEFAULT 1,
                    PRIMARY KEY (bucket, doc_key)
                );
                CREATE INDEX IF NOT EXISTS idx_documents_bucket_id
                    ON documents (bucket, id_hi, id_lo);
                {d.NoticeIndex}
                CREATE TABLE IF NOT EXISTS alliance_notice_reports (
                    reporter {d.Integer} NOT NULL, alliance {d.Integer} NOT NULL, notice_id TEXT NOT NULL,
                    reported_at {d.Integer} NOT NULL, description TEXT NOT NULL, background {d.Integer} NOT NULL,
                    PRIMARY KEY (reporter, notice_id)
                );
                CREATE TABLE IF NOT EXISTS counters (
                    bucket TEXT NOT NULL,
                    name TEXT NOT NULL,
                    value {d.Integer} NOT NULL,
                    PRIMARY KEY (bucket, name)
                );
                CREATE TABLE IF NOT EXISTS kv_store (
                    db_name TEXT NOT NULL,
                    kv_key TEXT NOT NULL,
                    value TEXT NOT NULL,
                    PRIMARY KEY (db_name, kv_key)
                );";
    }
}
