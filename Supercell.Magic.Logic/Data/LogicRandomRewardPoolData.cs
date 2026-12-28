namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    /// <summary>v17.360.13 LogicRandomRewardPoolData (random_reward_pools): the boxes that are drawn before the pool fills up again.</summary>
    public class LogicRandomRewardPoolData : LogicData
    {
        private LogicRandomRewardBoxData[] m_boxes;
        private int[] m_amounts;
        private int m_initialRarity;

        public LogicRandomRewardPoolData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicRandomRewardPoolData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_boxes = new LogicRandomRewardBoxData[this.GetArraySize("Box")];
            this.m_amounts = new int[this.GetArraySize("Amount")];
            this.m_initialRarity = this.GetIntegerValue("InitialRarity", 0);

            for (int i = 0; i < this.m_boxes.Length; i++)
            {
                this.m_boxes[i] = LogicDataTables.GetRandomRewardBoxByName(this.GetValue("Box", i), null);
            }

            for (int i = 0; i < this.m_amounts.Length; i++)
            {
                this.m_amounts[i] = this.GetIntegerValue("Amount", i);
            }
        }

        public int GetBoxCount()
        {
            return this.m_boxes.Length;
        }

        public LogicRandomRewardBoxData GetBox(int index)
        {
            return this.m_boxes[index];
        }

        public int GetAmount(int index)
        {
            return this.m_amounts[index];
        }

        public int GetInitialRarity()
        {
            return this.m_initialRarity;
        }
    }
}
