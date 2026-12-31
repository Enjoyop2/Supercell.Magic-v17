namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Common;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Titan.Util;

    public static class ClanEventStore
    {
        private static void EnsureSchema(DbConnection db)
        {
            DatabaseStorage.EnsureSchema(db, nameof(ClanEventStore), d => $@"
                CREATE TABLE IF NOT EXISTS clan_event_receipts (
                    player {d.Integer} NOT NULL, receipt {d.Integer} NOT NULL, clan {d.Integer} NOT NULL,
                    event_id {d.Integer} NOT NULL, amount {d.Integer} NOT NULL, name TEXT NOT NULL,
                    PRIMARY KEY(player, receipt));
                CREATE INDEX IF NOT EXISTS clan_event_totals ON clan_event_receipts(clan, event_id, player);");
        }

        public static void Save(GameDocument player, LogicArrayList<AvatarChange> changes)
        {
            using var db = DatabaseStorage.OpenConnection();
            EnsureSchema(db);
            using var transaction = db.BeginWrite();
            using var command = db.CreateCommand();
            command.Transaction = transaction;
            var avatar = player.LogicClientAvatar;
            for (int i = 0; i < changes.Size(); i++)
            {
                if (changes[i] is not ClanEventContributionChange contribution || contribution.Count <= 0)
                    continue;
                command.Parameters.Clear();
                command.CommandText = @"INSERT INTO clan_event_receipts(player,receipt,clan,event_id,amount,name)
                    VALUES(@player,@receipt,@clan,@event,@count,@name) ON CONFLICT(player,receipt) DO NOTHING";
                command.Bind("@player", (long)player.Id);
                command.Bind("@receipt", contribution.Receipt);
                command.Bind("@clan", contribution.ClanId);
                command.Bind("@event", contribution.EventId);
                command.Bind("@count", contribution.Count);
                command.Bind("@name", avatar.GetName() ?? string.Empty);
                command.ExecuteNonQuery();
            }
            command.Parameters.Clear();
            command.CommandText = @"UPDATE documents SET json=@json,cas=cas+1
                WHERE bucket='magic-players' AND doc_key=@key";
            command.Bind("@key", "game-" + (long)player.Id);
            command.Bind("@json", ServerDocument.Save(player));
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Missing clan contributor " + player.Id);
            transaction.Commit();
        }

        internal static IEnumerable<(int Event, long Player, string Name, long Count)> Totals(long clan)
        {
            using var db = DatabaseStorage.OpenConnection();
            EnsureSchema(db);
            using var query = db.CreateCommand();
            query.CommandText = @"SELECT event_id,player,MAX(name),SUM(amount)
                FROM clan_event_receipts WHERE clan=@clan GROUP BY event_id,player";
            query.Bind("@clan", clan);
            using var reader = query.ExecuteReader();
            while (reader.Read())
                yield return (reader.GetInt32(0), reader.GetInt64(1), reader.GetString(2), Convert.ToInt64(reader.GetValue(3)));
        }
    }
}
