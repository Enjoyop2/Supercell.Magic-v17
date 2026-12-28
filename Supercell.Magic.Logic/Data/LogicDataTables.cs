namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicDataTables
    {
        public const int TABLE_COUNT = 104;

        private static LogicDataTable[] m_tables;
        private static LogicAnimationTable m_animationTable;

        private static LogicCharacterData m_barbarianData;
        private static LogicSpellData m_lightningData;
        private static LogicCombatItemData m_skeletonData;
        private static LogicCombatItemData m_balloonSkeletonData;

        private static LogicResourceData m_diamondsData;
        private static LogicResourceData m_goldData;
        private static LogicResourceData m_elixirData;
        private static LogicResourceData m_darkElixirData;
        private static LogicResourceData m_gold2Data;
        private static LogicObstacleData m_deployAreaMarker;
        private static LogicResourceData m_elixir2Data;
        private static LogicResourceData m_warGoldData;
        private static LogicResourceData m_warElixirData;
        private static LogicResourceData m_warDarkElixirData;
        private static LogicResourceData m_medalsData;
        private static LogicResourceData m_sourElixirData;
        private static LogicResourceData m_eventTokenData;
        private static LogicResourceData m_bankedGoldData;
        private static LogicResourceData m_bankedElixirData;
        private static LogicResourceData m_bankedDarkElixirData;
        private static LogicResourceData m_bankedGold2Data;
        private static LogicResourceData m_bankedElixir2Data;
        private static LogicResourceData m_capitalResourceData;
        private static LogicResourceData m_clanEventResourceData;
        private static LogicBuildingPartLayoutData m_capitalHousePartLayout;
        private static LogicResourceData m_capitalRewardData;
        private static LogicResourceData m_commonOreData;
        private static LogicResourceData m_rareOreData;
        private static LogicResourceData m_epicOreData;
        private static LogicMissionData m_capitalIntroMissionData;
        private static LogicMissionData m_medalEventIntroMissionData;
        private static LogicMissionData m_medalEventOutroMissionData;
        private static LogicBuildingData m_clashoweenBuildingData;
        private static LogicDecoData m_clashoweenCompletionDeco;
        private static LogicBuildingData m_villagerApprenticeHQData;
        private static LogicBoosterData m_resourceBoosterData;
        private static LogicBoosterData m_maxArmyBoosterData;
        private static LogicBoosterData m_moveObstacleBoosterData;
        private static LogicBoosterData m_trainingBoosterData;
        private static LogicBoosterData m_upgradeWallBoosterData;
        private static LogicBoosterData m_builderBoosterData;
        private static LogicBoosterData m_clocktowerBoosterData;
        private static LogicBoosterData m_heroPotionBoosterData;
        private static LogicBoosterData m_laboratoryBoosterData;
        private static LogicBoosterData m_petShopBoosterData;
        private static LogicArrayList<LogicBoosterData> m_upgradeBoosters;
        private static LogicArrayList<LogicBoosterData> m_speedUpBoosters;

        private static LogicBuildingData m_townHallData;
        private static LogicBuildingData m_townHallVillage2Data;
        private static LogicBuildingData m_allianceCastleData;
        private static LogicBuildingData m_bowData;
        private static LogicBuildingData m_darkTowerData;
        private static LogicBuildingData m_ancientArtilleryData;
        private static LogicBuildingData m_workerData;
        private static LogicBuildingData m_laboratoryVillage2Data;
        private static LogicBuildingData m_petShopData;
        private static LogicBuildingData m_recoveryBuildingData;
        private static LogicBuildingData m_capitalHallData;
        private static LogicBuildingData m_districtHallData;
        private static LogicBuildingData m_capitalHouse;
        private static LogicArrayList<LogicCombatItemData> m_allCapitalCombatItems;

        public static int GetMaxMovableObjectCount()
        {
            return 2000;
        }

        public static void Init()
        {
            LogicDataTables.m_tables = new LogicDataTable[LogicDataTables.TABLE_COUNT];
        }

        public static void DeInit()
        {
            if (LogicDataTables.m_tables != null)
            {
                for (int i = 0; i < LogicDataTables.m_tables.Length; i++)
                {
                    if (LogicDataTables.m_tables[i] != null)
                    {
                        LogicDataTables.m_tables[i].Destruct();
                        LogicDataTables.m_tables[i] = null;
                    }
                }

                LogicDataTables.m_barbarianData = null;
                LogicDataTables.m_lightningData = null;
                LogicDataTables.m_skeletonData = null;
                LogicDataTables.m_balloonSkeletonData = null;

                LogicDataTables.m_diamondsData = null;
                LogicDataTables.m_goldData = null;
                LogicDataTables.m_elixirData = null;
                LogicDataTables.m_darkElixirData = null;
                LogicDataTables.m_gold2Data = null;
                LogicDataTables.m_deployAreaMarker = null;
                LogicDataTables.m_elixir2Data = null;
                LogicDataTables.m_warGoldData = null;
                LogicDataTables.m_warElixirData = null;
                LogicDataTables.m_warDarkElixirData = null;
                LogicDataTables.m_medalsData = null;
                LogicDataTables.m_sourElixirData = null;
                LogicDataTables.m_eventTokenData = null;
                LogicDataTables.m_bankedGoldData = null;
                LogicDataTables.m_bankedElixirData = null;
                LogicDataTables.m_bankedDarkElixirData = null;
                LogicDataTables.m_bankedGold2Data = null;
                LogicDataTables.m_bankedElixir2Data = null;
                LogicDataTables.m_capitalResourceData = null;
                LogicDataTables.m_clanEventResourceData = null;
                LogicDataTables.m_capitalHousePartLayout = null;
                LogicDataTables.m_capitalIntroMissionData = null;
                LogicDataTables.m_capitalRewardData = null;
                LogicDataTables.m_townHallData = null;
                LogicDataTables.m_townHallVillage2Data = null;
                LogicDataTables.m_allianceCastleData = null;
                LogicDataTables.m_bowData = null;
                LogicDataTables.m_darkTowerData = null;
                LogicDataTables.m_ancientArtilleryData = null;
                LogicDataTables.m_workerData = null;
                LogicDataTables.m_laboratoryVillage2Data = null;
                LogicDataTables.m_petShopData = null;
                LogicDataTables.m_recoveryBuildingData = null;
                LogicDataTables.m_capitalHallData = null;
                LogicDataTables.m_districtHallData = null;
                LogicDataTables.m_capitalHouse = null;
                LogicDataTables.m_allCapitalCombatItems = null;
            }
        }

        public static void InitDataTable(CSVNode node, LogicDataType index)
        {
            if (index == LogicDataType.ANIMATION)
            {
                if (LogicDataTables.m_animationTable != null)
                {
                    LogicDataTables.m_animationTable.SetTable(node);
                }
                else
                {
                    LogicDataTables.m_animationTable = new LogicAnimationTable(node, index);
                }
            }
            else
            {
                if (LogicDataTables.m_tables[(int) index] != null)
                {
                    LogicDataTables.m_tables[(int) index].SetTable(node.GetTable());
                }
                else
                {
                    switch (index)
                    {
                        case LogicDataType.GLOBAL:
                            LogicDataTables.m_tables[(int) index] = new LogicGlobals(node.GetTable(), index);
                            break;
                        case LogicDataType.CLIENT_GLOBAL:
                            LogicDataTables.m_tables[(int) index] = new LogicClientGlobals(node.GetTable(), index);
                            break;
                        case LogicDataType.UPGRADE_TASK:
                            LogicDataTables.m_tables[(int) index] = new LogicUpgradeTaskDataTable(node.GetTable(), index);
                            break;
                        default:
                            LogicDataTables.m_tables[(int) index] = new LogicDataTable(node.GetTable(), index);
                            break;
                    }
                }
            }
        }

        public static void CreateReferences()
        {
            if (LogicDataTables.m_tables[(int) LogicDataType.PARTICLE_EMITTER] != null)
            {
                LogicDataTables.m_tables[(int) LogicDataType.PARTICLE_EMITTER].CreateReferences();
            }

            for (int i = 0; i < LogicDataTables.m_tables.Length; i++)
            {
                if ((LogicDataType) i != LogicDataType.PARTICLE_EMITTER)
                {
                    if (LogicDataTables.m_tables[i] != null)
                    {
                        LogicDataTables.m_tables[i].CreateReferences();
                    }
                }
            }

            for (int i = 0; i < LogicDataTables.m_tables.Length; i++)
            {
                if (LogicDataTables.m_tables[i] != null)
                {
                    LogicDataTables.m_tables[i].CreateReferences2();
                }
            }

            // LogicDataTables.m_animationTable.CreateReferences();

            LogicDataTable buildingDataTable = LogicDataTables.m_tables[(int) LogicDataType.BUILDING];

            if (buildingDataTable != null)
            {
                for (int i = 0; i < buildingDataTable.GetItemCount(); i++)
                {
                    LogicBuildingData buildingData = (LogicBuildingData) buildingDataTable.GetItemAt(i);

                    if (buildingData.IsAllianceCastle() && LogicDataTables.m_allianceCastleData == null)
                    {
                        LogicDataTables.m_allianceCastleData = buildingData;
                    }

                    if (buildingData.IsTownHall() && LogicDataTables.m_townHallData == null)
                    {
                        LogicDataTables.m_townHallData = buildingData;
                    }

                    if (buildingData.IsTownHallVillage2() && LogicDataTables.m_townHallVillage2Data == null)
                    {
                        LogicDataTables.m_townHallVillage2Data = buildingData;
                    }
                }
            }

            LogicDataTables.m_bowData = LogicDataTables.GetBuildingByName("Bow", null);
            LogicDataTables.m_darkTowerData = LogicDataTables.GetBuildingByName("Dark Tower", null);
            LogicDataTables.m_ancientArtilleryData = LogicDataTables.GetBuildingByName("Ancient Artillery", null);
            LogicDataTables.m_workerData = LogicDataTables.GetBuildingByName("Worker Building", null);
            LogicDataTables.m_laboratoryVillage2Data = LogicDataTables.GetBuildingByName("Laboratory2", null);
            LogicDataTables.m_petShopData = LogicDataTables.GetBuildingByName("Pet Shop", null);
            LogicDataTables.m_recoveryBuildingData = LogicDataTables.GetBuildingByName("Recovery Building", null);
            LogicDataTables.m_capitalHallData = LogicDataTables.GetCapitalBuildingByName("Capital Hall", null);
            LogicDataTables.m_districtHallData = LogicDataTables.GetCapitalBuildingByName("District Hall", null);
            LogicDataTables.m_capitalHouse = LogicDataTables.GetCapitalBuildingByName("Player House", null);
            LogicDataTables.m_diamondsData = LogicDataTables.GetResourceByName("Diamonds", null);
            LogicDataTables.m_goldData = LogicDataTables.GetResourceByName("Gold", null);
            LogicDataTables.m_elixirData = LogicDataTables.GetResourceByName("Elixir", null);
            LogicDataTables.m_darkElixirData = LogicDataTables.GetResourceByName("DarkElixir", null);
            LogicDataTables.m_gold2Data = LogicDataTables.GetResourceByName("Gold2", null);
            LogicDataTables.m_deployAreaMarker = LogicDataTables.GetObstacleByName("DeployAreaMarker", null);
            LogicDataTables.m_elixir2Data = LogicDataTables.GetResourceByName("Elixir2", null);
            LogicDataTables.m_warGoldData = LogicDataTables.GetResourceByName("WarGold", null);
            LogicDataTables.m_warElixirData = LogicDataTables.GetResourceByName("WarElixir", null);
            LogicDataTables.m_warDarkElixirData = LogicDataTables.GetResourceByName("WarDarkElixir", null);
            LogicDataTables.m_medalsData = LogicDataTables.GetResourceByName("Medals", null);
            LogicDataTables.m_eventTokenData = LogicDataTables.GetResourceByName("EventTokens", null);
            LogicDataTables.m_sourElixirData = LogicDataTables.GetResourceByName("SourElixir", null);
            LogicDataTables.m_bankedGoldData = LogicDataTables.GetResourceByName("BankedGold", null);
            LogicDataTables.m_bankedElixirData = LogicDataTables.GetResourceByName("BankedElixir", null);
            LogicDataTables.m_bankedDarkElixirData = LogicDataTables.GetResourceByName("BankedDarkElixir", null);
            LogicDataTables.m_bankedGold2Data = LogicDataTables.GetResourceByName("BankedGold2", null);
            LogicDataTables.m_bankedElixir2Data = LogicDataTables.GetResourceByName("BankedElixir2", null);
            LogicDataTables.m_capitalResourceData = LogicDataTables.GetResourceByName("CapitalResource", null);
            LogicDataTables.m_clanEventResourceData = LogicDataTables.GetResourceByName("ClanEventResource", null);
            LogicDataTables.m_capitalHousePartLayout = LogicDataTables.GetBuildingPartLayoutByName("CcPlayerHouse", null);
            LogicDataTables.m_capitalRewardData = LogicDataTables.GetResourceByName("CapitalReward", null);
            LogicDataTables.m_commonOreData = LogicDataTables.GetResourceByName("CommonOre", null);
            LogicDataTables.m_rareOreData = LogicDataTables.GetResourceByName("RareOre", null);
            LogicDataTables.m_epicOreData = LogicDataTables.GetResourceByName("EpicOre", null);
            LogicDataTables.m_capitalIntroMissionData = LogicDataTables.GetMissionByName("Capital Intro Sentry", null);
            LogicDataTables.m_medalEventIntroMissionData = LogicDataTables.GetMissionByName("medal event intro", null);
            LogicDataTables.m_medalEventOutroMissionData = LogicDataTables.GetMissionByName("medal event outro", null);
            LogicDataTables.m_clashoweenBuildingData = LogicDataTables.GetBuildingByName("ClashoweenBuilding", null);
            LogicDataTables.m_clashoweenCompletionDeco = LogicDataTables.GetDecoByName("Halloween2023_completion_cauldron", null);
            LogicDataTables.m_villagerApprenticeHQData = LogicDataTables.GetBuildingByName("VillagerApprenticeHQ", null);
            LogicDataTables.m_resourceBoosterData = LogicDataTables.GetBoosterByName("BoostResource", null);
            LogicDataTables.m_maxArmyBoosterData = LogicDataTables.GetBoosterByName("MaxLevelArmy", null);
            LogicDataTables.m_moveObstacleBoosterData = LogicDataTables.GetBoosterByName("MoveObstacle", null);
            LogicDataTables.m_trainingBoosterData = LogicDataTables.GetBoosterByName("BoostProduction", null);
            LogicDataTables.m_upgradeWallBoosterData = LogicDataTables.GetBoosterByName("UpgradeWall", null);
            LogicDataTables.m_builderBoosterData = LogicDataTables.GetBoosterByName("BoostBuilders", null);
            LogicDataTables.m_clocktowerBoosterData = LogicDataTables.GetBoosterByName("BoostClocktower", null);
            LogicDataTables.m_heroPotionBoosterData = LogicDataTables.GetBoosterByName("HeroPotion", null);
            LogicDataTables.m_laboratoryBoosterData = LogicDataTables.GetBoosterByName("LabPotion", null);
            LogicDataTables.m_petShopBoosterData = LogicDataTables.GetBoosterByName("PetPotion", null);
            LogicDataTables.m_upgradeBoosters = new LogicArrayList<LogicBoosterData>();
            LogicDataTables.m_speedUpBoosters = new LogicArrayList<LogicBoosterData>();

            LogicDataTable boosterTable = LogicDataTables.GetTable(LogicDataType.BOOSTER);

            for (int i = 0; i < boosterTable.GetItemCount(); i++)
            {
                LogicBoosterData boosterData = (LogicBoosterData) boosterTable.GetItemAt(i);

                if (boosterData.IsStartAndFinishUpgrade())
                {
                    LogicDataTables.m_upgradeBoosters.Add(boosterData);
                }

                if (boosterData.IsFinishUpgrade())
                {
                    LogicDataTables.m_speedUpBoosters.Add(boosterData);
                }
            }

            LogicDataTables.m_barbarianData = LogicDataTables.GetCharacterByName("Barbarian", null);
            LogicDataTables.m_lightningData = LogicDataTables.GetSpellByName("LighningStorm", null);
            LogicDataTables.m_skeletonData = LogicDataTables.GetCharacterByName("Skeleton", null);
            LogicDataTables.m_balloonSkeletonData = LogicDataTables.GetCharacterByName("Balloon Skeleton", null);

            LogicDataTables.BuildAllCapitalCombatItemsList();
            // LogicDataTables::initGlobals (0x100A1D0E4).
            LogicEffectData.InitGlobalEffects();
        }

        /// <summary>The troops, then the spells. v17.360.13 LogicDataTables::buildAllCapitalCombatItemsList (0x100A1F7F0).</summary>
        private static void BuildAllCapitalCombatItemsList()
        {
            LogicDataTable characters = LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_CHARACTER];
            LogicDataTable spells = LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_SPELL];

            LogicDataTables.m_allCapitalCombatItems = new LogicArrayList<LogicCombatItemData>(characters.GetItemCount() + spells.GetItemCount());

            for (int i = 0; i < characters.GetItemCount(); i++)
            {
                LogicDataTables.m_allCapitalCombatItems.Add((LogicCombatItemData) characters.GetItemAt(i));
            }

            for (int i = 0; i < spells.GetItemCount(); i++)
            {
                LogicDataTables.m_allCapitalCombatItems.Add((LogicCombatItemData) spells.GetItemAt(i));
            }
        }

        public int GetTableCount()
        {
            return LogicDataTables.TABLE_COUNT;
        }

        public static bool CanReloadTable(LogicDataTable table)
        {
            return true;
        }

        public static bool IsSkeleton(LogicCharacterData data)
        {
            return data == LogicDataTables.m_skeletonData || data == LogicDataTables.m_balloonSkeletonData;
        }

        public static LogicDataTable GetTable(LogicDataType tableIndex)
        {
            if (LogicDataTables.m_tables == null)
                return null;
            int idx = (int) tableIndex;
            if (idx < 0 || idx >= LogicDataTables.m_tables.Length)
                return null;
            return LogicDataTables.m_tables[idx];
        }

        public static LogicData GetDataById(int globalId)
        {
            if (LogicDataTables.m_tables == null)
                return null;

            int tableIndex = GlobalID.GetClassID(globalId) - 1;

            if (tableIndex >= 0 && tableIndex < LogicDataTables.TABLE_COUNT && LogicDataTables.m_tables[tableIndex] != null)
            {
                return LogicDataTables.m_tables[tableIndex].GetItemById(globalId);
            }

            return null;
        }

        public static LogicData GetDataById(int globalId, LogicDataType dataType)
        {
            LogicData data = LogicDataTables.GetDataById(globalId);

            return data?.GetDataType() == dataType ? data : null;
        }

        public static LogicData GetDataById(int globalId, LogicDataType dataType, LogicDataType otherDataType)
        {
            return LogicDataTables.GetDataById(globalId, dataType) ?? LogicDataTables.GetDataById(globalId, otherDataType);
        }

        public static LogicBuildingData GetBuildingByName(string name, LogicData data)
        {
            return (LogicBuildingData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_BUILDING : LogicDataType.BUILDING)].GetDataByName(name, data);
        }

        public static LogicLocaleData GetLocaleByName(string name, LogicData data)
        {
            return (LogicLocaleData) LogicDataTables.m_tables[(int) LogicDataType.LOCALE].GetDataByName(name, data);
        }

        public static LogicDecoData GetDecoByName(string name, LogicData data)
        {
            return (LogicDecoData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_DECO : LogicDataType.DECO)].GetDataByName(name, data);
        }

        public static LogicBillingPackageData GetBillingPackageByName(string name, LogicData data)
        {
            return (LogicBillingPackageData) LogicDataTables.m_tables[(int) LogicDataType.BILLING_PACKAGE].GetDataByName(name, data);
        }

        public static LogicBuildingData GetRecoveryBuildingData()
        {
            return LogicDataTables.m_recoveryBuildingData;
        }

        public static LogicBuildingData GetLaboratoryData()
        {
            return LogicDataTables.GetBuildingByName("Laboratory", null);
        }

        public static LogicBuildingData GetLaboratoryVillage2Data()
        {
            return LogicDataTables.GetBuildingByName("Laboratory2", null);
        }

        public static LogicBuildingData GetPetShopData()
        {
            return LogicDataTables.m_petShopData;
        }

        public static LogicBuildingData GetHeroTavernData()
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.BUILDING];

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBuildingData data = (LogicBuildingData) table.GetItemAt(i);

                if (data.IsHeroTavern())
                {
                    return data;
                }
            }

            return null;
        }

        // 0x100A20C74. The value compared at offset 132 is the numeric row name minus one (0x1009CE520).
        public static LogicBuilderBaseTrophiesData GetBuilderBaseTrophiesByBHLevel(int builderHallLevel)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BB_TROPHIES);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBuilderBaseTrophiesData data = (LogicBuilderBaseTrophiesData) table.GetItemAt(i);

                if (int.Parse(data.GetName()) - 1 == builderHallLevel)
                    return data;
            }

            return null;
        }

        public static LogicData GetBuilderBaseHeroSlot()
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.BB_UNIT_SLOT];

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                if (table.GetItemAt(i).GetBooleanValue("Hero", 0))
                {
                    return table.GetItemAt(i);
                }
            }

            return null;
        }

        public static LogicVillageObjectData GetHeroTavernUpgradeObject()
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.VILLAGE_OBJECT];

            for (int i = table.GetItemCount() - 1; i >= 0; i--)
            {
                LogicVillageObjectData data = (LogicVillageObjectData) table.GetItemAt(i);

                if (data.IsHeroTavern())
                {
                    return data;
                }
            }

            return null;
        }

        /// <summary>The CSV file has room for more tables, but holds only one, so there is nothing to choose by name.</summary>
        public static LogicUpgradeTaskDataTable GetUpgradeTaskTable()
        {
            return (LogicUpgradeTaskDataTable) LogicDataTables.m_tables[(int) LogicDataType.UPGRADE_TASK];
        }

        public static LogicVillageObjectData GetForgeVillageObjectData()
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.VILLAGE_OBJECT];

            for (int i = table.GetItemCount() - 1; i >= 0; i--)
            {
                LogicVillageObjectData data = (LogicVillageObjectData) table.GetItemAt(i);

                if (data.IsForge())
                {
                    return data;
                }
            }

            return null;
        }

        public static LogicVillageObjectData GetSeasonalDefenseUpgradeObject()
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.VILLAGE_OBJECT];

            for (int i = table.GetItemCount() - 1; i >= 0; i--)
            {
                LogicVillageObjectData data = (LogicVillageObjectData) table.GetItemAt(i);

                if (data.IsSeasonalDefenseUpgradeObject())
                {
                    return data;
                }
            }

            return null;
        }

        public static LogicVillageObjectData GetVillageObjectByName(string name, LogicData data)
        {
            return (LogicVillageObjectData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_VILLAGE_OBJECT : LogicDataType.VILLAGE_OBJECT)].GetDataByName(name, data);
        }

        public static LogicHeroFlagData GetHeroFlagByName(string name, LogicData data)
        {
            return (LogicHeroFlagData) LogicDataTables.m_tables[(int) LogicDataType.HERO_FLAG].GetDataByName(name, data);
        }

        public static LogicVillageBackgroundData GetVillageBackgroundByName(string name, LogicData data)
        {
            return (LogicVillageBackgroundData) LogicDataTables.m_tables[(int) LogicDataType.VILLAGE_BACKGROUND].GetDataByName(name, data);
        }

        public static LogicVillageBackgroundData GetDefaultVillageBackground(int homeType, int stage)
        {
            // v17.360.13 LogicDataTables::getDefaultVillageBackground (0x100A20B18)
            switch (homeType)
            {
                case LogicVillageBackgroundData.HOME_TYPE_HOME:
                    return LogicDataTables.GetVillageBackgroundByName("HomeDefault", null);
                case LogicVillageBackgroundData.HOME_TYPE_WAR:
                    return LogicDataTables.GetVillageBackgroundByName("WarDefault", null);
                case LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE:
                    return LogicDataTables.GetBuilderBaseStageData(stage).GetDefaultScenery();
                case LogicVillageBackgroundData.HOME_TYPE_NPC:
                    return LogicDataTables.GetVillageBackgroundByName("NPCDefault", null);
                case LogicVillageBackgroundData.HOME_TYPE_CAPITAL:
                    return LogicDataTables.GetVillageBackgroundByName("CapitalCore", null);
                default:
                    Debugger.Warning(string.Format("unknown home type ({0})", homeType));
                    return null;
            }
        }

        public static LogicVariableData GetVariableByName(string name, LogicData data)
        {
            return (LogicVariableData) LogicDataTables.m_tables[(int) LogicDataType.VARIABLE].GetDataByName(name, data);
        }

        public static LogicAlliancePortalData GetAlliancePortalData(string name, LogicData data)
        {
            return (LogicAlliancePortalData) LogicDataTables.m_tables[(int) LogicDataType.ALLIANCE_PORTAL].GetDataByName(name, data);
        }

        public static LogicObstacleData GetObstacleByName(string name, LogicData data)
        {
            return (LogicObstacleData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_OBSTACLE : LogicDataType.OBSTACLE)].GetDataByName(name, data);
        }

        public static LogicBuildingPartData GetBuildingPartByName(string name, LogicData data)
        {
            return (LogicBuildingPartData) LogicDataTables.m_tables[(int) LogicDataType.BUILDING_PART].GetDataByName(name, data);
        }

        public static LogicBuildingPartLayoutData GetBuildingPartLayoutByName(string name, LogicData data)
        {
            return (LogicBuildingPartLayoutData) LogicDataTables.m_tables[(int) LogicDataType.BUILDING_PART_LAYOUT].GetDataByName(name, data);
        }

        public static LogicSpecialAbilityData GetSpecialAbilityByName(string name, LogicData data)
        {
            return (LogicSpecialAbilityData) LogicDataTables.m_tables[(int) LogicDataType.SPECIAL_ABILITY].GetDataByName(name, data);
        }

        public static LogicSeasonalDefenseArchetypeData GetSeasonalDefenseArchetypeDataByName(string name, LogicData data)
        {
            return (LogicSeasonalDefenseArchetypeData) LogicDataTables.m_tables[(int) LogicDataType.SEASONAL_DEFENSE_ARCHETYPE].GetDataByName(name, data);
        }

        public static LogicSeasonalDefenseData GetSeasonalDefenseDataByName(string name, LogicData data)
        {
            return (LogicSeasonalDefenseData) LogicDataTables.m_tables[(int) LogicDataType.SEASONAL_DEFENSE].GetDataByName(name, data);
        }

        /// <summary>The platform that carries the defenses of a season.</summary>
        public static LogicBuildingData GetSeasonalDefenseBuildingData()
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.BUILDING];

            for (int i = table.GetItemCount() - 1; i >= 0; i--)
            {
                LogicBuildingData data = (LogicBuildingData) table.GetItemAt(i);

                if (data.IsSeasonalDefense())
                {
                    return data;
                }
            }

            return null;
        }

        public static LogicSeasonalDefenseModuleData GetSeasonalDefenseModuleDataByName(string name, LogicData data)
        {
            return (LogicSeasonalDefenseModuleData) LogicDataTables.m_tables[(int) LogicDataType.SEASONAL_DEFENSE_MODULE].GetDataByName(name, data);
        }

        public static LogicCookbookArmyData GetCookbookArmyByName(string name, LogicData data)
        {
            return (LogicCookbookArmyData) LogicDataTables.m_tables[(int) LogicDataType.COOKBOOK_ARMY].GetDataByName(name, data);
        }

        public static LogicMiniLevelData GetMiniLevelDataByName(string name, LogicData data)
        {
            return (LogicMiniLevelData) LogicDataTables.m_tables[(int) LogicDataType.MINI_LEVEL].GetDataByName(name, data);
        }

        public static LogicWeaponData GetWeaponByName(string name, LogicData data)
        {
            return (LogicWeaponData) LogicDataTables.m_tables[(int) LogicDataType.WEAPON].GetDataByName(name, data);
        }

        public static LogicHeroData GetHeroByName(string name, LogicData data)
        {
            return (LogicHeroData) LogicDataTables.m_tables[(int) LogicDataType.HERO].GetDataByName(name, data);
        }

        /// <summary>A troop or, without one of that name, a spell.</summary>
        public static LogicCombatItemData GetCombatItemByName(string name, LogicData data)
        {
            return (LogicCombatItemData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER)].GetDataByName(name, null) ??
                   LogicDataTables.GetSpellByName(name, data);
        }

        public static LogicCharacterData GetCharacterByName(string name, LogicData data)
        {
            return (LogicCharacterData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER)].GetDataByName(name, data);
        }

        public static LogicCharacterData GetCharacterOrHeroByName(string name, LogicData data)
        {
            return (LogicCharacterData) LogicDataTables.m_tables[(int) LogicDataType.CHARACTER].GetDataByName(name, null) ??
                   (LogicCharacterData) LogicDataTables.m_tables[(int) LogicDataType.HERO].GetDataByName(name, data);
        }

        public static LogicSpellData GetSpellByName(string name, LogicData data)
        {
            return (LogicSpellData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL)].GetDataByName(name, data);
        }

        public static LogicEffectData GetEffectByName(string name, LogicData data)
        {
            return (LogicEffectData) LogicDataTables.m_tables[(int) LogicDataType.EFFECT].GetDataByName(name, data);
        }

        public static LogicParticleEmitterData GetParticleEmitterByName(string name, LogicData data)
        {
            return (LogicParticleEmitterData) LogicDataTables.m_tables[(int) LogicDataType.PARTICLE_EMITTER].GetDataByName(name, data);
        }

        public static LogicProjectileData GetProjectileByName(string name, LogicData data)
        {
            return (LogicProjectileData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_PROJECTILE : LogicDataType.PROJECTILE)].GetDataByName(name, data);
        }

        public static LogicRegionData GetRegionByName(string name, LogicData data)
        {
            return (LogicRegionData) LogicDataTables.m_tables[(int) LogicDataType.REGION].GetDataByName(name, data);
        }

        public static LogicCalendarEventFunctionData GetCalendarEventFunctionByName(string name, LogicData data)
        {
            return (LogicCalendarEventFunctionData) LogicDataTables.m_tables[(int) LogicDataType.CALENDAR_EVENT_FUNCTION].GetDataByName(name, data);
        }

        public static LogicEventEntryData GetEventEntryByName(string name, LogicData data)
        {
            return (LogicEventEntryData) LogicDataTables.m_tables[(int) LogicDataType.EVENT_ENTRY].GetDataByName(name, data);
        }

        public static LogicData GetDataByName(string name, int tableIdx, LogicData caller)
        {
            if (LogicDataTables.m_tables[tableIdx] != null)
            {
                return LogicDataTables.m_tables[tableIdx].GetDataByName(name, caller);
            }

            return null;
        }

        public static LogicLeagueData GetLeagueDataById(int id)
        {
            return (LogicLeagueData) LogicDataTables.m_tables[(int) LogicDataType.LEAGUE].GetItemAt(id);
        }

        public static LogicExperienceLevelData GetExperienceLevel(int level)
        {
            if (level > 0)
            {
                if (level - 1 < LogicDataTables.m_tables[(int) LogicDataType.EXPERIENCE_LEVEL].GetItemCount())
                {
                    return (LogicExperienceLevelData) LogicDataTables.m_tables[(int) LogicDataType.EXPERIENCE_LEVEL].GetItemAt(level - 1);
                }
            }

            Debugger.Error("LogicDataTables::getExperienceLevel parameter out of bounds");

            return null;
        }

        /// <summary>v17.360.13 LogicDataTables::getCapitalBuildingByName (0x100A1EF1C).</summary>
        public static LogicCapitalBuildingData GetCapitalBuildingByName(string name, LogicData data)
        {
            return (LogicCapitalBuildingData) LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_BUILDING].GetDataByName(name, data);
        }

        /// <summary>v17.360.13 LogicDataTables::getCapitalCharacterByName (0x100A1FAF8).</summary>
        public static LogicCapitalCharacterData GetCapitalCharacterByName(string name, LogicData data)
        {
            return (LogicCapitalCharacterData) LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_CHARACTER].GetDataByName(name, data);
        }

        /// <summary>v17.360.13 LogicDataTables::getCapitalSpellByName (0x100A1FB9C).</summary>
        public static LogicCapitalSpellData GetCapitalSpellByName(string name, LogicData data)
        {
            return (LogicCapitalSpellData) LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_SPELL].GetDataByName(name, data);
        }

        /// <summary>v17.360.13 LogicDataTables::getCapitalMissionByName (0x100A1FC2C).</summary>
        public static LogicCapitalMissionData GetCapitalMissionByName(string name, LogicData data)
        {
            return (LogicCapitalMissionData) LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_MISSION].GetDataByName(name, data);
        }

        /// <summary>v17.360.13 LogicDataTables::getCapitalSquadByName (0x100A202FC).</summary>
        public static LogicCapitalSquadData GetCapitalSquadByName(string name, LogicData data)
        {
            return (LogicCapitalSquadData) LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_SQUAD].GetDataByName(name, data);
        }

        /// <summary>The highest league that a clan with these trophies has reached. v17.360.13 LogicDataTables::getCapitalLeagueByTrophies (0x100A20C08).</summary>
        public static LogicCapitalLeagueData GetCapitalLeagueByTrophies(int trophies)
        {
            LogicDataTable table = LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_LEAGUE];

            for (int i = table.GetItemCount() - 1; i >= 0; i--)
            {
                LogicCapitalLeagueData data = (LogicCapitalLeagueData) table.GetItemAt(i);

                if (data.GetRequiredTrophies() <= trophies)
                {
                    return data;
                }
            }

            return null;
        }

        public static LogicCapitalReputationData GetCapitalReputationLevel(int level)
        {
            return (LogicCapitalReputationData) LogicDataTables.m_tables[(int) LogicDataType.CAPITAL_REPUTATION].GetItemAt(level - 1);
        }

        public static LogicAllianceLevelData GetAllianceLevel(int level)
        {
            return (LogicAllianceLevelData) LogicDataTables.m_tables[(int) LogicDataType.ALLIANCE_LEVEL].GetItemAt(level - 1);
        }

        public static int GetExperienceLevelCount()
        {
            return LogicDataTables.m_tables[(int) LogicDataType.EXPERIENCE_LEVEL].GetItemCount();
        }

        public static int GetAllianceLevelCount()
        {
            return LogicDataTables.m_tables[(int) LogicDataType.ALLIANCE_LEVEL].GetItemCount();
        }

        public static int GetTownHallLevelCount()
        {
            return LogicDataTables.m_tables[(int) LogicDataType.TOWNHALL_LEVEL].GetItemCount();
        }

        /// <summary>The limits of a Builder Base stage, or null when there is no such stage.</summary>
        public static LogicBBStageData GetBuilderBaseStageData(int stage)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BB_STAGE);
            return stage >= 0 && stage < table.GetItemCount() ? (LogicBBStageData) table.GetItemAt(stage) : null;
        }

        public static LogicTownhallLevelData GetTownHallLevel(int levelIndex)
        {
            if (levelIndex > -1)
            {
                if (levelIndex < LogicDataTables.m_tables[(int) LogicDataType.TOWNHALL_LEVEL].GetItemCount())
                {
                    return (LogicTownhallLevelData) LogicDataTables.m_tables[(int) LogicDataType.TOWNHALL_LEVEL].GetItemAt(levelIndex);
                }
            }

            Debugger.Error("LogicDataTables::getTownHallLevel parameter out of bounds");

            return null;
        }

        public static LogicNpcData GetNpcByName(string name, LogicData data)
        {
            return (LogicNpcData) LogicDataTables.m_tables[(int) LogicDataType.NPC].GetDataByName(name, data);
        }

        public static LogicMissionData GetMissionByName(string name, LogicData data)
        {
            return (LogicMissionData) LogicDataTables.m_tables[(int) (data != null && data.IsCapitalObject() ? LogicDataType.CAPITAL_MISSION : LogicDataType.MISSION)].GetDataByName(name, data);
        }

        public static LogicResourceData GetResourceByName(string name, LogicData data)
        {
            return (LogicResourceData) LogicDataTables.m_tables[(int) LogicDataType.RESOURCE].GetDataByName(name, data);
        }

        public static LogicData GetPreviewScenarioByName(string name, LogicData data)
        {
            return LogicDataTables.m_tables[(int) LogicDataType.PREVIEW_SCENARIO].GetDataByName(name, data);
        }

        public static LogicPetData GetPetByName(string name, LogicData data)
        {
            return (LogicPetData) LogicDataTables.m_tables[(int) LogicDataType.PET].GetDataByName(name, data);
        }

        public static LogicRandomRewardBoxData GetRandomRewardBoxByName(string name, LogicData data)
        {
            return (LogicRandomRewardBoxData) LogicDataTables.m_tables[(int) LogicDataType.RANDOM_REWARD_BOX].GetDataByName(name, data);
        }

        public static LogicRandomRewardData GetRandomRewardByName(string name, LogicData data)
        {
            return (LogicRandomRewardData) LogicDataTables.m_tables[(int) LogicDataType.RANDOM_REWARD].GetDataByName(name, data);
        }

        public static LogicRandomRewardPoolData GetRandomRewardPoolByName(string name, LogicData data)
        {
            return (LogicRandomRewardPoolData) LogicDataTables.m_tables[(int) LogicDataType.RANDOM_REWARD_POOL].GetDataByName(name, data);
        }

        public static LogicBoosterData GetBoosterByName(string name, LogicData data)
        {
            return (LogicBoosterData) LogicDataTables.m_tables[(int) LogicDataType.BOOSTER].GetDataByName(name, data);
        }

        public static LogicBoosterData GetResourceBoosterData()
        {
            return LogicDataTables.m_resourceBoosterData;
        }

        public static LogicBoosterData GetTrainingBoosterData()
        {
            return LogicDataTables.m_trainingBoosterData;
        }

        public static LogicBoosterData GetUpgradeWallBoosterData()
        {
            return LogicDataTables.m_upgradeWallBoosterData;
        }

        public static LogicBoosterData GetBuilderBoosterData()
        {
            return LogicDataTables.m_builderBoosterData;
        }

        public static LogicBoosterData GetClocktowerBoosterData()
        {
            return LogicDataTables.m_clocktowerBoosterData;
        }

        public static LogicBoosterData GetMoveObstacleBoosterData()
        {
            return LogicDataTables.m_moveObstacleBoosterData;
        }

        public static LogicBoosterData GetMaxArmyBoosterData()
        {
            return LogicDataTables.m_maxArmyBoosterData;
        }

        public static LogicBoosterData GetHeroPotionBoosterData()
        {
            return LogicDataTables.m_heroPotionBoosterData;
        }

        public static LogicBoosterData GetLaboratoryBoosterData()
        {
            return LogicDataTables.m_laboratoryBoosterData;
        }

        public static LogicBoosterData GetPetShopBoosterData()
        {
            return LogicDataTables.m_petShopBoosterData;
        }

        public static LogicArrayList<LogicBoosterData> GetSpeedUpBoosters()
        {
            return LogicDataTables.m_speedUpBoosters;
        }

        public static LogicArrayList<LogicBoosterData> GetUpgradeBoosters()
        {
            return LogicDataTables.m_upgradeBoosters;
        }

        public static LogicGlobalData GetClientGlobalByName(string name, LogicData data)
        {
            return (LogicGlobalData) LogicDataTables.m_tables[(int) LogicDataType.CLIENT_GLOBAL].GetDataByName(name, data);
        }

        public static LogicGlobalData GetGlobalByName(string name, LogicData data)
        {
            return (LogicGlobalData) LogicDataTables.m_tables[(int) LogicDataType.GLOBAL].GetDataByName(name, data);
        }

        public static LogicBuildingClassData GetBuildingClassByName(string name, LogicData data)
        {
            return (LogicBuildingClassData) LogicDataTables.m_tables[(int) LogicDataType.BUILDING_CLASS].GetDataByName(name, data);
        }

        public static LogicClientGlobals GetClientGlobals()
        {
            return (LogicClientGlobals) LogicDataTables.m_tables[(int) LogicDataType.CLIENT_GLOBAL];
        }

        public static LogicGlobals GetGlobals()
        {
            return (LogicGlobals) LogicDataTables.m_tables[(int) LogicDataType.GLOBAL];
        }

        public static LogicBuildingData GetAllianceCastleData()
        {
            return LogicDataTables.m_allianceCastleData;
        }

        public static LogicBuildingData GetWorkerData()
        {
            return LogicDataTables.m_workerData;
        }

        public static LogicBuildingData GetTownHallData()
        {
            return LogicDataTables.m_townHallData;
        }

        public static LogicBuildingData GetTownHallVillage2Data()
        {
            return LogicDataTables.m_townHallVillage2Data;
        }

        public static LogicResourceData GetDiamondsData()
        {
            return LogicDataTables.m_diamondsData;
        }

        public static LogicResourceData GetGoldData()
        {
            return LogicDataTables.m_goldData;
        }

        public static LogicResourceData GetElixirData()
        {
            return LogicDataTables.m_elixirData;
        }

        /// <summary>Every troop, then every spell.</summary>
        public static LogicArrayList<LogicCombatItemData> GetAllCombatItems()
        {
            LogicArrayList<LogicCombatItemData> combatItems = new LogicArrayList<LogicCombatItemData>();

            foreach (LogicDataType dataType in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
            {
                LogicDataTable table = LogicDataTables.GetTable(dataType);

                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    combatItems.Add((LogicCombatItemData) table.GetItemAt(i));
                }
            }

            return combatItems;
        }

        public static LogicCharacterData GetBarbarianData()
        {
            return LogicDataTables.m_barbarianData;
        }

        public static LogicSpellData GetLightningData()
        {
            return LogicDataTables.m_lightningData;
        }

        public static LogicResourceData GetDarkElixirData()
        {
            return LogicDataTables.m_darkElixirData;
        }

        public static LogicResourceData GetGold2Data()
        {
            return LogicDataTables.m_gold2Data;
        }

        public static LogicObstacleData GetDeployAreaMarker()
        {
            return LogicDataTables.m_deployAreaMarker;
        }

        public static LogicResourceData GetElixir2Data()
        {
            return LogicDataTables.m_elixir2Data;
        }

        public static LogicResourceData GetWarGoldData()
        {
            return LogicDataTables.m_warGoldData;
        }

        public static LogicResourceData GetWarElixirData()
        {
            return LogicDataTables.m_warElixirData;
        }

        public static LogicResourceData GetWarDarkElixirData()
        {
            return LogicDataTables.m_warDarkElixirData;
        }

        public static LogicResourceData GetEventTokenData()
        {
            return LogicDataTables.m_eventTokenData;
        }

        public static LogicResourceData GetSourElixirData()
        {
            return LogicDataTables.m_sourElixirData;
        }

        public static LogicResourceData GetMedalsData()
        {
            return LogicDataTables.m_medalsData;
        }

        public static LogicResourceData GetBankedGoldData()
        {
            return LogicDataTables.m_bankedGoldData;
        }

        public static LogicResourceData GetBankedElixirData()
        {
            return LogicDataTables.m_bankedElixirData;
        }

        public static LogicResourceData GetBankedDarkElixirData()
        {
            return LogicDataTables.m_bankedDarkElixirData;
        }

        public static LogicResourceData GetBankedGold2Data()
        {
            return LogicDataTables.m_bankedGold2Data;
        }

        public static LogicResourceData GetBankedElixir2Data()
        {
            return LogicDataTables.m_bankedElixir2Data;
        }

        public static LogicResourceData GetCapitalResourceData()
        {
            return LogicDataTables.m_capitalResourceData;
        }

        public static LogicResourceData GetClanEventResourceData()
        {
            return LogicDataTables.m_clanEventResourceData;
        }

        public static LogicBuildingData GetCapitalHallData()
        {
            return LogicDataTables.m_capitalHallData;
        }

        public static LogicBuildingData GetDistrictHallData()
        {
            return LogicDataTables.m_districtHallData;
        }

        /// <summary>The house of a clan member in the Clan Capital.</summary>
        public static LogicBuildingData GetCapitalHouse()
        {
            return LogicDataTables.m_capitalHouse;
        }

        public static LogicArrayList<LogicCombatItemData> GetAllCapitalCombatItems()
        {
            return LogicDataTables.m_allCapitalCombatItems;
        }

        public static LogicBuildingPartLayoutData GetCapitalHousePartLayout()
        {
            return LogicDataTables.m_capitalHousePartLayout;
        }

        public static LogicResourceData GetCapitalRewardData()
        {
            return LogicDataTables.m_capitalRewardData;
        }

        public static bool IsOre(LogicData data)
        {
            return data == LogicDataTables.m_commonOreData || data == LogicDataTables.m_rareOreData || data == LogicDataTables.m_epicOreData;
        }

        public static LogicResourceData GetCommonOreData()
        {
            return LogicDataTables.m_commonOreData;
        }

        public static LogicResourceData GetRareOreData()
        {
            return LogicDataTables.m_rareOreData;
        }

        public static LogicResourceData GetEpicOreData()
        {
            return LogicDataTables.m_epicOreData;
        }

        /// <summary>The mission that opens the forge.</summary>
        public static LogicMissionData GetCapitalIntroMissionData()
        {
            return LogicDataTables.m_capitalIntroMissionData;
        }

        public static LogicMissionData GetMedalEventIntroMissionData()
        {
            return LogicDataTables.m_medalEventIntroMissionData;
        }

        public static LogicMissionData GetMedalEventOutroMissionData()
        {
            return LogicDataTables.m_medalEventOutroMissionData;
        }

        public static LogicBuildingData GetClashoweenBuildingData()
        {
            return LogicDataTables.m_clashoweenBuildingData;
        }

        public static LogicBuildingData GetVillagerApprenticeHQData()
        {
            return LogicDataTables.m_villagerApprenticeHQData;
        }

        public static LogicDecoData GetClashoweenCompletionDeco()
        {
            return LogicDataTables.m_clashoweenCompletionDeco;
        }
    }
}