namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;

    public sealed class LogicAddClanProgressEventContributionCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ADD_CLAN_PROGRESS_EVENT_CONTRIBUTION;
        }

        public override int Execute(LogicLevel level)
        {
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
            level.GetHomeOwnerAvatarChangeListener().ClanProgressEventContributionAdded(calendarEvent.GetId(), count);
            return 0;
        }
    }
}
