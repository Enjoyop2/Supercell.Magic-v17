using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicMiniLevelData (mini_levels): the small levels after the last level of a building.</summary>
	public class LogicMiniLevelData : LogicData
	{
		private int m_levelCount;
		private int m_requiredTownHallLevel;
		private LogicBuildingData m_targetBuildingData;
		private LogicResourceData m_buildResourceData;

		private int[] m_strengthWeight;
		private int[] m_upgradeCost;
		private int[] m_upgradeTime;
		private int[][] m_maxStoredResource;
		private int[] m_resourcePer100Hours;
		private int[] m_resourceMax;
		private int[] m_hitpoints;
		private int[] m_dps;
		private int[] m_dpsLv2;
		private int[] m_dpsLv3;
		private int[] m_altDps;
		private int[] m_projectileSpellDamageBoost;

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
			m_requiredTownHallLevel = GetIntegerValue("RequiredTownHallLevel", 0) - 1;
			m_levelCount = m_row.GetBiggestArraySize();
			m_upgradeCost = new int[m_levelCount];
			m_upgradeTime = new int[m_levelCount];
			m_maxStoredResource = new int[resourceTable.GetItemCount()][];

			for (int i = 0; i < m_levelCount; i++)
			{
				m_upgradeCost[i] = GetClampedIntegerValue("BuildCost", i);
				m_upgradeTime[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
										3600 * GetClampedIntegerValue("BuildTimeH", i) +
										60 * GetClampedIntegerValue("BuildTimeM", i) +
										GetClampedIntegerValue("BuildTimeS", i);
			}

			m_strengthWeight = LoadStat("StrengthWeight");
			m_resourcePer100Hours = LoadStat("ResourcePer100Hours");
			m_resourceMax = LoadStat("ResourceMax");
			m_hitpoints = LoadStat("Hitpoints");
			m_dps = LoadStat("DPS");
			m_dpsLv2 = LoadStat("DPSLv2");
			m_dpsLv3 = LoadStat("DPSLv3");
			m_altDps = LoadStat("AltDPS", "DPS");
			m_projectileSpellDamageBoost = new int[m_levelCount];

			for (int i = 0; i < m_levelCount; i++)
			{
				m_projectileSpellDamageBoost[i] = GetClampedIntegerValue("ProjectileSpellDamageBoost", i);
			}

			for (int i = 0; i < resourceTable.GetItemCount(); i++)
			{
				m_maxStoredResource[i] = LoadStat("MaxStored" + resourceTable.GetItemAt(i).GetName());
			}
		}

		/// <summary>One column for all levels. A level without a value takes that of the default column, or else that of the level before.</summary>
		private int[] LoadStat(string column, string defaultColumn = null)
		{
			int[] values = new int[m_levelCount];

			for (int i = 0; i < m_levelCount; i++)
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

		public int GetLevelCount()
		{
			return m_levelCount;
		}

		public int GetRequiredTownHallLevel()
		{
			return m_requiredTownHallLevel;
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResourceData;
		}

		public int GetUpgradeCost(int level, LogicLevel logicLevel)
		{
			// v17.360.13 LogicMiniLevelData::getUpgradeCost (0x100A4BAAC)
			return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(m_upgradeCost[level], logicLevel, m_targetBuildingData, level + m_requiredTownHallLevel + 1);
		}

		public int GetUpgradeTime(int level, LogicLevel logicLevel)
		{
			// v17.360.13 LogicMiniLevelData::getUpgradeTime (0x100A4BAD4)
			return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(m_upgradeTime[level], logicLevel, m_targetBuildingData, level + m_requiredTownHallLevel + 1);
		}

		public int GetStrengthWeight(int level)
		{
			return m_strengthWeight[level];
		}

		public int GetMaxStoredResourceBuff(int level, LogicResourceData data)
		{
			return m_maxStoredResource[data.GetInstanceID()][level];
		}

		public int GetResourcePer100Hours(int level)
		{
			return m_resourcePer100Hours[level];
		}

		public int GetResourceMax(int level)
		{
			return m_resourceMax[level];
		}

		public int GetHitpoints(int level)
		{
			return m_hitpoints[level];
		}

		public int GetDPS(int level)
		{
			return m_dps[level];
		}

		public int GetDPSLv2(int level)
		{
			return m_dpsLv2[level];
		}

		public int GetDPSLv3(int level)
		{
			return m_dpsLv3[level];
		}

		public int GetAltDPS(int level)
		{
			return m_altDps[level];
		}

		public int GetProjectileSpellDamageBoost(int level)
		{
			return m_projectileSpellDamageBoost[level];
		}
	}
}