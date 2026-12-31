namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicCalendarEventSeasonPassCatchUp : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 63;
        private int m_multiplier;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public int GetMultiplier() => this.m_multiplier;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_multiplier = jsonObject.GetJSONNumber("multiplier")?.GetIntValue() ?? 200;
        }
    }
}
