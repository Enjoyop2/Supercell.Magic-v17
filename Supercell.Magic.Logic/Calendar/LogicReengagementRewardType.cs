namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicReengagementRewardType: a reward and the first town hall level that gets it.</summary>
    public class LogicReengagementRewardType
    {
        private LogicData m_reward;
        private int m_rewardAmount;
        private int m_minTH;

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_rewardAmount = LogicJSONHelper.GetInt(jsonObject, "rewardAmount", 0);
            this.m_minTH = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
            this.m_reward = LogicJSONHelper.GetLogicData(jsonObject, "reward");
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("rewardAmount", new LogicJSONNumber(this.m_rewardAmount));
            jsonObject.Put("minTH", new LogicJSONNumber(this.m_minTH));
            LogicJSONHelper.SetLogicData(jsonObject, "reward", this.m_reward);

            return jsonObject;
        }

        public LogicData GetReward()
        {
            return this.m_reward;
        }

        public int GetRewardAmount()
        {
            return this.m_rewardAmount;
        }

        public int GetMinTownHall()
        {
            return this.m_minTH;
        }
    }
}
