namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Titan.Debug;

    public class LogicCalendarErrorHandler
    {
        public void Error(LogicCalendarEvent calendarEvent, string message)
        {
            Debugger.Warning(string.Format("Error in calendar event {0}: {1}", LogicCalendarErrorHandler.ToString(calendarEvent), message));
        }

        public void ErrorField(LogicCalendarEvent calendarEvent, string field, string message)
        {
            Debugger.Warning(string.Format("Error in calendar event {0}, field {1}: {2}", LogicCalendarErrorHandler.ToString(calendarEvent), field, message));
        }

        public void ErrorFunction(LogicCalendarEvent calendarEvent, LogicCalendarFunction function, string message)
        {
            Debugger.Warning(string.Format("Error in calendar event {0}, function {1}: {2}", LogicCalendarErrorHandler.ToString(calendarEvent), LogicCalendarErrorHandler.ToString(function), message));
        }

        public void ErrorFunction(LogicCalendarEvent calendarEvent, LogicCalendarFunction function, string parameter, string message)
        {
            Debugger.Warning(string.Format("Error in calendar event {0}, function {1}, parameter {2}: {3}", LogicCalendarErrorHandler.ToString(calendarEvent), LogicCalendarErrorHandler.ToString(function), parameter, message));
        }

        public void Warning(LogicCalendarEvent calendarEvent, string message)
        {
            Debugger.Warning(string.Format("Warning in calendar event {0}: {1}", LogicCalendarErrorHandler.ToString(calendarEvent), message));
        }

        public void WarningField(LogicCalendarEvent calendarEvent, string field, string message)
        {
            Debugger.Warning(string.Format("Warning in calendar event {0}, field {1}: {2}", LogicCalendarErrorHandler.ToString(calendarEvent), field, message));
        }

        public void WarningFunction(LogicCalendarEvent calendarEvent, LogicCalendarFunction function, string message)
        {
            Debugger.Warning(string.Format("Warning in calendar event {0}, function {1}: {2}", LogicCalendarErrorHandler.ToString(calendarEvent), LogicCalendarErrorHandler.ToString(function), message));
        }

        public void WarningFunction(LogicCalendarEvent calendarEvent, LogicCalendarFunction function, string parameter, string message)
        {
            Debugger.Warning(string.Format("Warning in calendar event {0}, function {1}, parameter {2}: {3}", LogicCalendarErrorHandler.ToString(calendarEvent), LogicCalendarErrorHandler.ToString(function), parameter, message));
        }

        private static string ToString(LogicCalendarEvent calendarEvent)
        {
            return calendarEvent != null ? calendarEvent.GetId().ToString() : "<null>";
        }

        private static string ToString(LogicCalendarFunction function)
        {
            return function != null ? function.GetName() : "<null>";
        }
    }
}
