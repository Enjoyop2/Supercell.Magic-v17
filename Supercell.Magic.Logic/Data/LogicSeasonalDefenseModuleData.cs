using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicSeasonalDefenseModuleData (seasonal_defense_modules): one part of an archetype with its upgrade levels.</summary>
	public class LogicSeasonalDefenseModuleData : LogicData
	{
		private int m_levelCount;

		private LogicResourceData m_buildResource;
		private LogicSpecialAbilityData m_specialAbility;

		private int[] m_buildTime;
		private int[] m_buildCost;

		public LogicSeasonalDefenseModuleData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicSeasonalDefenseModuleData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_levelCount = m_row.GetBiggestArraySize();
			m_buildResource = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);
			m_specialAbility = LogicDataTables.GetSpecialAbilityByName(GetValue("SpecialAbility", 0), this);
			m_buildTime = new int[m_levelCount];
			m_buildCost = new int[m_levelCount];

			for (int i = 0; i < m_levelCount; i++)
			{
				m_buildTime[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
									  3600 * GetClampedIntegerValue("BuildTimeH", i) +
									  60 * GetClampedIntegerValue("BuildTimeM", i) +
									  GetClampedIntegerValue("BuildTimeS", i);
				m_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
			}
		}

		public int GetLevelCount()
		{
			return m_levelCount;
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResource;
		}

		public LogicSpecialAbilityData GetSpecialAbility()
		{
			return m_specialAbility;
		}

		public int GetBuildTime(int level)
		{
			return m_buildTime[level];
		}

		public int GetBuildCost(int level)
		{
			return m_buildCost[level];
		}
	}
}