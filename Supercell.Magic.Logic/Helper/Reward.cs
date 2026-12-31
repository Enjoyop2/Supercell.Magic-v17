namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Data;

    public class Reward
    {
        private readonly LogicData m_data;
        private readonly int m_amount;

        private readonly bool m_allowOverflow;
        private readonly bool m_sellOverflow;
        private readonly int m_diamondSource;

        public Reward(LogicData data, int amount, bool allowOverflow = false, bool sellOverflow = false, int diamondSource = -1)
        {
            this.m_data = data;
            this.m_amount = amount;
            this.m_allowOverflow = allowOverflow;
            this.m_sellOverflow = sellOverflow;
            this.m_diamondSource = diamondSource;
        }

        public LogicDataType GetRewardType()
        {
            return this.m_data.GetDataType();
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public int GetAmount()
        {
            return this.m_amount;
        }

        public bool IsAllowOverflow()
        {
            return this.m_allowOverflow;
        }

        public bool IsSellOverflow()
        {
            return this.m_sellOverflow;
        }

        public int GetDiamondSource()
        {
            return this.m_diamondSource;
        }
    }
}
