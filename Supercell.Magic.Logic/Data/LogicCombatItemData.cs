namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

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

            int size = this.m_upgradeLevelCount = this.m_row.GetBiggestArraySize();

            this.m_upgradeLevelByTownHall = new int[size];
            this.m_upgradeTime = new int[size];
            this.m_upgradeCost = new int[size];
            this.m_trainingTime = new int[size];
            this.m_laboratoryLevel = new int[size];

            this.m_upgradeResourceData = new LogicResourceData[size];

            for (int i = 0; i < size; i++)
            {
                this.m_upgradeLevelByTownHall[i] = this.GetClampedIntegerValue("UpgradeLevelByTH", i);
                this.m_upgradeTime[i] = 3600 * this.GetIntegerValue("UpgradeTimeH", i) + 60 * this.GetIntegerValue("UpgradeTimeM", i);
                this.m_upgradeCost[i] = this.GetClampedIntegerValue("UpgradeCost", i);
                this.m_trainingTime[i] = this.GetClampedIntegerValue("TrainingTime", i);
                this.m_laboratoryLevel[i] = this.GetClampedIntegerValue("LaboratoryLevel", i) - 1;

                this.m_upgradeResourceData[i] = LogicDataTables.GetResourceByName(this.GetClampedValue("UpgradeResource", i), this);

                if (this.m_upgradeResourceData[i] == null && this.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                {
                    // v14+: event/temporary/capital units may omit UpgradeResource
                    this.m_upgradeResourceData[i] = LogicDataTables.GetElixirData();
                }
            }

            if (this.GetName().Equals("Barbarian2"))
            {
                if (this.m_upgradeTime[0] == 0)
                {
                    this.m_upgradeTime[0] = 30;
                }
            }

            this.m_housingSpace = this.GetIntegerValue("HousingSpace", 0);
            this.m_productionEnabled = !this.GetBooleanValue("DisableProduction", 0);
            this.m_enableByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);
            this.m_productionBuildingData = LogicDataTables.GetBuildingByName(this.GetValue("ProductionBuilding", 0), this);
            this.m_unlockByTownHall = this.GetIntegerValue("UnlockByTH", 0) - 1;
            this.m_donateCost = LogicMath.Max(1, this.GetIntegerValue("DonateCost", 0));
            this.m_disableDonate = this.GetBooleanValue("DisableDonate", 0);

            // v17.360.13 LogicCombatItemData::createReferences (0x100A0BCFC): the rows that wait for a new troop.
            if (this.IsDeprecated())
            {
                this.m_productionEnabled = false;
                this.m_enableByCalendar = false;
                this.m_disableDonate = true;
            }

            this.m_healerWeight = this.GetIntegerValue("HealerWeight", 0);

            if (this.GetValue("HealerWeight", 0).Length == 0)
            {
                this.m_healerWeight = this.m_housingSpace;
            }
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();
            this.m_superLicence = null;
            if (!this.GetBooleanValue("EnabledBySuperLicence", 0))
                return;

            LogicDataTable licences = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
            for (int i = 0; licences != null && i < licences.GetItemCount(); i++)
            {
                LogicData licence = licences.GetItemAt(i);
                if (licence.GetValue("Replacement", 0) == this.GetName())
                {
                    this.m_superLicence = licence;
                    return;
                }
            }
        }

        internal int UnitLevelToPersistedLevel(int level)
        {
            if (level == -1 || this.m_superLicence == null)
                return level;

            int visualLevel = LogicMath.Max(0, this.GetIntegerValue("VisualLevel", 0) - 1);
            return LogicMath.Max(0, level - this.m_superLicence.GetIntegerValue("MinOriginalLevel", 0) + visualLevel);
        }

        internal int PersistedLevelToUnitLevel(int level)
        {
            if (level == -1 || this.m_superLicence == null)
                return level;

            int visualLevel = LogicMath.Max(0, this.GetIntegerValue("VisualLevel", 0) - 1);
            return level + this.m_superLicence.GetIntegerValue("MinOriginalLevel", 0) - visualLevel;
        }

        public bool IsDonationDisabled()
        {
            return this.m_disableDonate;
        }

        public bool CanBeDonated()
        {
            // v17.360.13 LogicCombatItemData::canBeDonated (0x100A0C88C)
            return !this.m_disableDonate && !this.IsEnableByCalendar() && this.IsProductionEnabled() && !(this is LogicCharacterData characterData && characterData.IsSecondaryTroop());
        }

        /// <summary>A clan castle takes troops from at most four laboratory levels above its own.</summary>
        public bool DisallowDonation(int upgLevel, int allianceCastleLevel)
        {
            if (this.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                return this.GetMaxDonationLevel(allianceCastleLevel) < 1;
            }

            LogicCombatItemData data = this;
            int level = upgLevel;

            if (this.m_superLicence != null)
            {
                data = (LogicCombatItemData) LogicDataTables.GetTable(this.GetDataType()).GetDataByName(this.m_superLicence.GetValue("Original", 0), this);
                level = upgLevel + this.m_superLicence.GetIntegerValue("MinOriginalLevel", 0);
            }

            return data.GetRequiredLaboratoryLevel(level) - 4 > allianceCastleLevel;
        }

        /// <summary>The highest level that a clan castle of this level accepts.</summary>
        public int GetMaxDonationLevel(int allianceCastleLevel)
        {
            if (this.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                int requiredTownHallLevel = this.m_productionBuildingData.GetRequiredTownHallLevel(this.GetRequiredProductionHouseLevel());

                return allianceCastleLevel + 6 < requiredTownHallLevel
                    ? 0
                    : LogicMath.Min(allianceCastleLevel - requiredTownHallLevel + 7, this.m_upgradeLevelCount - 1);
            }

            LogicSuperLicenceData licence = this.IsEnabledBySuperLicence() ? LogicSuperLicenceData.FindLicenceGivingItem(this) : null;
            LogicCombatItemData data = licence != null ? licence.GetOriginal() : this;
            int originalLevelOffset = licence != null ? LogicMath.Max(0, this.GetIntegerValue("VisualLevel", 0) - 1) : 0;
            int level = 1;

            while (level < this.m_upgradeLevelCount && data.GetRequiredLaboratoryLevel(originalLevelOffset + level) - 4 <= allianceCastleLevel)
            {
                level += 1;
            }

            return level - 1;
        }

        public int GetVisualUpgradeLevel(int upgLevel)
        {
            int visualLevel = this.GetIntegerValue("VisualLevel", 0) - 1;

            if (upgLevel < 0)
            {
                return 0;
            }

            return visualLevel >= 0 && (this.m_villageType == 1 || this.IsEnabledBySuperLicence() || !this.IsProductionEnabled()) ? visualLevel + upgLevel : upgLevel;
        }

        public int GetMinDonationLevel()
        {
            return this.m_superLicence != null
                ? this.m_superLicence.GetIntegerValue("MinOriginalLevel", 0) - LogicMath.Max(0, this.GetIntegerValue("VisualLevel", 0) - 1)
                : 0;
        }

        public int GetDonateCost()
        {
            return this.m_donateCost;
        }

        public int GetUpgradeLevelCount()
        {
            return this.m_upgradeLevelCount;
        }

        public int GetUpgradeTime(int idx, LogicLevel level)
        {
            return this.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO
                ? LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(this.m_upgradeTime[idx], level, this, idx + 1)
                : LogicGamePlayUtil.CalcResearchTimeWithDiscounts(this.m_upgradeTime[idx], level, this, idx + 1);
        }

        public LogicResourceData GetUpgradeResource(int idx)
        {
            return this.m_upgradeResourceData[idx];
        }

        public int GetUpgradeCost(int idx, LogicLevel level)
        {
            return this.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO
                ? LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_upgradeCost[idx], level, this, idx + 1)
                : LogicGamePlayUtil.CalcResearchCostWithDiscounts(this.m_upgradeCost[idx], level, this, idx + 1);
        }

        public int GetUnitOfType()
        {
            return this.m_productionBuildingData != null ? this.m_productionBuildingData.GetProducesUnitsOfType() : 0;
        }

        public int GetUnlockByTownHall()
        {
            return this.m_unlockByTownHall;
        }

        public int GetRequiredLaboratoryLevel(int idx)
        {
            return this.m_laboratoryLevel[idx];
        }

        public virtual int GetRequiredProductionHouseLevel()
        {
            return 0;
        }

        public bool IsUnlockedForProductionHouseLevel(int houseLevel, LogicLevel level)
        {
            // v17.360.13 LogicCombatItemData::isUnlockedForProductionHouseLevel (0x100A0C484)
            if (level != null && this.IsEnableByCalendar() && level.GetCalendar().IsCombatItemLockedByCalendarEvent(this, level))
            {
                return false;
            }

            if (this.m_unlockByTownHall >= 0)
            {
                return houseLevel >= 0 && level != null && level.GetTownHallLevel(this.GetVillageType()) >= this.m_unlockByTownHall;
            }

            if (this.IsEnabledBySuperLicence() && this.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
            {
                return true;
            }

            int requiredLevel = this.GetRequiredProductionHouseLevel();
            return requiredLevel != -1 && requiredLevel <= houseLevel;
        }

        public bool IsEnabledBySuperLicence()
        {
            return this.GetBooleanValue("EnabledBySuperLicence", 0);
        }

        /// <summary>The running event may boost one unit, which its players use without having unlocked it.</summary>
        public bool IsEnabledByEvent(LogicAvatar avatar)
        {
            return avatar.GetVariableByName("ProgressTrackEventBoostedTroop1") == this.GetGlobalID();
        }

        /// <summary>0 for troops, 1 for spells, 3 for siege machines.</summary>
        public int GetProductionQueueType()
        {
            return this.GetUnitOfType() == 3 ? 3 : this.GetCombatItemType();
        }

        public LogicBuildingData GetProductionHouseData()
        {
            return this.m_productionBuildingData;
        }

        public virtual bool IsUnderground()
        {
            return false;
        }

        public int GetHousingSpace()
        {
            return this.m_housingSpace;
        }

        public int GetUpgradeLevelByTownHall(int townHallLevel)
        {
            int levelCount = this.m_upgradeLevelCount;

            if (levelCount >= 2)
            {
                int index = 1;

                while (townHallLevel + 1 >= this.m_upgradeLevelByTownHall[index])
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
            LogicBuildingData laboratoryData = this.m_villageType == 0 ? LogicDataTables.GetLaboratoryData() : LogicDataTables.GetLaboratoryVillage2Data();

            return this.GetMaxUpgradeLevelForLaboratoryLevel(laboratoryData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
        }

        public int GetMaxUpgradeLevelForLaboratoryLevel(int laboratoryLevel)
        {
            int count = 0;

            while (count < this.m_upgradeLevelCount && this.m_laboratoryLevel[count] <= laboratoryLevel)
            {
                count += 1;
            }

            return count - 1;
        }

        public bool UseUpgradeLevelByTownHall()
        {
            return this.m_upgradeLevelByTownHall[0] > 0;
        }

        public int GetTrainingTime(int index, LogicLevel level)
        {
            int trainingTime = this.m_trainingTime[index];

            if (level.GetComponentManagerById(0).AllProductionBuildingsUpgrading(this.m_productionBuildingData))
            {
                trainingTime += LogicDataTables.GetGlobals().GetUpgradingProductionBuildingSlowdownPercentage() * trainingTime / 100;
            }

            trainingTime = level.GetProgressTrackEventManager().ScaleTrainingTime(this, trainingTime);
            return LogicGamePlayUtil.CalcTroopTrainingTimeWithDiscounts(trainingTime, level, this, index);
        }

        public bool IsProductionEnabled()
        {
            return this.m_productionEnabled;
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enableByCalendar;
        }

        public virtual int GetCombatItemType()
        {
            return -1;
        }

        public int GetHealerWeight()
        {
            return this.m_healerWeight;
        }
    }
}
