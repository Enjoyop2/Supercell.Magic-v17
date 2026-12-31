namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicRandomRewardData : LogicData
    {
        private int m_rewardType;
        private string m_rewardId;
        private string m_iconSWF;

        private int[] m_minAmounts;
        private int[] m_maxAmounts;
        private int[] m_requiredTownHallLevels;
        private int[] m_requiredBuilderHallLevels;

        public LogicRandomRewardData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicRandomRewardData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_rewardType = LogicRandomRewardData.GetRewardTypeByName(this.GetValue("RewardType", 0));
            this.m_rewardId = this.GetValue(this.HasColumn("RewardName") ? "RewardName" : "RewardId", 0);
            this.m_iconSWF = this.GetValue("IconSWF", 0);
            this.m_minAmounts = this.GetIntegerValues("MinAmount");
            this.m_maxAmounts = this.GetIntegerValues("MaxAmount");
            this.m_requiredTownHallLevels = this.GetIntegerValues("RequiredTHLevel");
            this.m_requiredBuilderHallLevels = this.GetIntegerValues("RequiredBHLevel");
        }

        private int[] GetIntegerValues(string column)
        {
            int[] values = new int[this.GetArraySize(column)];

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = this.GetIntegerValue(column, i);
            }

            return values;
        }

        private static int GetRewardTypeByName(string name)
        {
            switch (name.ToLowerInvariant())
            {
                case "resource":
                    return (int) LogicDataType.RESOURCE;
                case "booster":
                    return (int) LogicDataType.BOOSTER;
                case "skin":
                    return (int) LogicDataType.SKIN;
                case "deco":
                    return (int) LogicDataType.DECO;
                case "buildingpart":
                    return (int) LogicDataType.BUILDING_PART;
                case "characteritem":
                    return (int) LogicDataType.CHARACTER_ITEM;
                case "consumable":
                    return (int) LogicDataType.CONSUMABLE;
                case "collectionitem":
                    return (int) LogicDataType.COLLECTION_ITEM;
                case "emote":
                    return (int) LogicDataType.EMOTE;
                default:
                    return -1;
            }
        }

        public int GetRewardType()
        {
            return this.m_rewardType;
        }

        public string GetRewardId()
        {
            return this.m_rewardId;
        }

        public string GetIconSWF()
        {
            return this.m_iconSWF;
        }

        public int GetLevelCount()
        {
            return this.m_requiredTownHallLevels.Length;
        }

        public int GetMinAmount(int index)
        {
            return this.m_minAmounts[index];
        }

        public int GetMaxAmount(int index)
        {
            return this.m_maxAmounts[index];
        }

        public int GetRequiredTownHallLevel(int index)
        {
            return this.m_requiredTownHallLevels[index];
        }

        public int GetRequiredBuilderHallLevel(int index)
        {
            return this.m_requiredBuilderHallLevels[index];
        }

        public string GetRewardName() => GetValue("RewardName", 0);
    }
}
