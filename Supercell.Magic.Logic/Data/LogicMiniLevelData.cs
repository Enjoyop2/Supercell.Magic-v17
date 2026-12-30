using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicMiniLevelData (mini_levels): the small levels after the last level of a building.</summary>
	public class LogicMiniLevelData : LogicData
	{
		private int
			i_levelCount,
			i_requiredTownHallLevel;

		private int[]
			ai_strengthWeight,
			ai_upgradeCost,
			ai_upgradeTime,
			ai_resourcePer100Hours,
			ai_resourceMax,
			ai_hitpoints,
			ai_dps,
			ai_dpsLv2,
			ai_dpsLv3,
			ai_altDps,
			ai_projectileSpellDamageBoost;

		private LogicBuildingData m_targetBuildingData;
		private LogicResourceData m_buildResourceData;

		private int[][] m_maxStoredResource;

		public LogicMiniLevelData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicMiniLevelData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			m_targetBuildingData = LogicDataTables.GetBuildingByName(GetValue("TargetBuilding", 0), this);
			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);
			i_requiredTownHallLevel = GetIntegerValue("RequiredTownHallLevel", 0) - 1;
			i_levelCount = m_row.GetBiggestArraySize();
			ai_upgradeCost = new int[i_levelCount];
			ai_upgradeTime = new int[i_levelCount];
			m_maxStoredResource = new int[resourceTable.GetItemCount()][];

			for (int i = 0; i < i_levelCount; i++)
			{
				ai_upgradeCost[i] = GetClampedIntegerValue("BuildCost", i);
				ai_upgradeTime[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
										3600 * GetClampedIntegerValue("BuildTimeH", i) +
										60 * GetClampedIntegerValue("BuildTimeM", i) +
										GetClampedIntegerValue("BuildTimeS", i);
			}

			ai_strengthWeight = LoadStat("StrengthWeight");
			ai_resourcePer100Hours = LoadStat("ResourcePer100Hours");
			ai_resourceMax = LoadStat("ResourceMax");
			ai_hitpoints = LoadStat("Hitpoints");
			ai_dps = LoadStat("DPS");
			ai_dpsLv2 = LoadStat("DPSLv2");
			ai_dpsLv3 = LoadStat("DPSLv3");
			ai_altDps = LoadStat("AltDPS", "DPS");
			ai_projectileSpellDamageBoost = new int[i_levelCount];

			for (int i = 0; i < i_levelCount; i++)
			{
				ai_projectileSpellDamageBoost[i] = GetClampedIntegerValue("ProjectileSpellDamageBoost", i);
			}

			for (int i = 0; i < resourceTable.GetItemCount(); i++)
			{
				m_maxStoredResource[i] = LoadStat("MaxStored" + resourceTable.GetItemAt(i).GetName());
			}
		}

		/// <summary>One column for all levels. A level without a value takes that of the default column, or else that of the level before.</summary>
		private int[] LoadStat(string column, string defaultColumn = null)
		{
			int[] values = new int[i_levelCount];

			for (int i = 0; i < i_levelCount; i++)
			{
				values[i] = GetClampedIntegerValue(column, i);

				if (values[i] == 0 && defaultColumn != null)
				{
					values[i] = GetClampedIntegerValue(defaultColumn, i);
				}

				if (values[i] == 0 && i > 0)
				{
					values[i] = values[i - 1];
				}
			}

			return values;
		}

		public int GetLevelCount() =>
			i_levelCount;

		public int GetRequiredTownHallLevel() =>
			i_requiredTownHallLevel;

		public LogicResourceData GetBuildResource() =>
			m_buildResourceData;

		public int GetUpgradeCost(int level, LogicLevel logicLevel)
		{
			// v17.360.13 LogicMiniLevelData::getUpgradeCost (0x100A4BAAC)
			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(ai_upgradeCost[level], logicLevel, m_targetBuildingData, level + i_requiredTownHallLevel + 1);
		}

		public int GetUpgradeTime(int level, LogicLevel logicLevel)
		{
			// v17.360.13 LogicMiniLevelData::getUpgradeTime (0x100A4BAD4)
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(ai_upgradeTime[level], logicLevel, m_targetBuildingData, level + i_requiredTownHallLevel + 1);
		}

		public int GetStrengthWeight(int level) =>
			ai_strengthWeight[level];

		public int GetMaxStoredResourceBuff(int level, LogicResourceData data) =>
			m_maxStoredResource[data.GetInstanceID()][level];

		public int GetResourcePer100Hours(int level) =>
			ai_resourcePer100Hours[level];

		public int GetResourceMax(int level) =>
			ai_resourceMax[level];

		public int GetHitpoints(int level) =>
			ai_hitpoints[level];

		public int GetDPS(int level) =>
			ai_dps[level];

		public int GetDPSLv2(int level) =>
			ai_dpsLv2[level];

		public int GetDPSLv3(int level) =>
			ai_dpsLv3[level];

		public int GetAltDPS(int level) =>
			ai_altDps[level];

		public int GetProjectileSpellDamageBoost(int level) =>
			ai_projectileSpellDamageBoost[level];
	}
}