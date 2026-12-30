using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicSeasonalDefenseArchetypeData (seasonal_defense_archetypes): one defense of the platform.</summary>
	public class LogicSeasonalDefenseArchetypeData : LogicData
	{
		private LogicSpecialAbilityData m_specialAbility;

		private readonly LogicArrayList<LogicSeasonalDefenseModuleData> m_modules;
		private readonly LogicArrayList<int> m_totalModuleLevelThresholds;

		public LogicSeasonalDefenseArchetypeData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_modules = new LogicArrayList<LogicSeasonalDefenseModuleData>();
			m_totalModuleLevelThresholds = new LogicArrayList<int>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_specialAbility = LogicDataTables.GetSpecialAbilityByName(GetValue("SpecialAbility", 0), this);

			foreach (string module in GetValue("Modules", 0).Split(';'))
			{
				m_modules.Add(LogicDataTables.GetSeasonalDefenseModuleDataByName(module, this));
			}

			foreach (string threshold in GetValue("TotalModuleLevelThresholds", 0).Split(';'))
			{
				m_totalModuleLevelThresholds.Add(LogicStringUtil.ConvertToInt(threshold));
			}
		}

		public LogicSpecialAbilityData GetSpecialAbility()
		{
			return m_specialAbility;
		}

		public LogicArrayList<LogicSeasonalDefenseModuleData> GetModules()
		{
			return m_modules;
		}

		/// <summary>The levels that all modules together need for each level of the archetype.</summary>
		public LogicArrayList<int> GetTotalModuleLevelThresholds()
		{
			return m_totalModuleLevelThresholds;
		}
	}
}