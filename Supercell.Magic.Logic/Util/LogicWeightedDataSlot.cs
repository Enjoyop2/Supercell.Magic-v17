namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;

    /// <summary>v17.360.13 LogicWeightedDataSlot: a thing to choose from and how often it is chosen.</summary>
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

        /// <returns>-1 for a thing that is always chosen.</returns>
        public int GetWeight()
        {
            return this.m_weight;
        }
    }
}
