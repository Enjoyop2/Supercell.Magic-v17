namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;

    public class LogicGameObjectSign
    {
        private readonly LogicGameObjectData m_data;
        private readonly LogicCalendarEvent m_calendarEvent;

        public LogicGameObjectSign(LogicGameObjectData data, LogicCalendarEvent calendarEvent)
        {
            this.m_data = data;
            this.m_calendarEvent = calendarEvent;
        }

        public LogicGameObjectData GetData() => this.m_data;
        public LogicCalendarEvent GetCalendarEvent() => this.m_calendarEvent;
    }
}
