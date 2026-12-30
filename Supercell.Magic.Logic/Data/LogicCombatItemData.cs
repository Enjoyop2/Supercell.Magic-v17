using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicCombatItemData : LogicGameObjectData
	{
		public const int COMBAT_ITEM_TYPE_CHARACTER = 0;
		public const int COMBAT_ITEM_TYPE_SPELL = 1;
		public const int COMBAT_ITEM_TYPE_HERO = 2;
		public const int COMBAT_ITEM_TYPE_SIEGE_MACHINE = 3;
		public const int COMBAT_ITEM_TYPE_PET = 4;

		private LogicResourceData[] m_upgradeResourceData;

		protected int m_upgradeLevelCount;

		private int[] m_upgradeTime;
		private int[] m_upgradeCost;
		private int[] m_trainingTime;
		private int[] m_laboratoryLevel;
		private int[] m_upgradeLevelByTownHall;

		private int m_housingSpace;
		private LogicBuildingData m_productionBuildingData;
		private int m_unlockByTownHall;
		private int m_donateCost;

		private bool m_productionEnabled;
		private bool m_enableByCalendar;
		private bool m_disableDonate;
		private LogicData m_superLicence;

		private int m_healerWeight;

		public LogicCombatItemData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCombatItemData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int size = m_upgradeLevelCount = m_row.GetBiggestArraySize();

			m_upgradeLevelByTownHall = new int[size];
			m_upgradeTime = new int[size];
			m_upgradeCost = new int[size];
			m_trainingTime = new int[size];
			m_laboratoryLevel = new int[size];

			m_upgradeResourceData = new LogicResourceData[size];

			for (int i = 0; i < size; i++)
			{
				m_upgradeLevelByTownHall[i] = GetClampedIntegerValue("UpgradeLevelByTH", i);
				m_upgradeTime[i] = 3600 * GetIntegerValue("UpgradeTimeH", i) + 60 * GetIntegerValue("UpgradeTimeM", i);
				m_upgradeCost[i] = GetClampedIntegerValue("UpgradeCost", i);
				m_trainingTime[i] = GetClampedIntegerValue("TrainingTime", i);
				m_laboratoryLevel[i] = GetClampedIntegerValue("LaboratoryLevel", i) - 1;

				m_upgradeResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("UpgradeResource", i), this);

				if (m_upgradeResourceData[i] == null && GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
				{
					// v14+: event/temporary/capital units may omit UpgradeResource
					m_upgradeResourceData[i] = LogicDataTables.GetElixirData();
				}
			}

			if (GetName().Equals("Barbarian2"))
			{
				if (m_upgradeTime[0] == 0)
				{
					m_upgradeTime[0] = 30;
				}
			}

			m_housingSpace = GetIntegerValue("HousingSpace", 0);
			m_productionEnabled = !GetBooleanValue("DisableProduction", 0);
			m_enableByCalendar = GetBooleanValue("EnabledByCalendar", 0);
			m_productionBuildingData = LogicDataTables.GetBuildingByName(GetValue("ProductionBuilding", 0), this);
			m_unlockByTownHall = GetIntegerValue("UnlockByTH", 0) - 1;
			m_donateCost = LogicMath.Max(1, GetIntegerValue("DonateCost", 0));
			m_disableDonate = GetBooleanValue("DisableDonate", 0);

			// v17.360.13 LogicCombatItemData::createReferences (0x100A0BCFC): the rows that wait for a new troop.
			if (IsDeprecated())
			{
				m_productionEnabled = false;
				m_enableByCalendar = false;
				m_disableDonate = true;
			}

			m_healerWeight = GetIntegerValue("HealerWeight", 0);

			if (GetValue("HealerWeight", 0).Length == 0)
			{
				m_healerWeight = m_housingSpace;
			}
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();
			m_superLicence = null;
			if (!GetBooleanValue("EnabledBySuperLicence", 0))
				return;

			LogicDataTable licences = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
			for (int i = 0; licences != null && i < licences.GetItemCount(); i++)
			{
				LogicData licence = licences.GetItemAt(i);
				if (licence.GetValue("Replacement", 0) == GetName())
				{
					m_superLicence = licence;
					return;
				}
			}
		}

		internal int UnitLevelToPersistedLevel(int level)
		{
			if (level == -1 || m_superLicence == null)
				return level;

			int visualLevel = LogicMath.Max(0, GetIntegerValue("VisualLevel", 0) - 1);
			return LogicMath.Max(0, level - m_superLicence.GetIntegerValue("MinOriginalLevel", 0) + visualLevel);
		}

		internal int PersistedLevelToUnitLevel(int level)
		{
			if (level == -1 || m_superLicence == null)
				return level;

			int visualLevel = LogicMath.Max(0, GetIntegerValue("VisualLevel", 0) - 1);
			return level + m_superLicence.GetIntegerValue("MinOriginalLevel", 0) - visualLevel;
		}

		public bool IsDonationDisabled()
		{
			return m_disableDonate;
		}

		public bool CanBeDonated()
		{
			// v17.360.13 LogicCombatItemData::canBeDonated (0x100A0C88C)
			return !m_disableDonate && !IsEnableByCalendar() && IsProductionEnabled() && !(this is LogicCharacterData characterData && characterData.IsSecondaryTroop());
		}

		/// <summary>A clan castle takes troops from at most four laboratory levels above its own.</summary>
		public bool DisallowDonation(int upgLevel, int allianceCastleLevel)
		{
			if (GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
			{
				return GetMaxDonationLevel(allianceCastleLevel) < 1;
			}

			LogicCombatItemData data = this;
			int level = upgLevel;

			if (m_superLicence != null)
			{
				data = (LogicCombatItemData)LogicDataTables.GetTable(GetDataType()).GetDataByName(m_superLicence.GetValue("Original", 0), this);
				level = upgLevel + m_superLicence.GetIntegerValue("MinOriginalLevel", 0);
			}

			return data.GetRequiredLaboratoryLevel(level) - 4 > allianceCastleLevel;
		}

		/// <summary>The highest level that a clan castle of this level accepts.</summary>
		public int GetMaxDonationLevel(int allianceCastleLevel)
		{
			if (GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
			{
				int requiredTownHallLevel = m_productionBuildingData.GetRequiredTownHallLevel(GetRequiredProductionHouseLevel());

				return allianceCastleLevel + 6 < requiredTownHallLevel
					? 0
					: LogicMath.Min(allianceCastleLevel - requiredTownHallLevel + 7, m_upgradeLevelCount - 1);
			}

			LogicSuperLicenceData licence = IsEnabledBySuperLicence() ? LogicSuperLicenceData.FindLicenceGivingItem(this) : null;
			LogicCombatItemData data = licence != null ? licence.GetOriginal() : this;
			int originalLevelOffset = licence != null ? LogicMath.Max(0, GetIntegerValue("VisualLevel", 0) - 1) : 0;
			int level = 1;

			while (level < m_upgradeLevelCount && data.GetRequiredLaboratoryLevel(originalLevelOffset + level) - 4 <= allianceCastleLevel)
			{
				level += 1;
			}

			return level - 1;
		}

		public int GetVisualUpgradeLevel(int upgLevel)
		{
			int visualLevel = GetIntegerValue("VisualLevel", 0) - 1;

			if (upgLevel < 0)
			{
				return 0;
			}

			return visualLevel >= 0 && (m_villageType == 1 || IsEnabledBySuperLicence() || !IsProductionEnabled()) ? visualLevel + upgLevel : upgLevel;
		}

		public int GetMinDonationLevel()
		{
			return m_superLicence != null
				? m_superLicence.GetIntegerValue("MinOriginalLevel", 0) - LogicMath.Max(0, GetIntegerValue("VisualLevel", 0) - 1)
				: 0;
		}

		public int GetDonateCost()
		{
			return m_donateCost;
		}

		public int GetUpgradeLevelCount()
		{
			return m_upgradeLevelCount;
		}

		public int GetUpgradeTime(int idx, LogicLevel level)
		{
			return GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO
				? LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(m_upgradeTime[idx], level, this, idx + 1)
				: LogicGamePlayUtil.CalcResearchTimeWithDiscounts(m_upgradeTime[idx], level, this, idx + 1);
		}

		public LogicResourceData GetUpgradeResource(int idx)
		{
			return m_upgradeResourceData[idx];
		}

		public int GetUpgradeCost(int idx, LogicLevel level)
		{
			return GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO
				? LogicGamePlayUtil.CalcBuildingCostWithDiscounts(m_upgradeCost[idx], level, this, idx + 1)
				: LogicGamePlayUtil.CalcResearchCostWithDiscounts(m_upgradeCost[idx], level, this, idx + 1);
		}

		public int GetUnitOfType()
		{
			return m_productionBuildingData != null ? m_productionBuildingData.GetProducesUnitsOfType() : 0;
		}

		public int GetUnlockByTownHall()
		{
			return m_unlockByTownHall;
		}

		public int GetRequiredLaboratoryLevel(int idx)
		{
			return m_laboratoryLevel[idx];
		}

		public virtual int GetRequiredProductionHouseLevel()
		{
			return 0;
		}

		public bool IsUnlockedForProductionHouseLevel(int houseLevel, LogicLevel level)
		{
			// v17.360.13 LogicCombatItemData::isUnlockedForProductionHouseLevel (0x100A0C484)
			if (level != null && IsEnableByCalendar() && level.GetCalendar().IsCombatItemLockedByCalendarEvent(this, level))
			{
				return false;
			}

			if (m_unlockByTownHall >= 0)
			{
				return houseLevel >= 0 && level != null && level.GetTownHallLevel(GetVillageType()) >= m_unlockByTownHall;
			}

			if (IsEnabledBySuperLicence() && GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
			{
				return true;
			}

			int requiredLevel = GetRequiredProductionHouseLevel();
			return requiredLevel != -1 && requiredLevel <= houseLevel;
		}

		public bool IsEnabledBySuperLicence()
		{
			return GetBooleanValue("EnabledBySuperLicence", 0);
		}

		/// <summary>The running event may boost one unit, which its players use without having unlocked it.</summary>
		public bool IsEnabledByEvent(LogicAvatar avatar)
		{
			return avatar.GetVariableByName("ProgressTrackEventBoostedTroop1") == GetGlobalID();
		}

		/// <summary>0 for troops, 1 for spells, 3 for siege machines.</summary>
		public int GetProductionQueueType()
		{
			return GetUnitOfType() == 3 ? 3 : GetCombatItemType();
		}

		public LogicBuildingData GetProductionHouseData()
		{
			return m_productionBuildingData;
		}

		public virtual bool IsUnderground()
		{
			return false;
		}

		public int GetHousingSpace()
		{
			return m_housingSpace;
		}

		public int GetUpgradeLevelByTownHall(int townHallLevel)
		{
			int levelCount = m_upgradeLevelCount;

			if (levelCount >= 2)
			{
				int index = 1;

				while (townHallLevel + 1 >= m_upgradeLevelByTownHall[index])
				{
					if (++index >= levelCount)
					{
						return levelCount - 1;
					}
				}

				levelCount = index;
			}

			return levelCount - 1;
		}

		/// <summary>The last level that the laboratory of a town hall can research.</summary>
		public virtual int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			LogicBuildingData laboratoryData = m_villageType == 0 ? LogicDataTables.GetLaboratoryData() : LogicDataTables.GetLaboratoryVillage2Data();

			return GetMaxUpgradeLevelForLaboratoryLevel(laboratoryData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
		}

		public int GetMaxUpgradeLevelForLaboratoryLevel(int laboratoryLevel)
		{
			int count = 0;

			while (count < m_upgradeLevelCount && m_laboratoryLevel[count] <= laboratoryLevel)
			{
				count += 1;
			}

			return count - 1;
		}

		public bool UseUpgradeLevelByTownHall()
		{
			return m_upgradeLevelByTownHall[0] > 0;
		}

		public int GetTrainingTime(int index, LogicLevel level)
		{
			int trainingTime = m_trainingTime[index];

			if (level.GetComponentManagerById(0).AllProductionBuildingsUpgrading(m_productionBuildingData))
			{
				trainingTime += LogicDataTables.GetGlobals().GetUpgradingProductionBuildingSlowdownPercentage() * trainingTime / 100;
			}

			trainingTime = level.GetProgressTrackEventManager().ScaleTrainingTime(this, trainingTime);
			return LogicGamePlayUtil.CalcTroopTrainingTimeWithDiscounts(trainingTime, level, this, index);
		}

		public bool IsProductionEnabled()
		{
			return m_productionEnabled;
		}

		public override bool IsEnableByCalendar()
		{
			return m_enableByCalendar;
		}

		public virtual int GetCombatItemType()
		{
			return -1;
		}

		public int GetHealerWeight()
		{
			return m_healerWeight;
		}
	}
}