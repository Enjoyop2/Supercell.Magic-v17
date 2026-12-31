namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Json;

    internal sealed class LogicSceneryEvent
    {
        private readonly LogicSceneryClickableData m_data;
        private readonly LogicJSONObject m_override;

        internal LogicSceneryEvent(LogicSceneryClickableData data, LogicJSONObject config)
        {
            this.m_data = data;
            this.m_override = config;
        }

        public bool IsActive() => !this.m_data.GetEnabledByCalendar() || this.m_override != null;
        public int GetStepCount() => this.m_override != null ? this.m_override.GetJSONArray("animationMarkers")?.Size() ?? 0 : this.m_data.GetArraySize("TapAnimStart");
        public bool IsInteractionRecorded() => this.m_override != null ? this.m_override.GetJSONBoolean("isCountingClicks")?.IsTrue() == true : this.m_data.GetIsCountingClicks();

        public bool HasItem(int itemId)
        {
            if (this.m_override != null)
            {
                var locations = this.m_override.GetJSONArray("clickable_locations");
                for (int i = 0; i < (locations?.Size() ?? 0); i++)
                {
                    if (locations.Get(i) is LogicJSONObject location && location.GetJSONNumber("sceneryClickableLocation")?.GetIntValue() == itemId)
                        return true;
                }
                return false;
            }

            if (LogicDataTables.GetDataById(itemId) is not LogicSceneryClickableLocationData data || data.GetEnabledByCalendar())
                return false;
            for (int i = 0; i < this.m_data.GetArraySize("ClickableLocations"); i++)
                if (this.m_data.GetValue("ClickableLocations", i) == data.GetName())
                    return true;
            return false;
        }
    }
}
