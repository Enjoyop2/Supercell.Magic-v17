namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicForgeDiscountConf: what an event takes off the time and the cost of the forge.</summary>
    public class LogicForgeDiscountConf : LogicDiscountConf
    {
        private int m_minForgeTier;
        private int m_maxForgeTier;
        private int m_discountPercentageTime;
        private int m_discountPercentageCost;

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_minForgeTier = LogicJSONHelper.GetInt(jsonObject, "minForgeTier", 0);
            this.m_maxForgeTier = LogicJSONHelper.GetInt(jsonObject, "maxForgeTier", 0);
            this.m_discountPercentageTime = LogicJSONHelper.GetInt(jsonObject, "discountPercentageTime", 0);
            this.m_discountPercentageCost = LogicJSONHelper.GetInt(jsonObject, "discountPercentageCost", 0);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("minForgeTier", new LogicJSONNumber(this.m_minForgeTier));
            jsonObject.Put("maxForgeTier", new LogicJSONNumber(this.m_maxForgeTier));
            jsonObject.Put("discountPercentageTime", new LogicJSONNumber(this.m_discountPercentageTime));
            jsonObject.Put("discountPercentageCost", new LogicJSONNumber(this.m_discountPercentageCost));

            return jsonObject;
        }

        public int GetMinForgeTier()
        {
            return this.m_minForgeTier;
        }

        public int GetMaxForgeTier()
        {
            return this.m_maxForgeTier;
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
