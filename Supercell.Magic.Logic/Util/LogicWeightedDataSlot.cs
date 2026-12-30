using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Util
{
	/// <summary>v17.360.13 LogicWeightedDataSlot: a thing to choose from and how often it is chosen.</summary>
	public class LogicWeightedDataSlot
	{
		private readonly int
			m_count,
			m_weight;

		private readonly LogicData m_data;

		public LogicWeightedDataSlot(LogicData data, int count, int weight)
		{
			m_data = data;
			m_count = count;
			m_weight = weight;
		}

		public LogicData GetData() =>
			m_data;

		public int GetCount() =>
			m_count;

		/// <returns>-1 for a thing that is always chosen.</returns>
		public int GetWeight() =>
			m_weight;
	}
}