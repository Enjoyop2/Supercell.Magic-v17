using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Util
{
	/// <summary>v17.360.13 LogicWeightedDataSlot: a thing to choose from and how often it is chosen.</summary>
	public class LogicWeightedDataSlot
	{
		private readonly LogicData m_data;
		private readonly int m_count;
		private readonly int m_weight;

		public LogicWeightedDataSlot(LogicData data, int count, int weight)
		{
			m_data = data;
			m_count = count;
			m_weight = weight;
		}

		public LogicData GetData()
		{
			return m_data;
		}

		public int GetCount()
		{
			return m_count;
		}

		/// <returns>-1 for a thing that is always chosen.</returns>
		public int GetWeight()
		{
			return m_weight;
		}
	}
}