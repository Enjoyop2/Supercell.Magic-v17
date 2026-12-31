namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicCalendarEventGameEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 59;
        private string m_gameEvent;

        public override int GetCalendarEventType() => EVENT_TYPE;
        internal override string GetGameEvent() => this.m_gameEvent;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_gameEvent = LogicJSONHelper.GetString(jsonObject, "gameEvent", "", false);
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            json.Put("gameEvent", new LogicJSONString(this.m_gameEvent));
            return json;
        }
    }
}
