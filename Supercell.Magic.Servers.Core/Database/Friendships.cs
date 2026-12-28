namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Text.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    // One row per unordered pair. The requester is cleared only by the recipient's acceptance.
    public static class Friendships
    {
        public const int NONE = 1, SENT = 2, RECEIVED = 3, FRIEND = 4;

        public static bool Request(long from, long to) => Change(from, to,
            "INSERT INTO friendships (first, second, requester) VALUES (@a,@b,@from) ON CONFLICT DO NOTHING");

        public static bool Accept(long from, long to) => Change(from, to,
            "UPDATE friendships SET requester=NULL WHERE first=@a AND second=@b AND requester=@to");

        public static bool Remove(long from, long to) => Change(from, to,
            "DELETE FROM friendships WHERE first=@a AND second=@b");

        private static bool Change(long from, long to, string sql)
        {
            if (from == to)
                return false;
            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            command.CommandText = sql;
            command.Bind("@a", Math.Min(from, to));
            command.Bind("@b", Math.Max(from, to));
            command.Bind("@from", from);
            command.Bind("@to", to);
            return command.ExecuteNonQuery() == 1;
        }

        public static Dictionary<long, int> List(long player)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            command.CommandText = @"SELECT first, second, requester FROM friendships
                                    WHERE first=@id OR second=@id ORDER BY first,second";
            command.Bind("@id", player);
            using var rows = command.ExecuteReader();
            var players = new Dictionary<long, int>();
            while (rows.Read())
            {
                long other = rows.GetInt64(0) == player ? rows.GetInt64(1) : rows.GetInt64(0);
                players.Add(other, rows.IsDBNull(2) ? FRIEND : rows.GetInt64(2) == player ? SENT : RECEIVED);
            }
            return players;
        }

        public static bool AreFriends(long player, long other)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            command.CommandText = "SELECT 1 FROM friendships WHERE first=@a AND second=@b AND requester IS NULL";
            command.Bind("@a", Math.Min(player, other));
            command.Bind("@b", Math.Max(player, other));
            return command.ExecuteScalar() != null;
        }

        // Match only identifiers already linked to local accounts. A supplied ID never creates a friendship.
        public static Dictionary<long, string> Playing(long player, string field, LogicArrayList<string> ids)
        {
            var matches = new Dictionary<long, string>();
            if (ids == null || ids.Size() == 0)
                return matches;
            var requested = new HashSet<string>();
            for (int i = 0; i < ids.Size(); i++)
                if (!string.IsNullOrWhiteSpace(ids[i]))
                    requested.Add(ids[i]);

            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            var dialect = DatabaseStorage.Dialect;
            string identifier = dialect.JsonField("json", "@field");
            command.CommandText = $@"SELECT id_hi,id_lo,{identifier} FROM documents
                WHERE bucket='magic-players' AND doc_key LIKE 'account-%'
                  AND {identifier} IN (SELECT value FROM {dialect.JsonArray("@ids")})";
            command.Bind("@field", field);
            command.Bind("@ids", JsonSerializer.Serialize(requested));
            using var rows = command.ExecuteReader();
            while (rows.Read())
            {
                long id = LogicLong.ToLong(rows.GetInt32(0), rows.GetInt32(1));
                if (id != player)
                    matches[id] = rows.GetString(2);
            }
            return matches;
        }
    }
}
