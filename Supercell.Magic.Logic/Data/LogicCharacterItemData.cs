namespace Supercell.Magic.Logic.Data
{
    using System;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCharacterItemData (character_items): a piece of hero equipment.</summary>
    public class LogicCharacterItemData : LogicData
    {
        private readonly LogicArrayList<LogicCharacterData> m_allowedCharacters;

        private int m_rarity; // 0 common, 1 epic, 2 legendary
        private bool m_claimable;
        private int m_diamondValue;
        private int m_upgradeLevelCount;
        private int[] m_requiredBlacksmithLevel;
        private int[] m_requiredCharacterLevel;
        private LogicArrayList<LogicArrayList<LogicResourceData>> m_upgradeResources;
        private LogicArrayList<LogicArrayList<int>> m_upgradeCosts;
        private int[] m_speed;
        private int[] m_hitPoints;
        private int[] m_attackRange;
        private int[] m_attackSpeedPercentage;
        private int[] m_dps;
        private int[] m_healOnActivation;
        private int[] m_strengthWeight;
        private LogicData[] m_value408;

        private LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> m_mainAbilities;
        private LogicArrayList<LogicArrayList<int>> m_mainAbilityLevels;
        private LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> m_extraAbilities;
        private LogicArrayList<LogicArrayList<int>> m_extraAbilityLevels;

        public LogicCharacterItemData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_allowedCharacters = new LogicArrayList<LogicCharacterData>();
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            foreach (string name in this.GetValue("AllowedCharacters", 0).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                LogicData character = LogicDataTables.GetTable(LogicDataType.HERO).GetDataByName(name, null) ??
                                      LogicDataTables.GetTable(LogicDataType.CHARACTER).GetDataByName(name, null) ??
                                      LogicDataTables.GetTable(LogicDataType.PET).GetDataByName(name, this);

                if (character != null)
                {
                    this.m_allowedCharacters.Add((LogicCharacterData) character);
                }
            }

            string rarity = this.GetValue("Rarity", 0);
            this.m_rarity = string.Equals("LEGENDARY", rarity, StringComparison.OrdinalIgnoreCase) ? 2 :
                            string.Equals("EPIC", rarity, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
            this.m_claimable = this.GetBooleanValue("Claimable", 0);
            this.m_diamondValue = this.GetIntegerValue("DiamondValue", 0);
            this.m_upgradeLevelCount = this.m_row.GetBiggestArraySize();
            this.m_requiredBlacksmithLevel = this.GetIntegerValues("RequiredBlacksmithLevel");
            this.m_requiredCharacterLevel = this.GetIntegerValues("RequiredCharacterLevel");
            this.m_speed = this.GetIntegerValues("Speed");
            this.m_hitPoints = this.GetIntegerValues("HitPoints");
            this.m_attackRange = this.GetIntegerValues("AttackRange");
            this.m_attackSpeedPercentage = this.GetIntegerValues("AttackSpeedPercentage");
            this.m_dps = this.GetIntegerValues("DPS");
            this.m_healOnActivation = this.GetIntegerValues("HealOnActivation");
            this.m_strengthWeight = this.GetIntegerValues("StrengthWeight");

            this.LoadAbilities("MainAbilities", "MainAbilityLevels", out this.m_mainAbilities, out this.m_mainAbilityLevels);
            this.LoadAbilities("ExtraAbilities", "ExtraAbilityLevels", out this.m_extraAbilities, out this.m_extraAbilityLevels);

            // 0x1009F6BE4. A price change can reuse the previous list of resource types.
            int size = this.GetArraySize("UpgradeCosts");

            this.m_upgradeResources = new LogicArrayList<LogicArrayList<LogicResourceData>>(size);
            this.m_upgradeCosts = new LogicArrayList<LogicArrayList<int>>(size);

            for (int i = 0; i < size; i++)
            {
                string upgradeResources = this.GetClampedValue("UpgradeResources", i);

                if (string.IsNullOrEmpty(upgradeResources))
                {
                    this.m_upgradeResources.Add(null);
                    this.m_upgradeCosts.Add(null);
                    continue;
                }

                string[] resourceNames = upgradeResources.Split(';', StringSplitOptions.TrimEntries);
                string[] costs = this.GetClampedValue("UpgradeCosts", i).Split(';', StringSplitOptions.TrimEntries);

                if (resourceNames.Length != costs.Length)
                {
                    Debugger.Error("LogicCharacterItemData::createReferencesCustom - Upgrade resource count doesn't match upgrade cost count");
                }

                LogicArrayList<LogicResourceData> resourceArray = new LogicArrayList<LogicResourceData>(resourceNames.Length);
                LogicArrayList<int> costArray = new LogicArrayList<int>(costs.Length);

                for (int j = 0; j < resourceNames.Length; j++)
                {
                    resourceArray.Add(LogicDataTables.GetResourceByName(resourceNames[j], this));
                }

                for (int j = 0; j < costs.Length; j++)
                {
                    costArray.Add(LogicStringUtil.ConvertToInt(costs[j]));
                }

                this.m_upgradeResources.Add(resourceArray);
                this.m_upgradeCosts.Add(costArray);
            }

            if (this.m_row.GetColumnIndexByName("PreviewScenario") >= 0)
            {
                int count = this.GetArraySize("PreviewScenario");
                this.m_value408 = new LogicData[this.m_upgradeLevelCount];
                LogicData preview = null;

                for (int i = 0; i < this.m_upgradeLevelCount; i++)
                {
                    if (i < count)
                    {
                        string name = this.GetValue("PreviewScenario", i);

                        if (name.Length > 0)
                        {
                            preview = LogicDataTables.GetPreviewScenarioByName(name, this);
                        }
                    }

                    this.m_value408[i] = preview;
                }
            }

            this.ParseStatBars();
        }

        private void LoadAbilities(string abilityColumn, string levelColumn, out LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> abilities,
                                   out LogicArrayList<LogicArrayList<int>> abilityLevels)
        {
            int count = LogicMath.Max(this.GetArraySize(abilityColumn), this.GetArraySize(levelColumn));

            abilities = new LogicArrayList<LogicArrayList<LogicSpecialAbilityData>>(count);
            abilityLevels = new LogicArrayList<LogicArrayList<int>>(count);

            for (int i = 0; i < count; i++)
            {
                string[] names = this.GetClampedValue(abilityColumn, i).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                string[] levels = this.GetClampedValue(levelColumn, i).Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (names.Length == 0)
                {
                    abilities.Add(null);
                    abilityLevels.Add(null);
                    continue;
                }

                Debugger.DoAssert(names.Length == levels.Length, "LogicCharacterItemData::createReferencesCustom - Ability count doesn't match level count");

                LogicArrayList<LogicSpecialAbilityData> abilityArray = new LogicArrayList<LogicSpecialAbilityData>(names.Length);
                LogicArrayList<int> levelArray = new LogicArrayList<int>(names.Length);

                for (int j = 0; j < names.Length; j++)
                {
                    abilityArray.Add(LogicDataTables.GetSpecialAbilityByName(names[j], this));
                    levelArray.Add(LogicStringUtil.ConvertToInt(levels[j]) - 1);
                }

                abilities.Add(abilityArray);
                abilityLevels.Add(levelArray);
            }
        }

        private int[] GetIntegerValues(string column)
        {
            int[] values = new int[this.GetArraySize(column)];

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = this.GetIntegerValue(column, i);
            }

            return values;
        }

        private static int GetLastFoundValueForIndex(int index, int[] values)
        {
            return values.Length != 0 ? values[LogicMath.Min(index, values.Length - 1)] : 0;
        }

        private static LogicArrayList<LogicSpecialAbilityData> GetLastFoundAbilityArrayForIndex(int index, LogicArrayList<LogicArrayList<LogicSpecialAbilityData>> values)
        {
            return values.Size() != 0 ? values[LogicMath.Min(index, values.Size() - 1)] : null;
        }

        private static LogicArrayList<int> GetLastFoundValueArrayForIndex(int index, LogicArrayList<LogicArrayList<int>> values)
        {
            return values.Size() != 0 ? values[LogicMath.Min(index, values.Size() - 1)] : null;
        }

        public bool IsAllowedForCharacter(LogicCharacterData data)
        {
            return this.m_allowedCharacters.IndexOf(data) != -1;
        }

        public LogicArrayList<LogicCharacterData> GetAllowedCharacters()
        {
            return this.m_allowedCharacters;
        }

        /// <summary>The player has to win the item first. Other items come with a level of the blacksmith.</summary>
        public bool IsClaimable()
        {
            return this.m_claimable;
        }

        public int GetRarity()
        {
            return this.m_rarity;
        }

        public int GetDiamondValue()
        {
            return this.m_diamondValue;
        }

        public int GetUpgradeLevelCount()
        {
            return this.m_upgradeLevelCount;
        }

        public int GetRequiredBlacksmithLevel(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_requiredBlacksmithLevel);
        }

        /// <summary>-1 when the blacksmith cannot even make the first level.</summary>
        public int GetMaxUpgradeLevelForBlacksmithLevel(int blacksmithLevel)
        {
            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                if (this.GetRequiredBlacksmithLevel(i) - 1 > blacksmithLevel)
                {
                    return i - 1;
                }
            }

            return this.m_upgradeLevelCount - 1;
        }

        public int GetRequiredCharacterLevel(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_requiredCharacterLevel);
        }

        /// <summary>null when the item cannot be upgraded from this level.</summary>
        public LogicArrayList<LogicResourceData> GetUpgradeResources(int upgradeLevel)
        {
            return this.m_upgradeResources.Size() != 0 ? this.m_upgradeResources[LogicMath.Min(upgradeLevel, this.m_upgradeResources.Size() - 1)] : null;
        }

        /// <summary>One price for each of <see cref="GetUpgradeResources" />.</summary>
        public LogicArrayList<int> GetUpgradeCosts(int upgradeLevel)
        {
            return this.m_upgradeCosts.Size() != 0 ? this.m_upgradeCosts[LogicMath.Min(upgradeLevel, this.m_upgradeCosts.Size() - 1)] : null;
        }

        public int GetSpeed(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_speed);
        }

        public int GetHitPoints(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_hitPoints);
        }

        public int GetAttackRange(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_attackRange);
        }

        public int GetAttackSpeedPercentage(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_attackSpeedPercentage);
        }

        public int GetDPS(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_dps);
        }

        public int GetHealOnActivation(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_healOnActivation);
        }

        public int GetStrengthWeight(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueForIndex(upgradeLevel, this.m_strengthWeight);
        }

        public LogicArrayList<LogicSpecialAbilityData> GetMainAbilities(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundAbilityArrayForIndex(upgradeLevel, this.m_mainAbilities);
        }

        public LogicArrayList<int> GetMainAbilityLevels(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueArrayForIndex(upgradeLevel, this.m_mainAbilityLevels);
        }

        public LogicArrayList<LogicSpecialAbilityData> GetExtraAbilities(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundAbilityArrayForIndex(upgradeLevel, this.m_extraAbilities);
        }

        public LogicArrayList<int> GetExtraAbilityLevels(int upgradeLevel)
        {
            return LogicCharacterItemData.GetLastFoundValueArrayForIndex(upgradeLevel, this.m_extraAbilityLevels);
        }
    }
}
