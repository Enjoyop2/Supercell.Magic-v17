namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventCapitalRaid : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 28;

        private const int MAX_ATTACK_COUNT = 128;

        private int m_attackCount;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_attackCount = LogicJSONHelper.GetInt(jsonObject, "attackCount");

            this.DoFieldAssert(this.GetVisibleTime() != 0, "visibleTime", "Visible time must be set to get the raid countdown");
            this.DoFieldAssert(this.m_attackCount > 0, "attackCount", "Attack count must be more than zero");
            this.DoFieldAssert(this.m_attackCount < LogicCalendarEventCapitalRaid.MAX_ATTACK_COUNT, "attackCount",
                               string.Format("Attack count must be less than {0}", LogicCalendarEventCapitalRaid.MAX_ATTACK_COUNT));
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("attackCount", new LogicJSONNumber(this.m_attackCount));
            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventCapitalRaid.EVENT_TYPE;
        }

        public override bool HasEventEntry()
        {
            return this.GetSCFile() != null;
        }
    }
}
