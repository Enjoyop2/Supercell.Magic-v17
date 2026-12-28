namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;

    /// <summary>The player gives all collected resources to the event of the clan.</summary>
    public sealed class LogicAddClanProgressEventContributionCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ADD_CLAN_PROGRESS_EVENT_CONTRIBUTION;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAddClanProgressEventContributionCommand::execute (0x1008123CC)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            LogicCalendarEventClanProgress calendarEvent = LogicClanProgressEventUtil.GetPlayerActiveContributionEvent(level, playerAvatar, level.GetGameMode().GetCurrentTime());

            if (calendarEvent == null)
            {
                return -3;
            }

            if (!LogicClanProgressEventUtil.CanContributeToEvent(playerAvatar, calendarEvent))
            {
                return -4;
            }

            LogicResourceData clanEventResourceData = LogicDataTables.GetClanEventResourceData();

            if (clanEventResourceData == null)
            {
                return -5;
            }

            int count = playerAvatar.GetResourceCount(clanEventResourceData);

            if (count <= 0)
            {
                return -6;
            }

            playerAvatar.CommodityCountChangeHelper(0, clanEventResourceData, -count);
            level.GetHomeOwnerAvatarChangeListener().Slot704(calendarEvent.GetId(), count);
            return 0;
        }
    }
}
