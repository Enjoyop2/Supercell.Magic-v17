namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicClanProgressEventUtil: what a player does in the event of the clan.</summary>
    public static class LogicClanProgressEventUtil
    {
        /// <summary>v17.360.13 LogicClanProgressEventUtil::getPlayerActiveContributionEvent (0x100AD1C24)</summary>
        public static LogicCalendarEventClanProgress GetPlayerActiveContributionEvent(LogicLevel level, LogicClientAvatar avatar, int timestamp)
        {
            if (level == null || avatar == null)
            {
                return null;
            }

            LogicCalendarEventClanProgress calendarEvent =
                (LogicCalendarEventClanProgress) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventClanProgress.EVENT_TYPE);

            return calendarEvent != null && calendarEvent.IsActiveForPlayer(timestamp, avatar.GetTownHallLevel()) &&
                   calendarEvent.GetContributionStartTime() <= timestamp && calendarEvent.GetContributionEndTime() > timestamp
                ? calendarEvent
                : null;
        }

        /// <summary>v17.360.13 LogicClanProgressEventUtil::claimRewardSuccess (0x100AD1D9C)</summary>
        public static void ClaimRewardSuccess(LogicLevel level, int eventId, LogicDataSlot reward, int tierIndex)
        {
            if (level.GetState() != 1 || level.GetValue1296() != null || level.GetPlayerAvatar()?.GetAllianceId() == null || reward == null)
            {
                return;
            }

            LogicClientAvatar avatar = level.GetPlayerAvatar();

            avatar.GetChangeListener()?.Slot720(avatar.GetAllianceId(), eventId, tierIndex, reward, reward.GetCount());
            level.GetGameListener()?.ClanProgressEventRewardReceived(tierIndex, reward.GetData(), reward.GetCount(), 0);
        }

        /// <summary>v17.360.13 LogicClanProgressEventUtil::claimRewardFailed (0x100AD1E84)</summary>
        public static void ClaimRewardFailed(LogicLevel level, int eventId, int tierIndex)
        {
            level.GetGameListener()?.ClanProgressEventRewardClaimFailed(tierIndex);
        }

        /// <summary>v17.360.13 LogicClanProgressEventUtil::getPlayerActiveEvent (0x100AD1BC8)</summary>
        public static LogicCalendarEventClanProgress GetPlayerActiveEvent(LogicLevel level, LogicClientAvatar avatar, int timestamp)
        {
            if (level == null || avatar == null)
            {
                return null;
            }

            LogicCalendarEventClanProgress calendarEvent =
                (LogicCalendarEventClanProgress) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventClanProgress.EVENT_TYPE);

            return calendarEvent != null && calendarEvent.IsActiveForPlayer(timestamp, avatar.GetTownHallLevel()) ? calendarEvent : null;
        }

        /// <summary>v17.360.13 LogicClanProgressEventUtil::canContributeToEvent (0x100AD1CA4): some events keep the player in the first clan.</summary>
        public static bool CanContributeToEvent(LogicClientAvatar avatar, LogicCalendarEventClanProgress calendarEvent)
        {
            if (avatar == null || !avatar.IsInAlliance())
            {
                return false;
            }

            return avatar.GetLockedEventId() != calendarEvent.GetId() || !calendarEvent.HasClanLocking() || avatar.GetLockedAllianceId() == null ||
                   LogicLong.Equals(avatar.GetLockedAllianceId(), avatar.GetAllianceId());
        }

        /// <param name="sourceType">2 and 3 are battles. The boost then depends on the time at which the battle started.</param>
        public static void ResourcesCollected(LogicLevel level, LogicClientAvatar avatar, LogicResourceData data, int count, int sourceType, LogicGameObject gameObject)
        {
            bool battle = sourceType == 2 || sourceType == 3;

            if (level == null || !battle && level.GetState() != 1 || avatar == null || level.GetMatchType() == 5 || !avatar.IsInAlliance())
            {
                return;
            }

            int timestamp = level.GetGameMode().GetCurrentTime();

            if (level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventClanProgress.EVENT_TYPE) is LogicCalendarEventClanProgress calendarEvent &&
                calendarEvent.IsActiveForPlayer(timestamp, avatar.GetTownHallLevel()) && calendarEvent.GetContributionStartTime() <= timestamp &&
                calendarEvent.GetContributionEndTime() > timestamp && count >= 1 && calendarEvent.GetSourceResource() == data)
            {
                if (battle)
                {
                    timestamp = level.GetGameMode().GetStartTime();
                }

                if (calendarEvent.GetBoostStartTime() <= timestamp && calendarEvent.GetBoostEndTime() >= timestamp)
                {
                    count = (calendarEvent.GetBoostPercentage() + 100) * count / 100;
                }

                avatar.CommodityCountChangeHelper(0, LogicDataTables.GetClanEventResourceData(), count);

                if (gameObject != null)
                {
                    gameObject.GetListener().ResourcesCollected(LogicDataTables.GetClanEventResourceData(), count, false);
                }
            }
        }
    }
}
