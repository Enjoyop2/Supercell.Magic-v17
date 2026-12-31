namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicHiddenTreasureEventUtil
    {
        private const int REAL_TREASURE = 1;
        private const int FAKE_TREASURE = 2;

        public static void InitHiddenTreasureForAttack(LogicLevel level, int timestamp)
        {
            LogicCalendarEventHiddenTreasure calendarEvent =
                LogicProgressTrackEventUtil.IsEventLootAttack(level) ? LogicHiddenTreasureEventUtil.GetPlayerActiveHiddenTreasureEvent(level, timestamp) : null;

            if (calendarEvent == null)
            {
                return;
            }

            int availableCount = LogicHiddenTreasureEventUtil.GetTreasureAvailable(calendarEvent, timestamp, level.GetPlayerAvatar());

            if (availableCount < 1)
            {
                return;
            }

            LogicArrayList<LogicGameObject> gameObjects = level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicBuilding> buildings = new LogicArrayList<LogicBuilding>();

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];
                LogicBuildingData data = building.GetBuildingData();

                if (LogicSelectionManager.CanBeSelected(building) &&
                    (calendarEvent.GetLootableBuildingTypes().IndexOf(data) != -1 ||
                     !data.IsHidden() && calendarEvent.GetLootableBuildingClasses().IndexOf(data.GetBuildingClass()) != -1))
                {
                    buildings.Add(building);
                }
            }

            LogicSelectionManager.Shuffle(buildings, LogicSelectionManager.CreateRandom(level, timestamp));

            int realCount = LogicMath.Min(availableCount, calendarEvent.GetRealTreasurePerAttack());
            int totalCount = LogicMath.Min(calendarEvent.GetRealTreasurePerAttack() + calendarEvent.GetFakeTreasurePerAttack(), buildings.Size());

            for (int i = 0; i < totalCount; i++)
            {
                buildings[i].SetHiddenTreasureType(i < realCount ? LogicHiddenTreasureEventUtil.REAL_TREASURE : LogicHiddenTreasureEventUtil.FAKE_TREASURE);
            }
        }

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

            return calendarEvent.GetTreasurePerRefresh() + calendarEvent.GetTreasurePerRefresh() * refreshCount + calendarEvent.GetInitialTreasureCount();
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
