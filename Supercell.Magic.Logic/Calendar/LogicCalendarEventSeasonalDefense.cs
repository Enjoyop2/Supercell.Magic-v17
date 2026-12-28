namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicCalendarEventSeasonalDefense: the time of one season of the seasonal defense platform.</summary>
    public class LogicCalendarEventSeasonalDefense : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 49;

        private LogicSeasonalDefenseConf m_config;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicJSONObject configObject = jsonObject.GetJSONObject("config");

            this.m_config = null;

            if (configObject != null)
            {
                this.m_config = new LogicSeasonalDefenseConf();
                this.m_config.Load(configObject);
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_config != null)
            {
                jsonObject.Put("config", this.m_config.Save());
            }

            return jsonObject;
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventSeasonalDefense.EVENT_TYPE;
        }

        public LogicSeasonalDefenseConf GetConfig()
        {
            return this.m_config;
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            // v17.360.13 LogicCalendarEventSeasonalDefense::isActiveForPlayer (0x1007D3924)
            return this.m_config != null && this.m_config.GetMinTH() <= townHallLevel && this.GetStartTime() <= timestamp && this.GetEndTime() >= timestamp;
        }
    }
}
