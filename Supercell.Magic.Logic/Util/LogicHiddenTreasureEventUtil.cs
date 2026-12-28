namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicHiddenTreasureEventUtil: how much treasure the player can still find.</summary>
    public static class LogicHiddenTreasureEventUtil
    {
        /// <returns>Null when no event runs, or when the town hall of the player is too low for it.</returns>
        public static LogicCalendarEventHiddenTreasure GetPlayerActiveHiddenTreasureEvent(LogicLevel level, int timestamp)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (level.IsNpcVillage() || playerAvatar == null)
            {
                return null;
            }

            LogicCalendarEventHiddenTreasure calendarEvent =
                (LogicCalendarEventHiddenTreasure) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventHiddenTreasure.EVENT_TYPE);

            return calendarEvent != null && calendarEvent.IsActiveForPlayer(timestamp, playerAvatar.GetTownHallLevel()) ? calendarEvent : null;
        }

        public static int GetTreasureAvailable(LogicCalendarEventHiddenTreasure calendarEvent, int timestamp, LogicAvatar avatar)
        {
            return calendarEvent != null
                ? LogicHiddenTreasureEventUtil.GetTreasureAccumulated(calendarEvent, timestamp) - LogicHiddenTreasureEventUtil.GetTreasureCollected(avatar)
                : 0;
        }

        public static int GetTreasureCollected(LogicAvatar avatar)
        {
            return avatar != null ? avatar.GetVariableByName("HiddenTreasureRemaining") : 0;
        }

        public static int GetTreasureTotalCount(LogicCalendarEventHiddenTreasure calendarEvent)
        {
            return calendarEvent != null ? LogicHiddenTreasureEventUtil.GetTreasureAccumulated(calendarEvent, calendarEvent.GetEndTime()) : 0;
        }

        public static int GetTreasureAccumulated(LogicCalendarEventHiddenTreasure calendarEvent, int timestamp)
        {
            if (calendarEvent == null)
            {
                return 0;
            }

            int refreshTime = LogicHiddenTreasureEventUtil.GetRefreshTime(calendarEvent);
            int refreshCount = (LogicMath.Min(timestamp, calendarEvent.GetEndTime() - refreshTime) - calendarEvent.GetStartTime()) / refreshTime;

            return calendarEvent.GetTreasurePerRefresh() + calendarEvent.GetTreasurePerRefresh() * refreshCount;
        }

        public static int GetNextHiddenTreasureRefreshDuration(LogicCalendarEventHiddenTreasure calendarEvent, int timestamp)
        {
            if (calendarEvent == null)
            {
                return 0;
            }

            int refreshTime = LogicHiddenTreasureEventUtil.GetRefreshTime(calendarEvent);
            return refreshTime + calendarEvent.GetStartTime() - timestamp + (timestamp - calendarEvent.GetStartTime()) / refreshTime * refreshTime;
        }

        private static int GetRefreshTime(LogicCalendarEventHiddenTreasure calendarEvent)
        {
            return LogicMath.Max(60 * calendarEvent.GetTreasureRefreshTimeMinutes(), 1);
        }
    }
}
