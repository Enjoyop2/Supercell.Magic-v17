namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicRandomRewardBoxData : LogicData
    {
        private LogicRandomRewardData[] m_rewards;
        private LogicRandomRewardBoxData[] m_rewardBoxes;
        private int[] m_weights;
        private int m_boxRarity;

        public LogicRandomRewardBoxData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicRandomRewardBoxData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_rewards = new LogicRandomRewardData[this.GetArraySize("Reward")];
            this.m_rewardBoxes = new LogicRandomRewardBoxData[this.GetArraySize("RewardBox")];
            this.m_weights = new int[this.GetArraySize("Weight")];
            this.m_boxRarity = this.GetIntegerValue("BoxRarity", 0);

            for (int i = 0; i < this.m_rewards.Length; i++)
            {
                this.m_rewards[i] = LogicDataTables.GetRandomRewardByName(this.GetValue("Reward", i), null);
            }

            for (int i = 0; i < this.m_rewardBoxes.Length; i++)
            {
                this.m_rewardBoxes[i] = LogicDataTables.GetRandomRewardBoxByName(this.GetValue("RewardBox", i), null);
            }

            for (int i = 0; i < this.m_weights.Length; i++)
            {
                this.m_weights[i] = this.GetIntegerValue("Weight", i);
            }
        }

        public int GetRewardCount()
        {
            return this.m_rewards.Length;
        }

        public LogicRandomRewardData GetReward(int index)
        {
            return this.m_rewards[index];
        }

        public int GetRewardBoxCount()
        {
            return this.m_rewardBoxes.Length;
        }

        public LogicRandomRewardBoxData GetRewardBox(int index)
        {
            return this.m_rewardBoxes[index];
        }

        public int GetWeight(int index)
        {
            return this.m_weights[index];
        }

        public int GetBoxRarity()
        {
            return this.m_boxRarity;
        }

        public int GetRequiredTHLevel(int index) => GetClampedIntegerValue("RequiredTHLevel", index);
        public string GetFallbackReward() => GetValue("FallbackReward", 0);
        public string GetIconSWF() => GetValue("IconSWF", 0);
        public bool GetInstantOpen() => GetBooleanValue("InstantOpen", 0);
        public string GetChestMainSWF() => GetValue("ChestMainSWF", 0);
        public string GetChestMainExportName() => GetValue("ChestMainExportName", 0);
        public string GetChestSwf() => GetValue("ChestSwf", 0);
        public string GetChestExportName() => GetValue("ChestExportName", 0);
        public string GetVfxOverlay() => GetValue("VfxOverlay", 0);
        public string GetChestOpenExportName() => GetValue("ChestOpenExportName", 0);
        public string GetChestSceneSWF() => GetValue("ChestSceneSWF", 0);
        public string GetChestSceneExportName() => GetValue("ChestSceneExportName", 0);
        public int GetChestTapCount() => GetIntegerValue("ChestTapCount", 0);
        public string GetChestBreakSfx(int index) => GetClampedValue("ChestBreakSfx", index);
        public string GetChestAmbienceSfx() => GetValue("ChestAmbienceSfx", 0);
        public string GetChestTapSfx() => GetValue("ChestTapSfx", 0);
        public string GetChestFallSfx() => GetValue("ChestFallSfx", 0);
        public string GetChestRattleSfx() => GetValue("ChestRattleSfx", 0);
        public bool GetDisableUpgradeAnimation() => GetBooleanValue("DisableUpgradeAnimation", 0);
    }
}
