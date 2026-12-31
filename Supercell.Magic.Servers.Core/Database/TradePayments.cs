namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Titan.DataStream;

    // Only a saved command queue retires the notification.
    public static class TradePayments
    {
        public static void Record(AllianceDocument clan, long? offer, params GameAllowServerCommandMessage[] payments)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var tx = db.BeginWrite();
            using var cmd = db.CreateCommand();
            cmd.Transaction = tx;
            if (offer is long id)
            {
                cmd.CommandText = "DELETE FROM documents WHERE bucket='magic-streams' AND doc_key=@offer";
                cmd.Bind("@offer", "stream-" + id);
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Missing saved trade " + id);

                var list = clan.StreamEntryList;
                int index = list.IndexOf(id);
                if (index >= 0)
                {
                    list.Remove(index);
                    try
                    {
                        cmd.CommandText = "UPDATE documents SET json=@clan,cas=cas+1 WHERE bucket='magic-alliances' AND doc_key=@key";
                        cmd.Bind("@clan", ServerDocument.Save(clan));
                        cmd.Bind("@key", "data-" + (long)clan.Id);
                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("Missing trade clan " + clan.Id);
                    }
                    finally
                    {
                        list.Add(index, id);
                    }
                }
            }
            foreach (var payment in payments)
            {
                var buffer = new ByteStream(128);
                buffer.WriteLong(payment.AccountId);
                payment.Encode(buffer);
                cmd.Parameters.Clear();
                cmd.CommandText = "INSERT INTO kv_store(db_name,kv_key,value) VALUES('trade-payment',@receipt,@payment)";
                cmd.Bind("@receipt", Guid.NewGuid().ToString("N"));
                cmd.Bind("@payment", Convert.ToBase64String(buffer.GetByteArray(), 0, buffer.GetOffset()));
                cmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        public static List<(string Receipt, GameAllowServerCommandMessage Payment)> Pending()
        {
            using var db = DatabaseStorage.OpenConnection();
            using var cmd = db.CreateCommand();
            cmd.CommandText = "SELECT kv_key,value FROM kv_store WHERE db_name='trade-payment'";
            using var rows = cmd.ExecuteReader();
            var results = new List<(string, GameAllowServerCommandMessage)>();
            while (rows.Read())
            {
                var bytes = Convert.FromBase64String(rows.GetString(1));
                var buffer = new ByteStream(bytes, bytes.Length);
                var payment = new GameAllowServerCommandMessage { AccountId = buffer.ReadLong() };
                payment.Decode(buffer);
                results.Add((rows.GetString(0), payment));
            }
            return results;
        }

        public static bool Commit(string receipt, GameDocument player)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var tx = db.BeginWrite();
            using var cmd = db.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM kv_store WHERE db_name='trade-payment' AND kv_key=@receipt";
            cmd.Bind("@receipt", receipt);
            if (cmd.ExecuteNonQuery() != 1)
                return false;
            cmd.CommandText = "UPDATE documents SET json=@player,cas=cas+1 WHERE bucket='magic-players' AND doc_key=@key";
            cmd.Bind("@player", ServerDocument.Save(player));
            cmd.Bind("@key", "game-" + (long)player.Id);
            if (cmd.ExecuteNonQuery() != 1)
                return false;
            tx.Commit();
            return true;
        }
    }
}
