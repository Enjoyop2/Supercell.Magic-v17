namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicGameObjectDiscountConf: what an event takes off the upgrades of one object.</summary>
    public class LogicGameObjectDiscountConf : LogicDiscountConf
    {
        private LogicData m_data;
        private int m_minUpgradeLevel;
        private int m_maxUpgradeLevel;
        private int m_discountPercentageTime;
        private int m_discountPercentageCost;

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_minUpgradeLevel = LogicJSONHelper.GetInt(jsonObject, "minUpgradeLevel", 0);
            this.m_maxUpgradeLevel = LogicJSONHelper.GetInt(jsonObject, "maxUpgradeLevel", 0);
            this.m_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
            this.m_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
            this.m_data = LogicJSONHelper.GetLogicData(jsonObject, "type");
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("minUpgradeLevel", new LogicJSONNumber(this.m_minUpgradeLevel));
            jsonObject.Put("maxUpgradeLevel", new LogicJSONNumber(this.m_maxUpgradeLevel));
            jsonObject.Put("discountPercentageTime", new LogicJSONNumber(this.m_discountPercentageTime));
            jsonObject.Put("discountPercentageCost", new LogicJSONNumber(this.m_discountPercentageCost));
            LogicJSONHelper.SetLogicData(jsonObject, "type", this.m_data);

            return jsonObject;
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public int GetMinUpgradeLevel()
        {
            return this.m_minUpgradeLevel;
        }

        public int GetMaxUpgradeLevel()
        {
            return this.m_maxUpgradeLevel;
        }

        public override int GetDiscountPercentageTime()
        {
            return this.m_discountPercentageTime;
        }

        public override int GetDiscountPercentageCost()
        {
            return this.m_discountPercentageCost;
        }
    }
}
