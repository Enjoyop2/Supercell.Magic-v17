namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public partial class LogicNpcData : LogicData
    {
        public const int TYPE_CLASSIC = 0;
        public const int TYPE_CHALLENGE = 1;
        public const int TYPE_TUTORIAL = 2;
        public const int TYPE_TROOP_INTRO = 3;
        public const int TYPE_EVENT_SLOT = 4;

        private const int GEAR_COUNT = 2; // per hero

        private string m_mapInstanceName;
        private string m_levelFile;
        private string m_playerName;
        private string m_allianceName;
        private string m_tutorialInfoTID;

        private int m_type;
        private int m_villageType;
        private int m_tutorialUnlockTownHallLevel;
        private int m_tutorialTownHallLevel;
        private int m_minRecommendedTownHallLevel;
        private int m_expLevel;
        private int m_goldCount;
        private int m_elixirCount;
        private int m_darkElixirCount;
        private int m_allianceBadge;
        private int m_attackTimeSeconds;
        private bool m_allowSpecialBuildings;
        private bool m_directHeroControls;
        private bool m_heroAutoAbilityStepDisabled;

        private bool m_alwaysUnlocked;
        private bool m_singlePlayer;
        private bool m_useFullMapSize;

        private LogicCapitalDistrictData m_capitalDistrict;

        private readonly LogicArrayList<LogicNpcData> m_dependencies;
        private readonly LogicArrayList<LogicDataSlot> m_unitCount;
        private readonly LogicArrayList<LogicUnitSlot> m_allianceUnitCount;
        private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyUnits;
        private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyAllianceUnits;
        private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyPets; // the count is the global ID of the hero
        private readonly LogicArrayList<LogicUnitSlot> m_fixedArmyGear; // the data is the hero, the count the global ID of the item
        private readonly LogicArrayList<LogicSkinData> m_fixedArmySkins;
        private readonly LogicArrayList<LogicDataSlot> m_defendingHeroLevels;
        private readonly LogicArrayList<LogicSkinData> m_defendingHeroSkins;
        private readonly LogicArrayList<LogicData> m_deploySteps;
        private readonly LogicArrayList<LogicVillageBackgroundData> m_villageBackgrounds;

        public LogicNpcData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_dependencies = new LogicArrayList<LogicNpcData>();
            this.m_unitCount = new LogicArrayList<LogicDataSlot>();
            this.m_allianceUnitCount = new LogicArrayList<LogicUnitSlot>();
            this.m_fixedArmyUnits = new LogicArrayList<LogicUnitSlot>();
            this.m_fixedArmyAllianceUnits = new LogicArrayList<LogicUnitSlot>();
            this.m_fixedArmyPets = new LogicArrayList<LogicUnitSlot>();
            this.m_fixedArmyGear = new LogicArrayList<LogicUnitSlot>();
            this.m_fixedArmySkins = new LogicArrayList<LogicSkinData>();
            this.m_defendingHeroLevels = new LogicArrayList<LogicDataSlot>();
            this.m_defendingHeroSkins = new LogicArrayList<LogicSkinData>();
            this.m_deploySteps = new LogicArrayList<LogicData>();
            this.m_villageBackgrounds = new LogicArrayList<LogicVillageBackgroundData>();
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_type = this.ParseType(this.GetValue("Type", 0));

            if (this.m_type == LogicNpcData.TYPE_EVENT_SLOT)
            {
                this.m_singlePlayer = true;
                return;
            }

            this.m_capitalDistrict = LogicCapitalDistrictData.GetDistrictByName(this.GetValue("CapitalDistrict", 0), this);
            this.m_villageType = this.GetIntegerValue("VillageType", 0);
            this.m_heroAutoAbilityStepDisabled = this.GetBooleanValue("HERO_AUTO_ABILITY_STEP_DISABLED", 0);
            this.m_tutorialInfoTID = this.GetValue("TutorialInfoTID", 0);
            this.m_useFullMapSize = this.GetBooleanValue("UseFullMapSize", 0);
            this.m_alwaysUnlocked = this.GetBooleanValue("AlwaysUnlocked", 0);
            this.m_mapInstanceName = this.GetValue("MapInstanceName", 0);
            this.m_expLevel = this.GetIntegerValue("ExpLevel", 0);
            this.m_levelFile = this.GetValue("LevelFile", 0);
            this.m_goldCount = this.GetIntegerValue("Gold", 0);
            this.m_elixirCount = this.GetIntegerValue("Elixir", 0);
            this.m_darkElixirCount = this.GetIntegerValue("DarkElixir", 0);
            this.m_tutorialUnlockTownHallLevel = this.GetIntegerValue("TutorialUnlockTHLevel", 0);

            if (this.m_type != LogicNpcData.TYPE_TUTORIAL && this.m_tutorialUnlockTownHallLevel >= 1)
            {
                Debugger.Warning("Only tutorial npc maps can have TH unlock level.");
            }

            this.m_tutorialTownHallLevel = this.GetIntegerValue("TutorialTHLevel", 0);

            if (this.m_type == LogicNpcData.TYPE_CLASSIC && this.m_tutorialTownHallLevel >= 1)
            {
                Debugger.Warning("Classic NPC maps cannot have TH level.");
            }

            this.m_playerName = this.GetValue("PlayerName", 0);
            this.m_allianceName = this.GetValue("AllianceName", 0);
            this.m_allianceBadge = this.m_allianceName.Length != 0 ? this.GetIntegerValue("AllianceBadge", 0) : -1;

            int mapDependencySize = this.GetArraySize("MapDependencies");

            for (int i = 0; i < mapDependencySize; i++)
            {
                LogicNpcData data = LogicDataTables.GetNpcByName(this.GetValue("MapDependencies", i), this);

                if (data != null)
                {
                    this.m_dependencies.Add(data);
                }
            }

            int unitCountSize = this.GetArraySize("UnitType");

            if (unitCountSize > 0)
            {
                this.m_unitCount.EnsureCapacity(unitCountSize);

                for (int i = 0; i < unitCountSize; i++)
                {
                    int count = this.GetIntegerValue("UnitCount", i);

                    if (count > 0)
                    {
                        this.m_unitCount.Add(new LogicDataSlot(LogicDataTables.GetCharacterByName(this.GetValue("UnitType", i), this), count));
                    }
                }
            }

            int deployStepSize = this.GetArraySize("DeploySteps");

            for (int i = 0; i < deployStepSize; i++)
            {
                LogicData data = LogicDataTables.GetTable(LogicDataType.DEPLOY_STEP)?.GetDataByName(this.GetValue("DeploySteps", i), this);

                if (data != null)
                {
                    this.m_deploySteps.Add(data);
                }
            }

            this.m_singlePlayer = this.GetBooleanValue("SinglePlayer", 0);
            this.m_minRecommendedTownHallLevel = LogicMath.Max(this.GetIntegerValue("minRecommendedTHLevel", 0), 1) - 1;

            int villageBackgroundSize = this.GetArraySize("VillageBackground");

            for (int i = 0; i < villageBackgroundSize; i++)
            {
                LogicData data = LogicDataTables.GetDataById(this.GetIntegerValue("VillageBackground", i), LogicDataType.VILLAGE_BACKGROUND);

                if (data == null)
                {
                    break;
                }

                this.m_villageBackgrounds.Add((LogicVillageBackgroundData) data);
            }

            this.m_attackTimeSeconds = this.GetIntegerValue("AttackTimeSeconds", 0);
            this.m_directHeroControls = this.GetBooleanValue("DirectHeroControls", 0);
            this.m_allowSpecialBuildings = this.GetBooleanValue("AllowSpecialBuildings", 0);
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            if (this.m_type == LogicNpcData.TYPE_EVENT_SLOT)
            {
                return;
            }

            if (this.m_villageType == 0 && this.m_capitalDistrict == null)
            {
                int allianceUnitSize = this.GetArraySize("AllianceUnitType");

                for (int i = 0; i < allianceUnitSize; i++)
                {
                    LogicCharacterData data = LogicDataTables.GetCharacterByName(this.GetValue("AllianceUnitType", i), this);
                    int level = this.GetIntegerValue("AllianceUnitLevel", i) - 1;
                    int count = this.GetIntegerValue("AllianceUnitCount", i);

                    if (data.IsEnabledBySuperLicence())
                    {
                        level -= data.GetVisualUpgradeLevel(0);
                    }

                    if (count >= 1)
                    {
                        this.m_allianceUnitCount.Add(new LogicUnitSlot(data, level, count));
                    }
                }
            }

            int fixedArmySize = this.GetArraySize("FixedArmyUnitType");

            for (int i = 0; i < 2 * fixedArmySize; i++)
            {
                // The own units come first, then those of the clan castle.
                bool alliance = i >= fixedArmySize;
                int index = i % fixedArmySize;

                if (this.GetBooleanValue("FixedArmyUnitAlliance", index) != alliance)
                {
                    continue;
                }

                string name = this.GetValue("FixedArmyUnitType", index);
                LogicCombatItemData data = (LogicCombatItemData)
                    (LogicDataTables.GetTable(this.m_capitalDistrict != null ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER).GetDataByName(name, null) ??
                     LogicDataTables.GetTable(this.m_capitalDistrict != null ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL).GetDataByName(name, null) ??
                     LogicDataTables.GetHeroByName(name, null));

                if (data == null)
                {
                    Debugger.Warning(string.Format("npcs.csv - invalid {0}character: {1} row: {2}", this.m_capitalDistrict != null ? "capital " : string.Empty, name, this.GetName()));
                    continue;
                }

                int combatItemType = data.GetProductionQueueType();
                int upgLevel = this.GetIntegerValue("FixedArmyUnitLevel", index) - 1;
                int unitCount = this.GetIntegerValue("FixedArmyUnitCountOrStage", index);
                int stage = 0;

                if (data.GetVillageType() == 1)
                {
                    upgLevel -= data.GetVisualUpgradeLevel(0);
                    stage = unitCount;
                    unitCount = combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ? 1 : ((LogicCharacterData) data).GetUnitsInCamp(upgLevel);
                }
                else if (data.IsEnabledBySuperLicence())
                {
                    upgLevel -= data.GetVisualUpgradeLevel(0);
                }

                if (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO || combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    if (alliance)
                    {
                        Debugger.Error("npcs.csv - fixed army alliance units includes: " + name);
                    }

                    if (unitCount >= 2)
                    {
                        Debugger.Warning("npcs.csv - multiple units not allowed. Unit name: " + name);
                        unitCount = 1;
                    }
                }

                if (this.m_villageType != data.GetVillageType())
                {
                    Debugger.Warning("npcs.csv - village type mismatch. Unit name: " + name);
                }

                if (unitCount < 1)
                {
                    continue;
                }

                (alliance ? this.m_fixedArmyAllianceUnits : this.m_fixedArmyUnits).Add(new LogicUnitSlot(data, upgLevel, data.GetVillageType() == 1 ? stage : unitCount));

                string petName = this.GetValue("FixedArmyUnitPet", index);

                if (petName.Length != 0)
                {
                    if (alliance)
                    {
                        Debugger.Warning("npcs.csv - Cannot assign pet to alliance unit: " + name);
                    }
                    else if (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                    {
                        LogicPetData petData = LogicDataTables.GetPetByName(petName, this);

                        if (petData == null)
                        {
                            Debugger.Error("npcs.csv - invalid pet: " + petName);
                        }

                        this.m_fixedArmyPets.Add(new LogicUnitSlot(petData, this.GetIntegerValue("FixedArmyUnitPetLevel", index) - 1, data.GetGlobalID()));
                    }
                    else
                    {
                        Debugger.Warning("npcs.csv - Pet can only be assigned to heroes: " + name);
                    }
                }

                int skinId = this.GetIntegerValue("FixedArmySkin", index);

                if (skinId != 0)
                {
                    if (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                    {
                        LogicData skinData = LogicDataTables.GetDataById(skinId, LogicDataType.SKIN);

                        if (skinData == null)
                        {
                            Debugger.Error("npcs.csv - invalid skin global id: " + skinId);
                        }

                        this.m_fixedArmySkins.Add((LogicSkinData) skinData);
                    }
                    else
                    {
                        Debugger.Warning("npcs.csv - Skin can only be assigned to heroes: " + name);
                    }
                }

                if (data.GetVillageType() != 0 || combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                {
                    continue;
                }

                LogicHeroData heroData = (LogicHeroData) data;
                bool hasGear = false;

                for (int j = 1; j <= LogicNpcData.GEAR_COUNT; j++)
                {
                    int gearId = this.GetIntegerValue("FixedArmyGear" + j, index);

                    if (gearId == 0)
                    {
                        if (hasGear)
                        {
                            Debugger.Error("npcs.csv - none or all gear pieces need to specified for hero " + heroData.GetName());
                        }

                        continue;
                    }

                    if (alliance)
                    {
                        Debugger.Warning("npcs.csv - Cannot assign gear to alliance unit: " + name);
                        continue;
                    }

                    LogicCharacterItemData gearData = (LogicCharacterItemData) LogicDataTables.GetDataById(gearId, LogicDataType.CHARACTER_ITEM);

                    if (gearData == null)
                    {
                        Debugger.Error("npcs.csv - invalid gear global id: " + gearId);
                    }

                    int gearLevel = this.GetIntegerValue(string.Format("FixedArmyGear{0}Level", j), index);

                    if (gearLevel < 1 || gearLevel > gearData.GetUpgradeLevelCount())
                    {
                        Debugger.Error(string.Format("npcs.csv - invalid gear level for {0}: {1}", gearData.GetName(), gearLevel));
                    }

                    if (!gearData.IsAllowedForCharacter(heroData))
                    {
                        Debugger.Error(string.Format("npcs.csv - gear {0} not allowed for hero {1}", gearData.GetName(), heroData.GetName()));
                    }

                    this.m_fixedArmyGear.Add(new LogicUnitSlot(heroData, gearLevel - 1, gearId));
                    hasGear = true;
                }

                if (!hasGear)
                {
                    LogicDataTable gearTable = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
                    int missingGearCount = LogicNpcData.GEAR_COUNT;

                    for (int j = 0; j < gearTable.GetItemCount() && missingGearCount > 0; j++)
                    {
                        if (((LogicCharacterItemData) gearTable.GetItemAt(j)).IsAllowedForCharacter(heroData))
                        {
                            this.m_fixedArmyGear.Add(new LogicUnitSlot(heroData, heroData.GetMigrationGearLevel(upgLevel), gearTable.GetItemAt(j).GetGlobalID()));
                            missingGearCount -= 1;
                        }
                    }

                    if (missingGearCount > 0)
                    {
                        Debugger.Error(string.Format("character_items.csv - unable to find {0} default pieces of gear for hero: {1}", LogicNpcData.GEAR_COUNT, heroData.GetName()));
                    }
                }
            }

            for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) this.m_fixedArmyUnits[i].GetData();

                if (data.IsEnabledBySuperLicence())
                {
                    LogicCombatItemData originalData = LogicSuperLicenceData.FindLicenceGivingItem(data).GetOriginal();
                    int originalLevel = this.m_fixedArmyUnits[i].GetLevel() + data.GetVisualUpgradeLevel(0);

                    for (int j = 0; j < this.m_fixedArmyUnits.Size(); j++)
                    {
                        if (this.m_fixedArmyUnits[j].GetData() == originalData && this.m_fixedArmyUnits[j].GetLevel() != originalLevel)
                        {
                            Debugger.Error("npcs.csv - attacker army contains both super troop and original troop with different levels");
                        }
                    }
                }
            }

            int defendingHeroSize = this.GetArraySize("DefendingHero");

            for (int i = 0; i < defendingHeroSize; i++)
            {
                LogicHeroData heroData = LogicDataTables.GetHeroByName(this.GetValue("DefendingHero", i), this);
                int level = this.GetIntegerValue("DefendingHeroLevel", i);

                if (level < 1 || level > heroData.GetUpgradeLevelCount())
                {
                    Debugger.Error(string.Format("npcs.csv - Incorrect defending hero unit level for {0} in NPC {1}, valid range: 1 - {2}",
                                                 heroData.GetName(), this.GetName(), heroData.GetUpgradeLevelCount()));
                }

                for (int j = 0; j < this.m_defendingHeroLevels.Size(); j++)
                {
                    if (this.m_defendingHeroLevels[j].GetData() == heroData)
                    {
                        Debugger.Error(string.Format("npcs.csv - Same defending heroes found twice from NPC {0} ({1})", this.GetName(), heroData.GetName()));
                    }
                }

                this.m_defendingHeroLevels.Add(new LogicDataSlot(heroData, level - 1));
                this.m_defendingHeroSkins.Add((LogicSkinData) LogicDataTables.GetDataById(this.GetIntegerValue("DefendingHeroSkin", i), LogicDataType.SKIN));
            }
        }

        public LogicArrayList<LogicDataSlot> GetClonedUnits()
        {
            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < this.m_unitCount.Size(); i++)
            {
                units.Add(this.m_unitCount[i].Clone());
            }

            return units;
        }

        public LogicArrayList<LogicUnitSlot> GetClonedAllianceUnits()
        {
            return LogicUnitSlot.CloneArray(this.m_allianceUnitCount);
        }

        /// <summary>The army that this NPC gives to the player, null without one.</summary>
        public LogicArrayList<LogicUnitSlot> GetClonedFixedArmyUnits()
        {
            return this.m_fixedArmyUnits.Size() != 0 ? LogicUnitSlot.CloneArray(this.m_fixedArmyUnits) : null;
        }

        /// <summary>The clan castle troops and spells of the fixed army, null without any.</summary>
        public LogicArrayList<LogicUnitSlot> GetClonedFixedArmyAllianceUnits()
        {
            return this.m_fixedArmyAllianceUnits.Size() != 0 ? LogicUnitSlot.CloneArray(this.m_fixedArmyAllianceUnits) : null;
        }

        public LogicArrayList<LogicDataSlot> GetClonedDefendingHeroLevels()
        {
            LogicArrayList<LogicDataSlot> levels = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < this.m_defendingHeroLevels.Size(); i++)
            {
                levels.Add(this.m_defendingHeroLevels[i].Clone());
            }

            return levels;
        }

        public LogicArrayList<LogicUnitSlot> GetFixedArmyPets()
        {
            return this.m_fixedArmyPets;
        }

        public LogicArrayList<LogicUnitSlot> GetFixedArmyGear()
        {
            return this.m_fixedArmyGear;
        }

        public LogicArrayList<LogicSkinData> GetFixedArmySkins()
        {
            return this.m_fixedArmySkins;
        }

        public LogicSkinData GetDefendingHeroSkin(int idx)
        {
            return this.m_defendingHeroSkins[idx];
        }

        public LogicData GetDeployStep(int idx)
        {
            return this.m_deploySteps[idx];
        }

        public int GetDeployStepCount()
        {
            return this.m_deploySteps.Size();
        }

        public LogicArrayList<LogicVillageBackgroundData> GetVillageBackgrounds()
        {
            return this.m_villageBackgrounds;
        }

        public bool IsUnlockedInMap(LogicClientAvatar avatar)
        {
            if (this.m_alwaysUnlocked)
            {
                return true;
            }

            if (string.IsNullOrEmpty(this.m_mapInstanceName))
            {
                return false;
            }

            if (this.m_dependencies.Size() == 0)
            {
                return true;
            }

            for (int i = 0; i < this.m_dependencies.Size(); i++)
            {
                if (avatar.GetNpcStars(this.m_dependencies[i]) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public int GetHighestMapDepth()
        {
            if (this.m_dependencies.Size() == 0)
            {
                return 0;
            }

            int depth = 0;

            for (int i = 0; i < this.m_dependencies.Size(); i++)
            {
                depth = LogicMath.Max(depth, this.m_dependencies[i].GetHighestMapDepth());
            }

            return depth + 1;
        }

        private int ParseType(string type)
        {
            switch (type)
            {
                case "":
                case "CLASSIC": return LogicNpcData.TYPE_CLASSIC;
                case "CHALLENGE": return LogicNpcData.TYPE_CHALLENGE;
                case "TUTORIAL": return LogicNpcData.TYPE_TUTORIAL;
                case "TROOP_INTRO": return LogicNpcData.TYPE_TROOP_INTRO;
                case "EVENT_SLOT": return LogicNpcData.TYPE_EVENT_SLOT;
                default:
                    Debugger.Warning(string.Format("Illegal map type {0}, NPC row {1}", type, this.GetName()));
                    return LogicNpcData.TYPE_CLASSIC;
            }
        }

        /// <summary>0 classic, 1 challenge, 2 tutorial, 3 troop introduction, 4 event slot.</summary>
        public int GetNpcType()
        {
            return this.m_type;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }

        /// <summary>2 an attack on goblins, 9 a duel against goblins in the Builder Base, 12 an attack on a capital district.</summary>
        public int GetMatchType()
        {
            if (this.m_capitalDistrict != null)
            {
                return 12;
            }

            return this.m_villageType != 0 ? 9 : 2;
        }

        public bool UseNpcGraphicsVariants()
        {
            return this.m_type == LogicNpcData.TYPE_CLASSIC;
        }

        public LogicCapitalDistrictData GetCapitalDistrict()
        {
            return this.m_capitalDistrict;
        }

        /// <summary>The player steers the heroes of this battle by hand.</summary>
        public bool GetDirectHeroControls()
        {
            return this.m_directHeroControls;
        }

        public bool IsHeroAutoAbilityStepDisabled()
        {
            return this.m_heroAutoAbilityStepDisabled;
        }

        public int GetAttackTimeSeconds()
        {
            return this.m_attackTimeSeconds;
        }

        public bool GetAllowSpecialBuildings()
        {
            return this.m_allowSpecialBuildings;
        }

        public int GetTutorialUnlockTownHallLevel()
        {
            return this.m_tutorialUnlockTownHallLevel;
        }

        public int GetTutorialTownHallLevel()
        {
            return this.m_tutorialTownHallLevel;
        }

        public int GetMinRecommendedTownHallLevel()
        {
            return this.m_minRecommendedTownHallLevel;
        }

        public string GetTutorialInfoTID()
        {
            return this.m_tutorialInfoTID;
        }

        public string GetMapInstanceName()
        {
            return this.m_mapInstanceName;
        }

        public int GetExpLevel()
        {
            return this.m_expLevel;
        }

        public string GetLevelFile()
        {
            return this.m_levelFile;
        }

        public int GetGoldCount()
        {
            return this.m_goldCount;
        }

        public int GetElixirCount()
        {
            return this.m_elixirCount;
        }

        public int GetDarkElixirCount()
        {
            return this.m_darkElixirCount;
        }

        /// <param name="multiplier">In percent, see GetLootMultiplier.</param>
        public int GetGold(int multiplier)
        {
            return (this.m_goldCount * multiplier + 50) / 100;
        }

        public int GetElixir(int multiplier)
        {
            return (this.m_elixirCount * multiplier + 50) / 100;
        }

        public int GetDarkElixir(int multiplier)
        {
            return (this.m_darkElixirCount * multiplier + 50) / 100;
        }

        public int GetLootMultiplier(int townHallLevel)
        {
            return (this.m_type == LogicNpcData.TYPE_EVENT_SLOT || this.m_type == LogicNpcData.TYPE_CHALLENGE) && this.m_capitalDistrict == null
                ? LogicDataTables.GetTownHallLevel(townHallLevel).GetResourceScalingPercentage()
                : 100;
        }

        public bool IsAlwaysUnlocked()
        {
            return this.m_alwaysUnlocked;
        }

        public string GetPlayerName()
        {
            return this.m_playerName;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public int GetAllianceBadge()
        {
            return this.m_allianceBadge;
        }

        public bool UseFullMapSize()
        {
            return this.m_useFullMapSize;
        }

        public bool IsSinglePlayer()
        {
            return this.m_singlePlayer;
        }
    }
}