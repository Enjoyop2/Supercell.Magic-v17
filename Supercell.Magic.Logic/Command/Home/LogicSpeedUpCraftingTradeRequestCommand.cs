namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    public sealed class LogicSpeedUpCraftingTradeRequestCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            var player = level.GetPlayerAvatar();
            if (player == null)
                return -1;
            var manager = level?.GetPlayerAvatar() != null ? level.GetCraftingEventManager() : null;
            if (manager == null)
                return -2;
            int remaining = manager.GetTradeCooldown();
            if (remaining < 1)
                return -3;
            int cost = LogicGamePlayUtil.GetSpeedUpCost(remaining, 0, 0);
            if (!player.HasEnoughDiamonds(cost, true, level))
                return -4;

            player.UseDiamonds(cost);
            manager.ClearTradeCooldown();
            player.GetChangeListener().DiamondPurchaseMade(41, 0, 0, cost, level.GetVillageType());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SPEED_UP_CRAFTING_TRADE_REQUEST;
        }
    }
}
