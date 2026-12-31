namespace Supercell.Magic.Servers.Core.Capital
{
    using System;
    using System.Data.Common;
    using System.Text.Json;
    using Supercell.Magic.Servers.Core.Database;

    // Commit district changes and payments together.
    public static class CapitalStore
    {
        public static T Write<T>(long clan, Func<CapitalClan, DbCommand, T> change)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var transaction = db.BeginWrite("capital");
            using var command = db.CreateCommand();
            command.Transaction = transaction;
            var state = Load(command, clan);
            bool hadRaid = state.Raid != null;
            T result = change(state, command);
            Save(command, state);
            transaction.Commit();
            if (hadRaid && state.Raid == null) CapitalRouting.Notify(clan);
            return result;
        }

        public static CapitalClan Read(long clan)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            return Load(command, clan);
        }

        public static CapitalClan Load(DbCommand command, long clan)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT body FROM capitals WHERE clan=@id";
            command.Bind("@id", clan);
            return command.ExecuteScalar() is string json ? JsonSerializer.Deserialize<CapitalClan>(json) : new CapitalClan { Id = clan };
        }

        public static void Save(DbCommand command, CapitalClan clan)
        {
            command.Parameters.Clear();
            command.CommandText = "INSERT INTO capitals(clan,body) VALUES(@id,@body) ON CONFLICT(clan) DO UPDATE SET body=excluded.body";
            command.Bind("@id", clan.Id);
            command.Bind("@body", JsonSerializer.Serialize(clan));
            command.ExecuteNonQuery();
        }
    }
}
