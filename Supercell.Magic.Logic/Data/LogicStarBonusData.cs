namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicStarBonusData : LogicData
    {
        private LogicRandomRewardBoxData[] m_chestReward;

        public LogicStarBonusData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_chestReward = new LogicRandomRewardBoxData[this.GetArraySize("ChestReward")];
            for (int i = 0; i < this.m_chestReward.Length; i++)
                this.m_chestReward[i] = (LogicRandomRewardBoxData) LogicDataTables.GetTable(LogicDataType.RANDOM_REWARD_BOX).GetDataByName(this.GetValue("ChestReward", i), this);
        }

        public int GetIndexOfTownHallLevel(int townHallLevel)
        {
            for (int i = 0; i < this.m_chestReward.Length; i++)
            {
                if (this.GetTH(i) - 1 == townHallLevel)
                {
                    return i;
                }
            }

            return -1;
        }

        public LogicRandomRewardBoxData GetChestReward(int index) => this.m_chestReward[index];
        public int GetTH(int index) => this.GetClampedIntegerValue("TH", index);
        public int GetGoldReward(int index) => this.GetClampedIntegerValue("GoldReward", index);
        public int GetElixirReward(int index) => this.GetClampedIntegerValue("ElixirReward", index);
        public int GetDarkElixirReward(int index) => this.GetClampedIntegerValue("DarkElixirReward", index);
        public int GetCommonOreReward(int index) => this.GetClampedIntegerValue("CommonOreReward", index);
        public int GetRareOreReward(int index) => this.GetClampedIntegerValue("RareOreReward", index);
        public int GetEpicOreReward(int index) => this.GetClampedIntegerValue("EpicOreReward", index);
    }
}
