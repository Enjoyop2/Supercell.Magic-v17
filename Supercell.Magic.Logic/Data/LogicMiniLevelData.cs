namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Util;

    public class LogicMiniLevelData : LogicData
    {
        private int m_levelCount;
        private int m_requiredTownHallLevel;
        private LogicBuildingData m_targetBuildingData;
        private LogicResourceData m_buildResourceData;

        private int[] m_priceDiscountPercentage;
        private int[] m_timeDiscountPercentage;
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
        private LogicArrayList<int>[] m_specialAbilityLevelBuff;

        public LogicMiniLevelData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicMiniLevelData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

            this.m_targetBuildingData = LogicDataTables.GetBuildingByName(this.GetValue("TargetBuilding", 0), this);
            this.m_buildResourceData = LogicDataTables.GetResourceByName(this.GetValue("BuildResource", 0), this);
            this.m_requiredTownHallLevel = this.GetIntegerValue("RequiredTownHallLevel", 0) - 1;
            this.m_levelCount = this.m_row.GetBiggestArraySize();
            this.m_priceDiscountPercentage = new int[this.m_levelCount];
            this.m_timeDiscountPercentage = new int[this.m_levelCount];
            this.m_upgradeCost = new int[this.m_levelCount];
            this.m_upgradeTime = new int[this.m_levelCount];
            this.m_maxStoredResource = new int[resourceTable.GetItemCount()][];

            for (int i = 0; i < this.m_levelCount; i++)
            {
                this.m_priceDiscountPercentage[i] = this.GetClampedIntegerValue("PriceDiscountPercentage", i);
                this.m_timeDiscountPercentage[i] = this.GetClampedIntegerValue("TimeDiscountPercentage", i);
                this.m_upgradeCost[i] = this.GetClampedIntegerValue("BuildCost", i);
                this.m_upgradeTime[i] = 86400 * this.GetClampedIntegerValue("BuildTimeD", i) +
                                        3600 * this.GetClampedIntegerValue("BuildTimeH", i) +
                                        60 * this.GetClampedIntegerValue("BuildTimeM", i) +
                                        this.GetClampedIntegerValue("BuildTimeS", i);
            }

            this.m_strengthWeight = this.LoadStat("StrengthWeight");
            this.m_resourcePer100Hours = this.LoadStat("ResourcePer100Hours");
            this.m_resourceMax = this.LoadStat("ResourceMax");
            this.m_hitpoints = this.LoadStat("Hitpoints");
            this.m_dps = this.LoadStat("DPS");
            this.m_dpsLv2 = this.LoadStat("DPSLv2");
            this.m_dpsLv3 = this.LoadStat("DPSLv3");
            this.m_altDps = this.LoadStat("AltDPS", "DPS");
            this.m_projectileSpellDamageBoost = new int[this.m_levelCount];

            for (int i = 0; i < this.m_levelCount; i++)
            {
                this.m_projectileSpellDamageBoost[i] = this.GetClampedIntegerValue("ProjectileSpellDamageBoost", i);
            }

            this.m_specialAbilityLevelBuff = new LogicArrayList<int>[this.m_levelCount];

            for (int i = 0; i < this.m_levelCount; i++)
            {
                string levelBuff = this.GetClampedValue("SpecialAbilityLevelBuff", i);
                this.m_specialAbilityLevelBuff[i] = new LogicArrayList<int>();

                if (levelBuff.Length > 0)
                {
                    foreach (string value in levelBuff.Split(';'))
                    {
                        this.m_specialAbilityLevelBuff[i].Add(value.Length > 0 ? int.Parse(value) : 0);
                    }
                }
            }

            for (int i = 0; i < resourceTable.GetItemCount(); i++)
            {
                this.m_maxStoredResource[i] = this.LoadStat("MaxStored" + resourceTable.GetItemAt(i).GetName());
            }

            for (int i = 0; i < this.m_levelCount; i++)
            {
                if (this.m_priceDiscountPercentage[i] >= 1)
                {
                    int price = this.m_upgradeCost[i] * (100 - this.m_priceDiscountPercentage[i]);
                    int step = 250000;

                    if (this.m_buildResourceData.GetName() == "DarkElixir")
                        step = 10000;
                    else if (price >= 1000000100)
                        step = 1000000;
                    else if (price >= 500000000)
                        step = 500000;

                    this.m_upgradeCost[i] = step * ((price / 100 + step / 2) / step);
                }

                if (this.m_timeDiscountPercentage[i] >= 1)
                {
                    int time = this.m_upgradeTime[i] * (100 - this.m_timeDiscountPercentage[i]);
                    int step = time >= 8640100 ? 3600 : 1800;

                    this.m_upgradeTime[i] = step * ((time / 100 + step / 2) / step);
                }
            }
        }

        // Missing values use the default column, then the previous level.
        private int[] LoadStat(string column, string defaultColumn = null)
        {
            int[] values = new int[this.m_levelCount];

            for (int i = 0; i < this.m_levelCount; i++)
            {
                values[i] = this.GetClampedIntegerValue(column, i);

                if (values[i] == 0 && defaultColumn != null)
                {
                    values[i] = this.GetClampedIntegerValue(defaultColumn, i);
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
            return this.m_levelCount;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTownHallLevel;
        }

        public LogicResourceData GetBuildResource()
        {
            return this.m_buildResourceData;
        }

        public int GetUpgradeCost(int level, LogicLevel logicLevel)
        {
            return LogicGamePlayUtil.CalcBuildingCostWithDiscounts(this.m_upgradeCost[level], logicLevel, this.m_targetBuildingData, level + this.m_requiredTownHallLevel + 1);
        }

        public int GetUpgradeTime(int level, LogicLevel logicLevel)
        {
            return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(this.m_upgradeTime[level], logicLevel, this.m_targetBuildingData, level + this.m_requiredTownHallLevel + 1);
        }

        public int GetStrengthWeight(int level)
        {
            return this.m_strengthWeight[level];
        }

        public int GetMaxStoredResourceBuff(int level, LogicResourceData data)
        {
            return this.m_maxStoredResource[data.GetInstanceID()][level];
        }

        public int GetResourcePer100Hours(int level)
        {
            return this.m_resourcePer100Hours[level];
        }

        public int GetResourceMax(int level)
        {
            return this.m_resourceMax[level];
        }

        public int GetHitpoints(int level)
        {
            return this.m_hitpoints[level];
        }

        public int GetDPS(int level)
        {
            return this.m_dps[level];
        }

        public int GetDPSLv2(int level)
        {
            return this.m_dpsLv2[level];
        }

        public int GetDPSLv3(int level)
        {
            return this.m_dpsLv3[level];
        }

        public int GetAltDPS(int level)
        {
            return this.m_altDps[level];
        }

        public int GetProjectileSpellDamageBoost(int level)
        {
            return this.m_projectileSpellDamageBoost[level];
        }

        public bool HasSpecialAbilityLevelBuff(int level)
        {
            return level >= 0 && level < this.m_levelCount && this.m_specialAbilityLevelBuff[level].Size() > 0;
        }

        public int GetSpecialAbilityLevelBuff(int level, int index)
        {
            return index < this.m_specialAbilityLevelBuff[level].Size() ? this.m_specialAbilityLevelBuff[level][index] : 0;
        }

        public int GetPriceDiscountPercentage(int index) => this.m_priceDiscountPercentage[index];
        public int GetTimeDiscountPercentage(int index) => this.m_timeDiscountPercentage[index];
    }
}
