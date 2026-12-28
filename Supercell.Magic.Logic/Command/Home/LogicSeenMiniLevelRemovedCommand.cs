namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;

    /// <summary>The player has seen which mini levels went away and gets the price of their running upgrades back.</summary>
    public sealed class LogicSeenMiniLevelRemovedCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_MINI_LEVEL_REMOVED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSeenMiniLevelRemovedCommand::execute (0x1008C915C)
            LogicMiniLevelManager miniLevelManager = level.GetMiniLevelManager();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (miniLevelManager.GetRemovedBuildingCount() <= 0)
            {
                return -2;
            }

            if (homeOwnerAvatar == null)
            {
                return -3;
            }

            for (int i = 0; i < miniLevelManager.GetRefundAmount().Size(); i++)
            {
                homeOwnerAvatar.CommodityCountChangeHelper(0, miniLevelManager.GetRefundResourceData()[i], miniLevelManager.GetRefundAmount()[i], true);
            }

            miniLevelManager.RemovedLevelsAcknowledged();
            return 0;
        }
    }
}
