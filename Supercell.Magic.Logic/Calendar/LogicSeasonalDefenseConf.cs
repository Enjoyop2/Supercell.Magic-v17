namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicSeasonalDefenseConf
    {
        private string m_seasonName;
        private int m_minTH;
        private int m_minimumTownHall = -1;

        private LogicSeasonalDefenseData m_season;

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("seasonName", new LogicJSONString(this.m_seasonName));
            jsonObject.Put("minTH", new LogicJSONNumber(this.m_minTH));
            LogicJSONHelper.SetLogicData(jsonObject, "season", this.m_season);

            if (this.m_minimumTownHall >= 0)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "minimumTownHall", LogicDataTables.GetTownHallLevel(this.m_minimumTownHall));
            }

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_seasonName = jsonObject.GetJSONString("seasonName")?.GetStringValue() ?? string.Empty;
            this.m_minTH = jsonObject.GetJSONNumber("minTH")?.GetIntValue() ?? 0;

            if (LogicJSONHelper.GetString(jsonObject, "season", string.Empty, false).Length != 0)
            {
                this.m_season = LogicJSONHelper.GetLogicData(jsonObject, "season", null) as LogicSeasonalDefenseData;
            }

            if (LogicJSONHelper.GetString(jsonObject, "minimumTownHall", string.Empty, false).Length != 0)
            {
                this.m_minimumTownHall = (LogicJSONHelper.GetLogicData(jsonObject, "minimumTownHall", null) as LogicTownhallLevelData)?.GetInstanceID() ?? -1;
            }
        }

        public string GetSeasonName()
        {
            return this.m_seasonName;
        }

        public LogicSeasonalDefenseData GetSeason()
        {
            return this.m_season;
        }

        public int GetMinTH()
        {
            return this.m_minimumTownHall >= 0 ? this.m_minimumTownHall : this.m_minTH;
        }
    }
}
