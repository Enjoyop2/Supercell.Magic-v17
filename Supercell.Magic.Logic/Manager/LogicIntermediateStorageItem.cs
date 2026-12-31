namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;

    public class LogicIntermediateStorageItem
    {
        private int m_expirationTimestamp;
        private LogicDataSlot m_reward;

        public LogicIntermediateStorageItem()
        {
        }

        public LogicIntermediateStorageItem(int expirationTimestamp, LogicDataSlot reward)
        {
            this.m_expirationTimestamp = expirationTimestamp;
            this.m_reward = reward;
        }

        public int GetExpirationTimestamp()
        {
            return this.m_expirationTimestamp;
        }

        public void SetExpirationTimestamp(int timestamp)
        {
            this.m_expirationTimestamp = timestamp;
        }

        public LogicDataSlot GetReward()
        {
            return this.m_reward;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_expirationTimestamp = LogicJSONHelper.GetInt(jsonObject, "m_expirationTimestamp", 0);

            LogicJSONObject rewardObject = jsonObject.GetJSONObject("m_reward");

            if (rewardObject != null)
            {
                this.m_reward = new LogicDataSlot(null, 0);
                this.m_reward.ReadFromJSON(rewardObject);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_expirationTimestamp", new LogicJSONNumber(this.m_expirationTimestamp));

            if (this.m_reward != null)
            {
                LogicJSONObject rewardObject = new LogicJSONObject();
                this.m_reward.WriteToJSON(rewardObject);
                jsonObject.Put("m_reward", rewardObject);
            }

            return jsonObject;
        }
    }
}
