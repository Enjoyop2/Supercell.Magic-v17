namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;

    public static class LogicResourceFestEventUtil
    {
        public static int ApplyResourceFestBonus(LogicBuilding building, int value)
        {
            LogicLevel level = building.GetLevel();
            LogicCalendarEventResourceFest calendarEvent =
                (LogicCalendarEventResourceFest) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventResourceFest.EVENT_TYPE);

            if (calendarEvent == null || !calendarEvent.IsActiveForPlayer(level.GetGameMode().GetCurrentTime(), level.GetTownHallLevel(0)))
            {
                return value;
            }

            long valueWithBonus = (long) calendarEvent.GetBonusModifierForBuilding(building.GetBuildingData()) * value / 100 + value;
            return valueWithBonus >= int.MaxValue ? int.MaxValue : (int) valueWithBonus;
        }
    }
}
