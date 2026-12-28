namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;

    /// <summary>The clan looks for members with a notice, which costs gold.</summary>
    public sealed class LogicPublishAllianceNoticeCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PUBLISH_ALLIANCE_NOTICE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicPublishAllianceNoticeCommand::execute (0x1008A3E78)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -1;
            }

            if (!playerAvatar.IsInAlliance())
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -2;
            }

            LogicAvatarAllianceRole allianceRole = playerAvatar.GetAllianceRole();

            if (allianceRole != LogicAvatarAllianceRole.LEADER && allianceRole != LogicAvatarAllianceRole.CO_LEADER)
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -3;
            }

            if (level.GetGameMode() == null)
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -4;
            }

            if (playerAvatar.IsAllianceModificationDisabled())
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -5;
            }

            if (level.GetLiveGlobalManager() == null)
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -6;
            }

            int cost = level.GetLiveGlobalManager().GetAllianceNoticePublishingCostInGold();

            if (!playerAvatar.HasEnoughResources(LogicDataTables.GetGoldData(), cost, true, this, false))
            {
                level.GetGameListener().PublishAllianceNoticeFailed();
                return -7;
            }

            playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetGoldData(), -cost);
            level.GetGameListener().PublishAllianceNotice(cost);
            return 0;
        }
    }
}
