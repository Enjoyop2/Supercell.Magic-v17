namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;

    public class LogicRewardBoxInfo
    {
        public const int DELIVER_STATUS_DELIVERED = 0;
        public const int DELIVER_STATUS_CONSUMABLE = 1;
        public const int DELIVER_STATUS_INTERMEDIATE_STORAGE = 2;
        public const int DELIVER_STATUS_PARTIAL = 3;
        public const int DELIVER_STATUS_STORAGE_FULL = 4;
        public const int DELIVER_STATUS_UNCAPPED_PARTIAL = 5;

        private LogicDataSlot m_reward;
        private int m_rarity;
        private int m_initialRarity;
        private string m_customRewardIconSwf;
        private string m_customRewardIconExportName;
        private int m_deliverStatus;
        private LogicRandomRewardBoxData m_sourceBox;

        public LogicRewardBoxInfo()
        {
        }

        public LogicRewardBoxInfo(LogicDataSlot reward, string customRewardIconSwf, string customRewardIconExportName)
        {
            this.m_reward = reward;
            this.m_customRewardIconSwf = customRewardIconSwf;
            this.m_customRewardIconExportName = customRewardIconExportName;
        }

        public LogicDataSlot GetReward()
        {
            return this.m_reward;
        }

        public int GetRarity()
        {
            return this.m_rarity;
        }

        public void SetRarity(int rarity)
        {
            this.m_rarity = rarity;
        }

        public int GetInitialRarity()
        {
            return this.m_initialRarity;
        }

        public void SetInitialRarity(int initialRarity)
        {
            this.m_initialRarity = initialRarity;
        }

        public int GetDeliverStatus()
        {
            return this.m_deliverStatus;
        }

        public void SetDeliverStatus(int deliverStatus)
        {
            this.m_deliverStatus = deliverStatus;
        }

        public LogicRandomRewardBoxData GetSourceBox()
        {
            return this.m_sourceBox;
        }

        public void SetSourceBox(LogicRandomRewardBoxData sourceBox)
        {
            this.m_sourceBox = sourceBox;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject rewardObject = jsonObject.GetJSONObject("m_pReward");

            if (rewardObject != null)
            {
                this.m_reward = new LogicDataSlot(null, 0);
                this.m_reward.ReadFromJSON(rewardObject);
            }

            this.m_rarity = LogicJSONHelper.GetInt(jsonObject, "m_rarity", 0);
            this.m_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
            this.m_customRewardIconSwf = LogicJSONHelper.GetString(jsonObject, "m_customRewardIconSwf", string.Empty, false);
            this.m_customRewardIconExportName = LogicJSONHelper.GetString(jsonObject, "m_customRewardIconExportName", string.Empty, false);
            this.m_deliverStatus = LogicJSONHelper.GetInt(jsonObject, "m_deliverStatus", 0);
            this.m_sourceBox = (LogicRandomRewardBoxData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_pSourceBox", 0), LogicDataType.RANDOM_REWARD_BOX);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_reward != null)
            {
                LogicJSONObject rewardObject = new LogicJSONObject();
                this.m_reward.WriteToJSON(rewardObject);
                jsonObject.Put("m_pReward", rewardObject);
            }

            jsonObject.Put("m_rarity", new LogicJSONNumber(this.m_rarity));
            jsonObject.Put("m_initialRarity", new LogicJSONNumber(this.m_initialRarity));
            jsonObject.Put("m_customRewardIconSwf", new LogicJSONString(this.m_customRewardIconSwf));
            jsonObject.Put("m_customRewardIconExportName", new LogicJSONString(this.m_customRewardIconExportName));
            jsonObject.Put("m_deliverStatus", new LogicJSONNumber(this.m_deliverStatus));

            if (this.m_sourceBox != null)
            {
                jsonObject.Put("m_pSourceBox", new LogicJSONNumber(this.m_sourceBox.GetGlobalID()));
            }

            return jsonObject;
        }
    }
}
