namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;

    public class LogicWeightedDataSlot
    {
        private readonly LogicData m_data;
        private readonly int m_count;
        private readonly int m_weight;

        public LogicWeightedDataSlot(LogicData data, int count, int weight)
        {
            this.m_data = data;
            this.m_count = count;
            this.m_weight = weight;
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public int GetCount()
        {
            return this.m_count;
        }

        public int GetWeight()
        {
            return this.m_weight;
        }
    }
}
