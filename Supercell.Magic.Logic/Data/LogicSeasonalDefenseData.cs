using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicSeasonalDefenseData (seasonal_defense): the archetypes of one season.</summary>
	public class LogicSeasonalDefenseData : LogicData
	{
		private readonly LogicArrayList<LogicSeasonalDefenseArchetypeData> m_archetypes;

		public LogicSeasonalDefenseData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_archetypes = new LogicArrayList<LogicSeasonalDefenseArchetypeData>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			for (int i = 0; i < m_row.GetBiggestArraySize(); i++)
			{
				m_archetypes.Add(LogicDataTables.GetSeasonalDefenseArchetypeDataByName(GetValue("Archetypes", i), this));
			}
		}

		public LogicArrayList<LogicSeasonalDefenseArchetypeData> GetArchetypes()
		{
			return m_archetypes;
		}
	}
}