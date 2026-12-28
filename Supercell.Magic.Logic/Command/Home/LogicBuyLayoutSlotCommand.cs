namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicBuyLayoutSlotCommand : LogicCommand
    {
        public LogicBuyLayoutSlotCommand()
        {
            // LogicBuyLayoutSlotCommand.
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_LAYOUT_SLOT;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuyLayoutSlotCommand::execute (0x100830958)
            int slot = level.GetUnlockedGemLayoutCount();

            if (slot >= LogicDataTables.GetGlobals().GetLayoutCountWithGemPrice())
            {
                return -11;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int cost = LogicDataTables.GetGlobals().GetLayoutUnlockGemPrice(slot + 8);

            if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
            {
                return -1;
            }

            playerAvatar.UseDiamonds(cost);
            playerAvatar.GetChangeListener().DiamondPurchaseMade(22, 0, slot, cost, level.GetVillageType());
            level.NewLayoutBought();
            return 0;
        }
    }
}
