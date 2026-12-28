namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    /// <summary>The player looked at the offers of the trader.</summary>
    public sealed class LogicSetSeenTraderOfferCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_SEEN_TRADER_OFFER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetSeenTraderOfferCommand::execute (0x1009020A0)
            if (level.GetState() != 1)
            {
                return -1;
            }

            LogicTraderManager traderManager = level.GetTraderManager();

            if (!traderManager.IsTraderAvailable())
            {
                return -2;
            }

            if (traderManager.HasSeenCurrentCycle())
            {
                return -3;
            }

            traderManager.SetSeenCurrentCycle();
            level.GetGameListener().Slot1288(traderManager.GetCurrentCycle());
            return 0;
        }
    }
}
