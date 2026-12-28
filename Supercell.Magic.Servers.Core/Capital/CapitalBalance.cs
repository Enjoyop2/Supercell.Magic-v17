namespace Supercell.Magic.Servers.Core.Capital
{
    using System.Data.Common;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;

    // Capital commits cumulative payments with the map. Game saves the applied
    // totals with the avatar, so a crash on either side of that save is retryable.
    public static class CapitalBalance
    {
        public static void Record(DbCommand command, long player, int gold, int medals, int earned = 0)
        {
            command.Parameters.Clear();
            command.CommandText = @"INSERT INTO capital_balances(player,spent,medals,earned) VALUES(@player,@gold,@medals,@earned)
                ON CONFLICT(player) DO UPDATE SET spent=capital_balances.spent+excluded.spent, medals=capital_balances.medals+excluded.medals, earned=capital_balances.earned+excluded.earned";
            command.Bind("@player", player);
            command.Bind("@gold", gold);
            command.Bind("@medals", medals);
            command.Bind("@earned", earned);
            command.ExecuteNonQuery();
        }

        public static void Refresh(GameDocument document)
        {
            using var db = DatabaseStorage.OpenConnection();
            using var command = db.CreateCommand();
            Apply(command, document);
        }

        public static void Apply(DbCommand command, GameDocument document)
        {
            command.Parameters.Clear();
            command.CommandText = "SELECT spent, medals, earned FROM capital_balances WHERE player=@player";
            command.Bind("@player", (long)document.Id);
            using var row = command.ExecuteReader();
            if (!row.Read()) return;
            var avatar = document.LogicClientAvatar;
            int cost = checked((int)(row.GetInt64(0) - document.CapitalSpent));
            int reward = checked((int)(row.GetInt64(1) - document.CapitalMedals));
            int loot = checked((int)(row.GetInt64(2) - document.CapitalEarned));
            if (loot > 0)
            {
                avatar.AddCapitalResource(loot);
                document.CapitalEarned += loot;
            }
            if (cost > 0)
            {
                avatar.UseCapitalResource(cost);
                avatar.AddCapitalReputation(cost);
                document.CapitalSpent += cost;
            }
            if (reward > 0)
            {
                avatar.CommodityCountChangeHelper(0, LogicDataTables.GetCapitalRewardData(), reward);
                avatar.SetShowLastRaidSeasonResultsScreen(true);
                document.CapitalMedals += reward;
            }
        }
    }
}
