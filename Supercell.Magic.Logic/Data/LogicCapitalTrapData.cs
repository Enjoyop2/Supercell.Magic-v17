using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A trap of the Clan Capital.</summary>
	public class LogicCapitalTrapData : LogicTrapData
	{
		private int m_capitalTriggerCount;
		private int[] m_capitalHallLevel;

		public LogicCapitalTrapData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalTrapData.
		}

		/// <summary>v17.360.13 LogicCapitalTrapData::createReferences (0x1009EF214).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			m_capitalTriggerCount = GetIntegerValue("CapitalTriggerCount", 0);
			m_capitalHallLevel = new int[GetUpgradeLevelCount()];

			for (int i = 0; i < m_capitalHallLevel.Length; i++)
			{
				m_capitalHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("CapitalHallLevel", i), 1) - 1;
			}
		}

		/// <summary>v17.360.13 LogicCapitalTrapData::getRequiredCapitalHallLevel (0x1009EF2D8).</summary>
		public int GetRequiredCapitalHallLevel(int upgLevel)
		{
			return m_capitalHallLevel[upgLevel];
		}

		public override int GetCapitalTriggerCount()
		{
			return m_capitalTriggerCount;
		}
	}
}