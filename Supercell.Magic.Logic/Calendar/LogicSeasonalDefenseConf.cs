namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicSeasonalDefenseConf: the season that an event brings, and who gets it.</summary>
    public class LogicSeasonalDefenseConf
    {
        private string m_seasonName;
        private int m_minTH;

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("seasonName", new LogicJSONString(this.m_seasonName));
            jsonObject.Put("minTH", new LogicJSONNumber(this.m_minTH));

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_seasonName = jsonObject.GetJSONString("seasonName")?.GetStringValue() ?? string.Empty;
            this.m_minTH = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
        }

        /// <summary>The name of a row of seasonal_defense.csv.</summary>
        public string GetSeasonName()
        {
            return this.m_seasonName;
        }

        /// <summary>The first town hall level that has the season, counted from 0.</summary>
        public int GetMinTH()
        {
            return this.m_minTH;
        }
    }
}
