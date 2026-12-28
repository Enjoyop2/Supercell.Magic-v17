namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Data;
    using System.Data.Common;
    using Npgsql;
    using Supercell.Magic.Servers.Core.Settings;

    internal sealed class PostgreSqlDialect : IDatabaseDialect
    {
        public DbConnection Open(string path, bool shortTimeout)
        {
            string settings = Environment.GetEnvironmentVariable("MAGIC_POSTGRES_CONNECTION");
            if (string.IsNullOrWhiteSpace(settings))
                settings = EnvironmentSettings.PostgresConnection;
            if (string.IsNullOrWhiteSpace(settings))
                throw new InvalidOperationException("Set database.postgresql or MAGIC_POSTGRES_CONNECTION for PostgreSQL.");

            if (shortTimeout)
                settings = new NpgsqlConnectionStringBuilder(settings) { CommandTimeout = 1 }.ToString();
            var connection = new NpgsqlConnection(settings);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public DbTransaction BeginSnapshot(DbConnection connection) => connection.BeginTransaction(IsolationLevel.RepeatableRead);

        public DbTransaction BeginWrite(DbConnection connection, string scope)
        {
            var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
            try
            {
                // Matchmaking and reservations also lock the absence of a row. Use a
                // transaction-scoped lock before the first read, shared across service processes.
                if (scope != null)
                {
                    using var command = connection.CreateCommand();
                    command.Transaction = transaction;
                    command.CommandText = "SELECT pg_advisory_xact_lock(hashtextextended(current_schema() || ':' || @scope, 0))";
                    command.Bind("@scope", scope);
                    command.ExecuteNonQuery();
                }
                return transaction;
            }
            catch
            {
                transaction.Dispose();
                throw;
            }
        }

        public string Integer => "BIGINT";
        public string Blob => "BYTEA";
        public string Identity => "BIGSERIAL PRIMARY KEY";
        public string Now => "floor(extract(epoch FROM clock_timestamp()))::bigint";
        public string ForUpdate => " FOR UPDATE";
        public string ValidDocument => "magic_valid_json(json)";
        public string NoticeIndex => $@"
            CREATE OR REPLACE FUNCTION magic_valid_json(payload text) RETURNS boolean
            LANGUAGE plpgsql IMMUTABLE STRICT AS $$
            BEGIN
                PERFORM payload::jsonb;
                RETURN TRUE;
            EXCEPTION WHEN data_exception THEN
                RETURN FALSE;
            END $$;
            CREATE INDEX IF NOT EXISTS alliance_notices_by_expiry
                ON documents(({JsonNumber("notice.expires")}) DESC) WHERE bucket='magic-alliances' AND {ValidDocument};";

        public string After(string name, string operation, string statement, string condition = null)
        {
            if (condition != null)
                statement = $"IF {condition} THEN {statement}; END IF";
            return $@"CREATE OR REPLACE FUNCTION {name}() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN {statement}; RETURN NULL; END $$;
                CREATE OR REPLACE TRIGGER {name} AFTER {operation} FOR EACH ROW EXECUTE FUNCTION {name}();";
        }

        public string JsonText(string path, string column = "json") => $"({column}::jsonb #>> '{{{path.Replace('.', ',')}}}')";
        public string JsonNumber(string path, string column = "json") => JsonText(path, column) + "::bigint";
        public string JsonBoolean(string path, string column = "json") => JsonText(path, column) + "::boolean";
        public string JsonArray(string column, string path = null)
        {
            string value = path == null ? $"{column}::jsonb" : $"{column}::jsonb #> '{{{path.Replace('.', ',')}}}'";
            return $"jsonb_array_elements_text(NULLIF({value}, 'null'::jsonb))";
        }

        public string JsonSet(string column, string key, string parameter) =>
            $"(jsonb_set({column}::jsonb, '{{{key}}}', to_jsonb({parameter})))::text";
        public string ContainsName(string expression) => $"strpos(lower({expression}), lower(@query)) > 0";
        public string JsonField(string column, string parameter) => $"({column}::jsonb ->> {parameter})";
    }
}
