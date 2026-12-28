namespace Supercell.Magic.Servers.Core.War
{
    using System.Data.Common;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;

    // War increments the ledger in the same transaction as settlement or distribution.
    // Game persists the applied balance alongside the avatar, including any overflow gems.
    public static class LeagueMedals
    {
        public static void Credit(DbCommand command, long player, int amount)
        {
            command.Parameters.Clear();
            command.CommandText = @"INSERT INTO league_medals VALUES(@player,@amount)
                ON CONFLICT(player) DO UPDATE SET medals=league_medals.medals+excluded.medals";
            command.Bind("@player", player);
            command.Bind("@amount", amount);
            command.ExecuteNonQuery();
        }

        public static int Total(long player, string path = null)
        {
            using var db = DatabaseStorage.OpenConnection(path);
            using var command = db.CreateCommand();
            command.CommandText = "SELECT medals FROM league_medals WHERE player=@player";
            command.Bind("@player", player);
            return System.Convert.ToInt32(command.ExecuteScalar());
        }

        public static void Refresh(GameDocument document, string path = null)
        {
            int total = Total(document.Id, path);
            int reward = checked((int)(total - document.LeagueMedalsReceived));
            if (reward <= 0)
                return;
            document.LogicClientAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetMedalsData(), reward);
            document.LeagueMedalsReceived = total;
        }
    }
}
