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
		public const int
			COMBAT_ITEM_TYPE_CHARACTER = 0,
			COMBAT_ITEM_TYPE_SPELL = 1,
			COMBAT_ITEM_TYPE_HERO = 2,
			COMBAT_ITEM_TYPE_SIEGE_MACHINE = 3,
			COMBAT_ITEM_TYPE_PET = 4;

		private bool
			b_productionEnabled,
			b_enableByCalendar,
			b_disableDonate;

		private int
			i_housingSpace,
			i_unlockByTownHall,
			i_donateCost,
			i_healerWeight;

		private int[]
			ai_upgradeTime,
			ai_upgradeCost,
			ai_trainingTime,
			ai_laboratoryLevel,
			ai_upgradeLevelByTownHall;

		private LogicResourceData[] m_upgradeResourceData;

		protected int m_upgradeLevelCount;

		private LogicBuildingData m_productionBuildingData;

		private LogicData m_superLicence;

		public LogicCombatItemData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCombatItemData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int size = m_upgradeLevelCount = m_row.GetBiggestArraySize();

			ai_upgradeLevelByTownHall = new int[size];
			ai_upgradeTime = new int[size];
			ai_upgradeCost = new int[size];
			ai_trainingTime = new int[size];
			ai_laboratoryLevel = new int[size];

			m_upgradeResourceData = new LogicResourceData[size];

			for (int i = 0; i < size; i++)
			{
				ai_upgradeLevelByTownHall[i] = GetClampedIntegerValue("UpgradeLevelByTH", i);
				ai_upgradeTime[i] = 3600 * GetIntegerValue("UpgradeTimeH", i) + 60 * GetIntegerValue("UpgradeTimeM", i);
				ai_upgradeCost[i] = GetClampedIntegerValue("UpgradeCost", i);
				ai_trainingTime[i] = GetClampedIntegerValue("TrainingTime", i);
				ai_laboratoryLevel[i] = GetClampedIntegerValue("LaboratoryLevel", i) - 1;

				m_upgradeResourceData[i] = LogicDataTables.GetResourceByName(GetClampedValue("UpgradeResource", i), this);

				if (m_upgradeResourceData[i] == null && GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
				{
					// v14+: event/temporary/capital units may omit UpgradeResource
					m_upgradeResourceData[i] = LogicDataTables.GetElixirData();
				}
			}

			if (GetName().Equals("Barbarian2"))
			{
				if (ai_upgradeTime[0] == 0)
				{
					ai_upgradeTime[0] = 30;
				}
			}

			i_housingSpace = GetIntegerValue("HousingSpace", 0);
			b_productionEnabled = !GetBooleanValue("DisableProduction", 0);
			b_enableByCalendar = GetBooleanValue("EnabledByCalendar", 0);
			m_productionBuildingData = LogicDataTables.GetBuildingByName(GetValue("ProductionBuilding", 0), this);
			i_unlockByTownHall = GetIntegerValue("UnlockByTH", 0) - 1;
			i_donateCost = LogicMath.Max(1, GetIntegerValue("DonateCost", 0));
			b_disableDonate = GetBooleanValue("DisableDonate", 0);

			// v17.360.13 LogicCombatItemData::createReferences (0x100A0BCFC): the rows that wait for a new troop.
			if (IsDeprecated())
			{
				b_productionEnabled = false;
				b_enableByCalendar = false;
				b_disableDonate = true;
			}

			i_healerWeight = GetIntegerValue("HealerWeight", 0);

			if (GetValue("HealerWeight", 0).Length == 0)
			{
				i_healerWeight = i_housingSpace;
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

		public bool IsDonationDisabled() =>
			b_disableDonate;

		public bool CanBeDonated()
		{
			// v17.360.13 LogicCombatItemData::canBeDonated (0x100A0C88C)
			return !b_disableDonate && !IsEnableByCalendar() && IsProductionEnabled() && !(this is LogicCharacterData characterData && characterData.IsSecondaryTroop());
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

		public int GetMinDonationLevel() =>
			m_superLicence != null ? m_superLicence.GetIntegerValue("MinOriginalLevel", 0) - LogicMath.Max(0, GetIntegerValue("VisualLevel", 0) - 1) : 0;

		public int GetDonateCost() =>
			i_donateCost;

		public int GetUpgradeLevelCount() =>
			m_upgradeLevelCount;

		public int GetUpgradeTime(int idx, LogicLevel level) =>
			GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO ? LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(ai_upgradeTime[idx], level, this, idx + 1) : LogicGamePlayUtil.CalcResearchTimeWithDiscounts(ai_upgradeTime[idx], level, this, idx + 1);

		public LogicResourceData GetUpgradeResource(int idx) =>
			m_upgradeResourceData[idx];

		public int GetUpgradeCost(int idx, LogicLevel level) =>
			GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO ? LogicGamePlayUtil.CalcBuildingCostWithDiscounts(ai_upgradeCost[idx], level, this, idx + 1) : LogicGamePlayUtil.CalcResearchCostWithDiscounts(ai_upgradeCost[idx], level, this, idx + 1);

		public int GetUnitOfType() =>
			m_productionBuildingData != null ? m_productionBuildingData.GetProducesUnitsOfType() : 0;

		public int GetUnlockByTownHall() =>
			i_unlockByTownHall;

		public int GetRequiredLaboratoryLevel(int idx) =>
			ai_laboratoryLevel[idx];

		public virtual int GetRequiredProductionHouseLevel() =>
			0;

		public bool IsUnlockedForProductionHouseLevel(int houseLevel, LogicLevel level)
		{
			// v17.360.13 LogicCombatItemData::isUnlockedForProductionHouseLevel (0x100A0C484)
			if (level != null && IsEnableByCalendar() && level.GetCalendar().IsCombatItemLockedByCalendarEvent(this, level))
			{
				return false;
			}

			if (i_unlockByTownHall >= 0)
			{
				return houseLevel >= 0 && level != null && level.GetTownHallLevel(GetVillageType()) >= i_unlockByTownHall;
			}

			if (IsEnabledBySuperLicence() && GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
			{
				return true;
			}

			int requiredLevel = GetRequiredProductionHouseLevel();
			return requiredLevel != -1 && requiredLevel <= houseLevel;
		}

		public bool IsEnabledBySuperLicence() =>
			GetBooleanValue("EnabledBySuperLicence", 0);

		/// <summary>The running event may boost one unit, which its players use without having unlocked it.</summary>
		public bool IsEnabledByEvent(LogicAvatar avatar) =>
			avatar.GetVariableByName("ProgressTrackEventBoostedTroop1") == GetGlobalID();

		/// <summary>0 for troops, 1 for spells, 3 for siege machines.</summary>
		public int GetProductionQueueType() =>
			GetUnitOfType() == 3 ? 3 : GetCombatItemType();

		public LogicBuildingData GetProductionHouseData() =>
			m_productionBuildingData;

		public virtual bool IsUnderground() =>
			false;

		public int GetHousingSpace() =>
			i_housingSpace;

		public int GetUpgradeLevelByTownHall(int townHallLevel)
		{
			int levelCount = m_upgradeLevelCount;

			if (levelCount >= 2)
			{
				int index = 1;

				while (townHallLevel + 1 >= ai_upgradeLevelByTownHall[index])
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

			while (count < m_upgradeLevelCount && ai_laboratoryLevel[count] <= laboratoryLevel)
			{
				count += 1;
			}

			return count - 1;
		}

		public bool UseUpgradeLevelByTownHall() =>
			ai_upgradeLevelByTownHall[0] > 0;

		public int GetTrainingTime(int index, LogicLevel level)
		{
			int trainingTime = ai_trainingTime[index];

			if (level.GetComponentManagerById(0).AllProductionBuildingsUpgrading(m_productionBuildingData))
			{
				trainingTime += LogicDataTables.GetGlobals().GetUpgradingProductionBuildingSlowdownPercentage() * trainingTime / 100;
			}

			trainingTime = level.GetProgressTrackEventManager().ScaleTrainingTime(this, trainingTime);
			return LogicGamePlayUtil.CalcTroopTrainingTimeWithDiscounts(trainingTime, level, this, index);
		}

		public bool IsProductionEnabled() =>
			b_productionEnabled;

		public override bool IsEnableByCalendar() =>
			b_enableByCalendar;

		public virtual int GetCombatItemType() =>
			-1;

		public int GetHealerWeight() =>
			i_healerWeight;
	}
}