namespace Supercell.Magic.Logic.Level
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Achievement;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.GameObject.Listener;
    using Supercell.Magic.Logic.Cooldown;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Mission;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Message.Alliance;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    public class LogicLevel
    {
        public const int VILLAGE_COUNT = 2;
        public const int LEVEL_EXPANSION_VERSION = 2;

        private const int MAX_FAST_FORWARD_SECONDS = 31536000;

        public const int LEVEL_WIDTH = 25600;
        public const int LEVEL_HEIGHT = 25600;
        public const int NPC_LEVEL_WIDTH = 22528;
        public const int NPC_LEVEL_HEIGHT = 22528;
        public const int VILLAGE2_LEVEL_WIDTH = 20480;
        public const int VILLAGE2_LEVEL_HEIGHT = 20480;

        public const int TILEMAP_SIZE_X = 50;
        public const int TILEMAP_SIZE_Y = 50;
        public const int VILLAGE2_TILEMAP_SIZE_X = 40;
        public const int VILLAGE2_TILEMAP_SIZE_Y = 40;
        public const int STAGE_COUNT = 2;

        public const int LAYOUT_COUNT = 14;
        public const int ARMY_PRESET_COUNT = 7;
        public const int SAVED_ARMY_LOADOUT_COUNT = 8;
        public const int BUILDER_BASE_BACKGROUND_COUNT = 2;

        private readonly LogicTime m_time;
        private LogicGameMode m_gameMode;
        private LogicClientHome m_home;
        private LogicAvatar m_homeOwnerAvatar;
        private LogicAvatar m_visitorAvatar;
        private readonly LogicTileMap[] m_tileMaps;
        private readonly LogicBattleGrid m_battleGrid;
        private LogicNpcAttack m_npcAttack;
        private LogicRect m_playArea;
        private LogicLong m_revengeId;

        private readonly LogicGameObjectManager[] m_gameObjectManagers;
        private readonly LogicWorkerManager[] m_workerManagers;
        private LogicOfferManager m_offerManager;
        private LogicMiniLevelManager m_miniLevelManager;
        private LogicSeasonalDefenseManager m_seasonalDefenseManager;
        private readonly LogicAllianceGamesManager m_allianceGamesManager;
        private readonly LogicRewardBoxManager m_rewardBoxManager;
        private readonly LogicTraderManager m_traderManager;
        private readonly LogicBattlePassManager m_battlePassManager;
        private readonly LogicProgressTrackEventManager m_progressTrackEventManager;
        private readonly LogicStreakEventManager m_streakEventManager;
        private readonly LogicLastSeenManager m_lastSeenManager = new LogicLastSeenManager();
        private readonly LogicEventRewardTrackManager m_eventRewardTrackManager = new LogicEventRewardTrackManager();
        private readonly LogicLastEventIdStore m_lastEventIdStore = new LogicLastEventIdStore();
        private LogicAchievementManager m_achievementManager;
        private readonly LogicActionsTracker m_actionsTracker = new LogicActionsTracker();
        private readonly LogicTaskManager m_taskManager;
        private LogicCooldownManager m_cooldownManager;
        private LogicMissionManager m_missionManager;
        private readonly LogicBattleOptionsManager m_battleOptionsManager;
        private LogicBattleLog m_battleLog;
        private LogicArrayList<LogicBattleLog> m_stackedBattleLogs;
        private LogicArrayList<LogicJSONObject> m_remainingTrainerMaps;
        private LogicGameListener m_gameListener;
        private LogicJSONObject m_levelJSON;

        private readonly LogicArrayList<int> m_layoutState;
        private readonly LogicArrayList<int> m_layoutCooldown;
        private readonly LogicArrayList<int> m_layoutDisabledUntil;
        private readonly LogicArrayList<int> m_layoutStateVillage2;
        private readonly LogicArrayList<string> m_armyNames;
        private readonly LogicArrayList<LogicArrayList<LogicDataSlot>> m_armyPresets;
        private readonly LogicSuperLicencesManager m_superLicencesManager;
        private readonly LogicHeroProgressionManager m_heroProgressionManager;
        public LogicHeroProgressionManager GetHeroProgressionManager() => this.m_heroProgressionManager;

        private readonly LogicExpendableCombatItemManager m_expendableCombatItemManager;
        private readonly LogicIntermediateStorageManager m_intermediateStorageManager;
        private readonly LogicCollectionItemManager m_collectionItemManager;
        private readonly LogicCraftingEventManager m_craftingEventManager;
        private readonly LogicSeasonPassManager m_seasonPassManager;
        private readonly LogicGuardianManager m_guardianManager;
        private readonly LogicSelectionManager m_selectionManager;
        private readonly LogicEventBoostManager m_eventBoostManager;
        private readonly Manager.LogicChainOfferManager m_chainOfferManager;
        private readonly LogicEmoteManager m_emoteManager;
        private readonly LogicConsumableManager m_consumableManager;
        private readonly LogicForge m_forge;
        private readonly LogicUpgradeTaskManager m_upgradeTaskManager;
        private readonly LogicVillagerApprenticeManager m_villagerApprenticeManager;
        private readonly LogicReengagementManager m_reengagementManager;
        private readonly LogicDailyLoginManager m_dailyLoginManager;
        private LogicArrayList<LogicHeroData> m_placedHeroData;
        private LogicArrayList<LogicCharacter> m_placedHero;
        private LogicArrayList<LogicDataSlot> m_unplacedBuildings;
        private readonly LogicArrayList<string> m_dormantDecorations = new LogicArrayList<string>();

        private readonly LogicBitList m_npcMapsSeen;
        private readonly Dictionary<int, int> m_storedDecos = new Dictionary<int, int>();
        private readonly LogicArrayList<LogicDataSlot> m_upgradesCompletedAway = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<int> m_resourceFestBuildingTypes = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_enabledHeros = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<int> m_anniversaryRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_skins = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_selectedRandomSkins = new LogicArrayList<LogicData>();
        private readonly Dictionary<int, int> m_selectedRandomSkinModes = new Dictionary<int, int>();
        private readonly LogicArrayList<LogicData> m_villageBackgrounds = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_seenVillageBackgrounds = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_selectedRandomBackgrounds = new LogicArrayList<LogicData>();
        private readonly LogicVillageBackgroundData[] m_builderBaseBackgrounds = new LogicVillageBackgroundData[LogicLevel.BUILDER_BASE_BACKGROUND_COUNT];
        private LogicVillageBackgroundData m_homeBackground;
        private LogicVillageBackgroundData m_warBackground;
        private readonly LogicArrayList<LogicData> m_tempTroopsCurrentlyAvailable = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_expiredTempTroops = new LogicArrayList<LogicData>();
        private LogicArrayList<LogicUnitSlot> m_legendLeagueClanCastleUnits;
        private LogicArrayList<LogicUnitSlot> m_friendlyChallengeClanCastleUnits;
        private readonly LogicArmyLoadout m_activeArmyLoadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_ACTIVE);
        private LogicArmyLoadout m_friendlyArmyLoadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_FRIENDLY);
        private readonly LogicArrayList<LogicArmyLoadout> m_savedArmyLoadouts = new LogicArrayList<LogicArmyLoadout>(LogicLevel.SAVED_ARMY_LOADOUT_COUNT);

        private LogicArrayList<int> m_newShopBuildings;
        private LogicArrayList<int> m_newShopTraps;
        private LogicArrayList<int> m_newShopDecos;
        private LogicJSONObject m_value792;


        private int m_currentVillageType;
        private int m_warLayout;
        private int m_activeLayout;
        private int m_activeLayoutVillage2;
        private int m_selectedDefensiveLayout = -1;
        private readonly int[] m_layoutEditTimestamps = new int[LAYOUT_COUNT];
        private readonly int[] m_layoutEditTimestampsV2 = new int[LAYOUT_COUNT];
        private int m_lastDefenseSelectionTimestamp;
        private int m_lastLeagueSignupTimestamp;
        public int GetLastLeagueSignupTimestamp() => this.m_lastLeagueSignupTimestamp;
        public void SetLastLeagueSignupTimestamp(int value) => this.m_lastLeagueSignupTimestamp = value;

        private LogicCraftingManager m_craftingManager;
        public LogicCraftingManager GetCraftingManager() => this.m_craftingManager;
        public void SetCraftingManager(LogicCraftingManager manager) => this.m_craftingManager = manager;

        private int m_defensiveLayout;
        private int m_unlockedGemLayoutCount;
        private int m_homeOwnerLeagueType;
        private int m_lastAllianceLevel;
        private int m_lastSeasonSeen = -1;
        private int m_lastSeenNews;
        private int m_lastNewsStorySeen;
        private int m_waveNumber;
        private int m_levelExpansionVersion;
        private int m_matchType;
        private int m_remainingClockTowerBoostTime;
        private int m_remainingBuilderBoostTime;
        private int m_levelWidth;
        private int m_levelHeight;
        private LogicJSONArray m_warBuildings;
        private LogicJSONArray m_warTraps;
        private LogicArrayList<LogicUnitSlot> m_warCastleUnits;
        private int m_aliveBuildingCount;
        private int m_destructibleBuildingCount;
        private bool m_battleShieldKnown;
        private int m_previousBestWarStars;
        private int m_warType;
        private LogicNpcData m_npcData;
        private bool m_builderBaseHomeInitialized;
        private bool m_builderBaseStageLoaded;
        public bool IsBuilderBaseHomeInitialized() => this.m_builderBaseHomeInitialized;
        public bool IsBuilderBaseStageLoaded() => this.m_builderBaseStageLoaded;
        public void SetBuilderBaseHomeInitialized(bool value) => this.m_builderBaseHomeInitialized = value;
        public void SetBuilderBaseStageLoaded(bool value) => this.m_builderBaseStageLoaded = value;

        private int m_maxUnlockedStage;
        private int m_currentStage;
        private LogicCapitalDistrictData m_capitalDistrict;
        private LogicArrayList<LogicVillageBackgroundData> m_npcReplaySceneries;
        private AllianceCapitalInfo m_capitalInfo;
        private AllianceCapitalHouseInfo m_capitalHouseInfo;
        private int m_numCapitalUpgrades;
        private int m_totalCapitalLoot;
        private bool m_loadState;
        private bool m_consumablesAttackCounted;
        internal int m_deploymentGroupCounter;
        private int m_subTickCount;
        private int m_builderBaseStage;
        private int m_stage;
        internal int m_lastPlayed;
        private int m_nextTownHallBoostLevel;
        private int m_lastNameChange;
        private int m_creatorExpiration;
        private int m_sceneryRandomMode;

        private bool m_helpOpened;
        private bool m_warBase;
        private bool m_editModeShown;
        private bool m_npcVillage;
        private bool m_shadow;
        private bool m_borrowedArmyAttack;
        private LogicTimer m_reinforcementTimer;
        private bool m_battleStarted;
        private bool m_battleEndPending;
        private bool m_npcTutorialEndPending;
        private bool m_battleEndedByPlayer;
        private bool m_showDeploySteps;
        private bool m_arrangedWarBase;
        private int m_battleSpeedMultiplier = 1;
        internal int m_lastBattleSpeedChangeTick = -1;
        internal int m_firstBattleSpeedChangeTick = -1;
        private int m_battlePauseStartSubTick = -1;
        private bool m_value1156;
        private bool m_friendlyReplay;
        private int m_debugSelectedDefensiveLayout;
        private bool m_invulnerable;
        private bool m_value921;
        private bool m_value922;
        private bool m_layoutEditShownErase;
        private bool m_readyForAttack;
        private bool m_shopPersonalisation;
        private bool m_parentalConsent;
        private int m_resourceFestId;
        private bool m_enableAllHeros;
        private bool m_migratedArmyLoadouts;

        private bool m_loadedFromSnapshot;

        private bool m_feedbackTownHallDestroyed;
        private bool m_feedbackDestruction25;
        private bool m_feedbackDestruction50;
        private bool m_feedbackDestruction75;

        private string m_warTroopRequestMessage;
        private string m_troopRequestMessage;
        private string m_creatorTag = string.Empty;
        private readonly int[][] m_areaIndices = new int[2][];

        private LogicArrayList<LogicDataSlot> m_requiredReinforcements = new LogicArrayList<LogicDataSlot>();
        private bool m_requiredReinforcementsMax;
        private bool m_reinforceUsingGems;
        private int m_stolenEventTokens;

        public LogicLevel(LogicGameMode gameMode)
        {
            this.m_gameMode = gameMode;

            this.m_troopRequestMessage = string.Empty;
            this.m_warTroopRequestMessage = string.Empty;
            this.m_lastSeenNews = -1;
            this.m_readyForAttack = true;

            this.m_time = new LogicTime();
            this.m_gameListener = new LogicGameListener();
            this.m_achievementManager = new LogicAchievementManager(this);
            this.m_traderManager = new LogicTraderManager(this);
            this.m_actionsTracker.AddListener(this.m_achievementManager);
            this.m_taskManager = new LogicTaskManager(this);
            this.m_actionsTracker.AddListener(this.m_taskManager);
            this.m_heroProgressionManager = new LogicHeroProgressionManager(this);
            this.m_actionsTracker.AddListener(this.m_heroProgressionManager);
            this.m_allianceGamesManager = new LogicAllianceGamesManager(this);
            this.m_battlePassManager = new LogicBattlePassManager(this);
            this.m_progressTrackEventManager = new LogicProgressTrackEventManager(this);
            this.m_streakEventManager = new LogicStreakEventManager(this);
            this.m_layoutState = new LogicArrayList<int>();
            this.m_npcMapsSeen = new LogicBitList(LogicDataTables.GetTable(LogicDataType.NPC).GetItemCount());
            this.m_armyNames = new LogicArrayList<string>(LogicLevel.ARMY_PRESET_COUNT);
            this.m_armyPresets = new LogicArrayList<LogicArrayList<LogicDataSlot>>(LogicLevel.ARMY_PRESET_COUNT);
            this.m_superLicencesManager = new LogicSuperLicencesManager(this);
            this.m_rewardBoxManager = new LogicRewardBoxManager(this);
            this.m_expendableCombatItemManager = new LogicExpendableCombatItemManager(this);
            this.m_intermediateStorageManager = new LogicIntermediateStorageManager(this);
            this.m_collectionItemManager = new LogicCollectionItemManager(this);
            this.m_craftingEventManager = new LogicCraftingEventManager(this);
            this.m_seasonPassManager = new LogicSeasonPassManager(this);
            this.m_guardianManager = new LogicGuardianManager(this);
            this.m_selectionManager = new LogicSelectionManager(this);
            this.m_eventBoostManager = new LogicEventBoostManager(this);
            this.m_chainOfferManager = new Manager.LogicChainOfferManager(this);
            this.m_emoteManager = new LogicEmoteManager(this);
            this.m_consumableManager = new LogicConsumableManager(this);
            this.m_forge = new LogicForge(this);
            this.m_upgradeTaskManager = new LogicUpgradeTaskManager(this);
            this.m_villagerApprenticeManager = new LogicVillagerApprenticeManager(this);
            this.m_reengagementManager = new LogicReengagementManager(this);
            this.m_dailyLoginManager = new LogicDailyLoginManager(this);
            this.m_gameObjectManagers = new LogicGameObjectManager[LogicLevel.VILLAGE_COUNT];
            this.m_workerManagers = new LogicWorkerManager[LogicLevel.VILLAGE_COUNT];
            this.m_tileMaps = new[]
            {
                new LogicTileMap(LogicLevel.TILEMAP_SIZE_X, LogicLevel.TILEMAP_SIZE_Y),
                new LogicTileMap(LogicLevel.VILLAGE2_TILEMAP_SIZE_X, LogicLevel.VILLAGE2_TILEMAP_SIZE_Y)
            };

            for (int i = 0; i < this.m_tileMaps.Length; i++)
            {
                this.m_tileMaps[i].GetPathFinder().SetAccurateLineOfSight(true);
            }

            this.m_battleGrid = new LogicBattleGrid(this);

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_workerManagers[i] = new LogicWorkerManager(this);
                this.m_gameObjectManagers[i] = new LogicGameObjectManager(this, i);
            }

            this.m_levelWidth = LogicLevel.LEVEL_WIDTH;
            this.m_levelHeight = LogicLevel.LEVEL_HEIGHT;
            this.m_offerManager = new LogicOfferManager(this);
            this.m_miniLevelManager = new LogicMiniLevelManager(this);
            this.m_seasonalDefenseManager = new LogicSeasonalDefenseManager(this);
            this.m_playArea = new LogicRect(3, 3, 47, 47);
            this.m_cooldownManager = new LogicCooldownManager();
            this.m_battleOptionsManager = new LogicBattleOptionsManager(this);
            this.m_battleLog = new LogicBattleLog(this);
            this.m_missionManager = new LogicMissionManager(this);
            this.m_layoutState = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
            this.m_layoutCooldown = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
            this.m_layoutDisabledUntil = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
            this.m_layoutStateVillage2 = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
            this.m_unplacedBuildings = new LogicArrayList<LogicDataSlot>();
            this.m_newShopBuildings = new LogicArrayList<int>();
            this.m_newShopTraps = new LogicArrayList<int>();
            this.m_newShopDecos = new LogicArrayList<int>();

            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
            LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);
            LogicDataTable decoTable = LogicDataTables.GetTable(LogicDataType.DECO);

            this.m_newShopBuildings.EnsureCapacity(buildingTable.GetItemCount());

            for (int i = 0; i < buildingTable.GetItemCount(); i++)
            {
                this.m_newShopBuildings.Add(0);
            }

            this.m_newShopBuildings.EnsureCapacity(trapTable.GetItemCount());

            for (int i = 0; i < trapTable.GetItemCount(); i++)
            {
                this.m_newShopTraps.Add(0);
            }

            this.m_newShopBuildings.EnsureCapacity(decoTable.GetItemCount());

            for (int i = 0; i < decoTable.GetItemCount(); i++)
            {
                this.m_newShopDecos.Add(0);
            }

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                this.m_layoutState.Add(0);
            }
            
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                this.m_layoutCooldown.Add(0);
                this.m_layoutDisabledUntil.Add(0);
            }
            
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                this.m_layoutStateVillage2.Add(0);
            }
            
            for (int i = 0; i < LogicLevel.ARMY_PRESET_COUNT; i++)
            {
                this.m_armyNames.Add(string.Empty);
                this.m_armyPresets.Add(new LogicArrayList<LogicDataSlot>());
            }

            for (int i = 0; i < LogicLevel.SAVED_ARMY_LOADOUT_COUNT; i++)
            {
                this.m_savedArmyLoadouts.Add(new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED));
            }
        }

        public LogicGameMode GetGameMode()
        {
            return this.m_gameMode;
        }

        public int GetStolenEventTokens()
        {
            return this.m_stolenEventTokens;
        }

        public void SetStolenEventTokens(int value)
        {
            this.m_stolenEventTokens = value;
        }

        public LogicCalendar GetCalendar()
        {
            return this.m_gameMode.GetCalendar();
        }

        public LogicConfiguration GetLiveGlobalManager()
        {
            return this.m_gameMode.GetConfiguration();
        }

        public LogicGameListener GetGameListener()
        {
            return this.m_gameListener;
        }

        public void SetGameListener(LogicGameListener listener)
        {
            this.m_gameListener = listener;
        }

        public int GetBattleSpeedMultiplier() => this.m_battleSpeedMultiplier;
        public int GetBattlePauseStartSubTick() => this.m_battlePauseStartSubTick;

        public void SetBattleSpeedMultiplier(int multiplier)
        {
            this.m_battleSpeedMultiplier = multiplier;
            this.m_lastBattleSpeedChangeTick = this.m_time.GetTick();
            if (this.m_firstBattleSpeedChangeTick < 0)
                this.m_firstBattleSpeedChangeTick = this.m_lastBattleSpeedChangeTick;
        }

        internal void SetBattleSpeedWhilePaused(int multiplier)
        {
            if (multiplier == 0 && this.m_battleSpeedMultiplier != 0)
                this.m_battlePauseStartSubTick = this.m_time.GetTick();
            else if (multiplier != 0 && this.m_battleSpeedMultiplier == 0)
                this.m_battlePauseStartSubTick = -1;
            this.m_battleSpeedMultiplier = multiplier;
        }

        public int GetElapsedBattleSeconds()
        {
            if (this.GetState() != 2 || this.m_gameMode.IsInAttackPreparationMode())
                return -1;
            return LogicDataTables.GetGlobals().GetAttackLength(this.GetVillageType()) - this.m_gameMode.GetRemainingAttackSeconds(false);
        }

        public bool CanFastForwardBattle(LogicCalendarEventBattleFastForward settings)
        {
            if (this.m_npcVillage || this.m_borrowedArmyAttack || this.m_battleLog?.GetBattleStarted() != true)
                return false;

            int minimum;
            if (this.m_capitalDistrict != null)
            {
                if (!settings.GetEnabledInClanCapital())
                    return false;
                minimum = settings.GetCapitalMinSeconds();
            }
            else if (this.m_matchType == 8 || this.m_matchType == 9)
            {
                if (!settings.GetEnabledInBuilderBase())
                    return false;
                minimum = settings.GetBuilderBaseMinSeconds();
            }
            else
            {
                if (!settings.GetEnabledInHomeVillage())
                    return false;
                minimum = settings.GetMinSeconds();
            }
            int seconds = this.GetElapsedBattleSeconds();
            return seconds >= 0 && seconds >= minimum && (!settings.GetRequireNoActions() || !this.HasRemainingBattleActions());
        }

        private bool HasRemainingBattleActions()
        {
            LogicClientAvatar player = this.GetPlayerAvatar();
            if (player == null || this.m_battleLog == null)
                return false;

            if (this.GetVillageType() == 0 || this.m_capitalDistrict != null)
            {
                if (HasStock(player.GetUnits()) || HasStock(player.GetSpells()) || player.HasExpendableItems(this.m_matchType))
                    return true;
            }
            if (this.GetVillageType() == 1)
            {
                var slots = player.GetBuilderBaseUnitSlots();
                for (int i = 0; i < slots.Size(); i++)
                {
                    if (slots[i].Stage == this.GetCurrentStage() && slots[i].UnitCount > 0)
                        return true;
                }
                return false;
            }
            if (this.GetVillageType() != 0 || this.m_capitalDistrict != null)
                return false;

            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                var hero = (LogicHeroData) heroes.GetItemAt(i);
                if (hero.GetVillageType() == 0 && player.IsHeroAvailableForAttack(hero, this.CanDeployUpgradingHeroes()) && !this.IsAttackerHeroPlaced(hero))
                    return true;
            }
            if (this.m_battleLog.GetFirstSiegeMachine() == null && HasStock(player.GetCombatItemCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)))
                return true;
            if (!this.m_battleLog.IsAllianceUsed() && player.GetBattleAllianceUnits()?.Size() > 0)
                return true;

            var units = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
            for (int i = 0; i < units.Size(); i++)
            {
                LogicGameObject unit = units[i];
                if (unit.IsAlive() && unit.GetHitpointComponent()?.GetTeam() == 0 && unit.IsHero() &&
                    unit.GetSpecialAbilityComponent()?.CanBeActivatedByPlayer() == true)
                    return true;
            }
            return false;

            static bool HasStock(LogicArrayList<LogicDataSlot> items)
            {
                for (int i = 0; items != null && i < items.Size(); i++)
                {
                    if (items[i].GetCount() > 0)
                        return true;
                }
                return false;
            }
        }

        public bool GetValue1156() => this.m_value1156;
        public void SetValue1156(bool value) => this.m_value1156 = value;
        public int GetDebugSelectedDefensiveLayout() => this.m_debugSelectedDefensiveLayout;
        public void SetDebugSelectedDefensiveLayout(int value) => this.m_debugSelectedDefensiveLayout = value;

        public bool IsInvulnerable()
        {
            return this.m_invulnerable;
        }

        public void SetInvulnerable(bool state)
        {
            this.m_invulnerable = state;
        }

        public void SetEditModeShown()
        {
            this.m_editModeShown = true;
        }

        public void SetValue921(bool seen)
        {
            this.m_value921 = seen;
        }

        public void SetHelpOpened(bool opened)
        {
            this.m_helpOpened = opened;
        }

        public void SetValue922(bool opened)
        {
            this.m_value922 = opened;
        }

        public int GetPreviousBestWarStars()
        {
            return this.m_previousBestWarStars;
        }

        public void SetPreviousBestWarStars(int stars)
        {
            this.m_previousBestWarStars = stars;
        }

        public int GetState()
        {
            if (this.m_gameMode != null)
                return this.m_gameMode.GetState();
            return 0;
        }

        public LogicReplay GetReplay()
        {
            return this.m_gameMode.GetReplay();
        }

        public bool RecordNpcReplay()
        {
            return (this.m_matchType is 2 or 9 or 12) && LogicNpcAvatar.GetTrainerAvatar(this.m_homeOwnerAvatar) != null;
        }

        public bool IsNpcReplay()
        {
            return this.m_matchType is 2 or 9 or 12 && this.GetState() == 5;
        }

        public bool IsInHomeState()
        {
            return this.GetState() == 1 || this.GetState() == 4 && (this.m_gameMode.GetVisitType() == 7 || this.m_gameMode.GetVisitType() == 9);
        }

        public bool IsCapitalScout()
        {
            return this.GetState() == 4 && (this.m_gameMode.GetVisitType() == 10 || this.m_gameMode.GetVisitType() == 11);
        }

        public bool AllowLayoutChanges(bool value)
        {
            if (this.GetState() == 4 && this.m_capitalDistrict != null)
            {
                return this.m_gameMode.GetVisitType() == 9 || this.m_gameMode.GetVisitType() == 7 && value;
            }

            return this.GetState() == 1;
        }

        public bool IsActiveLayout(int layoutId)
        {
            return this.GetActiveLayout(this.m_currentVillageType) == layoutId || this.m_currentVillageType == 0 && this.m_capitalDistrict == null && this.m_warBase && this.m_warLayout == layoutId;
        }

        public bool GetAllowSpecialBuildings()
        {
            int state = this.GetState();
            int visitType = this.m_gameMode.GetVisitType();
            bool warVisit = state == 4 && (visitType == 1 || visitType == 3 || visitType == 4 || visitType == 5);

            if (state != 1 && (this.m_matchType == 5 || this.m_matchType == 7 || warVisit))
            {
                return false;
            }

            if (this.m_matchType == 3)
            {
                return this.m_gameMode.GetBattleModifierData() == null;
            }

            if (this.m_matchType == 10 || this.m_matchType == 15)
            {
                return false;
            }

            return this.m_matchType != 2 || this.m_npcData == null || this.m_npcData.GetAllowSpecialBuildings();
        }

        public void RemoveComponentFromComponentManager(LogicComponent component)
        {
            this.m_gameObjectManagers[component.GetParent().GetVillageType()].GetComponentManager().RemoveComponent(component);
        }

        public int GetMatchType()
        {
            return this.m_matchType;
        }

        public void SetMatchType(int matchType, LogicLong revengeId)
        {
            this.m_matchType = matchType;
            this.m_revengeId = revengeId;

            if (matchType == 2 || matchType == 9 || matchType == 12)
            {
                this.SetNpcVillage(true);
            }
            else
            {
                this.m_npcData = null;
            }
        }

        public LogicNpcData GetNpcData()
        {
            return this.m_npcData;
        }

        public void SetNpcData(LogicNpcData data)
        {
            this.m_npcData = data;
        }

        public void SetNpcVillageSize(LogicNpcAvatar npcAvatar)
        {
            if (this.m_currentVillageType == 1)
            {
                this.m_levelWidth = LogicLevel.VILLAGE2_LEVEL_WIDTH;
                this.m_levelHeight = LogicLevel.VILLAGE2_LEVEL_HEIGHT;
                this.m_playArea = new LogicRect(3, 3, 37, 37);
            }
            else if (npcAvatar.GetNpcData().GetCapitalDistrict() != null)
            {
                this.SetCapitalSize();
            }
            else if (npcAvatar.GetNpcData().UseFullMapSize())
            {
                this.m_levelWidth = LogicLevel.LEVEL_WIDTH;
                this.m_levelHeight = LogicLevel.LEVEL_HEIGHT;
                this.m_playArea = new LogicRect(3, 3, 47, 47);
            }
            else
            {
                this.m_levelWidth = LogicLevel.NPC_LEVEL_WIDTH;
                this.m_levelHeight = LogicLevel.NPC_LEVEL_HEIGHT;
                this.m_playArea = new LogicRect(0, 0, 44, 44);
            }
        }

        private void LoadNpcReplayMap()
        {
            LogicJSONNumber homeTypeNumber = this.m_levelJSON.GetJSONNumber("npc_home_type");

            if (homeTypeNumber == null)
            {
                return;
            }

            int homeType = homeTypeNumber.GetIntValue();

            if (homeType == LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
            {
                this.m_matchType = 12;
                this.SetCapitalSize();
            }
            else
            {
                this.m_matchType = 2;
                this.m_levelWidth = homeType != 0 ? LogicLevel.NPC_LEVEL_WIDTH : LogicLevel.LEVEL_WIDTH;
                this.m_levelHeight = homeType != 0 ? LogicLevel.NPC_LEVEL_HEIGHT : LogicLevel.LEVEL_HEIGHT;
                this.m_playArea = homeType != 0 ? new LogicRect(0, 0, 44, 44) : new LogicRect(3, 3, 47, 47);
            }

            LogicJSONArray sceneryArray = this.m_levelJSON.GetJSONArray("npc_replay_sceneries");

            this.m_npcReplaySceneries = new LogicArrayList<LogicVillageBackgroundData>();
            this.m_npcReplaySceneries.Add(sceneryArray != null
                                              ? (LogicVillageBackgroundData) LogicDataTables.GetDataById(sceneryArray.GetJSONNumber(0).GetIntValue(), LogicDataType.VILLAGE_BACKGROUND)
                                              : LogicDataTables.GetDefaultVillageBackground(homeType, 0));
        }

        private void SetCapitalSize()
        {
            this.m_levelWidth = LogicLevel.LEVEL_WIDTH;
            this.m_levelHeight = LogicLevel.LEVEL_HEIGHT;
            this.m_playArea = new LogicRect(0, 0, 50, 50);
        }

        public void SetRequiredReinforcements(LogicArrayList<LogicDataSlot> units, bool max)
        {
            this.m_requiredReinforcements = units;
            this.m_requiredReinforcementsMax = max;
        }

        public void SetRequiredReinforcements(LogicArrayList<LogicDataSlot> units)
        {
            this.m_requiredReinforcements = units;
        }

        public void SetTroopRequestMessage(string message)
        {
            this.m_troopRequestMessage = message;
        }

        public void SetWarTroopRequestMessage(string message)
        {
            this.m_warTroopRequestMessage = message;
        }

        public int GetRemainingClockTowerBoostTime()
        {
            return this.m_remainingClockTowerBoostTime;
        }

        public int GetRemainingBuilderBoostTime()
        {
            return this.m_remainingBuilderBoostTime;
        }

        public int GetRemainingBuilderBoostSeconds()
        {
            return this.m_workerManagers[0].GetBoostTimeRemaining();
        }

        public int GetWarLayout()
        {
            return this.m_warLayout;
        }

        public int GetActiveLayout(int villageType)
        {
            return villageType == 0 ? this.m_activeLayout : this.m_activeLayoutVillage2;
        }

        public int GetLayoutIndex()
        {
            return this.GetLayoutIndex(this.m_currentVillageType);
        }

        public int GetLayoutIndex(int villageType)
        {
            int visitType = this.m_gameMode.GetVisitType();

            if (this.GetArrangedWar() && visitType != 5 && this.m_arrangedWarBase)
            {
                return 7;
            }

            if (this.m_matchType == 5 || this.m_matchType == 7 || visitType == 1 || visitType >= 3 && visitType <= 5 || this.m_gameMode.GetVillageType() == 1)
            {
                return this.m_warLayout;
            }

            return this.GetActiveLayout(villageType);
        }

        public void SetActiveLayout(int layout, int villageType)
        {
            if (villageType == 0)
            {
                this.m_activeLayout = layout;
            }
            else
            {
                this.m_activeLayoutVillage2 = layout;
            }
        }

        public void SetActiveWarLayout(int layout)
        {
            this.m_warLayout = layout;
        }

        public void SetLayoutCooldown(int layout, int sourceLayout)
        {
            if (this.m_capitalDistrict != null)
            {
                this.m_layoutDisabledUntil[layout] = layout == sourceLayout ? this.GetEndOfCapitalRaid() : this.m_layoutDisabledUntil[sourceLayout];
                return;
            }

            if (this.m_homeOwnerAvatar != null && this.m_currentVillageType == 0 && (layout & 0xFFFFFFFE) != 6 && (layout & ~1) != 12)
            {
                LogicGlobals globals = LogicDataTables.GetGlobals();

                if (this.m_homeOwnerAvatar.GetTownHallLevel() >= globals.GetChallengeBaseCooldownEnabledTownHall())
                {
                    this.m_layoutCooldown[layout] = layout == sourceLayout ? 15 * globals.GetChallengeBaseSaveCooldown() : this.m_layoutCooldown[sourceLayout] / 15 * 15;
                }
            }
        }

        private int GetEndOfCapitalRaid()
        {
            LogicArrayList<LogicCalendarEvent> events = this.m_gameMode.GetCalendar().GetActiveCalendarEvents();
            int currentTime = this.m_gameMode.GetCurrentTime();

            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i].GetCalendarEventType() == LogicCalendarEventCapitalRaid.EVENT_TYPE && currentTime >= events[i].GetStartTime() && currentTime < events[i].GetEndTime())
                {
                    return events[i].GetEndTime();
                }
            }

            return 0;
        }

        public bool IsLayoutLocked(int layoutId)
        {
            return layoutId < 12 && this.m_unlockedGemLayoutCount + 8 <= layoutId;
        }

        public int GetUnlockedGemLayoutCount()
        {
            return this.m_unlockedGemLayoutCount;
        }

        public void NewLayoutBought()
        {
            if (this.m_unlockedGemLayoutCount >= LogicDataTables.GetGlobals().GetLayoutCountWithGemPrice())
            {
                Debugger.Error("All layouts are already unlocked.");
            }

            this.m_unlockedGemLayoutCount += 1;
        }

        public int GetDefensiveLayout()
        {
            return this.m_defensiveLayout;
        }

        public void SetDefensiveLayout(int layout)
        {
            this.m_defensiveLayout = layout;
        }

        public int GetLayoutCooldownEditTicks(int index)
        {
            return this.GetLiveGlobalManager().IsDynamicFeatureFlagOn("SkipCooldownCheckForFC") ? 0 : this.m_layoutCooldown[index];
        }

        public int GetLayoutState(int idx, int villageType)
        {
            return villageType != 1 ? this.m_layoutState[idx] : this.m_layoutStateVillage2[idx];
        }

        public void SetLayoutState(int layoutId, int villageType, int state)
        {
            (villageType == 0 ? this.m_layoutState : this.m_layoutStateVillage2)[layoutId] = state;
        }

        public int GetTownHallLevel(int villageType)
        {
            LogicBuilding townHall = this.m_gameObjectManagers[villageType].GetTownHall();

            if (townHall != null)
            {
                return townHall.GetUpgradeLevel();
            }

            return 0;
        }

        public int GetRequiredTownHallLevelForLayout(int layoutId, int villageType)
        {
            if (villageType <= -1)
            {
                villageType = this.m_currentVillageType;
            }

            if (this.m_capitalDistrict != null)
            {
                return 0;
            }

            if (layoutId < 0 || layoutId > 11)
            {
                Debugger.Warning("unknown layout in getRequiredTownHallLevelForLayout");
                return 10000;
            }

            switch (layoutId)
            {
                case 0:
                case 1:
                    return 0;
                case 2:
                case 4:
                    if (villageType == 1)
                    {
                        return LogicDataTables.GetGlobals().GetLayoutTownHallLevelVillage2Slot2();
                    }

                    return LogicDataTables.GetGlobals().GetLayoutTownHallLevelSlot2();
                case 3:
                case 5:
                case 8:
                case 9:
                case 10:
                case 11:
                    if (villageType == 1)
                    {
                        return LogicDataTables.GetGlobals().GetLayoutTownHallLevelVillage2Slot3();
                    }

                    return LogicDataTables.GetGlobals().GetLayoutTownHallLevelSlot3();
                default:
                    return 0;
            }
        }

        public void SaveLayoutForArrangedWar(LogicClientAvatar avatar)
        {
            if (avatar != null && avatar.GetHasBeenInArrangedWar() && !this.m_arrangedWarBase)
            {
                this.SaveLayout(this.m_warBase ? this.m_warLayout : this.m_activeLayout, 7);
                this.m_arrangedWarBase = true;
            }
        }

        public virtual int GetLayoutEditTimestamp(int layout)
        {
            if ((uint) layout >= LAYOUT_COUNT || (uint) this.m_currentVillageType > 1)
                return 0;
            return (this.m_currentVillageType == 0 ? this.m_layoutEditTimestamps : this.m_layoutEditTimestampsV2)[layout];
        }

        public void LayoutEdited(int layout)
        {
            if ((uint) layout < LAYOUT_COUNT && (uint) this.m_currentVillageType <= 1)
            {
                (this.m_currentVillageType == 0 ? this.m_layoutEditTimestamps : this.m_layoutEditTimestampsV2)[layout] = this.m_gameMode.GetCurrentTime();
            }
        }

        public void ActiveLayoutEdited()
        {
            int layout = this.GetActiveLayout(this.m_currentVillageType);

            this.SetLayoutCooldown(layout, layout);
            this.LayoutEdited(layout);

            if (layout == this.m_selectedDefensiveLayout)
            {
                this.CopyLayoutCooldown(12, layout);
            }
        }

        public virtual void CopyLayoutCooldown(int destination, int source)
        {
            if ((uint) destination >= LAYOUT_COUNT || (uint) source >= LAYOUT_COUNT || (uint) this.m_currentVillageType > 1)
                return;
            var timestamps = this.m_currentVillageType == 0 ? this.m_layoutEditTimestamps : this.m_layoutEditTimestampsV2;
            timestamps[destination] = timestamps[source];
        }

        public virtual int GetLegendMatchmakingStartTimestamp() => this.m_gameMode.GetLegendMatchmakingStartTimestamp();
        public virtual int GetLegendMatchmakingEndTimestamp() => this.m_gameMode.GetLegendMatchmakingEndTimestamp();

        public virtual void SetLegendDefenseLayout(int layout, int timestamp)
        {
            if (this.m_selectedDefensiveLayout == layout)
                return;
            this.m_selectedDefensiveLayout = layout;
            this.m_lastDefenseSelectionTimestamp = timestamp;
        }

        public int GetSelectedDefensiveLayout() => this.m_selectedDefensiveLayout;
        public void SetSelectedDefensiveLayout(int index) => this.m_selectedDefensiveLayout = index;
        public void SetLayoutTimestamp(int index, int timestamp) => this.m_layoutEditTimestamps[index] = timestamp;
        public int GetLayoutTimestamp(int index) => this.m_layoutEditTimestamps[index];

        public void UpdateLegendLayouts()
        {
            int index = this.m_selectedDefensiveLayout;
            if (index == -1 || this.GetState() != 1 || this.m_matchType == 5 || this.m_matchType == 7 || this.m_gameMode.GetVillageType() == 1)
                return;
            LogicGameObjectManager manager = this.GetGameObjectManagerAt(0);
            if (this.GetHomeOwnerAvatar() is not LogicClientAvatar owner || manager == null)
                return;

            if (owner.GetLeagueTier() != LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER).GetItemCount() - 1)
            {
                if (index != this.GetLayoutIndex(0))
                    return;
                this.SaveLayout(index, 12, 0);
                this.SaveLayout(index, 13, 0);
            }
            else
            {
                if (this.m_layoutEditTimestamps[12] >= this.m_gameMode.GetLegendMatchmakingStartTimestamp())
                    return;
                if (manager.IsLayoutValidForLegends(12))
                    this.SaveLayout(12, 13, 0);
                if (!manager.IsLayoutValidForLegends(index))
                    return;
                this.SaveLayout(index, 12, 0);
            }
            if ((uint) index < LAYOUT_COUNT)
                this.m_layoutEditTimestamps[12] = this.m_layoutEditTimestamps[index];
        }

        public void SaveLayout(int inputLayoutId, int outputLayoutId)
        {
            this.SaveLayout(inputLayoutId, outputLayoutId, this.m_currentVillageType);
        }

        public void SaveLayout(int inputLayoutId, int outputLayoutId, int villageType)
        {
            if ((uint) villageType > 1)
            {
                return;
            }

            LogicArrayList<LogicComponent> layoutComponents = this.GetComponentManagerById(villageType).GetComponents(LogicComponentType.LAYOUT);

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();
                LogicVector2 layoutPosition = gameObject.GetPositionLayout(inputLayoutId, false);
                LogicVector2 editModePosition = gameObject.GetPositionLayout(inputLayoutId, true);

                gameObject.SetPositionLayoutXY(layoutPosition.m_x, layoutPosition.m_y, gameObject.GetStageLayout(inputLayoutId, false), outputLayoutId, false);
                gameObject.SetPositionLayoutXY(editModePosition.m_x, editModePosition.m_y, gameObject.GetStageLayout(inputLayoutId, true), outputLayoutId, true);

                if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    LogicBuilding building = (LogicBuilding) gameObject;

                    if (building.GetWeaponMode(inputLayoutId, false) != 0)
                    {
                        building.SetWeaponModeWithID(building.GetWeaponMode(inputLayoutId, false), outputLayoutId, false);
                    }

                    if (building.GetWeaponMode(inputLayoutId, true) != 0)
                    {
                        building.SetWeaponModeWithID(building.GetWeaponMode(inputLayoutId, true), outputLayoutId, true);
                    }

                    // Zero is a valid draft.
                    var variants = building.GetBuildingVariantComponent();
                    if (variants != null)
                    {
                        variants.SetVariant(variants.GetVariant(inputLayoutId, false), outputLayoutId, false);
                        if (variants.HasDraft(inputLayoutId))
                            variants.SetVariant(variants.GetVariant(inputLayoutId, true), outputLayoutId, true);
                        else
                            variants.ClearDraft(outputLayoutId);
                        if (outputLayoutId == this.GetLayoutIndex(villageType))
                            variants.RefreshState(outputLayoutId, false);
                    }

                    if (building.GetComponent(LogicComponentType.GUARDIAN) is LogicGuardianComponent guardians)
                    {
                        guardians.SetGuardian(guardians.GetGuardian(inputLayoutId, false), outputLayoutId, false);
                        guardians.SetGuardian(guardians.GetGuardian(inputLayoutId, true), outputLayoutId, true);
                    }

                    LogicSeasonalDefenseComponent seasonalDefenseComponent = gameObject.GetSeasonalDefenseComponent();

                    if (seasonalDefenseComponent != null)
                    {
                        if (seasonalDefenseComponent.GetCurrentArchetype(inputLayoutId, false) != seasonalDefenseComponent.GetCurrentArchetype(outputLayoutId, false))
                        {
                            seasonalDefenseComponent.SetArchetype(seasonalDefenseComponent.GetCurrentArchetype(inputLayoutId, false), outputLayoutId, false);
                        }

                        if (seasonalDefenseComponent.GetCurrentArchetype(inputLayoutId, true) != seasonalDefenseComponent.GetCurrentArchetype(outputLayoutId, true))
                        {
                            seasonalDefenseComponent.SetArchetype(seasonalDefenseComponent.GetCurrentArchetype(inputLayoutId, true), outputLayoutId, true);
                        }
                    }

                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent(false);

                    if (combatComponent != null)
                    {
                        if (combatComponent.HasAltAttackMode())
                        {
                            if (combatComponent.UseAltAttackMode(inputLayoutId, false) ^ combatComponent.UseAltAttackMode(outputLayoutId, false))
                            {
                                combatComponent.ToggleAttackMode(outputLayoutId, false);
                            }

                            if (combatComponent.UseAltAttackMode(inputLayoutId, true) ^ combatComponent.UseAltAttackMode(outputLayoutId, true))
                            {
                                combatComponent.ToggleAttackMode(outputLayoutId, true);
                            }
                        }

                        if (combatComponent.GetAttackerItemData().GetTargetingConeAngle() != 0)
                        {
                            int aimAngle1 = combatComponent.GetAimAngle(inputLayoutId, false);
                            int aimAngle2 = combatComponent.GetAimAngle(outputLayoutId, false);

                            if (aimAngle1 != aimAngle2)
                            {
                                combatComponent.ToggleAimAngle(aimAngle1 - aimAngle2, outputLayoutId, false);
                            }
                        }
                    }

                    if (building.IsWall())
                    {
                        building.SetGate(outputLayoutId, false, building.IsGate(inputLayoutId, false));
                        building.SetGate(outputLayoutId, true, building.IsGate(inputLayoutId, true));
                    }
                }
                else if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
                {
                    LogicTrap trap = (LogicTrap) gameObject;

                    if (trap.HasAirMode())
                    {
                        if (trap.IsAirMode(inputLayoutId, false) ^ trap.IsAirMode(outputLayoutId, false))
                        {
                            trap.ToggleAirMode(outputLayoutId, false);
                        }

                        if (trap.IsAirMode(inputLayoutId, true) ^ trap.IsAirMode(outputLayoutId, true))
                        {
                            trap.ToggleAirMode(outputLayoutId, true);
                        }
                    }

                    if (trap.GetTrapData().GetDirectionCount() > 0)
                    {
                        trap.SetTrapDirection(outputLayoutId, false, trap.GetTrapDirection(inputLayoutId, false));
                        trap.SetTrapDirection(outputLayoutId, true, trap.GetTrapDirection(inputLayoutId, true));
                    }
                }
                else if (gameObject.GetGameObjectType() == LogicGameObjectType.HERO_FLAG)
                {
                    LogicHeroFlag heroFlag = (LogicHeroFlag) gameObject;

                    heroFlag.SetDefendingHero(heroFlag.GetDefendingHero(inputLayoutId, false), outputLayoutId, false);
                    heroFlag.SetDefendingHero(heroFlag.GetDefendingHero(inputLayoutId, true), outputLayoutId, true);
                }
            }
        }

        public int GetBuildingCount(bool includeDestructed, bool includeLocked)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.BUILDING);
            int cnt = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) gameObjects[i];
                LogicBuildingData buildingData = building.GetBuildingData();
                LogicHitpointComponent hitpointComponent = building.GetHitpointComponent();

                if (includeLocked || !building.IsLocked())
                {
                    if (hitpointComponent != null)
                    {
                        if (!buildingData.IsWall())
                        {
                            if (includeDestructed)
                            {
                                ++cnt;
                            }
                            else
                            {
                                if (building.GetHitpointComponent().GetHitpoints() > 0)
                                {
                                    ++cnt;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (building.IsConstructing())
                    {
                        if (hitpointComponent != null)
                        {
                            if (!buildingData.IsWall())
                            {
                                if (includeDestructed)
                                {
                                    ++cnt;
                                }
                                else
                                {
                                    if (building.GetHitpointComponent().GetHitpoints() > 0)
                                    {
                                        ++cnt;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return cnt;
        }

        public void RefreshBuildingCounts()
        {
            this.m_aliveBuildingCount = this.GetBuildingCount(false, true);
            this.m_destructibleBuildingCount = this.GetBuildingCount(true, false);
        }

        public int GetTombStoneCnt()
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
            int cnt = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (((LogicObstacle) gameObjects[i]).GetObstacleData().IsTombstone())
                {
                    ++cnt;
                }
            }

            return cnt;
        }

        public bool CanAddTombstone(bool countGrassTombstones)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
            int cnt = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicObstacle obstacle = (LogicObstacle) gameObjects[i];

                if (countGrassTombstones && obstacle.IsGrassTombstone() || obstacle.IsTombstone())
                {
                    ++cnt;
                }
            }

            return cnt < (this.m_capitalDistrict != null ? 150 : 80);
        }

        public int GetTallgrassCnt()
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
            int cnt = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (((LogicObstacle) gameObjects[i]).GetObstacleData().IsTallGrass())
                {
                    ++cnt;
                }
            }

            return cnt;
        }

        public void DefenseStateEnded()
        {
            if (this.m_npcAttack != null)
            {
                this.m_npcAttack.Destruct();
                this.m_npcAttack = null;
            }

            this.SetVisitorAvatar(null);
        }

        public void DefenseStateStarted(LogicAvatar avatar)
        {
            this.SetVisitorAvatar(avatar);

            if (this.m_npcAttack != null)
            {
                this.m_npcAttack.Destruct();
                this.m_npcAttack = null;
            }

            this.m_npcAttack = new LogicNpcAttack(this);
            this.RefreshBuildingCounts();

            if (this.m_battleLog != null)
            {
                this.m_battleLog.Destruct();
                this.m_battleLog = null;
            }

            this.m_battleLog = new LogicBattleLog(this);
            this.m_battleLog.CalculateAvailableResources(this, this.m_matchType);

            this.SetOwnerInformationToBattleLog();
        }

        public int GetRemainingClockTowerBoostSeconds()
        {
            LogicBuilding clockTower = this.m_gameObjectManagers[1].GetClockTower();

            if (clockTower != null && !clockTower.IsConstructing())
            {
                return clockTower.GetRemainingBoostTime();
            }

            return 0;
        }

        public LogicArrayList<LogicDataSlot> GetUnplacedBuildings()
        {
            return this.m_unplacedBuildings;
        }

        public int GetUnplacedBuildingCountPerData(LogicData data)
        {
            if (this.m_unplacedBuildings != null)
            {
                int cnt = 0;

                for (int i = 0; i < this.m_unplacedBuildings.Size(); i++)
                {
                    if (this.m_unplacedBuildings[i].GetData() == data)
                    {
                        ++cnt;
                    }
                }

                return cnt;
            }

            return 0;
        }

        public int GetUnplacedBuildingCount(LogicData data, int upgradeLevel)
        {
            if (this.m_unplacedBuildings != null)
            {
                int cnt = 0;

                for (int i = 0; i < this.m_unplacedBuildings.Size(); i++)
                {
                    if (this.m_unplacedBuildings[i].GetData() == data && this.m_unplacedBuildings[i].GetCount() == upgradeLevel)
                    {
                        ++cnt;
                    }
                }

                return cnt;
            }

            return 0;
        }

        public LogicDataSlot GetUnplacedBuildingDataSlotPerData(LogicData data)
        {
            for (int i = 0; this.m_unplacedBuildings != null && i < this.m_unplacedBuildings.Size(); i++)
            {
                if (this.m_unplacedBuildings[i].GetData() == data)
                {
                    return this.m_unplacedBuildings[i];
                }
            }

            return null;
        }

        public bool UnplacedBuildingConsumed(LogicData data, int upgradeLevel)
        {
            if (this.m_unplacedBuildings != null)
            {
                for (int i = 0; i < this.m_unplacedBuildings.Size(); i++)
                {
                    LogicDataSlot slot = this.m_unplacedBuildings[i];

                    if (slot.GetData() == data && slot.GetCount() == upgradeLevel)
                    {
                        slot.SetCount(slot.GetCount() - 1);
                        this.m_unplacedBuildings.Remove(i);

                        return true;
                    }
                }
            }

            return false;
        }

        public LogicDeco GetFirstStoredDecoration(LogicDecoData data)
        {
            LogicArrayList<LogicGameObject> decos = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.DECO);

            for (int i = 0; i < decos.Size(); i++)
            {
                if (decos[i].GetData() == data && decos[i].GetTileX() == -1 && decos[i].GetTileY() == -1)
                {
                    return (LogicDeco) decos[i];
                }
            }

            return null;
        }

        public int GetStoredDecorationCount(LogicDecoData data)
        {
            LogicArrayList<LogicGameObject> decos = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.DECO);
            int count = 0;

            for (int i = 0; i < decos.Size(); i++)
            {
                if (decos[i].GetData() == data && decos[i].GetTileX() == -1 && decos[i].GetTileY() == -1)
                {
                    count += 1;
                }
            }

            return count;
        }

        public int GetLegacyStoredDecorationCount(LogicDecoData data)
        {
            return this.m_storedDecos.TryGetValue(data.GetInstanceID(), out int count) ? count : 0;
        }

        public void MoveAllDecosToLegacyStorage()
        {
            LogicArrayList<LogicGameObject> decos = new LogicArrayList<LogicGameObject>();
            decos.AddAll(this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.DECO));

            for (int i = 0; i < decos.Size(); i++)
            {
                LogicDecoData data = (LogicDecoData) decos[i].GetData();

                this.m_storedDecos[data.GetInstanceID()] = this.GetLegacyStoredDecorationCount(data) + 1;
                this.m_gameObjectManagers[this.m_currentVillageType].RemoveGameObject(decos[i]);
            }
        }

        public LogicOfferManager GetOfferManager()
        {
            return this.m_offerManager;
        }

        public bool IsLoadedFromSnapshot()
        {
            return this.m_loadedFromSnapshot;
        }

        public LogicAllianceGamesManager GetAllianceGamesManager()
        {
            return this.m_allianceGamesManager;
        }

        public LogicTraderManager GetTraderManager()
        {
            return this.m_traderManager;
        }

        public LogicProgressTrackEventManager GetProgressTrackEventManager()
        {
            return this.m_progressTrackEventManager;
        }

        public LogicStreakEventManager GetStreakEventManager()
        {
            return this.m_streakEventManager;
        }

        public LogicBattlePassManager GetBattlePassManager()
        {
            return this.m_battlePassManager;
        }

        public LogicSeasonalDefenseManager GetSeasonalDefenseManager()
        {
            return this.m_seasonalDefenseManager;
        }

        public LogicMiniLevelManager GetMiniLevelManager()
        {
            return this.m_miniLevelManager;
        }

        public int GetWidth()
        {
            return this.m_levelWidth;
        }

        public int GetHeight()
        {
            return this.m_levelHeight;
        }

        public int GetWidthInTiles(int villageType)
        {
            if (villageType == 1)
            {
                return LogicLevel.VILLAGE2_TILEMAP_SIZE_X;
            }

            return this.m_npcVillage || this.m_capitalDistrict != null ? this.m_levelWidth >> 9 : LogicLevel.TILEMAP_SIZE_X;
        }

        public int GetHeightInTiles(int villageType)
        {
            if (villageType == 1)
            {
                return LogicLevel.VILLAGE2_TILEMAP_SIZE_Y;
            }

            return this.m_npcVillage || this.m_capitalDistrict != null ? this.m_levelHeight >> 9 : LogicLevel.TILEMAP_SIZE_Y;
        }

        public bool IsBeforeBuilderBaseStages()
        {
            return !this.m_npcVillage && this.m_levelExpansionVersion < LogicLevel.LEVEL_EXPANSION_VERSION;
        }

        public int GetLevelExpansionVersion()
        {
            return this.m_levelExpansionVersion;
        }

        public void SetLevelExpansionVersion(int version)
        {
            this.m_levelExpansionVersion = version;
        }

        public bool GetBattleEndPending()
        {
            return this.m_battleEndPending;
        }

        public void EndBattle(bool byPlayer)
        {
            this.m_battleEndPending = true;
            this.m_battleEndedByPlayer = byPlayer;

            if (LogicDataTables.GetGlobals().UseDeployStep3StarsWarningPopup() && this.m_npcVillage && this.m_showDeploySteps && this.m_npcData.GetNpcType() != LogicNpcData.TYPE_CHALLENGE &&
                this.m_npcData.GetDeployStepCount() >= 1 && this.m_battleLog.GetStars() == 3)
            {
                this.m_battleEndPending = false;
                this.m_npcTutorialEndPending = true;
            }

            this.GetGameObjectManager().ClearRecalledUnits();
        }

        public bool IsNpcTutorialEndPending()
        {
            return this.m_npcTutorialEndPending;
        }

        public void EndNpcTutorial()
        {
            if (this.m_npcTutorialEndPending)
            {
                this.m_battleEndPending = true;
                this.m_npcTutorialEndPending = false;
            }
        }

        public bool IsBattleEndedByPlayer()
        {
            return this.m_battleEndedByPlayer;
        }

        public int GetVillageType()
        {
            return this.m_currentVillageType;
        }

        public void SetCurrentVillageType(int villageType)
        {
            int previousVillageType = this.m_currentVillageType;
            int stageCount = previousVillageType == 1 ? this.m_maxUnlockedStage + 1 : 1;

            this.m_currentVillageType = villageType;
            this.m_battleLog.SetVillageType(villageType);

            this.m_levelWidth = villageType == 1 ? LogicLevel.VILLAGE2_LEVEL_WIDTH : LogicLevel.LEVEL_WIDTH;
            this.m_levelHeight = villageType == 1 ? LogicLevel.VILLAGE2_LEVEL_HEIGHT : LogicLevel.LEVEL_HEIGHT;
            this.m_playArea = villageType == 1 ? new LogicRect(3, 3, 37, 37) : new LogicRect(3, 3, 47, 47);

            for (int i = 0; i < stageCount; i++)
            {
                this.m_tileMaps[i].RemoveAllGameObjects();
            }

            this.m_gameObjectManagers[previousVillageType].SetVillageVisible(false);
            this.m_gameObjectManagers[villageType].SetVillageVisible(true);
        }

        public string GetArmyName(int armyId)
        {
            return this.m_armyNames[armyId];
        }

        public LogicArrayList<LogicDataSlot> GetArmyPreset(int id)
        {
            return this.m_armyPresets[id];
        }

        public void SetArmyPreset(int id, LogicArrayList<LogicDataSlot> slots)
        {
            LogicDataSlot.CopyArray(slots, this.m_armyPresets[id]);
        }

        public void RemovePresetArmyCalendarTroops()
        {
            if (LogicDataTables.GetGlobals().CleanUpPresetArmiesFromCalendarUnits())
            {
                for (int i = 0; i < this.m_armyPresets.Size(); i++)
                {
                    LogicArrayList<LogicDataSlot> slots = this.m_armyPresets[i];

                    for (int j = slots.Size() - 1; j >= 0; j--)
                    {
                        if (!this.m_gameMode.GetCalendar().IsProductionEnabled((LogicCombatItemData) slots[j].GetData()))
                        {
                            slots.Remove(j);
                        }
                    }
                }
            }
        }

        public LogicArmyLoadout GetArmyLoadout(int type, int index)
        {
            switch (type)
            {
                case LogicArmyLoadout.TYPE_SAVED:
                case 4:
                case 5:
                case 6:
                case 7:
                    return this.m_savedArmyLoadouts[index];
                case LogicArmyLoadout.TYPE_FRIENDLY:
                    return this.m_friendlyArmyLoadout;
                case LogicArmyLoadout.TYPE_ACTIVE:
                    return this.m_activeArmyLoadout;
                default:
                    Debugger.Warning("unknown loadoutType in getArmyLoadout");
                    return this.m_activeArmyLoadout;
            }
        }

        public LogicArmyLoadout GetActiveArmyLoadout()
        {
            return this.m_activeArmyLoadout;
        }

        public LogicArmyLoadout GetFriendlyArmyLoadout()
        {
            return this.m_friendlyArmyLoadout;
        }

        public LogicArrayList<LogicArmyLoadout> GetSavedArmyLoadouts()
        {
            return this.m_savedArmyLoadouts;
        }

        public void SetActiveArmyLoadout(LogicArmyLoadout loadout, bool keepClanCastle)
        {
            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                if (!keepClanCastle || i != LogicArmySlotType.CLAN_CASTLE)
                {
                    this.m_activeArmyLoadout.SetSlots(i, loadout.GetSlots(i));
                }
            }

            if (!keepClanCastle)
            {
                this.SetRequiredReinforcementsFromLoadout(this.m_activeArmyLoadout);
            }
        }

        public void SetSavedArmyLoadout(LogicArmyLoadout loadout, int index)
        {
            this.m_savedArmyLoadouts[index] = new LogicArmyLoadout(loadout);
        }

        public void SetSavedArmyLoadout(LogicArmyLoadout loadout, int index, string name)
        {
            this.SetSavedArmyLoadout(loadout, index);
            this.m_savedArmyLoadouts[index].SetCustomName(name);
        }

        public void SetFriendlyArmyLoadout(LogicArmyLoadout loadout)
        {
            this.m_friendlyArmyLoadout = new LogicArmyLoadout(loadout);
        }

        public void SetRequiredReinforcementsFromLoadout(LogicArmyLoadout loadout)
        {
            this.m_requiredReinforcements = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                LogicClanCastleArmySlot slot = loadout.GetClanCastleSlotAt(i);
                this.m_requiredReinforcements.Add(new LogicDataSlot(slot.GetCombatItemData(), slot.GetCount()));
            }
        }

        // 2 ignore building and licence, 4 extra heroes, 8 locked heroes, items and pets.
        // 16 inactive events, 32 unlimited troops and siege machines, 64 keep hero order.
        public void ValidateArmyLoadout(LogicArmyLoadout loadout, int flags)
        {
            this.ValidateArmyHeroesLoadout(loadout, flags);
            this.ValidateArmyUnitsLoadout(loadout, flags);
            this.ValidateArmyCCLoadout(loadout, flags);
        }

        public void ValidateArmyHeroesLoadout(LogicArmyLoadout loadout, int flags)
        {
            LogicHeroTavernComponent heroTavernComponent = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

            if (heroTavernComponent == null && (flags & 12) != 12)
            {
                if ((flags & 8) == 0)
                {
                    loadout.ClearSlots(LogicArmySlotType.HERO);
                }

                return;
            }

            if (this.m_homeOwnerAvatar == null)
            {
                return;
            }

            int slotCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

            for (int i = 0; heroTavernComponent != null && (flags & 64) == 0 && i < slotCount; i++)
            {
                LogicHeroData hero = loadout.GetHeroSlotAt(i).GetHeroData();

                if (hero == null || heroTavernComponent.IsHeroUnlocked(hero))
                {
                    continue;
                }

                for (int j = i + 1; j < slotCount; j++)
                {
                    LogicHeroData nextHero = loadout.GetHeroSlotAt(j).GetHeroData();

                    if (nextHero != null && heroTavernComponent.IsHeroUnlocked(nextHero))
                    {
                        loadout.SwapSlots(LogicArmySlotType.HERO, i, j);
                        break;
                    }
                }
            }

            this.FillHeroesToArmyPresets(loadout, flags);

            LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
            {
                if ((flags & 4) == 0 && i >= heroTavernComponent.GetNumHeroSlots())
                {
                    break;
                }

                LogicHeroArmySlot slot = loadout.GetHeroSlotAt(i);
                LogicHeroData hero = slot.GetHeroData();

                if (hero == null || hero.GetVillageType() != 0 || (flags & 8) == 0 && !heroTavernComponent.IsHeroUnlocked(hero))
                {
                    slots.Add(new LogicHeroArmySlot());
                }
                else
                {
                    slots.Add(new LogicHeroArmySlot(hero, slot.GetPetData(), this.ValidateHeroItemsAndFallbackToDefaultItems(flags, slot),
                                                    LogicHeroArmySlot.IsModeAllowedForHero(slot.GetHeroMode(), hero)
                                                        ? slot.GetHeroMode()
                                                        : this.m_homeOwnerAvatar.GetHeroMode(hero)));
                }
            }

            this.ValidateHeroPetsAndReplaceWithAvailable(flags, slots);
            loadout.SetSlots(LogicArmySlotType.HERO, slots);
        }

        private void FillHeroesToArmyPresets(LogicArmyLoadout loadout, int flags)
        {
            int count = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent()?.GetNumHeroSlots() ?? 0;

            if (count == 0)
            {
                count = this.m_homeOwnerAvatar.GetHomeVillageHeroLineUp().Size();
            }

            if ((flags & 4) != 0)
            {
                count = LogicMath.Max(count, loadout.GetSlotsCount(LogicArmySlotType.HERO));
            }

            if (loadout.GetSlotsCount(LogicArmySlotType.HERO) == count)
            {
                return;
            }

            LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();

            for (int i = 0; i < count; i++)
            {
                slots.Add(i < loadout.GetSlotsCount(LogicArmySlotType.HERO) ? loadout.GetHeroSlotAt(i) : new LogicHeroArmySlot());
            }

            loadout.SetSlots(LogicArmySlotType.HERO, slots);
        }

        private LogicArrayList<LogicData> ValidateHeroItemsAndFallbackToDefaultItems(int flags, LogicHeroArmySlot slot)
        {
            LogicHeroData hero = slot.GetHeroData();
            LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();

            for (int i = 0; i < hero.GetItemSlotCount(); i++)
            {
                LogicCharacterItemData item = i < slot.GetItemDatas().Size() ? (LogicCharacterItemData) slot.GetItemDatas()[i] : null;

                items.Add(item != null && ((flags & 8) != 0 || this.m_homeOwnerAvatar.IsCharacterItemUnlocked(item)) &&
                          LogicHeroArmySlot.IsItemDataAllowedForHero(item, hero)
                              ? item
                              : null);
            }

            for (int i = 0; i < hero.GetDefaultItems().Size(); i++)
            {
                int emptyIndex = items.IndexOf(null);

                if (emptyIndex != -1 && items.IndexOf(hero.GetDefaultItems()[i]) == -1)
                {
                    items[emptyIndex] = hero.GetDefaultItems()[i];
                }
            }

            return items;
        }

        private void ValidateHeroPetsAndReplaceWithAvailable(int flags, LogicArrayList<LogicArmySlot> slots)
        {
            LogicArrayList<LogicPetData> availablePets = this.GetAvailablePets();

            for (int i = 0; i < slots.Size(); i++)
            {
                LogicHeroArmySlot slot = (LogicHeroArmySlot) slots[i];
                int index = availablePets.IndexOf(slot.GetPetData());

                if (index != -1 && LogicHeroArmySlot.IsPetDataAllowedForHero(slot.GetPetData(), slot.GetHeroData()))
                {
                    availablePets.Remove(index);
                }
            }

            for (int i = 0; i < slots.Size(); i++)
            {
                LogicHeroArmySlot slot = (LogicHeroArmySlot) slots[i];
                LogicPetData pet = slot.GetPetData();

                if (!LogicHeroArmySlot.IsPetDataAllowedForHero(pet, slot.GetHeroData()) ||
                    pet != null && (flags & 8) == 0 && pet.GetRequiredLaboratoryLevel(0) > this.m_homeOwnerAvatar.GetPetShopLevel())
                {
                    pet = null;

                    for (int j = 0; j < availablePets.Size() && pet == null; j++)
                    {
                        if (LogicHeroArmySlot.IsPetDataAllowedForHero(availablePets[j], slot.GetHeroData()))
                        {
                            pet = availablePets[j];
                            availablePets.Remove(j);
                        }
                    }
                }

                slot.TrySetPetData(pet);
            }
        }

        // Pets with the same required level keep the order of the table.
        private LogicArrayList<LogicPetData> GetAvailablePets()
        {
            LogicArrayList<LogicPetData> pets = new LogicArrayList<LogicPetData>();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PET);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicPetData pet = (LogicPetData) table.GetItemAt(i);

                if (pet.IsDeprecated() || pet.IsSecondaryTroop() || pet.IsEnableByCalendar() || pet.GetVillageType() != 0 ||
                    pet.GetRequiredLaboratoryLevel(0) > this.m_homeOwnerAvatar.GetPetShopLevel())
                {
                    continue;
                }

                int index = pets.Size();

                while (index > 0 && pets[index - 1].GetRequiredLaboratoryLevel(0) > pet.GetRequiredLaboratoryLevel(0))
                {
                    index--;
                }

                pets.Add(index, pet);
            }

            return pets;
        }

        public void ValidateArmyUnitsLoadout(LogicArmyLoadout loadout, int flags)
        {
            if (this.m_homeOwnerAvatar != null)
            {
                this.ValidateArmyUnitSlots(loadout, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, flags);
                this.ValidateArmyUnitSlots(loadout, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL, flags);
                this.ValidateArmyUnitSlots(loadout, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE, flags);
            }
        }

        private void ValidateArmyUnitSlots(LogicArmyLoadout loadout, int combatItemType, int flags)
        {
            int slotType = LogicArmySlotType.GetUnitSlotType(combatItemType);
            LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();
            int freeCapacity = (flags & (slotType == LogicArmySlotType.SPELL ? 2 : 32)) != 0
                ? 1000
                : this.m_gameObjectManagers[0].GetUnitProduction(combatItemType).GetMaxArmyCapacity();

            for (int i = 0; i < loadout.GetSlotsCount(slotType) && freeCapacity > 0; i++)
            {
                LogicArmySlot slot = loadout.GetSlotAt(slotType, i);
                LogicCombatItemData data = slot.GetCombatItemData();

                if (data == null || !this.IsValidArmyUnit(slotType, data, flags))
                {
                    continue;
                }

                int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, this.GetPlayerAvatar().GetUnitUpgradeLevel(data));
                int count = LogicMath.Min(slot.GetCount(), freeCapacity);
                int usedCapacity = housingSpace * count;

                if (usedCapacity > freeCapacity)
                {
                    count = freeCapacity / housingSpace;
                }

                if (count > 0)
                {
                    LogicArmySlot newSlot = slot.Clone();

                    newSlot.TrySetCount(count);
                    slots.Add(newSlot);
                    freeCapacity -= usedCapacity;
                }
            }

            loadout.SetSlots(slotType, slots);
        }

        private bool IsValidArmyUnit(int slotType, LogicCombatItemData data, int flags)
        {
            if (data.GetVillageType() != 0 || !data.IsProductionEnabled() || (flags & 16) == 0 && !this.GetCalendar().IsProductionEnabled(data))
            {
                return false;
            }

            if (slotType == LogicArmySlotType.TROOP && ((LogicCharacterData) data).IsSecondaryTroop())
            {
                return false;
            }

            bool needsLicence = slotType == LogicArmySlotType.SPELL || (flags & 2) == 0;

            if (needsLicence && !this.m_superLicencesManager.IsAllowed(data) &&
                (slotType != LogicArmySlotType.TROOP || !this.m_superLicencesManager.CouldBeAllowed(data)))
            {
                return false;
            }

            if ((flags & 2) != 0)
            {
                return true;
            }

            LogicBuilding productionHouse = this.m_gameObjectManagers[0].GetHighestBuilding(data.GetProductionHouseData());

            return productionHouse != null && data.IsUnlockedForProductionHouseLevel(productionHouse.GetUpgradeLevel(), this) &&
                   (slotType == LogicArmySlotType.SIEGE || this.m_expiredTempTroops.IndexOf(data) == -1);
        }

        public void ValidateArmyCCLoadout(LogicArmyLoadout loadout, int flags)
        {
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicBuilding allianceCastle = this.m_gameObjectManagers[0].GetAllianceCastle();
            LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();
            int stateHash = loadout.GetStateHash(LogicArmySlotType.CLAN_CASTLE);
            int[] freeCapacity = new int[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE + 1];

            if (allianceCastle == null || allianceCastle.IsLocked())
            {
                playerAvatar.GetChangeListener().SetAllianceCastleLevel(-1);
                playerAvatar.SetAllianceCastleLevel(-1);
            }
            else
            {
                for (int i = 0; i < freeCapacity.Length; i++)
                {
                    freeCapacity[i] = playerAvatar.GetAllianceCastleTotalCapacity(i);
                }
            }

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                LogicClanCastleArmySlot slot = loadout.GetClanCastleSlotAt(i);
                LogicCombatItemData data = slot.GetCombatItemData();
                int count = LogicMath.Min(slot.GetCount(), 1000);

                if (data == null || !data.CanBeDonated() || count < 1 || slot.GetLevel() < 0 || slot.GetLevel() >= data.GetUpgradeLevelCount())
                {
                    continue;
                }

                if ((flags & 16) == 0 && !this.GetCalendar().IsProductionEnabled(data))
                {
                    continue;
                }

                if ((flags & 2) == 0 && (data.GetVillageType() != 0 || data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()) ||
                                         data.IsEnabledBySuperLicence() && !LogicSuperLicenceData.FindLicenceGivingItem(data).IsEnabled(this.GetCalendar())))
                {
                    continue;
                }

                if ((flags & 32) == 0)
                {
                    int queueType = data.GetProductionQueueType();
                    int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, playerAvatar.GetUnitUpgradeLevel(data));
                    int usedCapacity = count * housingSpace;

                    count = LogicMath.Min(count, freeCapacity[queueType] / housingSpace);
                    freeCapacity[queueType] -= usedCapacity;
                }

                if (count > 0)
                {
                    slots.Add(new LogicClanCastleArmySlot(data, count, slot.GetLevel()));
                }
            }

            loadout.SetSlots(LogicArmySlotType.CLAN_CASTLE, slots);

            if (loadout.GetLoadoutType() == LogicArmyLoadout.TYPE_ACTIVE && loadout.GetStateHash(LogicArmySlotType.CLAN_CASTLE) != stateHash)
            {
                this.SetRequiredReinforcementsFromLoadout(loadout);
            }
        }

        public void ApplyActiveArmyLoadout(bool loading)
        {
            if (this.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                this.ValidateArmyLoadout(this.m_activeArmyLoadout, 0);
                this.ApplyActiveArmyLoadoutToUnits();
                this.ApplyActiveArmyLoadoutToHeroes(loading);
                this.ApplyRequiredReinforcementsToActiveLoadout();

                if (!loading)
                {
                    this.AutoFillClanCastle();
                }
            }
        }

        public void ApplyActiveArmyLoadoutToUnits()
        {
            this.ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            this.ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            this.ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
        }

        public void ApplyActiveArmyLoadoutToUnits(int combatItemType)
        {
            LogicArrayList<LogicDataSlot> units = this.m_homeOwnerAvatar.GetCombatItemCount(combatItemType);
            LogicArrayList<LogicDataSlot> newUnits = new LogicArrayList<LogicDataSlot>();
            int slotType = LogicArmySlotType.GetUnitSlotType(combatItemType);

            this.m_homeOwnerAvatar.SetActiveArmyLoadoutType(this.m_activeArmyLoadout.GetLoadoutType());

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();

                if (data.GetVillageType() != 0)
                {
                    continue;
                }

                int delta = (this.m_superLicencesManager.IsAllowed(data) ? this.m_activeArmyLoadout.GetSlotsItemCount(slotType, data) : 0) - units[i].GetCount();

                if (delta != 0)
                {
                    this.m_homeOwnerAvatar.CommodityCountChangeHelper(0, data, delta);
                }

                if (delta > 0)
                {
                    newUnits.Add(new LogicDataSlot(data, delta));
                }
                else if (delta < 0)
                {
                    this.m_gameObjectManagers[0].GetComponentManager().RemoveUnitsFromStorages(data, -delta);
                }
            }

            for (int i = 0; i < this.m_activeArmyLoadout.GetSlotsCount(slotType); i++)
            {
                LogicArmySlot slot = this.m_activeArmyLoadout.GetSlotAt(slotType, i);
                int delta = slot.GetCount() - this.m_homeOwnerAvatar.GetUnitCount(slot.GetCombatItemData());

                if (delta != 0 && this.m_superLicencesManager.IsAllowed(slot.GetCombatItemData()))
                {
                    this.m_homeOwnerAvatar.CommodityCountChangeHelper(0, slot.GetCombatItemData(), delta);

                    if (delta > 0)
                    {
                        newUnits.Add(new LogicDataSlot(slot.GetCombatItemData(), delta));
                    }
                }
            }

            for (int i = 0; i < newUnits.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) newUnits[i].GetData();
                LogicBuilding productionHouse = this.m_gameObjectManagers[0].GetHighestBuilding(data.GetProductionHouseData());

                for (int j = 0; productionHouse != null && j < newUnits[i].GetCount(); j++)
                {
                    this.m_gameObjectManagers[0].UnitFinished(data, productionHouse);
                }
            }
        }

        public void ApplyActiveArmyLoadoutToHeroes(bool loading)
        {
            LogicHeroTavernComponent heroTavernComponent = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

            if (heroTavernComponent == null || this.m_homeOwnerAvatar == null)
            {
                return;
            }

            this.ApplyArmyLoadoutToHeroes(this.m_activeArmyLoadout, heroTavernComponent);

            for (int i = 0; i < this.m_activeArmyLoadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
            {
                LogicHeroArmySlot slot = this.m_activeArmyLoadout.GetHeroSlotAt(i);
                LogicHeroData hero = slot.GetHeroData();

                if (hero == null || slot.GetHeroMode() == this.m_homeOwnerAvatar.GetHeroMode(hero))
                {
                    continue;
                }

                if (loading)
                {
                    slot.TrySetHeroMode(this.m_homeOwnerAvatar.GetHeroMode(hero));
                }
                else
                {
                    this.m_homeOwnerAvatar.SetHeroMode(hero, slot.GetHeroMode());
                    this.m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, hero, slot.GetHeroMode());
                }
            }
        }

        public void ApplyFriendlyArmyLoadoutToHeroes()
        {
            LogicHeroTavernComponent heroTavernComponent = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

            if (heroTavernComponent == null || this.m_homeOwnerAvatar == null)
            {
                return;
            }

            this.ValidateArmyHeroesLoadout(this.m_friendlyArmyLoadout, 0);
            this.ApplyArmyLoadoutToHeroes(this.m_friendlyArmyLoadout, heroTavernComponent);

            for (int i = 0; i < this.m_friendlyArmyLoadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
            {
                LogicHeroArmySlot slot = this.m_friendlyArmyLoadout.GetHeroSlotAt(i);
                LogicHeroData hero = slot.GetHeroData();

                if (hero == null)
                {
                    continue;
                }

                int heroMode = this.m_homeOwnerAvatar.GetHeroMode(hero);
                this.m_homeOwnerAvatar.SetPreviousHeroMode(hero, heroMode);
                this.m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(6, hero, heroMode);

                if (slot.GetHeroMode() != heroMode)
                {
                    this.m_homeOwnerAvatar.SetHeroMode(hero, slot.GetHeroMode());
                    this.m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, hero, slot.GetHeroMode());
                }
            }
        }

        private void ApplyArmyLoadoutToHeroes(LogicArmyLoadout loadout, LogicHeroTavernComponent heroTavernComponent)
        {
            LogicAvatarChangeListener listener = this.m_homeOwnerAvatar.GetChangeListener();
            LogicArrayList<LogicHeroData> heroes = new LogicArrayList<LogicHeroData>();

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
            {
                heroes.Add(loadout.GetHeroSlotAt(i).GetHeroData());
            }

            if (heroes.Size() > 0)
            {
                heroTavernComponent.SetOffensiveHeroLineup(heroes);
            }

            for (int i = 0; i < heroes.Size(); i++)
            {
                LogicHeroData hero = heroes[i];

                if (hero == null)
                {
                    continue;
                }

                LogicPetData pet = loadout.GetHeroSlotAt(i).GetPetData();

                if (pet != this.m_homeOwnerAvatar.GetPet(hero, false))
                {
                    LogicHeroData previousHero = pet != null ? this.m_homeOwnerAvatar.GetHeroForPet(pet) : null;

                    if (previousHero != null)
                    {
                        this.m_homeOwnerAvatar.SetPet(previousHero, 0);
                        listener.CommodityCountChanged(112, previousHero, 0);
                    }

                    this.m_homeOwnerAvatar.SetPet(hero, pet != null ? pet.GetGlobalID() : 0);
                    listener.CommodityCountChanged(112, hero, pet != null ? pet.GetGlobalID() : 0);
                }

                LogicArrayList<LogicData> items = loadout.GetHeroSlotAt(i).GetItemDatas();

                for (int j = 0; j < items.Size(); j++)
                {
                    LogicCharacterItemData item = (LogicCharacterItemData) items[j];
                    LogicCharacterItemData previousItem = this.m_homeOwnerAvatar.GetEquippedCharacterItemInSlot(hero, j);

                    if (item == previousItem)
                    {
                        continue;
                    }

                    if (previousItem != null)
                    {
                        this.m_homeOwnerAvatar.SetCharacterItemEquippedCharacter(previousItem, null);
                        this.m_homeOwnerAvatar.SetCharacterItemEquippedSlot(previousItem, -1);
                        listener.CommodityCountChanged(2, previousItem, 0);
                        listener.CommodityCountChanged(3, previousItem, -1);
                    }

                    this.m_homeOwnerAvatar.SetCharacterItemEquippedCharacter(item, hero);
                    this.m_homeOwnerAvatar.SetCharacterItemEquippedSlot(item, j);
                    listener.CommodityCountChanged(2, item, hero.GetGlobalID());
                    listener.CommodityCountChanged(3, item, j);
                }
            }
        }

        public void ApplyFriendlyArmyLoadoutToUnits()
        {
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicArrayList<LogicDataSlot> units = playerAvatar.GetPresetUnitList(1);

            for (int i = 0; i < units.Size(); i++)
            {
                if (units[i].GetCount() > 0)
                {
                    playerAvatar.CommodityCountChangeHelper(10, units[i].GetData(), -units[i].GetCount());
                }
            }

            playerAvatar.ClearPresetUnitList(1);
            this.ValidateArmyUnitsLoadout(this.m_friendlyArmyLoadout, 0);
            playerAvatar.SetFriendlyArmyLoadoutType(this.m_friendlyArmyLoadout.GetLoadoutType());

            for (int i = 0; i < LogicArmySlotType.CLAN_CASTLE; i++)
            {
                for (int j = 0; j < this.m_friendlyArmyLoadout.GetSlotsCount(i); j++)
                {
                    LogicArmySlot slot = this.m_friendlyArmyLoadout.GetSlotAt(i, j);
                    playerAvatar.CommodityCountChangeHelper(10, slot.GetCombatItemData(), slot.GetCount());
                }
            }
        }

        public void RefreshFriendlyArmyClanCastleUnits()
        {
            if (this.m_homeOwnerAvatar == null)
            {
                return;
            }

            this.ValidateArmyLoadout(this.m_friendlyArmyLoadout, 0);

            for (int i = 0; i < this.m_friendlyArmyLoadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                LogicClanCastleArmySlot slot = this.m_friendlyArmyLoadout.GetClanCastleSlotAt(i);
                slot.TrySetLevel(slot.GetCombatItemData().GetMaxDonationLevel(this.m_homeOwnerAvatar.GetAllianceCastleLevel()));
            }

            this.GetPlayerAvatar().SetFriendlyAllianceUnits(this.m_friendlyArmyLoadout);
        }

        public void ApplyRequiredReinforcementsToActiveLoadout()
        {
            this.m_activeArmyLoadout.ClearSlots(LogicArmySlotType.CLAN_CASTLE);

            for (int i = 0; i < this.m_requiredReinforcements.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) this.m_requiredReinforcements[i].GetData();
                int level = this.m_requiredReinforcementsMax
                    ? data.GetMaxDonationLevel(this.m_gameObjectManagers[0].GetAllianceCastle()?.GetUpgradeLevel() ?? -1)
                    : 0;

                this.m_activeArmyLoadout.TryAddSlot(new LogicClanCastleArmySlot(data, this.m_requiredReinforcements[i].GetCount(), level));
            }
        }

        public void FixNewHeroSlotsToPresetArmyLoadouts()
        {
            for (int i = 0; i < this.m_savedArmyLoadouts.Size(); i++)
            {
                this.FillHeroesToArmyPresets(this.m_savedArmyLoadouts[i], -1);
            }

            this.FillHeroesToArmyPresets(this.m_friendlyArmyLoadout, 0);
        }

        private void FillActiveHeroesToArmyLoadout(LogicArmyLoadout loadout)
        {
            LogicBuilding heroTavern = this.m_gameObjectManagers[0].GetHeroTavern();

            if (heroTavern == null)
            {
                loadout.ClearSlots(LogicArmySlotType.HERO);
                return;
            }

            if (loadout.GetSlotsCount(LogicArmySlotType.HERO) != 0)
            {
                return;
            }

            LogicHeroTavernComponent heroTavernComponent = heroTavern.GetHeroTavernComponent();
            LogicArrayList<LogicData> lineUp = this.m_homeOwnerAvatar.GetHomeVillageHeroLineUp();
            bool useLineUp = heroTavernComponent == null || heroTavernComponent.GetNumHeroSlots() == 0;
            int slotCount = useLineUp ? lineUp.Size() : heroTavernComponent.GetNumHeroSlots();

            for (int i = 0; i < slotCount; i++)
            {
                LogicHeroData hero = useLineUp ? (LogicHeroData) lineUp[i] : heroTavernComponent.GetHeroFromAttackingLineUp(i);

                loadout.GetSlots(LogicArmySlotType.HERO).Add(hero != null && hero.GetVillageType() == 0
                                                                 ? LogicHeroArmySlot.CreateFromAvatar(this.m_homeOwnerAvatar, hero)
                                                                 : new LogicHeroArmySlot());
            }
        }

        private void MigrateHeroesToArmyLoadout()
        {
            if (this.m_gameMode.GetState() != 1 || this.m_homeOwnerAvatar == null || !this.m_homeOwnerAvatar.IsClientAvatar())
            {
                return;
            }

            LogicHeroTavernComponent heroTavernComponent = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();
            bool armyLoadoutsEnabled = this.GetLiveGlobalManager().IsArmyLoadoutsEnabled();

            for (int i = 0; heroTavernComponent != null && !armyLoadoutsEnabled && i < heroTavernComponent.GetNumHeroSlots(); i++)
            {
                if (heroTavernComponent.GetHeroFromAttackingLineUp(i) == null)
                {
                    heroTavernComponent.FinalizeMigration();
                    break;
                }
            }

            if (this.m_migratedArmyLoadouts || !armyLoadoutsEnabled)
            {
                return;
            }

            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (this.m_homeOwnerAvatar.GetHeroState(hero) != 0 && hero.GetVillageType() == 0)
                {
                    this.m_homeOwnerAvatar.SetHeroToFullHealth(hero, true);
                }
            }

            this.FillActiveHeroesToArmyLoadout(this.m_activeArmyLoadout);

            for (int i = 0; i < this.m_savedArmyLoadouts.Size(); i++)
            {
                if (this.m_savedArmyLoadouts[i].GetCustomName().Length == 0 && i < this.m_armyNames.Size())
                {
                    this.m_savedArmyLoadouts[i].SetCustomName(this.m_armyNames[i]);
                }

                this.FillHeroesToArmyPresets(this.m_savedArmyLoadouts[i], 0);
            }
        }

        private void MigrateUnitsToArmyLoadout()
        {
            if (this.m_gameMode.GetState() != 1 || this.m_homeOwnerAvatar == null || !this.m_homeOwnerAvatar.IsClientAvatar() || this.m_migratedArmyLoadouts ||
                !this.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return;
            }

            this.m_migratedArmyLoadouts = true;
            this.m_gameObjectManagers[0].GetUnitProduction(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER).SpeedUp();
            this.m_gameObjectManagers[0].GetUnitProduction(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL).SpeedUp();
            this.m_gameObjectManagers[0].GetUnitProduction(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE).SpeedUp();

            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            int minHousing = 70 * this.m_gameObjectManagers[this.m_currentVillageType].GetComponentManager().GetTotalMaxHousing(0) / 100;

            if (playerAvatar.GetUnitsTotalCapacity() < minHousing && this.GetPreviousArmyTotalHousingCount() > minHousing)
            {
                this.CopyPreviousArmyToCurrent();
            }

            LogicArrayList<LogicDataSlot> friendlyUnits = playerAvatar.GetPresetUnitList(1);
            LogicLevel.SetArmyLoadoutUnits(this.m_friendlyArmyLoadout, friendlyUnits);

            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

            units.AddAll(playerAvatar.GetCombatItemCount(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER));
            units.AddAll(playerAvatar.GetCombatItemCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL));
            units.AddAll(playerAvatar.GetCombatItemCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE));
            LogicLevel.SetArmyLoadoutUnits(this.m_activeArmyLoadout, units);

            if (friendlyUnits.Size() == 0)
            {
                LogicLevel.SetArmyLoadoutUnits(this.m_friendlyArmyLoadout, units);
            }

            if (!this.m_friendlyArmyLoadout.IsEmpty())
            {
                this.m_friendlyArmyLoadout.ClearSlots(LogicArmySlotType.HERO);
                this.FillActiveHeroesToArmyLoadout(this.m_friendlyArmyLoadout);
            }

            for (int i = 0; i < this.m_armyPresets.Size(); i++)
            {
                LogicArmyLoadout loadout = this.m_savedArmyLoadouts[i];
                LogicLevel.SetArmyLoadoutUnits(loadout, this.m_armyPresets[i]);

                if (!loadout.IsEmpty())
                {
                    loadout.ClearSlots(LogicArmySlotType.HERO);
                    this.FillActiveHeroesToArmyLoadout(loadout);
                }
            }
        }

        private static void SetArmyLoadoutUnits(LogicArmyLoadout loadout, LogicArrayList<LogicDataSlot> units)
        {
            LogicArrayList<LogicArmySlot> troopSlots = new LogicArrayList<LogicArmySlot>();
            LogicArrayList<LogicArmySlot> spellSlots = new LogicArrayList<LogicArmySlot>();
            LogicArrayList<LogicArmySlot> siegeSlots = new LogicArrayList<LogicArmySlot>();

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();
                int count = units[i].GetCount();

                if (count < 1)
                {
                    continue;
                }

                switch (data.GetProductionQueueType())
                {
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                        troopSlots.Add(new LogicTroopArmySlot((LogicCharacterData) data, count));
                        break;
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                        spellSlots.Add(new LogicSpellArmySlot((LogicSpellData) data, count));
                        break;
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                        siegeSlots.Add(new LogicSiegeArmySlot((LogicCharacterData) data, count));
                        break;
                }
            }

            loadout.SetSlots(LogicArmySlotType.TROOP, troopSlots);
            loadout.SetSlots(LogicArmySlotType.SPELL, spellSlots);
            loadout.SetSlots(LogicArmySlotType.SIEGE, siegeSlots);
        }

        public int GetPreviousArmyTotalHousingCount()
        {
            LogicArrayList<LogicDataSlot> units = this.GetPlayerAvatar().GetPresetUnitList(0);
            int housing = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();

                if (data.GetDataType() == LogicDataType.CHARACTER && data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
                    !data.IsEnableByCalendar() && !data.IsEnabledBySuperLicence() && data.IsProductionEnabled())
                {
                    housing += LogicGamePlayUtil.GetHousingSpace(data, this.GetPlayerAvatar().GetUnitUpgradeLevel(data)) * units[i].GetCount();
                }
            }

            return housing;
        }

        public void CopyPreviousArmyToCurrent()
        {
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicDataTable[] tables = { LogicDataTables.GetTable(LogicDataType.CHARACTER), LogicDataTables.GetTable(LogicDataType.SPELL) };

            for (int i = 0; i < tables.Length; i++)
            {
                for (int j = 0; j < tables[i].GetItemCount(); j++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) tables[i].GetItemAt(j);
                    bool copied = !data.IsEnableByCalendar() && !data.IsEnabledBySuperLicence() && data.IsProductionEnabled() &&
                                  data.GetProductionQueueType() != LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;

                    playerAvatar.SetUnitCount(data, copied ? playerAvatar.GetPresetUnitCount(data, 0) : 0);
                }
            }
        }

        private void MigrateHeroesGears()
        {
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
            LogicDataTable itemTable = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                if (hero.GetVillageType() != 0)
                {
                    continue;
                }

                LogicArrayList<LogicCharacterItemData> items = new LogicArrayList<LogicCharacterItemData>();

                for (int j = 0; j < itemTable.GetItemCount(); j++)
                {
                    LogicCharacterItemData item = (LogicCharacterItemData) itemTable.GetItemAt(j);

                    if (LogicDataPair.GetSecond(playerAvatar.GetCharacterItemEquippedCharacter(), item) == hero)
                    {
                        items.Add(item);
                    }
                }

                if (items.Size() == hero.GetItemSlotCount())
                {
                    continue;
                }

                for (int j = 0; j < items.Size(); j++)
                {
                    playerAvatar.SetCharacterItemEquippedCharacter(items[j], null);
                    playerAvatar.SetCharacterItemEquippedSlot(items[j], -1);
                    playerAvatar.GetChangeListener().CommodityCountChanged(2, items[j], 0);
                    playerAvatar.GetChangeListener().CommodityCountChanged(3, items[j], -1);
                }

                this.FillCharacterItemsWithDefault(hero);
            }
        }

        internal void FillCharacterItemsWithDefault(LogicHeroData hero)
        {
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicAvatarChangeListener listener = playerAvatar.GetChangeListener();

            int next = 0;
            for (int i = 0; i < hero.GetItemSlotCount(); i++)
            {
                if (playerAvatar.GetEquippedCharacterItemInSlot(hero, i) != null)
                    continue;
                LogicCharacterItemData item = (LogicCharacterItemData) hero.GetDefaultItems()[next++];
                int upgradeLevel = LogicMath.Max(0, hero.GetMigrationGearLevel(playerAvatar.GetUnitUpgradeLevel(hero)));

                playerAvatar.SetCharacterItemEquippedCharacter(item, hero);
                playerAvatar.SetCharacterItemEquippedSlot(item, i);
                playerAvatar.SetCharacterItemUpgradeLevel(item, upgradeLevel);
                listener.CommodityCountChanged(1, item, upgradeLevel);
                listener.CommodityCountChanged(2, item, hero.GetGlobalID());
                listener.CommodityCountChanged(3, item, i);
                this.GetGameListener()?.OnCharacterItemEquipped(hero, item, i);
            }
        }

        private void CleanupExcessAllianceUnits()
        {
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicArrayList<LogicUnitSlot> units = playerAvatar.GetAllianceUnits();
            int[] freeCapacity = new int[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE + 1];

            for (int i = 0; i < freeCapacity.Length; i++)
            {
                freeCapacity[i] = playerAvatar.GetAllianceCastleTotalCapacity(i);
            }

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();
                int level = units[i].GetLevel();
                int queueType = data.GetProductionQueueType();
                int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, level);

                if (housingSpace < 1)
                {
                    continue;
                }

                int maxCount = LogicMath.Max(freeCapacity[queueType] / housingSpace, 0);
                int excess = units[i].GetCount() - maxCount;

                if (excess > 0)
                {
                    playerAvatar.SetAllianceUnitCount(data, level, maxCount);

                    for (int j = 0; j < excess; j++)
                    {
                        playerAvatar.GetChangeListener().AllianceUnitRemoved(data, level);
                    }
                }

                freeCapacity[queueType] -= units[i].GetCount() * housingSpace;
            }
        }

        private void CleanupRequiredReinforcements()
        {
            if (this.m_homeOwnerAvatar == null)
            {
                return;
            }

            LogicCalendar calendar = this.GetCalendar();
            LogicBuilding castle = this.m_gameObjectManagers[0].GetAllianceCastle();
            bool hasCastle = castle != null && !castle.IsLocked();
            int castleLevel = hasCastle ? this.m_homeOwnerAvatar.GetAllianceCastleLevel() : -1;
            int[] freeCapacity = new int[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE + 1];

            for (int i = 0; hasCastle && i < freeCapacity.Length; i++)
            {
                freeCapacity[i] = LogicMath.Max(0, this.m_homeOwnerAvatar.GetAllianceCastleTotalCapacity(i));
            }

            LogicArrayList<LogicDataSlot> slots = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < this.m_requiredReinforcements.Size(); i++)
            {
                LogicDataSlot slot = this.m_requiredReinforcements[i];

                if (slot.GetCount() < 1 || !(slot.GetData() is LogicCombatItemData data) ||
                    !LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.CLAN_CASTLE, data) || data.DisallowDonation(0, castleLevel) ||
                    data.IsEnabledBySuperLicence() && LogicSuperLicenceData.FindLicenceGivingItem(data)?.IsEnabled(calendar) != true ||
                    data.GetHousingSpace() < 1)
                {
                    continue;
                }

                int type = data.GetCombatItemType();
                int count = LogicMath.Min(slot.GetCount(), freeCapacity[type] / data.GetHousingSpace());

                if (count < 1)
                {
                    continue;
                }

                freeCapacity[type] -= count * data.GetHousingSpace();
                int index = LogicDataSlot.GetDataIndex(slots, data);

                if (index != -1)
                {
                    slots[index].SetCount(slots[index].GetCount() + count);
                }
                else
                {
                    slot.SetCount(count);
                    slots.Add(slot);
                }
            }

            this.m_requiredReinforcements.Clear();
            this.m_requiredReinforcements.AddAll(slots);
        }

        private void CleanupClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
        {
            if (units == null || this.m_homeOwnerAvatar == null)
            {
                return;
            }

            LogicCalendar calendar = this.GetCalendar();
            LogicBuilding castle = this.m_gameObjectManagers[0].GetAllianceCastle();
            bool hasCastle = castle != null && !castle.IsLocked();
            int castleLevel = hasCastle ? this.m_homeOwnerAvatar.GetAllianceCastleLevel() : -1;
            int freeCapacity = hasCastle ? LogicMath.Max(0, this.m_homeOwnerAvatar.GetAllianceCastleTotalCapacity()) : 0;
            LogicArrayList<LogicUnitSlot> slots = new LogicArrayList<LogicUnitSlot>();

            for (int i = 0; i < units.Size() && slots.Size() < 50; i++)
            {
                if (!(units[i].GetData() is LogicCombatItemData data) || data.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ||
                    !LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.CLAN_CASTLE, data) || data.DisallowDonation(0, castleLevel) ||
                    data.IsEnabledBySuperLicence() && LogicSuperLicenceData.FindLicenceGivingItem(data)?.IsEnabled(calendar) != true ||
                    data.GetHousingSpace() < 1)
                {
                    continue;
                }

                int minLevel = LogicMath.Max(0, data.GetMinDonationLevel());
                int maxLevel = data.GetMaxDonationLevel(castleLevel);
                int count = LogicMath.Min(units[i].GetCount(), freeCapacity / data.GetHousingSpace());

                if (maxLevel < minLevel || count < 1)
                {
                    continue;
                }

                freeCapacity -= count * data.GetHousingSpace();
                slots.Add(new LogicUnitSlot(data, LogicMath.Clamp(units[i].GetLevel(), minLevel, maxLevel), count));
            }

            units.Clear();
            units.AddAll(slots);
        }

        private void CleanupExcessBoosters()
        {
            if (this.m_gameMode.GetState() != 1 || !this.GetLiveGlobalManager().IsArmyLoadoutsEnabled() || this.m_homeOwnerAvatar == null ||
                !this.m_homeOwnerAvatar.IsClientAvatar())
            {
                return;
            }

            LogicBoosterData booster = LogicDataTables.GetTrainingBoosterData();
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            int count = booster != null ? playerAvatar.GetBoosterCount(booster) : 0;

            if (count > 0)
            {
                playerAvatar.SetBoosterCount(booster, 0);
                playerAvatar.GetChangeListener().CommodityCountChanged(0, booster, 0);
                playerAvatar.AddFreeDiamonds(booster.GetDiamondValue() * count, 8);
            }
        }

        public LogicUpgradeTaskManager GetUpgradeTaskManager()
        {
            return this.m_upgradeTaskManager;
        }

        public LogicForge GetForge()
        {
            return this.m_forge;
        }

        public LogicVillagerApprenticeManager GetVillagerApprenticeManager()
        {
            return this.m_villagerApprenticeManager;
        }

        public LogicLastSeenManager GetLastSeenManager()
        {
            return this.m_lastSeenManager;
        }

        public LogicEventRewardTrackManager GetEventRewardTrackManager()
        {
            return this.m_eventRewardTrackManager;
        }

        public LogicLastEventIdStore GetLastEventIdStore()
        {
            return this.m_lastEventIdStore;
        }

        public int GetLastPlayed()
        {
            return this.m_lastPlayed;
        }

        public LogicReengagementManager GetReengagementManager()
        {
            return this.m_reengagementManager;
        }

        public LogicDailyLoginManager GetDailyLoginManager()
        {
            return this.m_dailyLoginManager;
        }

        public LogicRewardBoxManager GetRewardBoxManager()
        {
            return this.m_rewardBoxManager;
        }

        public LogicExpendableCombatItemManager GetExpendableCombatItemManager() => this.m_expendableCombatItemManager;

        public LogicIntermediateStorageManager GetIntermediateStorageManager()
        {
            return this.m_intermediateStorageManager;
        }

        public LogicCollectionItemManager GetCollectionItemManager() => this.m_collectionItemManager;

        public LogicCraftingEventManager GetCraftingEventManager() => this.m_craftingEventManager;

        public LogicSeasonPassManager GetSeasonPassManager() => this.m_seasonPassManager;

        public virtual LogicGuardianComponent GetGuardianComponent(LogicGameObject building) =>
            building?.GetComponent(LogicComponentType.GUARDIAN) as LogicGuardianComponent;

        public virtual void GuardianUpgradeStarted(LogicGuardianData guardian) =>
            this.m_gameListener?.GuardianUpgradeStarted(guardian);

        public virtual LogicGuardianManager GetGuardianManager() => this.m_guardianManager;

        public LogicSelectionManager GetSelectionManager()
        {
            return this.m_selectionManager;
        }

        public Manager.LogicChainOfferManager GetChainOfferManager() => this.m_chainOfferManager;

        public LogicEmoteManager GetEmoteManager() => this.m_emoteManager;

        public LogicConsumableManager GetConsumableManager()
        {
            return this.m_consumableManager;
        }

        public LogicSuperLicencesManager GetSuperLicencesManager()
        {
            return this.m_superLicencesManager;
        }

        public bool GetArrangedWar()
        {
            return this.m_warType == 1;
        }

        public int GetWarType()
        {
            return this.m_warType;
        }

        public bool GetArrangedWarBase()
        {
            return this.m_arrangedWarBase;
        }

        public void SetArrangedWarBase(bool value)
        {
            this.m_arrangedWarBase = value;
        }

        public void SetWarType(int warType)
        {
            this.m_warType = warType;
        }

        public void SetShadow(bool shadow)
        {
            this.m_shadow = shadow;
        }

        public void StripAndStoreHiddenObjects()
        {
            if (this.m_matchType is not (5 or 10 or 13 or 15))
            {
                return;
            }

            LogicGameObjectManager gameObjectManager = this.GetGameObjectManager();

            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);

            this.m_warBuildings = new LogicJSONArray(buildings.Size());
            this.m_warTraps = new LogicJSONArray(traps.Size());

            for (int i = 0; i < buildings.Size();)
            {
                if (((LogicBuildingData) buildings[i].GetData()).IsHidden())
                {
                    this.StripAndStoreGameObject(gameObjectManager, buildings[i], this.m_warBuildings);
                }
                else
                {
                    i += 1;
                }
            }

            for (int i = traps.Size() - 1; i >= 0; i--)
            {
                if (!((LogicTrapData) traps[i].GetData()).IsVisible())
                {
                    this.StripAndStoreGameObject(gameObjectManager, traps[i], this.m_warTraps);
                }
            }

            this.RefreshBuildingCounts();
        }

        private void StripAndStoreGameObject(LogicGameObjectManager gameObjectManager, LogicGameObject gameObject, LogicJSONArray jsonArray)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
            jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
            gameObject.SaveToSnapshot(jsonObject, 0, this.m_loadState);
            jsonArray.Add(jsonObject);
            gameObjectManager.RemoveGameObject(gameObject);
        }

        public LogicJSONArray GetWarBuildings()
        {
            return this.m_warBuildings;
        }

        public LogicJSONArray GetWarTraps()
        {
            return this.m_warTraps;
        }

        public LogicArrayList<LogicUnitSlot> GetWarCastleUnits()
        {
            return this.m_warCastleUnits;
        }

        public void SetWarBuildings(LogicJSONArray buildingArray)
        {
            this.m_warBuildings = buildingArray;
        }

        public void SetWarTraps(LogicJSONArray trapArray)
        {
            this.m_warTraps = trapArray;
        }

        public void SetWarCastleUnits(LogicArrayList<LogicUnitSlot> units)
        {
            this.m_warCastleUnits = units;
        }

        public LogicJSONArray RemoveWarBuildings()
        {
            LogicJSONArray warBuildings = this.m_warBuildings;
            this.m_warBuildings = null;
            return warBuildings;
        }

        public LogicJSONArray RemoveWarTraps()
        {
            LogicJSONArray warTraps = this.m_warTraps;
            this.m_warTraps = null;
            return warTraps;
        }

        public LogicArrayList<LogicUnitSlot> RemoveWarCastleUnits()
        {
            LogicArrayList<LogicUnitSlot> warCastleUnits = this.m_warCastleUnits;
            this.m_warCastleUnits = null;
            return warCastleUnits;
        }

        public void AddHiddenGameObjects(LogicJSONArray buildingArray, LogicJSONArray trapArray)
        {
            LogicGameObjectManager gameObjectManager = this.GetGameObjectManager();

            gameObjectManager.LoadGameObjectsJsonArray(buildingArray, true);
            gameObjectManager.LoadGameObjectsJsonArray(trapArray, true);

            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (((LogicBuildingData) buildings[i].GetData()).IsHidden())
                {
                    buildings[i].LoadingFinished();
                }
            }

            for (int i = 0; i < traps.Size(); i++)
            {
                traps[i].LoadingFinished();
            }

            this.m_battleGrid.Build();

            for (int i = 0; i < buildings.Size(); i++)
            {
                buildings[i].GetHeroBaseComponent()?.RefreshPatrolPath();
                buildings[i].GetBunkerComponent()?.RefreshPatrolPath();
                buildings[i].GetDefenceUnitProduction()?.RefreshPatrolPath();
                buildings[i].GetGuardianComponent()?.RefreshPatrolPath();
            }

            LogicArrayList<LogicGameObject> heroFlags = gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG);

            for (int i = 0; i < heroFlags.Size(); i++)
            {
                ((LogicHeroFlag) heroFlags[i]).RefreshPatrolPath(false);
            }
        }

        public void SetFriendlyChallengeClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
        {
            this.m_friendlyChallengeClanCastleUnits = units != null ? LogicLevel.CloneUnitSlots(units) : null;
        }

        public void SetLegendLeagueClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
        {
            this.m_legendLeagueClanCastleUnits = units != null ? LogicLevel.CloneUnitSlots(units) : null;
        }

        private static LogicArrayList<LogicUnitSlot> CloneUnitSlots(LogicArrayList<LogicUnitSlot> units)
        {
            LogicArrayList<LogicUnitSlot> clones = new LogicArrayList<LogicUnitSlot>(units.Size());

            for (int i = 0; i < units.Size(); i++)
            {
                clones.Add(new LogicUnitSlot(units[i].GetData(), units[i].GetLevel(), units[i].GetCount()));
            }

            return clones;
        }

        public void ClearUpgradesCompletedAway()
        {
            this.m_upgradesCompletedAway.Clear();
        }

        public bool SetNpcUnlockSeen(LogicNpcData data)
        {
            if (data.GetNpcType() != LogicNpcData.TYPE_TUTORIAL || data.GetTutorialUnlockTownHallLevel() > this.GetTownHallLevel(0) + 1)
            {
                return false;
            }

            this.m_npcMapsSeen.Set(data.GetInstanceID(), true);
            return true;
        }

        public bool IsNpcUnlockSeen(LogicNpcData data)
        {
            return data.GetNpcType() != LogicNpcData.TYPE_TUTORIAL || this.m_npcMapsSeen.Get(data.GetInstanceID());
        }

        public void SetSupportedCreator(string tag, int expiration)
        {
            this.m_creatorTag = tag;
            this.m_creatorExpiration = expiration;
        }

        public bool HasCurrentSupportedCreator()
        {
            return this.m_gameMode.GetCurrentTime() < this.m_creatorExpiration && this.m_creatorTag.Length != 0;
        }

        public void UpgradeCompleted(LogicData data, int upgradeLevel, bool force)
        {
            if (this.GetState() != 1 || force)
            {
                this.m_upgradesCompletedAway.Add(new LogicDataSlot(data, upgradeLevel));
            }
        }

        public void ClearUnplacedBuildings()
        {
            this.m_unplacedBuildings?.Clear();
            this.m_dormantDecorations.Clear();
        }

        public void ClearVillageBackgrounds()
        {
            this.m_villageBackgrounds.Clear();
            this.m_homeBackground = null;
            this.m_warBackground = null;

            for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
            {
                this.m_builderBaseBackgrounds[i] = null;
            }
        }

        public void ClearSeenVillageBackgrounds()
        {
            this.m_seenVillageBackgrounds.Clear();
        }

        public void ClearSkins()
        {
            this.m_skins.Clear();
        }

        public bool IsBorrowedArmyAttack()
        {
            return this.m_borrowedArmyAttack;
        }

        public void SetBorrowedArmyAttack(bool value)
        {
            this.m_borrowedArmyAttack = value;
        }

        public int GetNpcLevelAttackTime()
        {
            return this.m_homeOwnerAvatar.IsNpcAvatar() ? ((LogicNpcAvatar) this.m_homeOwnerAvatar).GetNpcData().GetAttackTimeSeconds() : 0;
        }

        public void SetArmyPresetName(int armyId, string name)
        {
            this.m_armyNames[armyId] = string.Concat(name.EnumerateRunes().Take(16));
        }

        public bool IsReadyForAttack()
        {
            return this.m_readyForAttack;
        }

        public void SetReadyForAttack(bool ready)
        {
            this.m_readyForAttack = ready;
        }

        public LogicBattleOptionsManager GetBattleOptionsManager() => this.m_battleOptionsManager;

        public int GetDestroyedBuildingCount()
        {
            return this.m_destructibleBuildingCount - this.m_aliveBuildingCount;
        }

        public LogicBattleGrid GetBattleGrid()
        {
            return this.m_battleGrid;
        }

        public LogicBattleLog GetBattleLog()
        {
            return this.m_battleLog;
        }

        public LogicTime GetLogicTime()
        {
            return this.m_time;
        }

        public LogicRect GetPlayArea()
        {
            return this.m_playArea;
        }

        public LogicAchievementManager GetAchievementManager()
        {
            return this.m_achievementManager;
        }

        public LogicActionsTracker GetActionsTracker()
        {
            return this.m_actionsTracker;
        }

        public LogicTaskManager GetTaskManager()
        {
            return this.m_taskManager;
        }

        public LogicMissionManager GetMissionManager()
        {
            return this.m_missionManager;
        }

        public LogicWorkerManager GetWorkerManagerById(int index)
        {
            return this.m_workerManagers[index];
        }

        public void AllocateGearUpWorker(LogicGameObject gameObject)
        {
            this.m_workerManagers[1].AllocateWorker(gameObject, true);
        }

        public void DeallocateGearUpWorker(LogicGameObject gameObject)
        {
            this.m_workerManagers[1].DeallocateWorker(gameObject);
        }

        public LogicGameObjectManager GetGameObjectManager()
        {
            return this.m_gameObjectManagers[this.m_currentVillageType];
        }

        public LogicGameObjectManager GetGameObjectManagerAt(int index)
        {
            return this.m_gameObjectManagers[index];
        }

        public LogicComponentManager GetComponentManager()
        {
            return this.m_gameObjectManagers[this.m_currentVillageType].GetComponentManager();
        }

        public LogicComponentManager GetComponentManagerById(int villageType)
        {
            return this.m_gameObjectManagers[villageType].GetComponentManager();
        }

        public LogicCooldownManager GetCooldownManager()
        {
            return this.m_cooldownManager;
        }

        public bool CanDeployUpgradingHeroes()
        {
            return this.m_friendlyReplay || this.m_gameMode.IsFriendlyAttack() || this.GetArrangedWar();
        }

        public bool GetAllowDirectHeroControls()
        {
            if (this.m_npcData != null)
                return this.m_npcData.GetDirectHeroControls();

            return this.m_homeOwnerAvatar != null && this.m_homeOwnerAvatar.GetAllowDirectHeroControlWhenAttacked();
        }

        public LogicTileMap GetTileMap()
        {
            return this.m_tileMaps[0];
        }

        public LogicTileMap GetTileMap(int stage)
        {
            return this.m_tileMaps[stage];
        }

        public LogicClientAvatar GetPlayerAvatar()
        {
            if (this.GetState() != 1 && this.GetState() != 3)
            {
                return (LogicClientAvatar) this.m_visitorAvatar;
            }

            return (LogicClientAvatar) this.m_homeOwnerAvatar;
        }

        public int GetHomeOwnerStoreGroup()
        {
            return this.m_homeOwnerAvatar is LogicClientAvatar homeOwnerAvatar ? homeOwnerAvatar.GetStoreGroup() : 100;
        }

        public LogicAvatar GetHomeOwnerAvatar()
        {
            return this.m_homeOwnerAvatar;
        }

        public LogicAvatarChangeListener GetHomeOwnerAvatarChangeListener()
        {
            return this.m_homeOwnerAvatar.GetChangeListener();
        }

        public int GetHomeOwnerLeagueType()
        {
            if (this.m_gameMode.GetState() == 1 && this.m_homeOwnerAvatar.IsClientAvatar())
            {
                return ((LogicClientAvatar) this.m_homeOwnerAvatar).GetLeagueType();
            }

            return this.m_homeOwnerLeagueType;
        }

        public LogicAvatar GetVisitorAvatar()
        {
            return this.m_visitorAvatar;
        }

        public LogicClientHome GetHome()
        {
            return this.m_home;
        }

        public void SetHome(LogicClientHome home, bool replay, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar)
        {
            this.m_home = home;
            this.m_levelJSON = (LogicJSONObject) LogicJSONParser.Parse(home.GetHomeJSON());
            this.m_offerManager.Init(homeOwnerAvatar is LogicClientAvatar homeOwnerClientAvatar ? homeOwnerClientAvatar.GetStoreGroup(this.GetCalendar()) : 100);

            LogicJSONBoolean warBaseBoolean = this.m_levelJSON.GetJSONBoolean("war_base");

            if (warBaseBoolean != null)
            {
                this.m_warBase = warBaseBoolean.IsTrue();
            }

            LogicJSONBoolean arrangedWarBoolean = this.m_levelJSON.GetJSONBoolean("arr_war_base");

            if (arrangedWarBoolean != null)
            {
                this.m_arrangedWarBase = arrangedWarBoolean.IsTrue();
            }

            LogicJSONObject allianceGamesObject = this.m_levelJSON.GetJSONObject("alliance_games");

            if (allianceGamesObject != null)
            {
                this.m_allianceGamesManager.Load(allianceGamesObject);
            }

            LogicJSONObject traderObject = this.m_levelJSON.GetJSONObject("trader");

            if (traderObject != null)
            {
                this.m_traderManager.Load(traderObject);
            }

            LogicJSONObject battlePassObject = this.m_levelJSON.GetJSONObject("battlepass");

            if (battlePassObject != null)
            {
                this.m_battlePassManager.Load(battlePassObject);
            }

            LogicJSONObject progressTrackEventObject = this.m_levelJSON.GetJSONObject("progress_track_event");

            if (progressTrackEventObject != null)
            {
                this.m_progressTrackEventManager.Load(progressTrackEventObject);
            }

            LogicJSONObject seasonalDefenseObject = this.m_levelJSON.GetJSONObject("seasonal_defense");

            if (seasonalDefenseObject != null)
            {
                this.m_seasonalDefenseManager.Load(seasonalDefenseObject);
            }

            LogicJSONObject streakEventObject = this.m_levelJSON.GetJSONObject("streak_event");

            if (streakEventObject != null)
            {
                this.m_streakEventManager.Load(streakEventObject);
            }

            LogicJSONObject intermediateStorageObject = this.m_levelJSON.GetJSONObject("intermediate_storage");

            if (intermediateStorageObject != null)
            {
                this.m_intermediateStorageManager.Load(intermediateStorageObject);
            }

            LogicJSONObject expendables = this.m_levelJSON.GetJSONObject("expendable_combat_items");
            if (expendables != null)
                this.m_expendableCombatItemManager.Load(expendables);

            LogicJSONObject rewardBoxesObject = this.m_levelJSON.GetJSONObject("reward_boxes");

            if (rewardBoxesObject != null)
            {
                this.m_rewardBoxManager.Load(rewardBoxesObject);
            }

            LogicJSONObject consumableObject = this.m_levelJSON.GetJSONObject("consumable");

            if (consumableObject != null)
            {
                this.m_consumableManager.Load(consumableObject);
            }

            LogicJSONObject reengageObject = this.m_levelJSON.GetJSONObject("reengage");

            if (reengageObject != null)
            {
                this.m_reengagementManager.Load(reengageObject, homeOwnerAvatar);
            }

            LogicJSONObject dailyLoginObject = this.m_levelJSON.GetJSONObject("dailylogin");

            if (dailyLoginObject != null)
            {
                this.m_dailyLoginManager.Load(dailyLoginObject);
            }

            LogicJSONObject superLicencesObject = this.m_levelJSON.GetJSONObject("superlicences");

            if (superLicencesObject != null)
            {
                this.m_superLicencesManager.Load(superLicencesObject);
            }

            LogicJSONObject miniLevelManagerObject = this.m_levelJSON.GetJSONObject("mini_level_manager");

            if (miniLevelManagerObject != null)
            {
                this.m_miniLevelManager.Load(miniLevelManagerObject);
            }

            if (this.m_levelJSON.GetJSONObject("guardian_manager") is LogicJSONObject guardians)
                this.m_guardianManager.Load(guardians);

            LogicJSONObject lastEventIdStoreObject = this.m_levelJSON.GetJSONObject("last_event_id_store");

            if (lastEventIdStoreObject != null)
            {
                this.m_lastEventIdStore.Load(lastEventIdStoreObject);
            }

            LogicJSONObject lastSeenObject = this.m_levelJSON.GetJSONObject("last_seen_manager");

            if (lastSeenObject != null)
            {
                this.m_lastSeenManager.Load(lastSeenObject);
            }

            if (this.m_levelJSON.GetJSONObject("crafting_event") is LogicJSONObject craftingEventObject)
                this.m_craftingEventManager.Load(craftingEventObject);

            if (this.m_levelJSON.GetJSONObject("hero_progression") is LogicJSONObject heroProgression)
                this.m_heroProgressionManager.Load(heroProgression);

            this.LoadHomeSettings(this.m_levelJSON);
            if (this.m_levelJSON.GetJSONObject("chain_offer") is LogicJSONObject chainOffer)
                this.m_chainOfferManager.Load(chainOffer);

            if (this.m_levelJSON.GetJSONObject("emotes") is LogicJSONObject emotes)
                this.m_emoteManager.Load(emotes);

            if (this.m_levelJSON.GetJSONObject("collection") is LogicJSONObject collectionItemObject)
                this.m_collectionItemManager.Load(collectionItemObject);

            if (this.m_levelJSON.GetJSONObject("season_pass_manager") is LogicJSONObject seasonPassObject)
                this.m_seasonPassManager.Load(seasonPassObject);

            LogicJSONObject eventRewardTrackObject = this.m_levelJSON.GetJSONObject("event_reward_track_manager");

            if (eventRewardTrackObject != null)
            {
                this.m_eventRewardTrackManager.Load(eventRewardTrackObject);
            }

            if (this.m_npcData?.GetCapitalDistrict() != null)
            {
                this.m_capitalDistrict = this.m_npcData.GetCapitalDistrict();
                this.m_capitalInfo = AllianceCapitalInfo.MakeDefaultCapitalInfo(this.m_capitalDistrict);
                this.SetCapitalSize();
            }

            LogicJSONNumber unlockedGemLayoutsNumber = this.m_levelJSON.GetJSONNumber("unlocked_gem_layouts");
            this.m_unlockedGemLayoutCount = unlockedGemLayoutsNumber != null ? unlockedGemLayoutsNumber.GetIntValue() : 0;
            this.m_maxUnlockedStage = LogicJSONHelper.GetInt(this.m_levelJSON, "unlocked_stages", 0) > 0 ? 1 : 0;
            this.m_npcMapsSeen.ReadFromJSON(this.m_levelJSON.GetJSONObject("npc_maps_seen"), LogicDataTables.GetTable(LogicDataType.NPC).GetItemCount());

            LogicJSONNumber activeLayoutNumber = this.m_levelJSON.GetJSONNumber("active_layout");

            if (activeLayoutNumber != null)
            {
                this.m_activeLayout = activeLayoutNumber.GetIntValue();
            }

            LogicJSONNumber activeLayout2Number = this.m_levelJSON.GetJSONNumber("act_l2");

            if (activeLayout2Number != null)
            {
                this.m_activeLayoutVillage2 = activeLayout2Number.GetIntValue();
            }

            if (this.m_activeLayout < 0)
            {
                this.m_activeLayout = 0;
            }

            if (this.m_activeLayoutVillage2 < 0)
            {
                this.m_activeLayoutVillage2 = 0;
            }

            LogicJSONNumber warLayoutNumber = this.m_levelJSON.GetJSONNumber("war_layout");

            if (warLayoutNumber != null)
            {
                this.m_warLayout = warLayoutNumber.GetIntValue();
            }
            else
            {
                this.m_warLayout = this.m_warBase ? 1 : this.m_activeLayout;
            }

            LogicJSONNumber defensiveLayoutNumber = this.m_levelJSON.GetJSONNumber("defensive_layout");
            this.m_defensiveLayout = defensiveLayoutNumber != null ? defensiveLayoutNumber.GetIntValue() :
                this.m_capitalDistrict != null ? this.m_activeLayout : this.m_activeLayoutVillage2;

            if (this.m_warLayout < 0)
            {
                this.m_warLayout = 0;
            }

            for (int i = 0; i < this.m_layoutState.Size(); i++)
            {
                this.m_layoutState[i] = 0;
            }

            LogicJSONArray layoutStateArray = this.m_levelJSON.GetJSONArray("layout_state");

            if (layoutStateArray != null)
            {
                int arraySize = layoutStateArray.Size();

                for (int i = 0; i < this.m_layoutState.Size(); i++)
                {
                    if (i >= arraySize)
                    {
                        break;
                    }

                    LogicJSONNumber numObject = layoutStateArray.GetJSONNumber(i);

                    if (numObject != null)
                    {
                        int num = numObject.GetIntValue();

                        if (num > -1)
                        {
                            this.m_layoutState[i] = num;
                        }
                    }
                }
            }

            for (int i = 0; i < this.m_layoutStateVillage2.Size(); i++)
            {
                this.m_layoutStateVillage2[i] = 0;
            }

            LogicJSONArray layoutState2Array = this.m_levelJSON.GetJSONArray("layout_state2");

            if (layoutState2Array != null)
            {
                int arraySize = layoutState2Array.Size();

                for (int i = 0; i < this.m_layoutStateVillage2.Size(); i++)
                {
                    if (i >= arraySize)
                    {
                        break;
                    }

                    LogicJSONNumber numObject = layoutState2Array.GetJSONNumber(i);

                    if (numObject != null)
                    {
                        int num = numObject.GetIntValue();

                        if (num > -1)
                        {
                            this.m_layoutStateVillage2[i] = num;
                        }
                    }
                }
            }

            for (int i = 0; i < this.m_layoutCooldown.Size(); i++)
            {
                this.m_layoutCooldown[i] = 0;
            }

            LogicJSONArray layoutCooldownArray = this.m_levelJSON.GetJSONArray("layout_cooldown");

            if (layoutCooldownArray != null)
            {
                int arraySize = layoutCooldownArray.Size();

                for (int i = 0; i < this.m_layoutCooldown.Size(); i++)
                {
                    if (i >= arraySize)
                    {
                        break;
                    }

                    LogicJSONNumber numObject = layoutCooldownArray.GetJSONNumber(i);

                    if (numObject != null)
                    {
                        int num = LogicMath.Min(numObject.GetIntValue(), 15 * LogicDataTables.GetGlobals().GetChallengeBaseSaveCooldown());

                        if (num > -1)
                        {
                            this.m_layoutCooldown[i] = num;
                        }
                    }
                }
            }

            LogicJSONArray layoutDisabledUntilArray = this.m_levelJSON.GetJSONArray("layout_disabled_until");

            for (int i = 0; i < this.m_layoutDisabledUntil.Size(); i++)
            {
                this.m_layoutDisabledUntil[i] = layoutDisabledUntilArray != null && i < layoutDisabledUntilArray.Size() ?
                    LogicMath.Max(layoutDisabledUntilArray.GetJSONNumber(i)?.GetIntValue() ?? 0, 0) : 0;
            }

            this.ClearUnplacedBuildings();

            LogicJSONArray unplacedArray = this.m_levelJSON.GetJSONArray("unplaced");

            if (unplacedArray != null)
            {
                int arraySize = unplacedArray.Size();

                for (int i = 0; i < arraySize; i++)
                {
                    LogicDataSlot dataSlot = new LogicDataSlot(null, 0);
                    dataSlot.ReadFromJSON(unplacedArray.GetJSONObject(i));

                    if (dataSlot.GetData() != null)
                    {
                        this.AddUnplacedBuilding(dataSlot);
                    }
                    else
                    {
                        this.AddDormantDecoration(unplacedArray.GetJSONObject(i));
                    }
                }
            }

            LogicJSONHelper.CopyMapFromJSON(this.m_levelJSON.GetJSONArray("stored_decos"), this.m_storedDecos);

            this.m_gameMode.GetCalendar().LoadProgress(this.m_levelJSON);
            this.m_lastPlayed = LogicJSONHelper.GetInt(this.m_levelJSON, "last_played", 0);
            this.LoadSkins();
            this.LoadVillageBackgrounds();

            if (this.m_gameMode.GetState() == 1)
            {
                this.RefreshHeroesRandomSkins(homeOwnerAvatar);
                this.RefreshVillagesRandomBackgrounds(homeOwnerAvatar);
            }

            LogicLevel.LoadOwnedData(this.m_levelJSON.GetJSONArray("temp_troops_currently_available"), this.m_tempTroopsCurrentlyAvailable, data => data is LogicCombatItemData);
            this.m_legendLeagueClanCastleUnits = LogicLevel.LoadUnitSlots(this.m_levelJSON.GetJSONArray("leg_cc"));
            this.m_friendlyChallengeClanCastleUnits = LogicLevel.LoadUnitSlots(this.m_levelJSON.GetJSONArray("fc_cc"));

            LogicJSONNumber waveNumObject = this.m_levelJSON.GetJSONNumber("wave_num");

            if (waveNumObject != null)
            {
                if (this.GetState() != 1)
                {
                    this.m_waveNumber = waveNumObject.GetIntValue();
                }
            }

            this.m_friendlyReplay = LogicJSONHelper.GetBool(this.m_levelJSON, "friendly_replay");
            if (LogicJSONHelper.GetBool(this.m_levelJSON, "arrWar"))
            {
                this.m_warType = 1;
            }

            bool war = LogicJSONHelper.GetBool(this.m_levelJSON, "war");
            bool direct = LogicJSONHelper.GetBool(this.m_levelJSON, "direct");

            if (LogicJSONHelper.GetBool(this.m_levelJSON, "rankedLeague"))
                this.SetMatchType(15, null);
            else if (LogicJSONHelper.GetBool(this.m_levelJSON, "legendary"))
            {
                this.SetMatchType(10, null);
            }
            else if (LogicJSONHelper.GetBool(this.m_levelJSON, "direct2"))
            {
                this.SetMatchType(8, null);
            }
            else if (direct)
            {
                this.SetMatchType(war ? 7 : 3, null);
            }
            else if (war)
            {
                this.SetMatchType(5, null);
            }
            else if (LogicJSONHelper.GetBool(this.m_levelJSON, "capitalRaid"))
            {
                this.SetMatchType(13, null);
            }
            else if (LogicJSONHelper.GetBool(this.m_levelJSON, "capitalFriendly"))
            {
                this.SetMatchType(11, null);
            }

            if (this.GetState() == 5 && this.m_levelJSON.GetJSONNumber("matchType") is LogicJSONNumber matchType &&
                matchType.GetIntValue() != this.m_matchType)
                this.SetMatchType(matchType.GetIntValue(), null);

            if (homeOwnerAvatar.IsNpcAvatar())
            {
                this.SetNpcVillageSize((LogicNpcAvatar) homeOwnerAvatar);
            }
            else if (this.GetState() == 5)
            {
                this.LoadNpcReplayMap();
            }

            if (!this.m_npcVillage)
            {
                LogicJSONNumber expVerNumber = this.m_levelJSON.GetJSONNumber("exp_ver");

                if (expVerNumber != null)
                {
                    this.m_levelExpansionVersion = expVerNumber.GetIntValue();
                }
                else
                {
                    this.m_levelExpansionVersion = 0;
                }
            }

            bool ownPlayArea = this.m_npcVillage || this.m_capitalDistrict != null;

            this.m_gameObjectManagers[0].SetPlayArea(ownPlayArea ? this.m_playArea : new LogicRect(3, 3, 47, 47));
            this.m_gameObjectManagers[1].SetPlayArea(ownPlayArea ? this.m_playArea : new LogicRect(3, 3, 37, 37));

            if (this.m_matchType == 9 && LogicJSONHelper.GetInt(this.m_levelJSON, "unlocked_stages", 0) >= 1)
            {
                int last = LogicJSONHelper.GetInt(this.m_levelJSON, "unlocked_stages", 0);
                this.m_remainingTrainerMaps = new LogicArrayList<LogicJSONObject>(last + 1);
                string village = LogicJSONParser.CreateJSONString(this.m_levelJSON);
                for (int stage = 0; stage <= last; stage++)
                {
                    LogicJSONObject map = LogicJSONParser.ParseObject(village);
                    LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("buildings2"));
                    LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("traps2"));
                    LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("decos2"));
                    LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("obstacles2"));
                    if (stage > 0)
                        map.Put("stage", new LogicJSONNumber(stage));
                    this.m_remainingTrainerMaps.Add(map);
                }
                this.m_levelJSON = this.GetBuilderBaseChallengeNextStage();
            }

            if (this.m_matchType == 8 || this.m_matchType == 9)
            {
                this.m_gameObjectManagers[0].LoadFromSnapshot(this.m_levelJSON);
                this.m_gameObjectManagers[1].LoadFromSnapshot(this.m_levelJSON);
                this.m_loadedFromSnapshot = true;
                this.m_stage = LogicJSONHelper.GetInt(this.m_levelJSON, "stage", 0);
            }
            else if (this.m_matchType == 3 || this.m_matchType == 5 || this.m_matchType == 7 || this.m_matchType == 10 ||
                     this.m_matchType == 11 || this.m_matchType == 12 || this.m_matchType == 13 || this.m_matchType == 15 ||
                     this.m_gameMode.GetVisitType() == 1 ||
                     this.m_gameMode.GetVisitType() == 2 ||
                     this.m_gameMode.GetVisitType() == 3 ||
                     this.m_gameMode.GetVisitType() == 4 ||
                     this.m_gameMode.GetVisitType() == 5 ||
                     this.IsCapitalScout())
            {
                this.m_loadState = LogicJSONHelper.GetBool(this.m_levelJSON, "load_state");
                this.m_gameObjectManagers[0].LoadFromSnapshot(this.m_levelJSON, this.m_loadState);
                this.m_loadedFromSnapshot = true;

                if (this.m_matchType is 5 or 10 or 15 && LogicDataTables.GetGlobals().ReadyForWarAttackCheck())
                {
                    this.m_readyForAttack = false;
                }
            }
            else
            {
                this.m_gameObjectManagers[0].Load(this.m_levelJSON);
                this.m_gameObjectManagers[1].Load(this.m_levelJSON);
                this.m_cooldownManager.Load(this.m_levelJSON);
                this.m_offerManager.Load(this.m_levelJSON);
                this.m_upgradeTaskManager.Load(this.m_levelJSON);
            }

            if (this.m_matchType != 8 && this.m_matchType != 9)
            {
                this.m_gameMode.GetCalendar().GetFastForwardHelper().Load(this.m_levelJSON);
            }

            if (!this.m_npcVillage && this.GetState() != 4)
            {
                if (this.GetState() != 5)
                {
                    while (this.m_levelExpansionVersion < LogicLevel.LEVEL_EXPANSION_VERSION && this.LevelExpansionVersionUpgrade(this.m_levelExpansionVersion, homeOwnerAvatar))
                    {
                        this.m_levelExpansionVersion += 1;
                    }
                }

                this.m_shopPersonalisation = !LogicJSONHelper.GetBool(this.m_levelJSON, "disableShopPersonalisation");
                this.m_lastNewsStorySeen = LogicJSONHelper.GetInt(this.m_levelJSON, "lastNewsStorySeen", 0);
                this.m_lastNameChange = LogicJSONHelper.GetInt(this.m_levelJSON, "last_name_change", 0);
                this.m_creatorTag = LogicJSONHelper.GetString(this.m_levelJSON, "creator_tag", string.Empty, false);
                this.m_creatorExpiration = LogicJSONHelper.GetInt(this.m_levelJSON, "creator_expiration", 0);
                LogicDataSlot.ReadFromJSON(this.m_levelJSON.GetJSONArray("upgradesCompletedAway"), this.m_upgradesCompletedAway);
                this.m_numCapitalUpgrades = LogicJSONHelper.GetInt(this.m_levelJSON, "num_capital_upgrades", 0);
                this.m_totalCapitalLoot = LogicJSONHelper.GetInt(this.m_levelJSON, "total_capital_loot", 0);
                this.m_forge.Load(this.m_levelJSON);
                this.m_parentalConsent = LogicJSONHelper.GetBool(this.m_levelJSON, "parentalConsent");
                this.m_resourceFestId = LogicJSONHelper.GetInt(this.m_levelJSON, "resourceFestId", 0);
                LogicJSONHelper.CopyIntArray(this.m_levelJSON.GetJSONArray("resourceFestBuildingTypes"), this.m_resourceFestBuildingTypes);
                LogicJSONHelper.CopyIntArray(this.m_levelJSON.GetJSONArray("anniversaryRewards"), this.m_anniversaryRewards);
            }

            if (!this.m_npcVillage)
            {
                this.m_villagerApprenticeManager.Load(this.m_levelJSON);
            }

            this.RefreshBuildingCounts();
            this.RefreshCapitalPlayerHouseGameObjects();

            this.SetHomeOwnerAvatar(homeOwnerAvatar);
            this.SetVisitorAvatar(visitorAvatar);
        }

        private void LoadSkins()
        {
            LogicLevel.LoadOwnedData(this.m_levelJSON.GetJSONArray("skins"), this.m_skins, data => data is LogicSkinData skin && !skin.IsDefaultSkin());
            LogicLevel.LoadOwnedData(this.m_levelJSON.GetJSONArray("selected_random_skins"), this.m_selectedRandomSkins, data => data is LogicSkinData);
            LogicJSONHelper.CopyMapFromJSON(this.m_levelJSON.GetJSONArray("selected_random_mode"), this.m_selectedRandomSkinModes);
        }

        private static void RemoveObjectsNotInStage(int stage, LogicJSONArray jsonArray)
        {
            for (int i = (jsonArray?.Size() ?? 0) - 1; i >= 0; i--)
            {
                if (LogicJSONHelper.GetInt(jsonArray.GetJSONObject(i), "s", 0) != stage)
                {
                    jsonArray.Remove(i);
                }
            }
        }

        private void LoadVillageBackgrounds()
        {
            Predicate<LogicData> notDefault = data => data is LogicVillageBackgroundData background && !background.IsDefaultBackground();

            LogicLevel.LoadOwnedData(this.m_levelJSON.GetJSONArray("vbgs"), this.m_villageBackgrounds, notDefault);
            LogicLevel.LoadOwnedData(this.m_levelJSON.GetJSONArray("sbgs"), this.m_seenVillageBackgrounds, notDefault);
            LogicLevel.LoadOwnedData(this.m_levelJSON.GetJSONArray("selected_random_background"), this.m_selectedRandomBackgrounds,
                                     data => data is LogicVillageBackgroundData);

            LogicJSONArray backgroundArray = this.m_levelJSON.GetJSONArray("bg");
            LogicVillageBackgroundData homeBackground = this.GetUsableBackground(backgroundArray, 0, LogicVillageBackgroundData.HOME_TYPE_HOME);
            LogicVillageBackgroundData warBackground = this.GetUsableBackground(backgroundArray, 1, LogicVillageBackgroundData.HOME_TYPE_WAR);

            this.m_homeBackground = homeBackground != null && !homeBackground.IsDefaultBackground() ? homeBackground : null;
            this.m_warBackground = warBackground != null && !warBackground.IsDefaultBackground() ? warBackground : null;

            LogicJSONArray builderBaseArray = backgroundArray != null && backgroundArray.Size() > 2 ? backgroundArray.GetJSONArray(2) : null;

            for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
            {
                this.m_builderBaseBackgrounds[i] = this.GetUsableBackground(builderBaseArray, i, LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE);
            }

            LogicJSONNumber randomModeNumber = this.m_levelJSON.GetJSONNumber("scenery_random_mode");

            if (randomModeNumber != null)
            {
                this.m_sceneryRandomMode = randomModeNumber.GetIntValue();
            }
            else
            {
                Dictionary<int, int> randomModes = new Dictionary<int, int>();
                LogicJSONHelper.CopyMapFromJSON(this.m_levelJSON.GetJSONArray("selected_random_background_mode"), randomModes);

                foreach (KeyValuePair<int, int> randomMode in randomModes)
                {
                    if (randomMode.Key <= LogicVillageBackgroundData.HOME_TYPE_CAPITAL && randomMode.Value >= 1)
                    {
                        this.m_sceneryRandomMode |= 1 << randomMode.Key;
                    }
                }
            }
        }

        private LogicVillageBackgroundData GetUsableBackground(LogicJSONArray backgroundArray, int index, int homeType)
        {
            LogicJSONNumber idNumber = backgroundArray != null && index < backgroundArray.Size() ? backgroundArray.GetJSONNumber(index) : null;
            LogicVillageBackgroundData data = idNumber != null
                ? (LogicVillageBackgroundData) LogicDataTables.GetDataById(idNumber.GetIntValue(), LogicDataType.VILLAGE_BACKGROUND)
                : null;

            if (data == null || !data.IsEnableByCalendar() && data.GetHomeType() != homeType)
            {
                return null;
            }

            return this.HasVillageBackground(data, false) ? data : null;
        }

        private static void LoadOwnedData(LogicJSONArray idArray, LogicArrayList<LogicData> datas, Predicate<LogicData> isValid)
        {
            for (int i = 0; idArray != null && i < idArray.Size(); i++)
            {
                LogicData data = LogicDataTables.GetDataById(idArray.GetJSONNumber(i).GetIntValue());

                if (isValid(data))
                {
                    datas.Add(data);
                }
            }
        }

        private static LogicArrayList<LogicUnitSlot> LoadUnitSlots(LogicJSONArray slotArray)
        {
            if (slotArray == null)
            {
                return null;
            }

            LogicArrayList<LogicUnitSlot> slots = new LogicArrayList<LogicUnitSlot>(slotArray.Size());

            for (int i = 0; i < slotArray.Size(); i++)
            {
                LogicUnitSlot slot = new LogicUnitSlot(null, 0, 0);
                slot.ReadFromJSON(slotArray.GetJSONObject(i));
                slots.Add(slot);
            }

            return slots;
        }

        public void SaveClanCapitalToJSON(LogicJSONObject jsonObject, int layoutId)
        {
            if (layoutId == -1)
            {
                this.m_gameObjectManagers[0].SaveToSnapshot(jsonObject, true, 0);
            }
            else
            {
                this.m_gameObjectManagers[0].SaveToSnapshot(jsonObject, layoutId, true, true, false, true, 0, false);
            }

            jsonObject.Put("load_state", new LogicJSONBoolean(true));

            if (this.m_matchType == 13)
            {
                jsonObject.Put("capitalRaid", new LogicJSONBoolean(true));
            }
            else if (this.m_matchType == 11)
            {
                jsonObject.Put("capitalFriendly", new LogicJSONBoolean(true));
            }

            this.SaveCommon(jsonObject, true);
        }

        private void SaveDistrictToJSON(LogicJSONObject jsonObject)
        {
            jsonObject.Put("active_layout", new LogicJSONNumber(this.m_activeLayout));

            LogicJSONArray layoutStateArray = new LogicJSONArray(this.m_layoutState.Size());

            for (int i = 0; i < this.m_layoutState.Size(); i++)
            {
                layoutStateArray.Add(new LogicJSONNumber(this.m_layoutState[i]));
            }

            jsonObject.Put("layout_state", layoutStateArray);
            this.m_gameObjectManagers[0].Save(jsonObject);
            jsonObject.Put("num_capital_upgrades", new LogicJSONNumber(this.m_numCapitalUpgrades));
            jsonObject.Put("total_capital_loot", new LogicJSONNumber(this.m_totalCapitalLoot));

            LogicJSONArray layoutDisabledUntilArray = new LogicJSONArray(this.m_layoutDisabledUntil.Size());
            int currentTime = this.m_gameMode.GetCurrentTime();
            bool layoutDisabled = false;

            for (int i = 0; i < this.m_layoutDisabledUntil.Size(); i++)
            {
                bool disabled = currentTime < this.m_layoutDisabledUntil[i];

                layoutDisabledUntilArray.Add(new LogicJSONNumber(disabled ? this.m_layoutDisabledUntil[i] : 0));
                layoutDisabled |= disabled;
            }

            if (layoutDisabled)
            {
                jsonObject.Put("layout_disabled_until", layoutDisabledUntilArray);
            }

            if (this.m_defensiveLayout != this.m_activeLayout)
            {
                jsonObject.Put("defensive_layout", new LogicJSONNumber(this.m_defensiveLayout));
            }

            this.SaveCommon(jsonObject, false);
        }

        // Display levels start at one.
        private static LogicJSONObject CreateVillageDataEntry(int id, int level)
        {
            var entry = new LogicJSONObject();
            entry.Put("data", new LogicJSONNumber(id));
            entry.Put("lvl", new LogicJSONNumber(level + 1));
            return entry;
        }

        private void AddVillageDataWorker(LogicGameObject target, int id, LogicJSONObject entry, LogicBuilderApprentice builder)
        {
            if (target == null)
                return;
            if (target.IsTempWorker())
                entry.Put("extra", new LogicJSONBoolean(true));
            if (builder == null)
                return;
            if (builder.IsAllocatedJob(id, -1))
                entry.Put("helper_timer", new LogicJSONNumber(builder.GetJobTimeRemaining(this)));
            if (builder.GetRecurrentTargetId() == id)
                entry.Put("helper_recurrent", new LogicJSONBoolean(builder.IsRecurrentUsage()));
        }

        private static void AddVillageDataLevels(Dictionary<(int Id, int Level), int> counts, LogicJSONArray entries)
        {
            foreach (var pair in counts.OrderBy(pair => pair.Key))
            {
                var (id, level) = pair.Key;
                int supercharge = 0;
                if (LogicDataTables.GetDataById(id) is LogicBuildingData building && building.GetMiniLevelData() != null)
                {
                    supercharge = LogicMath.Max(0, level - building.GetUpgradeLevelCount() + 1);
                    level -= supercharge;
                }
                var entry = CreateVillageDataEntry(id, level);
                entry.Put("cnt", new LogicJSONNumber(pair.Value));
                if (supercharge > 0)
                    entry.Put("supercharge", new LogicJSONNumber(supercharge));
                entries.Add(entry);
            }
        }

        private static void AddVillageDataCounts(Dictionary<int, int> counts, LogicJSONArray entries)
        {
            foreach (var pair in counts.OrderBy(pair => pair.Key))
            {
                var entry = new LogicJSONObject();
                entry.Put("data", new LogicJSONNumber(pair.Key));
                entry.Put("cnt", new LogicJSONNumber(pair.Value));
                entries.Add(entry);
            }
        }

        public LogicJSONObject CreateVillageDataJson()
        {
            if (this.m_homeOwnerAvatar is not LogicClientAvatar owner)
                return null;

            var json = new LogicJSONObject();
            json.Put("tag", new LogicJSONString(HashTagCodeGenerator.m_instance.ToCode(owner.GetId())));
            json.Put("timestamp", new LogicJSONNumber(this.m_gameMode.GetCurrentTime()));

            var helpers = new LogicJSONArray();
            LogicBuilderApprentice builder = null;
            LogicResearcherApprentice researcher = null;
            var apprenticeTable = LogicDataTables.GetTable(LogicDataType.VILLAGER_APPRENTICE);
            for (int i = 0; i < apprenticeTable.GetItemCount(); i++)
            {
                var data = (LogicVillagerApprenticeData) apprenticeTable.GetItemAt(i);
                var helper = this.m_villagerApprenticeManager.GetApprentice(data.GetApprenticeType());
                if (helper == null || helper.GetLevel() < 0)
                    continue;

                var entry = CreateVillageDataEntry(data.GetGlobalID(), helper.GetLevel());
                if (helper.GetState() is LogicVillagerApprentice.STATE_WORKING or LogicVillagerApprentice.STATE_COOLDOWN)
                    entry.Put("helper_cooldown", new LogicJSONNumber(this.m_villagerApprenticeManager.GetCooldownRemaining()));
                helpers.Add(entry);
                if (helper is LogicBuilderApprentice buildingHelper)
                    builder = buildingHelper;
                if (helper is LogicResearcherApprentice researchHelper)
                    researcher = researchHelper;
            }
            if (helpers.Size() > 0)
                json.Put("helpers", helpers);

            var guardians = this.m_guardianManager.GetGuardians();
            if (guardians.Size() > 0)
            {
                var entries = new LogicJSONArray();
                for (int i = 0; i < guardians.Size(); i++)
                {
                    var data = guardians[i];
                    var entry = CreateVillageDataEntry(data.GetGlobalID(), this.m_guardianManager.GetUpgradeLevel(data));
                    if (this.m_guardianManager.IsUpgrading(data))
                    {
                        entry.Put("timer", new LogicJSONNumber(this.m_guardianManager.GetRemainingUpgradeSeconds(data)));
                        var worker = this.m_guardianManager.GetWorkerTarget(data);
                        this.AddVillageDataWorker(worker, worker.GetGlobalID(), entry, builder);
                    }
                    entries.Add(entry);
                }
                json.Put("guardians", entries);
            }

            for (int village = 0; village < VILLAGE_COUNT; village++)
            {
                var manager = this.m_gameObjectManagers[village];
                string suffix = village == 0 ? "" : "2";
                var buildings = new LogicJSONArray();
                var buildingCounts = new Dictionary<(int, int), int>();
                json.Put("buildings" + suffix, buildings);
                var placed = manager.GetGameObjects(LogicGameObjectType.BUILDING);
                for (int i = 0; i < placed.Size(); i++)
                {
                    var building = (LogicBuilding) placed[i];
                    if (building.IsLocked() && !building.IsConstructing())
                        continue;

                    int id = building.GetData().GetGlobalID();
                    var defense = building.GetSeasonalDefenseComponent();
                    if (defense != null)
                    {
                        var platform = new LogicJSONObject();
                        platform.Put("data", new LogicJSONNumber(id));
                        var types = new LogicJSONArray();
                        for (int j = 0; j < defense.m_archetypes.Size(); j++)
                        {
                            var archetype = defense.m_archetypes[j];
                            var type = new LogicJSONObject();
                            type.Put("data", new LogicJSONNumber(archetype.GetData().GetGlobalID()));
                            var modules = new LogicJSONArray();
                            for (int k = 0; k < archetype.GetModules().Size(); k++)
                            {
                                var module = archetype.GetModules()[k];
                                int moduleId = module.GetData().GetGlobalID();
                                var item = CreateVillageDataEntry(moduleId, module.GetLevel());
                                if (module.IsUpgrading())
                                {
                                    item.Put("timer", new LogicJSONNumber(module.GetRemainingUpgradeSeconds()));
                                    this.AddVillageDataWorker(module.GetWorkerTarget(), moduleId, item, builder);
                                }
                                modules.Add(item);
                            }
                            type.Put("modules", modules);
                            types.Add(type);
                        }
                        platform.Put("types", types);
                        buildings.Add(platform);
                        continue;
                    }

                    int level = building.GetUpgradeLevel();
                    int charge = building.GetMiniLevelData() != null ? LogicMath.Max(0, building.GetMiniLevel() + 1) : 0;
                    LogicJSONObject entry = null;
                    if (building.IsConstructing())
                    {
                        entry = CreateVillageDataEntry(id, building.IsUpgrading() || building.IsGearing() ? level : level - 1);
                        entry.Put("timer", new LogicJSONNumber(building.GetRemainingConstructionTime()));
                        this.AddVillageDataWorker(building, building.GetGlobalID(), entry, builder);
                        if (building.m_upgradingMiniLevel)
                            entry.Put("supercharge", new LogicJSONNumber(charge));
                    }
                    if (building.GetGearLevel() > 0)
                    {
                        entry ??= CreateVillageDataEntry(id, level);
                        entry.Put("gear_up", new LogicJSONNumber(building.GetGearLevel()));
                        if (charge > 0)
                            entry.Put("supercharge", new LogicJSONNumber(charge));
                    }
                    var weapon = building.GetWeaponComponent();
                    if (!building.IsGearing() && weapon != null && !weapon.GetWeaponData().CopyOwnerUpgradeLevel())
                    {
                        entry ??= CreateVillageDataEntry(id, level);
                        entry.Put("weapon", new LogicJSONNumber(weapon.GetWeaponLevel() + 1));
                        if (weapon.IsUpgrading())
                        {
                            entry.Put("timer", new LogicJSONNumber(weapon.GetRemainingUpgradeTime()));
                            this.AddVillageDataWorker(building, building.GetGlobalID(), entry, builder);
                        }
                    }
                    var variant = building.GetBuildingVariantComponent()?.GetVariantData(this.GetActiveLayout(village), false);
                    if (variant != null)
                    {
                        if (entry == null)
                        {
                            entry = CreateVillageDataEntry(id, level);
                            if (charge > 0)
                                entry.Put("supercharge", new LogicJSONNumber(charge));
                        }
                        entry.Put("building_variant", new LogicJSONNumber(variant.GetGlobalID()));
                    }
                    if (entry != null)
                        buildings.Add(entry);
                    else
                        buildingCounts[(id, level + charge)] = buildingCounts.GetValueOrDefault((id, level + charge)) + 1;
                }

                var traps = new LogicJSONArray();
                var trapCounts = new Dictionary<(int, int), int>();
                json.Put("traps" + suffix, traps);
                var placedTraps = manager.GetGameObjects(LogicGameObjectType.TRAP);
                for (int i = 0; i < placedTraps.Size(); i++)
                {
                    var trap = (LogicTrap) placedTraps[i];
                    int id = trap.GetData().GetGlobalID();
                    int level = trap.GetUpgradeLevel();
                    if (trap.IsConstructing())
                    {
                        var entry = CreateVillageDataEntry(id, trap.IsUpgrading() ? level : level - 1);
                        entry.Put("timer", new LogicJSONNumber(trap.GetRemainingConstructionTime()));
                        this.AddVillageDataWorker(trap, trap.GetGlobalID(), entry, builder);
                        traps.Add(entry);
                    }
                    else
                        trapCounts[(id, level)] = trapCounts.GetValueOrDefault((id, level)) + 1;
                }

                var decos = new LogicJSONArray();
                var obstacles = new LogicJSONArray();
                json.Put("decos" + suffix, decos);
                json.Put("obstacles" + suffix, obstacles);
                var decoCounts = new Dictionary<int, int>();
                var obstacleCounts = new Dictionary<int, int>();
                foreach (var type in new[] { LogicGameObjectType.DECO, LogicGameObjectType.OBSTACLE })
                {
                    var counts = type == LogicGameObjectType.DECO ? decoCounts : obstacleCounts;
                    var objects = manager.GetGameObjects(type);
                    for (int i = 0; i < objects.Size(); i++)
                    {
                        int id = objects[i].GetData().GetGlobalID();
                        counts[id] = counts.GetValueOrDefault(id) + 1;
                    }
                }

                var units = new LogicJSONArray();
                var siege = new LogicJSONArray();
                var heroes = new LogicJSONArray();
                var spells = new LogicJSONArray();
                json.Put("units" + suffix, units);
                if (village == 0)
                    json.Put("siege_machines", siege);
                json.Put("heroes" + suffix, heroes);
                if (village == 0)
                    json.Put("spells", spells);

                var laboratory = manager.GetLaboratory()?.GetUnitUpgradeComponent();
                foreach (var type in new[] { LogicDataType.CHARACTER, LogicDataType.HERO, LogicDataType.SPELL })
                {
                    if (village != 0 && type == LogicDataType.SPELL)
                        continue;

                    var table = LogicDataTables.GetTable(type);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        var data = (LogicCombatItemData) table.GetItemAt(i);
                        if (data.GetVillageType() != village || !data.IsProductionEnabled() || data.IsEnabledBySuperLicence() ||
                            data.UseUpgradeLevelByTownHall() || data.IsEnableByCalendar() && (type != LogicDataType.HERO || !this.GetCalendar().IsEnabled(data)))
                            continue;

                        int id = data.GetGlobalID();
                        if (data is LogicHeroData hero)
                        {
                            if (owner.GetHeroState(hero) == 0)
                                continue;
                            var heroEntry = CreateVillageDataEntry(id, data.GetVisualUpgradeLevel(owner.GetUnitUpgradeLevel(data)));
                            if (village == 0)
                            {
                                var tavern = manager.GetHeroTavern()?.GetHeroTavernComponent();
                                if (tavern?.IsHeroUpgrading(hero) == true)
                                {
                                    heroEntry.Put("timer", new LogicJSONNumber(tavern.GetRemainingUpgradeSecondsForHero(hero)));
                                    this.AddVillageDataWorker(tavern.GetWorkerTargetForHero(hero), id, heroEntry, builder);
                                }
                            }
                            else
                            {
                                var altar = manager.GetAltarForHeroData(hero, false)?.GetHeroBaseComponent();
                                if (altar?.IsUpgrading() == true)
                                    heroEntry.Put("timer", new LogicJSONNumber(altar.GetRemainingUpgradeSeconds()));
                            }
                            heroes.Add(heroEntry);
                            continue;
                        }

                        if (data is LogicCharacterData troop && troop.IsSecondaryTroop() ||
                            data.GetRequiredProductionHouseLevel() > manager.GetHighestBuildingLevel(data.GetProductionHouseData(), false))
                            continue;

                        var entry = CreateVillageDataEntry(id, data.GetVisualUpgradeLevel(owner.GetUnitUpgradeLevel(data)));
                        if (laboratory != null)
                        {
                            var slot = laboratory.GetUpgradeSlot();
                            if (slot?.GetUnit() == data)
                                entry.Put("timer", new LogicJSONNumber(slot.GetRemainingSeconds()));
                            else if (laboratory.GetTemporaryUpgradeSlot() is { } temporary && temporary.GetUnit() == data)
                            {
                                entry.Put("timer", new LogicJSONNumber(temporary.GetRemainingSeconds()));
                                entry.Put("extra", new LogicJSONBoolean(true));
                            }
                            if (village == 0 && researcher != null)
                            {
                                if (researcher.IsAllocatedJob(id))
                                    entry.Put("helper_timer", new LogicJSONNumber(researcher.GetJobTimeRemaining(this)));
                                if (researcher.GetRecurrentTargetId() == id)
                                    entry.Put("helper_recurrent", new LogicJSONBoolean(researcher.IsRecurrentUsage()));
                            }
                        }

                        if (type == LogicDataType.SPELL)
                            spells.Add(entry);
                        else if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                            siege.Add(entry);
                        else
                            units.Add(entry);
                    }
                }

                if (village == 0)
                {
                    var pets = new LogicJSONArray();
                    var shop = manager.GetPetShop();
                    if (shop != null)
                    {
                        var table = LogicDataTables.GetTable(LogicDataType.PET);
                        for (int i = 0; i < table.GetItemCount(); i++)
                        {
                            var pet = (LogicPetData) table.GetItemAt(i);
                            if (pet.IsDeprecated() || pet.IsSecondaryTroop() || pet.GetRequiredLaboratoryLevel(0) > shop.GetUpgradeLevel())
                                continue;
                            var entry = CreateVillageDataEntry(pet.GetGlobalID(), pet.GetVisualUpgradeLevel(owner.GetUnitUpgradeLevel(pet)));
                            var slot = shop.GetUnitUpgradeComponent()?.GetUpgradeSlot();
                            if (slot?.GetUnit() == pet)
                                entry.Put("timer", new LogicJSONNumber(slot.GetRemainingSeconds()));
                            pets.Add(entry);
                        }
                    }
                    json.Put("pets", pets);

                    var equipment = new LogicJSONArray();
                    var blacksmith = manager.GetBlacksmith();
                    if (blacksmith != null)
                    {
                        var table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
                        for (int i = 0; i < table.GetItemCount(); i++)
                        {
                            var item = (LogicCharacterItemData) table.GetItemAt(i);
                            if (!item.IsDeprecated() && !item.IsEnableByCalendar() && item.GetRequiredBlacksmithLevel(0) - 1 <= blacksmith.GetUpgradeLevel())
                                equipment.Add(CreateVillageDataEntry(item.GetGlobalID(), owner.GetCharacterItemUpgradeLevel(item)));
                        }
                    }
                    json.Put("equipment", equipment);

                    var parts = new LogicJSONArray();
                    if (owner.GetTownHallLevel(0) >= LogicDataTables.GetGlobals().GetMinTownHallLevelForCapital())
                    {
                        var table = LogicDataTables.GetTable(LogicDataType.BUILDING_PART);
                        for (int i = 0; i < table.GetItemCount(); i++)
                        {
                            var part = (LogicBuildingPartData) table.GetItemAt(i);
                            if (owner.IsBuildingPartOwned(part))
                                parts.Add(new LogicJSONNumber(part.GetGlobalID()));
                        }
                    }
                    json.Put("house_parts", parts);
                }

                for (int i = 0; this.m_unplacedBuildings != null && i < this.m_unplacedBuildings.Size(); i++)
                {
                    var slot = this.m_unplacedBuildings[i];
                    if (slot.GetData() is not LogicGameObjectData data || data.GetVillageType() != village)
                        continue;
                    int id = data.GetGlobalID();
                    int level = slot.GetCount();
                    switch (data)
                    {
                        case LogicDecoData:
                            decoCounts[id] = decoCounts.GetValueOrDefault(id) + 1;
                            break;
                        case LogicTrapData:
                            trapCounts[(id, level)] = trapCounts.GetValueOrDefault((id, level)) + 1;
                            break;
                        case LogicBuildingData building when building.IsHeroBarrack():
                            var hero = building.GetHeroData();
                            buildings.Add(CreateVillageDataEntry(id, 0));
                            heroes.Add(CreateVillageDataEntry(hero.GetGlobalID(), hero.GetVisualUpgradeLevel(level)));
                            break;
                        case LogicBuildingData building:
                            level = LogicMath.Min(level, building.GetUpgradeLevelCount() - 1);
                            buildingCounts[(id, level)] = buildingCounts.GetValueOrDefault((id, level)) + 1;
                            break;
                    }
                }
                AddVillageDataLevels(buildingCounts, buildings);
                AddVillageDataLevels(trapCounts, traps);
                AddVillageDataCounts(decoCounts, decos);
                AddVillageDataCounts(obstacleCounts, obstacles);

                var skins = new LogicJSONArray();
                for (int i = 0; i < this.m_skins.Size(); i++)
                {
                    if (this.m_skins[i] is LogicSkinData skin && skin.GetCharacter().GetVillageType() == village)
                        skins.Add(new LogicJSONNumber(skin.GetGlobalID()));
                }
                json.Put("skins" + suffix, skins);

                var variants = new LogicJSONArray();
                if (this.GetLiveGlobalManager().IsDynamicFeatureFlagOn("EnableBuildingVariants", true))
                {
                    var table = LogicDataTables.GetTable(LogicDataType.BUILDING_VARIANT);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        var variant = (LogicBuildingVariantData) table.GetItemAt(i);
                        var building = variant.GetBuilding();
                        if (building == null || variant.IsDeprecated() || building.GetVillageType() != village)
                            continue;
                        int level = manager.GetHighestBuildingLevel(building, false);
                        if (level < variant.GetMinBuildingLevel() || variant.GetMaxBuildingLevel() > 0 && level > variant.GetMaxBuildingLevel())
                            continue;
                        var required = variant.GetRequiredCharacter();
                        if (required == null || owner.GetUnitUpgradeLevel(required) >= variant.GetRequiredCharacterLevel() - 1)
                            variants.Add(new LogicJSONNumber(variant.GetGlobalID()));
                    }
                }
                json.Put("building_variants" + suffix, variants);

                var sceneries = new LogicJSONArray();
                for (int i = 0; i < this.m_villageBackgrounds.Size(); i++)
                {
                    if (this.m_villageBackgrounds[i] is LogicVillageBackgroundData background && background.GetHomeType() != 4 &&
                        (background.GetHomeType() == 2 ? 1 : 0) == village)
                        sceneries.Add(new LogicJSONNumber(background.GetGlobalID()));
                }
                json.Put("sceneries" + suffix, sceneries);
            }

            var emotes = new LogicJSONArray();
            for (int i = 0; i < owner.GetEmotes().Size(); i++)
                emotes.Add(new LogicJSONNumber(owner.GetEmotes()[i].GetGlobalID()));
            json.Put("emotes", emotes);

            var boosts = new LogicJSONObject();
            var homeLab = this.m_gameObjectManagers[0].GetLaboratory();
            var petShop = this.m_gameObjectManagers[0].GetPetShop();
            var clockTower = this.m_gameObjectManagers[1].GetClockTower();
            int builderBoost = this.m_workerManagers[0].GetBoostTimeRemaining();
            int labBoost = homeLab?.GetUnitUpgradeComponent() != null ? homeLab.GetRemainingBoostTime() : 0;
            int petBoost = petShop?.GetUnitUpgradeComponent() != null ? petShop.GetRemainingBoostTime() : 0;
            int clockBoost = clockTower?.IsConstructing() == false ? clockTower.GetRemainingBoostTime() : 0;
            int clockCooldown = clockTower?.IsConstructing() == false ? clockTower.GetRemainingBoostCooldownTime() : 0;
            int builderConsumable = this.m_consumableManager.GetRemainingBoostUpgradeSeconds();
            int labConsumable = this.m_consumableManager.GetRemainingBoostResearchSeconds();
            if (builderBoost > 0)
                boosts.Put("builder_boost", new LogicJSONNumber(builderBoost));
            if (labBoost > 0)
                boosts.Put("lab_boost", new LogicJSONNumber(labBoost));
            if (petBoost > 0)
                boosts.Put("pet_boost", new LogicJSONNumber(petBoost));
            if (clockBoost > 0)
                boosts.Put("clocktower_boost", new LogicJSONNumber(clockBoost));
            if (clockCooldown > 0)
                boosts.Put("clocktower_cooldown", new LogicJSONNumber(clockCooldown));
            if (builderConsumable > 0)
                boosts.Put("builder_consumable", new LogicJSONNumber(builderConsumable));
            if (labConsumable > 0)
                boosts.Put("lab_consumable", new LogicJSONNumber(labConsumable));
            json.Put("boosts", boosts);
            return json;
        }

        public void SaveToJSON(LogicJSONObject jsonObject)
        {
            if (this.m_capitalDistrict != null)
            {
                this.SaveDistrictToJSON(jsonObject);
                return;
            }

            if (!this.m_npcVillage)
            {
                if (this.m_waveNumber > 0)
                {
                    jsonObject.Put("wave_num", new LogicJSONNumber(this.m_waveNumber));
                }

                if (this.m_matchType == 5 || this.m_matchType == 7)
                {
                    jsonObject.Put("war", new LogicJSONBoolean(true));
                }

                if (this.m_matchType == 3 || this.m_matchType == 7)
                {
                    jsonObject.Put("direct", new LogicJSONBoolean(true));
                }

                if (this.m_matchType == 8)
                {
                    jsonObject.Put("direct2", new LogicJSONBoolean(true));
                }

                if (this.m_matchType == 10)
                {
                    jsonObject.Put("legendary", new LogicJSONBoolean(true));
                }

                if (this.m_matchType == 15)
                    jsonObject.Put("rankedLeague", new LogicJSONBoolean(true));

                if (this.m_matchType == 4)
                    jsonObject.Put("revenge", new LogicJSONBoolean(true));
                if (this.m_matchType != 0)
                    jsonObject.Put("matchType", new LogicJSONNumber(this.m_matchType));

                if (this.m_shadow)
                {
                    jsonObject.Put("shadow", new LogicJSONBoolean(true));
                }

                if (this.GetArrangedWar())
                {
                    jsonObject.Put("arrWar", new LogicJSONBoolean(true));
                }
                if (this.CanDeployUpgradingHeroes())
                    jsonObject.Put("friendly_replay", new LogicJSONBoolean(true));

                jsonObject.Put("npc_maps_seen", this.m_npcMapsSeen.WriteToJSON());
                jsonObject.Put("unlocked_gem_layouts", new LogicJSONNumber(this.m_unlockedGemLayoutCount));
                jsonObject.Put("active_layout", new LogicJSONNumber(this.m_activeLayout));
                jsonObject.Put("act_l2", new LogicJSONNumber(this.m_activeLayoutVillage2));

                if (this.m_defensiveLayout != this.m_activeLayoutVillage2)
                {
                    jsonObject.Put("defensive_layout", new LogicJSONNumber(this.m_defensiveLayout));
                }

                if (this.m_warBase && LogicDataTables.GetGlobals().RevertBrokenWarLayouts() && !this.m_gameObjectManagers[0].IsWarLayoutValid())
                {
                    this.m_warBase = false;
                }

                if (this.m_warBase)
                {
                    jsonObject.Put("war_layout", new LogicJSONNumber(this.m_warLayout));
                }

                LogicJSONArray layoutStateArray = new LogicJSONArray();

                for (int i = 0; i < this.m_layoutState.Size(); i++)
                {
                    layoutStateArray.Add(new LogicJSONNumber(this.m_layoutState[i]));
                }

                jsonObject.Put("layout_state", layoutStateArray);

                LogicJSONArray layoutState2Array = new LogicJSONArray();

                for (int i = 0; i < this.m_layoutStateVillage2.Size(); i++)
                {
                    layoutState2Array.Add(new LogicJSONNumber(this.m_layoutStateVillage2[i]));
                }

                jsonObject.Put("layout_state2", layoutState2Array);

                LogicJSONArray layoutCooldownArray = new LogicJSONArray();

                for (int i = 0; i < this.m_layoutCooldown.Size(); i++)
                {
                    layoutCooldownArray.Add(new LogicJSONNumber(this.m_layoutCooldown[i]));
                }

                jsonObject.Put("layout_cooldown", layoutCooldownArray);
                LogicLevel.SaveUnitSlots(jsonObject, "leg_cc", this.m_legendLeagueClanCastleUnits);
                LogicLevel.SaveUnitSlots(jsonObject, "fc_cc", this.m_friendlyChallengeClanCastleUnits);
            }
            else if (this.m_activeLayout >= 1)
            {
                jsonObject.Put("active_layout", new LogicJSONNumber(this.m_activeLayout));
            }

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameObjectManagers[i].Save(jsonObject);
            }

            if (this.m_npcVillage && LogicDataTables.GetTable(LogicDataType.GUARDIAN) != null)
                jsonObject.Put("guardian_manager", this.m_guardianManager.Save());

            if (!this.m_npcVillage)
            {
                this.m_cooldownManager.Save(jsonObject);
                this.SaveShopNewItems(jsonObject);
                this.m_offerManager.Save(jsonObject);
                this.m_gameMode.GetCalendar().GetFastForwardHelper().Save(jsonObject, this.m_gameMode.GetCurrentTime());
                jsonObject.Put("last_alliance_level", new LogicJSONNumber(this.m_lastAllianceLevel));
                jsonObject.Put("last_season_seen", new LogicJSONNumber(this.m_lastSeasonSeen));
                jsonObject.Put("last_news_seen", new LogicJSONNumber(this.m_lastSeenNews));

                if (this.m_troopRequestMessage.Length > 0)
                {
                    jsonObject.Put("troop_req_msg", new LogicJSONString(this.m_troopRequestMessage));
                }

                if (this.m_requiredReinforcements.Size() > 0)
                {
                    jsonObject.Put("req_units", LogicDataSlot.WriteToJSON(this.m_requiredReinforcements, true));
                }

                jsonObject.Put("reinforce_using_gems", new LogicJSONBoolean(this.m_reinforceUsingGems));

                if (this.m_requiredReinforcementsMax)
                {
                    jsonObject.Put("req_units_max", new LogicJSONBoolean(true));
                }

                if (this.m_warTroopRequestMessage.Length > 0)
                {
                    jsonObject.Put("war_req_msg", new LogicJSONString(this.m_warTroopRequestMessage));
                }

                jsonObject.Put("war_base", new LogicJSONBoolean(this.m_warBase));
                jsonObject.Put("arr_war_base", new LogicJSONBoolean(this.m_arrangedWarBase));

                LogicJSONArray armyNameArray = new LogicJSONArray();

                for (int i = 0; i < this.m_armyNames.Size(); i++)
                {
                    armyNameArray.Add(new LogicJSONString(this.m_armyNames[i]));
                }

                jsonObject.Put("army_names", armyNameArray);

                LogicJSONArray armyPresetArray = new LogicJSONArray();

                for (int i = 0; i < this.m_armyPresets.Size(); i++)
                {
                    armyPresetArray.Add(LogicDataSlot.WriteToJSON(this.m_armyPresets[i], true));
                }

                jsonObject.Put("army_presets", armyPresetArray);

                if (this.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
                {
                    jsonObject.Put("active_army_loadout", this.m_activeArmyLoadout.Save());
                    jsonObject.Put("friendly_army_loadout", this.m_friendlyArmyLoadout.Save());

                    LogicJSONArray savedLoadoutArray = new LogicJSONArray(this.m_savedArmyLoadouts.Size());

                    for (int i = 0; i < this.m_savedArmyLoadouts.Size(); i++)
                    {
                        savedLoadoutArray.Add(this.m_savedArmyLoadouts[i].Save());
                    }

                    jsonObject.Put("saved_army_loadouts", savedLoadoutArray);
                }

                int accountFlags = 0;

                if (this.m_helpOpened)
                {
                    accountFlags |= 1 << 0;
                }

                if (this.m_editModeShown)
                {
                    accountFlags |= 1 << 1;
                }

                if (this.m_value921)
                {
                    accountFlags |= 1 << 2;
                }

                if (this.m_value922)
                {
                    accountFlags |= 1 << 3;
                }

                jsonObject.Put("account_flags", new LogicJSONNumber(accountFlags));
                jsonObject.Put(this.GetPersistentBoolVariableName(0), new LogicJSONBoolean(this.m_layoutEditShownErase));

                if (this.m_unplacedBuildings != null && this.m_unplacedBuildings.Size() > 0 || this.m_dormantDecorations.Size() > 0)
                {
                    LogicJSONArray unplacedArray = new LogicJSONArray();

                    for (int i = 0; this.m_unplacedBuildings != null && i < this.m_unplacedBuildings.Size(); i++)
                    {
                        LogicJSONObject obj = new LogicJSONObject();
                        this.m_unplacedBuildings[i].WriteToJSON(obj);
                        unplacedArray.Add(obj);
                    }

                    for (int i = 0; i < this.m_dormantDecorations.Size(); i++)
                    {
                        unplacedArray.Add(LogicJSONParser.ParseObject(this.m_dormantDecorations[i]));
                    }

                    jsonObject.Put("unplaced", unplacedArray);
                }

                if (this.m_storedDecos.Count > 0)
                {
                    Dictionary<int, int> storedDecos = this.m_storedDecos.Where(deco => deco.Value >= 1).ToDictionary(deco => deco.Key, deco => deco.Value);
                    jsonObject.Put("stored_decos", LogicJSONHelper.CreateJSONFromMap(storedDecos));
                }

                this.m_gameMode.GetCalendar().SaveProgress(jsonObject);

                jsonObject.Put("alliance_games", this.m_allianceGamesManager.Save());
                jsonObject.Put("trader", this.m_traderManager.Save());
                jsonObject.Put("battlepass", this.m_battlePassManager.Save());
                jsonObject.Put("streak_event", this.m_streakEventManager.Save());
                jsonObject.Put("progress_track_event", this.m_progressTrackEventManager.Save());
                jsonObject.Put("reengage", this.m_reengagementManager.Save());
                jsonObject.Put("dailylogin", this.m_dailyLoginManager.Save());
                jsonObject.Put("superlicences", this.m_superLicencesManager.Save());
                jsonObject.Put("reward_boxes", this.m_rewardBoxManager.Save());
                jsonObject.Put("intermediate_storage", this.m_intermediateStorageManager.Save());
                jsonObject.Put("expendable_combat_items", this.m_expendableCombatItemManager.Save());
                jsonObject.Put("consumable", this.m_consumableManager.Save());
                this.m_villagerApprenticeManager.Save(jsonObject);
                jsonObject.Put("mini_level_manager", this.m_miniLevelManager.Save());
                if (LogicDataTables.GetTable(LogicDataType.GUARDIAN) != null)
                    jsonObject.Put("guardian_manager", this.m_guardianManager.Save());
                jsonObject.Put("last_event_id_store", this.m_lastEventIdStore.Save());
                jsonObject.Put("last_seen_manager", this.m_lastSeenManager.Save());
                jsonObject.Put("crafting_event", this.m_craftingEventManager.Save());
                jsonObject.Put("hero_progression", this.m_heroProgressionManager.Save());
                this.SaveHomeSettings(jsonObject);
                jsonObject.Put("chain_offer", this.m_chainOfferManager.Save());
                jsonObject.Put("emotes", this.m_emoteManager.Save());
                jsonObject.Put("collection", this.m_collectionItemManager.Save());
                jsonObject.Put("season_pass_manager", this.m_seasonPassManager.Save());
                jsonObject.Put("event_reward_track_manager", this.m_eventRewardTrackManager.Save());
                jsonObject.Put("resourceFestBuildingTypes", LogicJSONHelper.CreateJSONArray(this.m_resourceFestBuildingTypes));
                LogicLevel.SaveOwnedData(jsonObject, "skins", this.m_skins);
                LogicLevel.SaveOwnedData(jsonObject, "selected_random_skins", this.m_selectedRandomSkins);

                if (this.m_selectedRandomSkinModes.Count > 0)
                {
                    Dictionary<int, int> randomModes = this.m_selectedRandomSkinModes.Where(mode => mode.Value >= 1).ToDictionary(mode => mode.Key, mode => 1);
                    jsonObject.Put("selected_random_mode", LogicJSONHelper.CreateJSONFromMap(randomModes));
                }

                LogicLevel.SaveOwnedData(jsonObject, "selected_random_background", this.m_selectedRandomBackgrounds);
                LogicLevel.SaveOwnedData(jsonObject, "temp_troops_currently_available", this.m_tempTroopsCurrentlyAvailable);

                if (this.m_sceneryRandomMode != 0)
                {
                    jsonObject.Put("scenery_random_mode", new LogicJSONNumber(this.m_sceneryRandomMode));
                }

                jsonObject.Put("disableShopPersonalisation", new LogicJSONBoolean(!this.m_shopPersonalisation));
                jsonObject.Put("lastNewsStorySeen", new LogicJSONNumber(this.m_lastNewsStorySeen));
                jsonObject.Put("last_name_change", new LogicJSONNumber(this.m_lastNameChange));
                jsonObject.Put("creator_tag", new LogicJSONString(this.m_creatorTag));
                jsonObject.Put("creator_expiration", new LogicJSONNumber(this.m_creatorExpiration));
                this.m_upgradeTaskManager.Save(jsonObject);
                jsonObject.Put("last_played", new LogicJSONNumber(this.m_lastPlayed));
                jsonObject.Put("next_th_boost_level", new LogicJSONNumber(this.m_nextTownHallBoostLevel));
                jsonObject.Put("upgradesCompletedAway", LogicDataSlot.WriteToJSON(this.m_upgradesCompletedAway, true));
                this.m_forge.Save(jsonObject);

                if (this.m_parentalConsent)
                {
                    jsonObject.Put("parentalConsent", new LogicJSONBoolean(true));
                }

                jsonObject.Put("resourceFestId", new LogicJSONNumber(this.m_resourceFestId));

                jsonObject.Put("anniversaryRewards", LogicJSONHelper.CreateJSONArray(this.m_anniversaryRewards));

                this.SaveCommon(jsonObject, false);
            }
        }

        private void SaveCommon(LogicJSONObject jsonObject, bool snapshot)
        {
            if (this.m_levelExpansionVersion > 0)
            {
                jsonObject.Put("exp_ver", new LogicJSONNumber(this.m_levelExpansionVersion));
            }

            if (this.m_migratedArmyLoadouts)
            {
                jsonObject.Put("migrated_army_loadouts", new LogicJSONBoolean(true));
            }

            if (this.m_maxUnlockedStage >= 1)
            {
                jsonObject.Put("unlocked_stages", new LogicJSONNumber(this.m_maxUnlockedStage));
            }

            jsonObject.Put("seasonal_defense", this.m_seasonalDefenseManager.Save());

            if (!snapshot)
            {
                LogicLevel.SaveOwnedData(jsonObject, "sbgs", this.m_seenVillageBackgrounds);
            }

            LogicJSONArray backgroundArray = new LogicJSONArray(3);
            LogicJSONArray builderBaseArray = new LogicJSONArray(LogicLevel.BUILDER_BASE_BACKGROUND_COUNT);

            backgroundArray.Add(LogicLevel.CreateBackgroundNumber(this.m_homeBackground?.IsDefaultBackground() == true ? null : this.m_homeBackground, LogicVillageBackgroundData.HOME_TYPE_HOME));
            backgroundArray.Add(LogicLevel.CreateBackgroundNumber(this.m_warBackground?.IsDefaultBackground() == true ? null : this.m_warBackground, LogicVillageBackgroundData.HOME_TYPE_WAR));
            backgroundArray.Add(builderBaseArray);

            for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
            {
                builderBaseArray.Add(LogicLevel.CreateBackgroundNumber(this.m_builderBaseBackgrounds[i], LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE));
            }

            jsonObject.Put("bg", backgroundArray);
            LogicLevel.SaveOwnedData(jsonObject, "vbgs", snapshot ? LogicLevel.GetUsedBackgrounds(backgroundArray, builderBaseArray) : this.m_villageBackgrounds);

            if (this.m_selectedDefensiveLayout != -1)
                jsonObject.Put("selected_defensive_layout", new LogicJSONNumber(this.m_selectedDefensiveLayout));
            if (this.m_lastDefenseSelectionTimestamp != 0)
                jsonObject.Put("last_defense_selection_timestamp", new LogicJSONNumber(this.m_lastDefenseSelectionTimestamp));
            if (this.m_lastLeagueSignupTimestamp != 0)
                jsonObject.Put("last_league_signup_timestamp", new LogicJSONNumber(this.m_lastLeagueSignupTimestamp));
            LogicJSONArray editTimes = new LogicJSONArray(LAYOUT_COUNT);
            for (int i = 0; i < LAYOUT_COUNT; i++)
                editTimes.Add(new LogicJSONNumber(this.m_layoutEditTimestamps[i]));
            jsonObject.Put("layout_edit_timestamps", editTimes);
            LogicJSONArray editTimesV2 = new LogicJSONArray(LAYOUT_COUNT);
            for (int i = 0; i < LAYOUT_COUNT; i++)
                editTimesV2.Add(new LogicJSONNumber(this.m_layoutEditTimestampsV2[i]));
            jsonObject.Put("layout_edit_timestamps_v2", editTimesV2);
        }

        private static LogicArrayList<LogicData> GetUsedBackgrounds(LogicJSONArray backgroundArray, LogicJSONArray builderBaseArray)
        {
            LogicArrayList<LogicData> usedBackgrounds = new LogicArrayList<LogicData>();

            for (int i = 0; i < 2 + builderBaseArray.Size(); i++)
            {
                LogicData data = LogicDataTables.GetDataById((i < 2 ? backgroundArray.GetJSONNumber(i) : builderBaseArray.GetJSONNumber(i - 2)).GetIntValue(), LogicDataType.VILLAGE_BACKGROUND);

                if (data != null)
                {
                    usedBackgrounds.Add(data);
                }
            }

            return usedBackgrounds;
        }

        private static LogicJSONNumber CreateBackgroundNumber(LogicVillageBackgroundData data, int homeType)
        {
            return new LogicJSONNumber(data != null && (data.IsEnableByCalendar() || data.GetHomeType() == homeType) ? data.GetGlobalID() : 0);
        }

        private static void SaveOwnedData(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> datas)
        {
            if (datas.Size() > 0)
            {
                jsonObject.Put(key, LogicJSONHelper.CreateJSONArray(datas));
            }
        }

        private static void SaveUnitSlots(LogicJSONObject jsonObject, string key, LogicArrayList<LogicUnitSlot> slots)
        {
            if (slots == null)
            {
                return;
            }

            LogicJSONArray slotArray = new LogicJSONArray(slots.Size());

            for (int i = 0; i < slots.Size(); i++)
            {
                LogicJSONObject slotObject = new LogicJSONObject();
                slots[i].WriteToJSON(slotObject);
                slotArray.Add(slotObject);
            }

            jsonObject.Put(key, slotArray);
        }

        private void SaveShopNewItems(LogicJSONObject jsonObject)
        {
            this.SaveSeenShopItems(jsonObject, "seenShopBuildings", LogicDataType.BUILDING, this.m_newShopBuildings);
            this.SaveSeenShopItems(jsonObject, "seenShopTraps", LogicDataType.TRAP, this.m_newShopTraps);
            this.SaveSeenShopItems(jsonObject, "seenShopDecos", LogicDataType.DECO, this.m_newShopDecos);
        }

        private void SaveSeenShopItems(LogicJSONObject jsonObject, string key, LogicDataType dataType, LogicArrayList<int> newItems)
        {
            LogicDataTable table = LogicDataTables.GetTable(dataType);
            LogicJSONObject seenItems = new LogicJSONObject();

            for (int i = 0; i < newItems.Size(); i++)
            {
                LogicGameObjectData data = (LogicGameObjectData) table.GetItemAt(i);

                if (data == null || data is LogicBuildingData buildingData && !buildingData.GetBuildingClass().CanBuy())
                {
                    continue;
                }

                int seenCount = this.GetShopUnlockCount(data, this.GetShopUnlockLevel(data)) - newItems[i];

                if (seenCount != 0)
                {
                    seenItems.Put(data.GetGlobalID().ToString(), new LogicJSONNumber(seenCount));
                }
            }

            if (dataType == LogicDataType.DECO && this.m_value792 != null)
            {
                for (int i = 0; i < this.m_value792.GetObjectCount(); i++)
                {
                    string id = this.m_value792.GetKey(i);
                    seenItems.Put(id, new LogicJSONNumber(this.m_value792.GetJSONNumber(id).GetIntValue()));
                }
            }

            jsonObject.Put(key, seenItems);
        }

        public void LoadShopNewItems()
        {
            if (this.m_levelJSON != null)
            {
                this.LoadShopNewItems("seenShopBuildings", "newShopBuildings", LogicDataType.BUILDING, this.m_newShopBuildings);
                this.LoadShopNewItems("seenShopTraps", "newShopTraps", LogicDataType.TRAP, this.m_newShopTraps);
                this.LoadShopNewItems("seenShopDecos", "newShopDecos", LogicDataType.DECO, this.m_newShopDecos);
            }
        }

        private void LoadShopNewItems(string seenKey, string oldKey, LogicDataType dataType, LogicArrayList<int> newItems)
        {
            for (int i = 0; i < newItems.Size(); i++)
            {
                newItems[i] = 0;
            }

            if (dataType == LogicDataType.DECO)
            {
                this.m_value792 = null;
            }

            LogicJSONObject seenItems = this.m_levelJSON.GetJSONObject(seenKey);
            LogicJSONArray oldItems = this.m_levelJSON.GetJSONArray(oldKey);

            if (seenItems == null && oldItems == null)
            {
                return;
            }

            LogicDataTable table = LogicDataTables.GetTable(dataType);

            for (int i = 0; i < newItems.Size(); i++)
            {
                LogicGameObjectData data = (LogicGameObjectData) table.GetItemAt(i);

                if (data == null || data is LogicBuildingData buildingData && !buildingData.GetBuildingClass().CanBuy())
                {
                    continue;
                }

                int seenCount = seenItems != null ? seenItems.GetJSONNumber(data.GetGlobalID().ToString())?.GetIntValue() ?? 0 :
                    i < oldItems.Size() ? oldItems.GetJSONNumber(i).GetIntValue() : 0;

                newItems[i] = LogicMath.Max(this.GetShopUnlockCount(data, this.GetShopUnlockLevel(data)) - seenCount, 0);
            }

            if (dataType == LogicDataType.DECO && seenItems != null)
            {
                this.LoadSeenShopItemsWithoutData(seenItems);
            }
        }

        private void LoadSeenShopItemsWithoutData(LogicJSONObject seenItems)
        {
            for (int i = 0; i < seenItems.GetObjectCount(); i++)
            {
                string id = seenItems.GetKey(i);

                if (int.TryParse(id, out int globalId) && GlobalID.GetClassID(globalId) == (int) LogicDataType.DECO + 1 && LogicDataTables.GetDataById(globalId) == null &&
                    seenItems.GetJSONNumber(id) != null)
                {
                    this.m_value792 ??= new LogicJSONObject();
                    this.m_value792.Put(id, new LogicJSONNumber(seenItems.GetJSONNumber(id).GetIntValue()));
                }
            }
        }

        private int GetShopUnlockLevel(LogicGameObjectData data)
        {
            if (data.GetDataType() == LogicDataType.DECO)
            {
                return this.m_homeOwnerAvatar.GetExpLevel();
            }

            return data.GetVillageType() == 0 ? this.m_homeOwnerAvatar.GetTownHallLevel() : this.m_homeOwnerAvatar.GetVillage2TownHallLevel();
        }

        public int GetUnlockedShopItemCount(LogicGameObjectData data, int villageType)
        {
            if (!data.IsEnabledInVillageType(villageType) || !this.m_gameMode.GetCalendar().IsEnabled(data))
            {
                return 0;
            }

            switch (data.GetDataType())
            {
                case LogicDataType.BUILDING:
                    return this.m_newShopBuildings[data.GetInstanceID()];
                case LogicDataType.TRAP:
                    return this.m_newShopTraps[data.GetInstanceID()];
                case LogicDataType.DECO:
                    return this.m_newShopDecos[data.GetInstanceID()];
                default:
                    return 0;
            }
        }

        public bool SetUnlockedShopItemCount(LogicGameObjectData data, int index, int count, int villageType)
        {
            if (data.IsEnabledInVillageType(villageType))
            {
                switch (data.GetDataType())
                {
                    case LogicDataType.BUILDING:
                        this.m_newShopBuildings[index] = count;
                        break;
                    case LogicDataType.TRAP:
                        this.m_newShopTraps[index] = count;
                        break;
                    case LogicDataType.DECO:
                        this.m_newShopDecos[index] = count;
                        break;
                    default: return false;
                }

                return true;
            }

            return false;
        }

        public void SetLastSeenAllianceLevel(int value)
        {
            this.m_lastAllianceLevel = value;
        }

        public int GetLastNewsStorySeen()
        {
            return this.m_lastNewsStorySeen;
        }

        public void SetLastNewsStorySeen(int value)
        {
            this.m_lastNewsStorySeen = value;
        }

        public int GetLastSeasonSeen()
        {
            return this.m_lastSeasonSeen;
        }

        public void SetLastSeenSeason(int value)
        {
            this.m_lastSeasonSeen = value;
        }

        public void RefreshNewShopUnlocksExp()
        {
            int expLevel = this.m_homeOwnerAvatar.GetExpLevel();

            if (this.m_homeOwnerAvatar.GetExpLevel() > 0)
            {
                LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DECO);

                for (int i = 0; i < this.m_newShopDecos.Size(); i++)
                {
                    LogicData data = table.GetItemAt(i);

                    int totalShopUnlock = this.GetShopUnlockCount(data, expLevel);
                    int shopUnlockCount = totalShopUnlock - this.GetShopUnlockCount(data, expLevel - 1);

                    if (shopUnlockCount > 0)
                    {
                        this.m_newShopDecos[i] += shopUnlockCount;
                    }
                }
            }
        }

        public void TownhallUpgraded(int villageType)
        {
            this.RefreshNewShopUnlocksTH(villageType);

            if (villageType == 0)
            {
                this.m_emoteManager.GiveDefaultEmotes();
            }

            LogicArrayList<LogicGameObject> obstacles = this.m_gameObjectManagers[villageType].GetGameObjects(LogicGameObjectType.OBSTACLE);

            for (int i = 0; i < obstacles.Size(); i++)
            {
                obstacles[i].GetListener()?.RefreshState();
            }
        }

        public void RefreshNewShopUnlocksTH(int villageType)
        {
            int townHallLevel = this.GetTownHallLevel(villageType);

            if (townHallLevel > 0)
            {
                LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

                for (int i = 0; i < this.m_newShopBuildings.Size(); i++)
                {
                    LogicBuildingData data = (LogicBuildingData) buildingTable.GetItemAt(i);

                    if (data.IsEnabledInVillageType(villageType) && data.GetBuildingClass().CanBuy())
                    {
                        this.m_newShopBuildings[i] += LogicMath.Max(this.GetShopUnlockCount(data, townHallLevel) - this.GetShopUnlockCount(data, townHallLevel - 1), 0);
                    }
                }

                LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);

                for (int i = 0; i < this.m_newShopTraps.Size(); i++)
                {
                    LogicTrapData data = (LogicTrapData) trapTable.GetItemAt(i);

                    if (data.IsEnabledInVillageType(villageType))
                    {
                        this.m_newShopTraps[i] += LogicMath.Max(this.GetShopUnlockCount(data, townHallLevel) - this.GetShopUnlockCount(data, townHallLevel - 1), 0);
                    }
                }
            }
        }

        public void RefreshResourceCaps()
        {
            if (this.m_homeOwnerAvatar != null && this.m_homeOwnerAvatar.IsClientAvatar())
            {
                LogicClientAvatar clientAvatar = (LogicClientAvatar) this.m_homeOwnerAvatar;
                LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

                for (int i = 0, cnt = 0; i < table.GetItemCount(); i++, cnt = 0)
                {
                    LogicResourceData data = (LogicResourceData) table.GetItemAt(i);

                    if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        cnt = LogicDataTables.GetGlobals().GetCapitalResourceCaps()[LogicGamePlayUtil.GetCapitalEstateLevel(clientAvatar)];
                    }
                    else if (data == LogicDataTables.GetCapitalRewardData())
                    {
                        cnt = LogicDataTables.GetGlobals().GetCapitalRewardCaps()[LogicGamePlayUtil.GetCapitalEstateLevel(clientAvatar)];
                    }
                    else if (data.IsBankedResource())
                    {
                        cnt = this.m_seasonPassManager.IsActive()
                            ? this.m_seasonPassManager.GetBankedResourceCapacity(data)
                            : LogicBattlePassManager.GetBankedResourceCapacityAtPerkAmount(data,
                                clientAvatar.GetVariableByName(data.GetVillageType() == 1 ? "PassPerkSavingsPayoutBB" : "PassPerkSavingsPayout"));
                    }

                    for (int j = 0; j < 2 && !data.IsBankedResource(); j++)
                    {
                        if (data.GetWarResourceReferenceData() != null)
                        {
                            LogicArrayList<LogicComponent> components =
                                this.m_gameObjectManagers[j].GetComponentManager().GetComponents(LogicComponentType.WAR_RESOURCE_STORAGE);

                            for (int k = 0; k < components.Size(); k++)
                            {
                                LogicWarResourceStorageComponent resourceWarStorageComponent = (LogicWarResourceStorageComponent) components[k];

                                if (resourceWarStorageComponent.IsEnabled())
                                {
                                    cnt += resourceWarStorageComponent.GetMax(i);
                                }
                            }
                        }
                        else
                        {
                            LogicArrayList<LogicComponent> components =
                                this.m_gameObjectManagers[j].GetComponentManager().GetComponents(LogicComponentType.RESOURCE_STORAGE);

                            for (int k = 0; k < components.Size(); k++)
                            {
                                LogicResourceStorageComponent resourceStorageComponent = (LogicResourceStorageComponent) components[k];

                                if (resourceStorageComponent.IsEnabled())
                                {
                                    cnt += resourceStorageComponent.GetMax(i);
                                }
                            }
                        }
                    }

                    if (!data.IsPremiumCurrency() && !data.IsUncapped())
                    {
                        clientAvatar.SetResourceCap(data, cnt);
                        clientAvatar.GetChangeListener().CommodityCountChanged(1, data, cnt);
                    }
                }
            }
        }

        public void SetHomeOwnerAvatar(LogicAvatar avatar)
        {
            this.m_homeOwnerAvatar = avatar;

            if (avatar != null)
            {
                avatar.SetLevel(this);

                if (avatar.IsClientAvatar())
                {
                    this.m_homeOwnerLeagueType = ((LogicClientAvatar) avatar).GetLeagueType();
                }

                if (this.m_battleLog != null)
                {
                    if (avatar.GetName() != null)
                    {
                        this.m_battleLog.SetDefenderName(avatar.GetName());
                    }

                    if (avatar.IsNpcAvatar() && avatar.GetAllianceName() != null)
                    {
                        this.m_battleLog.SetDefenderAllianceName(avatar.GetAllianceName());
                        this.m_battleLog.SetDefenderAllianceBadge(avatar.GetAllianceBadgeInfo());
                    }
                }

                if (this.m_capitalDistrict != null)
                {
                    return;
                }

                if (avatar.IsClientAvatar())
                {
                    LogicClientAvatar clientAvatar = (LogicClientAvatar) avatar;

                    bool canUseEventBoosts = clientAvatar.CanUseEventBoosts();

                    if (this.GetState() == 1)
                    {
                        clientAvatar.SetMaxedOutArmy(canUseEventBoosts && clientAvatar.GetMaxArmyRemainingSeconds() >= 1);

                        if (clientAvatar.GetStarBonusMultiplierSeconds() >= 1)
                        {
                            clientAvatar.SetStarBonusMultiplier(LogicDataTables.GetGlobals().GetThUpgradeStarBonusBoostMultiplier());
                        }

                        clientAvatar.SetVariableFlag(2, false);
                    }

                    clientAvatar.SetBoosterHp(canUseEventBoosts && clientAvatar.GetHeroPotionRemainingSeconds() >= 1);
                }

                this.m_gameObjectManagers[0].GetComponentManager().DivideAvatarUnitsToStorages(0);
                this.m_gameObjectManagers[1].GetComponentManager().DivideAvatarUnitsToStorages(1);

                if (this.m_matchType is 5 or 10 or 15)
                {
                    this.HideWarCastleUnits();
                }
                else
                {
                    this.m_gameObjectManagers[0].GetComponentManager().AddAvatarAllianceUnitsToCastle();
                }
            }
        }

        private void HideWarCastleUnits()
        {
            LogicBuilding allianceCastle = this.m_gameObjectManagers[0].GetAllianceCastle();

            if (allianceCastle != null)
            {
                allianceCastle.GetBunkerComponent()?.RemoveAllUnits();
                this.m_warCastleUnits = LogicLevel.CloneUnitSlots(this.m_homeOwnerAvatar.GetAllianceUnits());
                this.m_homeOwnerAvatar.ClearAllianceUnits();
            }
        }

        public void SetVisitorAvatar(LogicAvatar avatar)
        {
            if (this.m_visitorAvatar != avatar && this.m_visitorAvatar != null)
            {
                this.m_visitorAvatar.Destruct();
                this.m_visitorAvatar = null;
            }

            this.m_visitorAvatar = avatar;

            if (avatar != null)
            {
                avatar.SetLevel(this);

                if (this.m_battleLog != null && avatar.IsClientAvatar())
                {
                    LogicClientAvatar clientAvatar = (LogicClientAvatar) this.m_visitorAvatar;

                    this.m_battleLog.SetAttackerBonusStarsPreBattle(clientAvatar.GetStarBonusStarCount());
                    this.m_battleLog.SetAttackerBuilderHallLevel(clientAvatar.GetVillage2TownHallLevel());
                    this.m_battleLog.SetAttackerHomeId(clientAvatar.GetCurrentHomeId());
                    this.m_battleLog.SetAttackerName(clientAvatar.GetName());

                    if (avatar.IsInAlliance())
                    {
                        this.m_battleLog.SetAttackerAllianceId(clientAvatar.GetAllianceId());
                        this.m_battleLog.SetAttackerAllianceBadge(clientAvatar.GetAllianceBadgeInfo());
                        this.m_battleLog.SetAttackerAllianceLevel(clientAvatar.GetAllianceExpLevel());

                        string allianceName = clientAvatar.GetAllianceName();

                        if (allianceName != null)
                        {
                            this.m_battleLog.SetAttackerAllianceName(allianceName);
                        }
                    }
                    else
                    {
                        this.m_battleLog.SetAttackerAllianceBadge(-1);
                    }
                }

                bool friendlyArmy = this.m_currentVillageType == 0 && !this.m_borrowedArmyAttack &&
                                    (this.m_matchType == 3 || this.m_matchType == 7 || this.m_matchType == 5 && this.GetArrangedWar());
                bool friendlyAllianceUnits = friendlyArmy && this.GetLiveGlobalManager().IsArmyLoadoutsEnabled();

                if (friendlyAllianceUnits)
                {
                    avatar.RefreshFriendlyBattleAllianceUnits();
                }

                if (this.GetState() != 2 && this.GetState() != 4)
                {
                    return;
                }

                if (avatar.IsClientAvatar())
                {
                    LogicClientAvatar clientAvatar = (LogicClientAvatar) avatar;

                    if (this.m_npcVillage && this.m_npcData != null)
                    {
                        this.m_showDeploySteps = clientAvatar.GetDeployStepEnable(this.m_npcData);
                    }

                    if (this.m_capitalDistrict == null)
                    {
                        bool canUseEventBoosts = clientAvatar.CanUseEventBoosts();

                        clientAvatar.SetMaxedOutArmy(canUseEventBoosts && clientAvatar.GetMaxArmyRemainingSeconds() >= 1);
                        clientAvatar.SetBoosterHp(canUseEventBoosts && clientAvatar.GetHeroPotionRemainingSeconds() >= 1);

                        if (clientAvatar.GetStarBonusMultiplierSeconds() >= 1)
                        {
                            clientAvatar.SetStarBonusMultiplier(LogicDataTables.GetGlobals().GetThUpgradeStarBonusBoostMultiplier());
                        }
                    }
                }

                if (this.m_matchType >= 11 && this.m_matchType <= 13)
                {
                    avatar.ClearAllianceUnits();
                }
                else if (!friendlyAllianceUnits)
                {
                    avatar.RefreshBattleAllianceUnits();
                }

                if (this.GetState() == 2)
                {
                    if (this.m_capitalDistrict != null && (this.m_matchType == 11 || this.m_matchType == 13))
                    {
                        LogicLevel.TakeArmy(avatar, avatar.GetPresetUnitList(2));
                    }
                    else if (friendlyArmy)
                    {
                        LogicLevel.TakeArmy(avatar, avatar.GetPresetUnitList(1));
                    }
                }
            }
        }

        private static void TakeArmy(LogicAvatar avatar, LogicArrayList<LogicDataSlot> army)
        {
            LogicArrayList<LogicCombatItemData> combatItems = LogicDataTables.GetAllCombatItems();

            for (int i = 0; i < combatItems.Size(); i++)
            {
                LogicLevel.SetArmyUnitCount(avatar, combatItems[i], 0);
            }

            for (int i = 0; i < army.Size(); i++)
            {
                if (army[i].GetCount() >= 1)
                {
                    LogicLevel.SetArmyUnitCount(avatar, (LogicCombatItemData) army[i].GetData(), army[i].GetCount());
                }
            }
        }

        private static void SetArmyUnitCount(LogicAvatar avatar, LogicCombatItemData data, int count)
        {
            avatar.SetCommodityCount(0, data, count);
            avatar.GetChangeListener().CommodityCountChanged(0, data, count);
        }

        public void SetOwnerInformationToBattleLog()
        {
            if (this.m_homeOwnerAvatar.IsClientAvatar())
            {
                LogicClientAvatar clientAvatar = (LogicClientAvatar) this.m_homeOwnerAvatar;

                if (clientAvatar.IsInAlliance())
                {
                    this.m_battleLog.SetDefenderAllianceId(clientAvatar.GetAllianceId());

                    string allianceName = clientAvatar.GetAllianceName();

                    if (allianceName != null)
                    {
                        this.m_battleLog.SetDefenderAllianceName(allianceName);
                    }

                    this.m_battleLog.SetDefenderAllianceBadge(clientAvatar.GetAllianceBadgeInfo());
                    this.m_battleLog.SetDefenderAllianceLevel(clientAvatar.GetAllianceExpLevel());
                }
                else
                {
                    this.m_battleLog.SetDefenderAllianceBadge(-1);
                }

                this.m_battleLog.SetDefenderHomeId(clientAvatar.GetCurrentHomeId());
                this.m_battleLog.SetDefenderBuilderHallLevel(clientAvatar.GetVillage2TownHallLevel());
            }
        }

        private void AddDefenderHeroesToBattleLog()
        {
            LogicArrayList<LogicGameObject> heroFlags = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.HERO_FLAG);
            LogicArrayList<LogicDataSlot> heroes = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < heroFlags.Size(); i++)
            {
                LogicHeroData heroData = ((LogicHeroFlag) heroFlags[i]).GetDefendingHero(this.m_activeLayout, false);

                if (heroData != null)
                {
                    heroes.Add(new LogicDataSlot(heroData, 1));
                }
            }

            this.m_battleLog.SetDefenderHeroes(heroes);
        }

        private void AddSeasonalDefenseToBattleLog()
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<int> archetypes = new LogicArrayList<int>();
            LogicArrayList<LogicDataSlot> moduleSlots = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicSeasonalDefenseComponent component = (LogicSeasonalDefenseComponent) buildings[i].GetComponent(LogicComponentType.SEASONAL_DEFENSE);
                LogicSeasonalDefenseArchetype archetype = component?.GetLogicArchetype(component.GetCurrentArchetype(this.GetActiveLayout(this.m_currentVillageType), false));

                if (archetype != null)
                {
                    archetypes.Add(archetype.GetData().GetGlobalID());

                    LogicArrayList<LogicSeasonalDefenseModule> modules = archetype.GetModules();

                    for (int j = 0; j < modules.Size(); j++)
                    {
                        moduleSlots.Add(new LogicDataSlot(modules[j].GetData(), modules[j].GetLevel()));
                    }
                }
            }

            this.m_battleLog.SetSeasonalArchetypes(archetypes);
            this.m_battleLog.SetSeasonalModules(moduleSlots);
        }

        private void AddDefenderGuardiansToBattleLog()
        {
            LogicArrayList<LogicComponent> guardianComponents =
                this.m_gameObjectManagers[this.m_currentVillageType].GetComponentManager().GetComponents(LogicComponentType.GUARDIAN);

            for (int i = 0; i < guardianComponents.Size(); i++)
            {
                LogicGuardianData guardian = ((LogicGuardianComponent) guardianComponents[i]).GetGuardian(this.GetActiveLayout(this.m_currentVillageType), false);
                this.m_battleLog.AddGuardianUsed(guardian, this.m_guardianManager.GetUpgradeLevel(guardian));
            }
        }

        private void SetDefenderTownHallVariantToBattleLog()
        {
            if (this.m_battleLog == null || this.GetState() != 2 && this.GetState() != 5 || this.m_currentVillageType != 0 || this.m_capitalDistrict != null)
            {
                return;
            }

            LogicBuildingVariantData variant = this.m_gameObjectManagers[0].GetTownHall()?.GetBuildingVariantComponent()?.GetActiveVariant();
            this.m_battleLog.SetDefenderThVariantId(variant != null ? variant.GetGlobalID() : 0);
        }

        public void SetPersistentBool(int idx, bool value)
        {
            switch (idx)
            {
                case 0:
                    this.m_layoutEditShownErase = value;
                    break;
                default:
                    Debugger.Warning("setPersistentBool() index out of bounds");
                    break;
            }
        }

        public string GetPersistentBoolVariableName(int idx)
        {
            switch (idx)
            {
                case 0:
                    return "bool_layout_edit_shown_erase";
                default:
                    Debugger.Error("Boolean index out of bounds");
                    return null;
            }
        }

        public void AddUnplacedBuilding(LogicDataSlot obj)
        {
            if (this.m_unplacedBuildings == null)
            {
                this.m_unplacedBuildings = new LogicArrayList<LogicDataSlot>();
            }

            if (obj.GetData() is LogicGameObjectData data)
            {
                int villageType = data.GetVillageType();
                this.SetUnlockedShopItemCount(data, data.GetInstanceID(), this.GetUnlockedShopItemCount(data, villageType) + 1, villageType);
            }

            this.m_unplacedBuildings.Add(0, obj);
        }

        public void AddDormantDecoration(int globalId)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            jsonObject.Put("id", new LogicJSONNumber(globalId));
            jsonObject.Put("cnt", new LogicJSONNumber(0));
            this.AddDormantDecoration(jsonObject);
        }

        private void AddDormantDecoration(LogicJSONObject jsonObject)
        {
            int globalId = LogicJSONHelper.GetInt(jsonObject, "id", 0);

            if (GlobalID.GetClassID(globalId) != (int) LogicDataType.DECO + 1)
            {
                Debugger.Warning("LogicLevel::load - Dropping unplaced item with unknown data. Global ID: " + globalId);
                return;
            }

            this.m_dormantDecorations.Add(LogicJSONParser.CreateJSONString(jsonObject));
        }

        public int GetShopUnlockCount(LogicData data, int arg)
        {
            if (data == null)
                return 0;

            int unlock = 0;

            switch (data.GetDataType())
            {
                case LogicDataType.BUILDING:
                    LogicBuildingData buildingData = (LogicBuildingData) data;

                    if (!buildingData.IsLocked())
                    {
                        unlock = LogicDataTables.GetTownHallLevel(arg).GetUnlockedBuildingCount(buildingData) - buildingData.GetStartingHomeCount();

                        if (unlock < 0)
                            unlock = 0;
                    }

                    break;
                case LogicDataType.TRAP:
                    unlock = LogicDataTables.GetTownHallLevel(arg).GetUnlockedTrapCount((LogicTrapData) data);
                    break;
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;

                    if (decoData.GetRequiredExpLevel() <= arg && decoData.IsInShop() && decoData.GetBuildResource() != LogicDataTables.GetSparkyStoneData() &&
                        this.GetTownHallLevel(decoData.GetVillageType()) >= decoData.GetRequiredTownHallLevel())
                    {
                        unlock = decoData.GetMaxCount();
                    }

                    break;
            }

            return unlock;
        }

        public void BattleStarted()
        {
            this.m_battleStarted = true;

            if (this.m_matchType == 4 && this.m_revengeId != null && !LogicDataTables.GetGlobals().RemoveRevengeWhenBattleIsLoaded())
            {
                this.GetPlayerAvatar().GetChangeListener().RevengeUsed(this.m_revengeId);
                this.m_revengeId = null;
            }

            if (this.GetState() != 5)
            {
                switch (this.m_matchType)
                {
                    case 1:
                    case 3:
                    case 4:
                    case 7:
                    case 11:
                    case 13:
                    case 15:
                        this.m_readyForAttack = true;
                        goto case 10;
                    case 10:
                        this.m_homeOwnerAvatar.GetChangeListener()?.AttackStarted();
                        this.GetPlayerAvatar().GetChangeListener()?.AttackStarted();
                        break;
                    case 5:
                    case 8:
                        this.GetPlayerAvatar().GetChangeListener()?.BattleFeedback(4, 0);
                        break;
                }
            }
        }

        public bool GetClockTowerBoostPaused()
        {
            LogicBuilding clockTower = this.m_gameObjectManagers[1].GetClockTower();

            if (clockTower != null)
            {
                return clockTower.IsBoostPaused();
            }

            return false;
        }

        public bool IsInCombatState()
        {
            int state = this.GetState();
            return state == 2 || state == 3 || state == 5;
        }

        public bool IsHomePvpBattle()
        {
            return this.m_matchType is 1 or 4 or 10 or 15;
        }

        public bool IsBuilderPvpBattle()
        {
            return this.m_matchType == 8 && !this.m_gameMode.IsFriendlyAttack();
        }

        public bool IsWarBase()
        {
            return this.m_warBase;
        }

        public void SetWarBase(bool enabled)
        {
            this.m_warBase = enabled;
        }

        public bool IsNpcVillage()
        {
            return this.m_npcVillage;
        }

        public void SetNpcVillage(bool enabled)
        {
            this.m_npcVillage = enabled;

            if (this.m_currentVillageType == 1)
            {
                this.m_levelWidth = LogicLevel.VILLAGE2_LEVEL_WIDTH;
                this.m_levelHeight = LogicLevel.VILLAGE2_LEVEL_HEIGHT;
                this.m_playArea = new LogicRect(3, 3, 37, 37);
            }
            else if (!enabled || this.m_npcData != null && this.m_npcData.UseFullMapSize())
            {
                this.m_levelWidth = LogicLevel.LEVEL_WIDTH;
                this.m_levelHeight = LogicLevel.LEVEL_HEIGHT;
                this.m_playArea = new LogicRect(3, 3, 47, 47);
            }
            else
            {
                this.m_levelWidth = LogicLevel.NPC_LEVEL_WIDTH;
                this.m_levelHeight = LogicLevel.NPC_LEVEL_HEIGHT;
                this.m_playArea = new LogicRect(0, 0, 44, 44);
            }
        }

        public bool IsGearUpCapReached(LogicBuildingData data, bool canCallListener)
        {
            int unlockedCount = LogicDataTables.GetTownHallLevel(this.GetTownHallLevel(this.m_currentVillageType)).GetUnlockedBuildingGearupCount(data);
            bool reached = unlockedCount != 0 && this.m_gameObjectManagers[this.m_currentVillageType].GetGearUpBuildingCount(data) >= unlockedCount;

            if (reached && canCallListener)
            {
                this.m_gameListener.BuildingGearUpCapReached(data);
            }

            return reached;
        }

        public bool IsBuildingCapReached(LogicBuildingData data, bool canCallListener)
        {
            int townHallLevel = 0;

            if (this.m_gameObjectManagers[this.m_currentVillageType].GetTownHall() != null)
            {
                townHallLevel = this.m_gameObjectManagers[this.m_currentVillageType].GetTownHall().GetUpgradeLevel();
            }

            int cap = LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(data);
            int count = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjectCountByData(data) + this.GetUnplacedBuildingCountPerData(data) +
                        this.GetMergedBuildingsCountPerData(data, this.m_currentVillageType);

            if (count >= cap && canCallListener)
            {
                this.m_gameListener.BuildingCapReached(data);
            }

            // What the player is paying for already has its place.
            return count + this.GetPendingOfferCountPerData(data) >= cap;
        }

        private int GetPendingOfferCountPerData(LogicData data)
        {
            LogicDeliverableBundle bundle = this.m_offerManager.GetPendingOffer()?.GetDeliverableBundle();
            int count = 0;

            for (int i = 0; bundle != null && i < bundle.GetDeliverableCount(); i++)
            {
                LogicDeliverable deliverable = bundle.GetDeliverable(i);

                if (deliverable is LogicDeliverableBuilding building && building.GetBuildingData() == data ||
                    deliverable is LogicDeliverableDeco deco && deco.GetDecorationData() == data)
                {
                    count += 1;
                }
            }

            return count;
        }

        public bool IsTrapCapReached(LogicTrapData data, bool canCallListener)
        {
            int townHallLevel = 0;

            if (this.m_gameObjectManagers[this.m_currentVillageType].GetTownHall() != null)
            {
                townHallLevel = this.m_gameObjectManagers[this.m_currentVillageType].GetTownHall().GetUpgradeLevel();
            }

            bool reached = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjectCountByData(data) + this.GetUnplacedBuildingCountPerData(data) +
                           this.GetMergedBuildingsCountPerData(data, this.m_currentVillageType) >=
                           LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedTrapCount(data);

            if (reached && canCallListener)
            {
                this.m_gameListener.TrapCapReached(data);
            }

            return reached;
        }

        public bool IsDecoCapReached(LogicDecoData data, bool canCallListener)
        {
            bool reached = this.m_homeOwnerAvatar.GetExpLevel() < data.GetRequiredExpLevel() ||
                           this.GetTownHallLevel(data.GetVillageType()) < data.GetRequiredTownHallLevel() ||
                           this.GetPurchasedDecoCountPerData(data, this.m_currentVillageType) + this.GetPendingOfferCountPerData(data) >= data.GetMaxCount();

            if (reached && canCallListener)
            {
                this.m_gameListener.DecoCapReached(data);
            }

            return reached;
        }

        public bool BlocksCapitalDeployArea(int x, int y, int width, int height)
        {
            if (this.m_capitalDistrict == null)
            {
                return false;
            }

            LogicCompoundArea deployArea = this.m_capitalDistrict.GetDeployArea();
            int margin = LogicDataTables.GetGlobals().GetCapitalBuildingNoDeployMargin();

            for (int i = 0; i < deployArea.Size(); i++)
            {
                LogicRect area = deployArea[i];

                if (x + width + margin > area.GetStartX() && x - margin < area.GetEndX() && y + height + margin > area.GetStartY() && y - margin < area.GetEndY())
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsValidPlaceForBuilding(int x, int y, int stage, int width, int height, LogicGameObject gameObject)
        {
            if (this.m_playArea.IsInside(x, y) && this.m_playArea.IsInside(x + width, y + height) && !this.BlocksCapitalDeployArea(x, y, width, height))
            {
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        if (!this.m_tileMaps[stage].GetTile(x + i, y + j).IsBuildable(gameObject))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }

            return false;
        }

        public int GetPurchasedBuildingCountPerData(LogicData data, int villageType)
        {
            return this.m_gameObjectManagers[villageType].GetGameObjectCountByData(data) + this.GetUnplacedBuildingCountPerData(data) +
                   this.GetMergedBuildingsCountPerData(data, villageType);
        }

        public int GetPurchasedDecoCountPerData(LogicDecoData data, int villageType)
        {
            return this.GetPurchasedBuildingCountPerData(data, villageType);
        }

        public int GetMergedBuildingsCountPerData(LogicData data, int villageType)
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjectManagers[villageType].GetGameObjects(LogicGameObjectType.BUILDING);
            int count = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                LogicArrayList<LogicMergeRequirement> requirements = building.GetBuildingData().GetMergeRequirements();
                int upgradeLevel = building.GetUpgradeLevel();

                if (building.IsUpgrading() && building.GetBuildingData().GetMergeRequirements(upgradeLevel + 1) != null)
                {
                    upgradeLevel += 1;
                }

                for (int j = 0; j < requirements.Size(); j++)
                {
                    for (int k = 0; k < requirements[j].GetBuildings().Size(); k++)
                    {
                        if (requirements[j].GetBuildings()[k] == data && requirements[j].GetUpgradeLevel() <= upgradeLevel)
                        {
                            count += 1;
                        }
                    }
                }
            }

            return count;
        }

        public void AddSkin(LogicSkinData data)
        {
            if (data != null && !data.IsDefaultSkin() && this.m_skins.IndexOf(data) == -1)
            {
                this.m_skins.Add(data);
            }
        }

        public bool HasSkin(LogicSkinData data)
        {
            return data != null && (data.IsDefaultSkin() || this.m_skins.IndexOf(data) != -1);
        }

        public bool RemoveSkin(LogicSkinData data)
        {
            if (data == null || this.m_skins.IndexOf(data) == -1)
            {
                return false;
            }

            this.m_skins.Remove(this.m_skins.IndexOf(data));

            if (this.m_selectedRandomSkins.IndexOf(data) != -1)
            {
                this.m_selectedRandomSkins.Remove(this.m_selectedRandomSkins.IndexOf(data));
            }

            LogicAvatar avatar = this.GetPlayerAvatar();
            LogicCharacterData characterData = data.GetCharacter();

            if (avatar.GetSkin(characterData) == data)
            {
                avatar.SetSkin(characterData, null);
                avatar.GetChangeListener().CommodityCountChanged(111, characterData, 0);
            }

            return true;
        }

        public void ToggleSelectRandomSkinsMode(LogicCharacterData data, bool enabled)
        {
            this.m_selectedRandomSkinModes[data.GetGlobalID()] = enabled ? 1 : 0;
        }

        public bool GetSelectRandomSkinsMode(LogicCharacterData data)
        {
            return this.m_selectedRandomSkinModes.TryGetValue(data.GetGlobalID(), out int mode) && mode != 0;
        }

        public void AddSelectedSkin(LogicSkinData data)
        {
            if (this.HasSkin(data) && this.m_selectedRandomSkins.IndexOf(data) == -1)
            {
                this.m_selectedRandomSkins.Add(data);
            }
        }

        public void RemoveSelectedRandomSkinsForHero(LogicHeroData data)
        {
            for (int i = this.m_selectedRandomSkins.Size() - 1; i >= 0; i--)
            {
                if (((LogicSkinData) this.m_selectedRandomSkins[i]).GetCharacter() == data)
                {
                    this.m_selectedRandomSkins.Remove(i);
                }
            }
        }

        private void GetSelectedRandomSkins(LogicCharacterData data, LogicArrayList<LogicSkinData> skins)
        {
            for (int i = 0; i < this.m_selectedRandomSkins.Size(); i++)
            {
                LogicSkinData skinData = (LogicSkinData) this.m_selectedRandomSkins[i];

                if (skinData.GetCharacter() == data)
                {
                    skins.Add(skinData);
                }
            }
        }

        public void RefreshHeroesRandomSkins(LogicAvatar avatar)
        {
            LogicRandom random = new LogicRandom(this.m_lastPlayed);
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData heroData = (LogicHeroData) heroTable.GetItemAt(i);

                if (!this.GetSelectRandomSkinsMode(heroData) || !heroData.IsProductionEnabled() || avatar.GetHeroState(heroData) == 0)
                {
                    continue;
                }

                LogicArrayList<LogicSkinData> skins = new LogicArrayList<LogicSkinData>();
                this.GetSelectedRandomSkins(heroData, skins);

                if (skins.Size() == 0)
                {
                    continue;
                }

                LogicSkinData currentSkin = avatar.GetSkin(heroData);
                LogicSkinData skinData = skins[random.Rand(skins.Size())];
                bool hasOtherSkin = false;

                for (int j = 0; j < skins.Size(); j++)
                {
                    hasOtherSkin |= skins[j] != currentSkin;
                }

                // Duplicate skins can leave no alternative.
                while (hasOtherSkin && skinData == currentSkin)
                {
                    skinData = skins[random.Rand(skins.Size())];
                }

                if (this.HasSkin(skinData))
                {
                    avatar.SetSkin(heroData, skinData);
                    avatar.GetChangeListener().CommodityCountChanged(111, heroData, skinData.GetGlobalID());
                }
            }
        }

        public void AddVillageBackground(LogicVillageBackgroundData data)
        {
            if (data != null && !data.IsDefaultBackground() && this.m_villageBackgrounds.IndexOf(data) == -1)
            {
                this.m_villageBackgrounds.Add(data);
            }
        }

        public bool HasVillageBackground(LogicVillageBackgroundData data, bool ownedOnly)
        {
            return data != null &&
                   (data.IsDefaultBackground() || !ownedOnly && this.GetCalendar().IsFreeVillageBackground(data) || this.m_villageBackgrounds.IndexOf(data) != -1);
        }

        public bool RemoveVillageBackground(LogicVillageBackgroundData data)
        {
            if (data == null || this.m_villageBackgrounds.IndexOf(data) == -1)
            {
                return false;
            }

            this.m_villageBackgrounds.Remove(this.m_villageBackgrounds.IndexOf(data));
            this.RemoveSelectedRandomBackground(data);

            if (this.m_homeBackground == data)
            {
                this.m_homeBackground = null;
            }

            if (this.m_warBackground == data)
            {
                this.m_warBackground = null;
            }

            for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
            {
                if (this.m_builderBaseBackgrounds[i] == data)
                {
                    this.m_builderBaseBackgrounds[i] = null;
                }
            }

            return true;
        }

        public bool AddSeenVillageBackground(LogicVillageBackgroundData data)
        {
            if (data.IsDefaultBackground() || this.m_seenVillageBackgrounds.IndexOf(data) != -1)
            {
                return false;
            }

            this.m_seenVillageBackgrounds.Add(data);
            return true;
        }

        public LogicVillageBackgroundData GetCurrentVillageBackground(int homeType, int stage)
        {
            if (this.m_npcReplaySceneries != null && this.m_npcReplaySceneries.Size() > stage && this.m_npcReplaySceneries[stage] != null)
            {
                return this.m_npcReplaySceneries[stage];
            }

            if (this.m_npcVillage)
            {
                LogicVillageBackgroundData npcBackground = this.m_npcData != null && this.m_npcData.GetVillageBackgrounds().Size() > stage ? this.m_npcData.GetVillageBackgrounds()[stage] : null;

                return npcBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE ? homeType : LogicVillageBackgroundData.HOME_TYPE_NPC, stage);
            }

            if (this.m_capitalDistrict != null && homeType != LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
            {
                return this.m_homeBackground ?? (this.IsCapitalScout() || this.IsInCombatState() ? this.m_capitalDistrict.GetRaidVillageBackground() : this.m_capitalDistrict.GetVillageBackground());
            }

            switch (homeType)
            {
                case LogicVillageBackgroundData.HOME_TYPE_HOME:
                    return this.m_homeBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType, 0);
                case LogicVillageBackgroundData.HOME_TYPE_WAR:
                    return this.m_warBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType, 0);
                case LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE:
                    return this.m_builderBaseBackgrounds[stage] ?? LogicDataTables.GetDefaultVillageBackground(homeType, stage);
                default:
                    return LogicDataTables.GetDefaultVillageBackground(homeType, 0);
            }
        }

        public void SetCurrentVillageBackground(LogicVillageBackgroundData data, int homeType, int stage)
        {
            if (this.m_capitalDistrict != null && homeType != LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
            {
                this.m_homeBackground = data;
                return;
            }

            switch (homeType)
            {
                case LogicVillageBackgroundData.HOME_TYPE_HOME:
                    this.m_homeBackground = data;
                    break;
                case LogicVillageBackgroundData.HOME_TYPE_WAR:
                    this.m_warBackground = data;
                    break;
                case LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE:
                    this.m_builderBaseBackgrounds[stage] = data;
                    break;
            }
        }

        public void ToggleSelectBackgroundRandomMode(int homeType, bool enabled)
        {
            if (homeType >= LogicVillageBackgroundData.HOME_TYPE_HOME && homeType <= LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
            {
                this.m_sceneryRandomMode = enabled ? this.m_sceneryRandomMode | 1 << homeType : this.m_sceneryRandomMode & ~(1 << homeType);
            }
        }

        public bool GetSelectedBackgroundRandomMode(int homeType)
        {
            return homeType >= LogicVillageBackgroundData.HOME_TYPE_HOME && homeType <= LogicVillageBackgroundData.HOME_TYPE_CAPITAL &&
                   (this.m_sceneryRandomMode & 1 << homeType) != 0;
        }

        public void AddSelectedRandomBackground(LogicVillageBackgroundData data)
        {
            if (this.HasVillageBackground(data, false) && this.m_selectedRandomBackgrounds.IndexOf(data) == -1)
            {
                this.m_selectedRandomBackgrounds.Add(data);
            }
        }

        private void RemoveSelectedRandomBackground(LogicVillageBackgroundData data)
        {
            int index = this.m_selectedRandomBackgrounds.IndexOf(data);

            if (index != -1)
            {
                this.m_selectedRandomBackgrounds.Remove(index);
            }
        }

        public void RemoveSelectedRandomBackgroundForHomeType(int homeType)
        {
            for (int i = this.m_selectedRandomBackgrounds.Size() - 1; i >= 0; i--)
            {
                if (((LogicVillageBackgroundData) this.m_selectedRandomBackgrounds[i]).GetHomeType() == homeType)
                {
                    this.m_selectedRandomBackgrounds.Remove(i);
                }
            }
        }

        private void GetSelectedRandomBackgrounds(int homeType, LogicArrayList<LogicVillageBackgroundData> backgrounds)
        {
            for (int i = 0; i < this.m_selectedRandomBackgrounds.Size(); i++)
            {
                LogicVillageBackgroundData backgroundData = (LogicVillageBackgroundData) this.m_selectedRandomBackgrounds[i];

                if (backgroundData.GetHomeType() == homeType)
                {
                    backgrounds.Add(backgroundData);
                }
            }
        }

        public void RefreshVillagesRandomBackgrounds(LogicAvatar avatar)
        {
            LogicRandom random = new LogicRandom(this.m_lastPlayed);

            for (int homeType = LogicVillageBackgroundData.HOME_TYPE_HOME; homeType <= LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE; homeType++)
            {
                bool isBuilderBase = homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;
                int townHallLevel = isBuilderBase ? avatar.GetVillage2TownHallLevel() : avatar.GetTownHallLevel();
                int stageCount = this.GetMaxUnlockedStage(isBuilderBase ? 1 : 0) + 1;
                bool failed = false;

                for (int stage = 0; stage < stageCount; stage++)
                {
                    LogicVillageBackgroundData currentBackground = this.GetCurrentVillageBackground(homeType, stage);

                    if (currentBackground.GetRequiredTownHallLevel() > townHallLevel)
                    {
                        this.SetCurrentVillageBackground(LogicDataTables.GetDefaultVillageBackground(homeType, stage), homeType, stage);
                        this.RemoveSelectedRandomBackground(currentBackground);
                        failed = stageCount != 1;
                    }
                }

                if (!this.GetSelectedBackgroundRandomMode(homeType))
                {
                    continue;
                }

                LogicArrayList<LogicVillageBackgroundData> backgrounds = new LogicArrayList<LogicVillageBackgroundData>();
                this.GetSelectedRandomBackgrounds(homeType, backgrounds);

                if (backgrounds.Size() < stageCount)
                {
                    continue;
                }

                for (int stage = 0; stage < stageCount; stage++)
                {
                    LogicVillageBackgroundData currentBackground = this.GetCurrentVillageBackground(homeType, stage);
                    int index = random.Rand(backgrounds.Size());

                    for (int i = 0; i < 4 && backgrounds.Size() >= 2 && backgrounds[index] == currentBackground; i++)
                    {
                        index = random.Rand(backgrounds.Size());
                    }

                    LogicVillageBackgroundData backgroundData = backgrounds[index];

                    if (this.HasVillageBackground(backgroundData, false) && backgroundData.GetRequiredTownHallLevel() <= townHallLevel)
                    {
                        this.SetCurrentVillageBackground(backgroundData, homeType, stage);

                        if (stageCount != 1)
                        {
                            backgrounds.Remove(index);
                        }
                    }
                    else
                    {
                        this.RemoveSelectedRandomBackground(backgroundData);
                        failed = stageCount != 1;
                    }
                }

                for (int stage = 0; failed && stage < stageCount; stage++)
                {
                    this.SetCurrentVillageBackground(LogicDataTables.GetDefaultVillageBackground(homeType, stage), homeType, stage);
                }
            }
        }

        public LogicJSONObject GetBuilderBaseChallengeNextStage()
        {
            if (this.m_remainingTrainerMaps == null || this.m_remainingTrainerMaps.Size() == 0)
                return null;

            LogicJSONObject next = this.m_remainingTrainerMaps[0];
            this.m_remainingTrainerMaps.Remove(0);
            return next;
        }

        public void SetNextStageAttack(LogicJSONObject home)
        {
            this.m_tileMaps[this.m_stage].RemoveAllGameObjects();
            this.m_stage++;
            this.m_placedHeroData?.Clear();
            this.m_placedHero?.Clear();
            this.GetGameObjectManager().SetNextStageAttack(home);
            this.m_gameListener.RefreshVillageLights();
            this.m_battleEndPending = false;
            this.m_battleSpeedMultiplier = 1;
            this.m_lastBattleSpeedChangeTick = -1;
            this.m_firstBattleSpeedChangeTick = -1;
            this.m_battlePauseStartSubTick = -1;
            this.m_battleStarted = false;
            this.RefreshBuildingCounts();
            this.m_stackedBattleLogs ??= new LogicArrayList<LogicBattleLog>(this.m_maxUnlockedStage + 1);
            this.m_stackedBattleLogs.Add(this.m_battleLog);
            this.m_battleLog = this.m_battleLog.CloneForNextStage();
            this.m_battleLog.SetStage(this.m_stage);
            this.m_battleGrid.Build();
            this.m_gameListener.NextStageAttackLoaded();
            this.m_readyForAttack = true;
        }

        public void CombineStackedBattleLogs()
        {
            if (this.m_stackedBattleLogs == null)
                return;

            LogicBattleLog last = this.m_battleLog;
            this.m_stackedBattleLogs.Add(last);
            this.m_battleLog = last.CloneForNextStage();
            this.m_battleLog.SetStage(this.m_stage);
            this.m_battleLog.SetDestructionPercentage(last.GetDestructionPercentage());
            this.m_battleLog.SetTownHallDestroyed(last.GetTownHallDestroyed());

            int battleTime = 0, prepTime = 0, tacticalViewTime = 0;
            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < this.m_stackedBattleLogs.Size(); i++)
            {
                LogicBattleLog log = this.m_stackedBattleLogs[i];
                for (int j = 0; j < heroes.GetItemCount(); j++)
                {
                    LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(j);
                    if (hero.GetVillageType() != 1 || log.GetDeployedUnitCountByData(hero) < 1)
                        continue;

                    if (this.m_battleLog.GetDeployedUnitCountByData(hero) == 0)
                    {
                        this.m_battleLog.IncrementDeployedAttackerUnits(hero, 1, log.GetCombatItemLevel(hero));
                        this.m_battleLog.SetCombatItemLevel(hero, log.GetCombatItemLevel(hero));
                        LogicSkinData skin = log.GetSkin(hero);
                        if (skin != null)
                            this.m_battleLog.AddSkin(hero, skin);
                    }
                    break;
                }

                battleTime += log.GetBattleTime();
                prepTime += log.GetPrepTime();
                tacticalViewTime += log.GetTacticalViewTime();
            }

            // Count survivors once across both maps.
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(this.m_homeOwnerAvatar);
            LogicArrayList<LogicBuilderBaseUnitSlot> slots = (trainer ?? this.m_visitorAvatar).GetBuilderBaseUnitSlots();
            for (int i = 0; i < slots.Size(); i++)
            {
                LogicBuilderBaseUnitSlot slot = slots[i];
                int count = slot.TotalUnitCount - slot.UnitCount;
                if (slot.IsHeroSlot() || count < 1)
                    continue;

                LogicCharacterData unit = (LogicCharacterData) slot.Unit;
                int upgLevel = trainer != null ? trainer.GetFixedArmyUnitSlot(unit).GetLevel() : this.m_visitorAvatar.GetUnitUpgradeLevelWithBooster(unit);
                this.m_battleLog.IncrementDeployedAttackerUnits(unit, count, upgLevel);
                this.m_battleLog.SetCombatItemLevel(unit, upgLevel);
            }

            this.m_battleLog.SetBattleEnded(battleTime);
            this.m_battleLog.SetPrepTime(prepTime);
            this.m_battleLog.SetTacticalViewTime(tacticalViewTime);
        }

        public bool IsStageUnlocked(int villageType, int stage)
        {
            return stage >= 0 && stage <= this.GetMaxUnlockedStage(villageType);
        }

        public int GetMaxUnlockedStage(int villageType)
        {
            return villageType == 1 ? this.m_maxUnlockedStage : 0;
        }

        public int GetStage()
        {
            return this.m_stage;
        }

        public int GetCurrentStage()
        {
            return this.m_currentStage;
        }

        public void SetCurrentStage(int stage)
        {
            this.m_currentStage = stage;
            this.m_battleLog.SetStage(stage);
        }

        public int GetBuilderBaseStage()
        {
            return this.m_builderBaseStage;
        }

        public void SetBuilderBaseStage(int stage)
        {
            this.m_builderBaseStage = stage;
        }

        public void SaveCurrentVillageType()
        {
            if (this.GetState() == 1)
            {
                this.m_homeOwnerAvatar.SetVariableByName("VillageToGoTo", this.m_currentVillageType + 16 * this.m_builderBaseStage);
            }
        }

        public void SetMaxUnlockedStage(int stage)
        {
            this.m_maxUnlockedStage = stage;
        }

        public bool IsAllowedPositionForObject(LogicGameObject gameObject, int x, int y)
        {
            int width = gameObject.GetWidthInTiles();
            int height = gameObject.GetHeightInTiles();

            if (gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE && this.BlocksCapitalDeployArea(x, y, width, height))
            {
                return false;
            }

            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.OBSTACLE:
                case LogicGameObjectType.DECO:
                    return x >= 0 && y >= 0 && x <= (this.m_levelWidth >> 9) - width && y <= (this.m_levelHeight >> 9) - height;
                default:
                    return this.m_playArea.IsInside(x, y) && this.m_playArea.IsInside(x + width, y + height);
            }
        }

        public bool IsValidPlaceForDecoration(int x, int y, int stage, int width, int height, LogicGameObject gameObject)
        {
            return this.IsValidPlaceForDecorationWithIgnoreList(x, y, stage, width, height, new[] { gameObject }, 1);
        }

        public bool IsValidPlaceForDecorationWithIgnoreList(int x, int y, int stage, int width, int height, LogicGameObject[] gameObjects, int count)
        {
            if (x < 0 || y < 0 || x > (this.m_levelWidth >> 9) - width || y > (this.m_levelHeight >> 9) - height || this.BlocksCapitalDeployArea(x, y, width, height))
            {
                return false;
            }

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (this.m_tileMaps[stage].GetTile(x + i, y + j)?.IsBuildableWithIgnoreList(gameObjects, count) == false)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        internal bool IsValidPlaceForCompoundBuilding(LogicCompoundBuildingData data, int x, int y, int stage, LogicGameObject gameObject)
        {
            if (x < 0 || y < 0 || x > (this.m_levelWidth >> 9) - data.GetWidth() || y > (this.m_levelHeight >> 9) - data.GetHeight())
                return false;

            for (int i = 0; i < data.GetWidth(); i++)
            {
                for (int j = 0; j < data.GetHeight(); j++)
                {
                    LogicCompoundBuildingObject part = data.GetObject(i, j);
                    if (part == null)
                        continue;

                    int tileX = x + i;
                    int tileY = y + j;
                    if (this.m_tileMaps[stage].GetTile(tileX, tileY)?.IsBuildable(gameObject) == false ||
                        (!(part.GetData() is LogicDecoData) && !this.m_playArea.IsInside(tileX, tileY)) ||
                        this.BlocksCapitalDeployArea(tileX, tileY, 1, 1))
                        return false;
                }
            }

            return true;
        }

        public bool IsValidPlaceForObstacle(int x, int y, int stage, int width, int height, bool edge, bool ignoreTallGrass, LogicGameObject gameObject = null)
        {
            if (x >= 0 && y >= 0)
            {
                if (x <= (this.m_levelWidth >> 9) - width && y <= (this.m_levelHeight >> 9) - height)
                {
                    if (edge)
                    {
                        x -= 1;
                        y -= 1;
                        width += 2;
                        height += 2;
                    }

                    for (int i = 0; i < width; i++)
                    {
                        for (int j = 0; j < height; j++)
                        {
                            LogicTile tile = this.m_tileMaps[stage].GetTile(x + i, y + j);

                            if (tile != null)
                            {
                                if (!ignoreTallGrass)
                                {
                                    if (tile.GetTallGrass() != null)
                                    {
                                        return false;
                                    }
                                }

                                if (!tile.IsBuildable(gameObject))
                                {
                                    return false;
                                }
                            }
                        }
                    }

                    return true;
                }
            }

            return false;
        }

        public bool IsValidPlaceForBuildingWithIgnoreList(int x, int y, int stage, int width, int height, LogicGameObject[] gameObjects, int count)
        {
            if (this.m_playArea.IsInside(x, y) && !this.BlocksCapitalDeployArea(x, y, width, height))
            {
                if (this.m_playArea.IsInside(x + width, y + height))
                {
                    for (int i = 0; i < width; i++)
                    {
                        for (int j = 0; j < height; j++)
                        {
                            if (!this.m_tileMaps[stage].GetTile(x + i, y + j).IsBuildableWithIgnoreList(gameObjects, count))
                            {
                                return false;
                            }
                        }
                    }

                    return true;
                }
            }

            return false;
        }

        public bool IsAttackerHeroPlaced(LogicHeroData data)
        {
            if (this.m_placedHeroData != null)
            {
                for (int i = 0; i < this.m_placedHeroData.Size(); i++)
                {
                    if (this.m_placedHeroData[i] == data)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public void SetAttackerHeroPlaced(LogicHeroData data, LogicCharacter hero)
        {
            if (this.m_placedHeroData == null)
            {
                this.m_placedHeroData = new LogicArrayList<LogicHeroData>();
                this.m_placedHero = new LogicArrayList<LogicCharacter>();
            }

            int index = this.m_placedHeroData.IndexOf(data);

            if (index == -1)
            {
                this.m_placedHero.Add(hero);
                this.m_placedHeroData.Add(data);
            }
            else
            {
                Debugger.Warning("setAttackerHeroPlaced called twice for same hero");
            }
        }

        public bool IsAnyAttackerHeroPlaced()
        {
            return this.m_placedHeroData != null && this.m_placedHeroData.Size() > 0;
        }

        public bool HasAliveAttackers()
        {
            LogicArrayList<LogicGameObject> characters = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.CHARACTER);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent != null && hitpointComponent.GetTeam() == 0 && character.IsConsideredAttackingUnit() &&
                    (hitpointComponent.GetHitpoints() > 0 || character.GetWaitingForDieDamage() || character.GetWaitingForHeal() || character.IsWaitingToSpawnUnits()))
                {
                    if (character.GetRecalled() && !character.IsRedeploying() && character.IsHero() && this.IsAnyAttackerHeroPlaced() &&
                        character.GetVillageType() == 1)
                    {
                        continue;
                    }

                    return true;
                }
            }

            return false;
        }

        public bool GetProjectileShieldInfo(int midX, int midY, LogicVector2 output)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.SPELL);

            int speed = 0x7FFFFFFF;
            int damage = 100;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicSpell spell = (LogicSpell) gameObjects[i];

                if (spell.IsDeployed() && !spell.GetHitsCompleted())
                {
                    LogicSpellData spellData = spell.GetSpellData();

                    if (spellData.GetShieldProjectileSpeed(spell.GetUpgradeLevel()) != 0)
                    {
                        int radius = spellData.GetRadius(spell.GetUpgradeLevel());
                        int distanceX = spell.GetMidX() - midX;
                        int distanceY = spell.GetMidY() - midY;

                        if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius)
                        {
                            if (distanceX * distanceX + distanceY * distanceY < (uint) (radius * radius))
                            {
                                speed = LogicMath.Min(speed, spellData.GetShieldProjectileSpeed(spell.GetUpgradeLevel()));
                                damage = 100 - spellData.GetShieldProjectileDamageMod(spell.GetUpgradeLevel());
                            }
                        }
                    }
                }
            }

            if (this.m_placedHero != null)
            {
                for (int i = 0; i < this.m_placedHero.Size(); i++)
                {
                    LogicCharacter hero = this.m_placedHero[i];

                    if (hero.GetAbilityTime() > 0 && hero.IsAlive())
                    {
                        LogicHeroData heroData = this.m_placedHeroData[i];

                        int upgLevel = hero.GetUpgradeLevel();
                        int abilityShieldProjectileSpeed = heroData.GetAbilityShieldProjectileSpeed(upgLevel);

                        if (abilityShieldProjectileSpeed != 0)
                        {
                            int radius = heroData.GetAbilityRadius();
                            int distanceX = hero.GetMidX() - midX;
                            int distanceY = hero.GetMidY() - midY;

                            if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius)
                            {
                                if (abilityShieldProjectileSpeed < speed && distanceX * distanceX + distanceY * distanceY < (uint) (radius * radius))
                                {
                                    speed = abilityShieldProjectileSpeed;
                                    damage = 100 - heroData.GetAbilityShieldProjectileDamageMod(upgLevel);
                                }
                            }
                        }
                    }
                }
            }

            output.m_x = speed;
            output.m_y = damage;

            return speed != 0x7FFFFFFF;
        }

        public void AreaAbility(LogicCharacter hero, int time)
        {
            if (!hero.IsHero())
            {
                return;
            }

            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
            LogicHeroData data = (LogicHeroData) hero.GetData();

            int upgLevel = hero.GetUpgradeLevel();
            int damageBoostPercent = data.GetAbilityDamageBoostPercent(upgLevel);
            int damageBoost = data.GetAbilityDamageBoost(upgLevel);

            switch (hero.GetAbilityExtraPowerLevel())
            {
                case 1:
                    damageBoostPercent = (int) (damageBoostPercent * 2.2f);
                    damageBoost = (int) (damageBoost * 2.2f);
                    break;
                case 2:
                    damageBoostPercent = (int) (damageBoostPercent * 3.5f);
                    damageBoost = (int) (damageBoost * 3.5f);
                    break;
            }

            LogicCharacter abilityAffectsHero = data.GetAbilityAffectsHero() ? hero : null;
            LogicCharacterData abilityAffectsCharacter = data.GetAbilityAffectsCharacter();
            LogicCharacterData summonTroop = data.GetAbilitySummonTroop();

            int x = hero.GetX();
            int y = hero.GetY();
            int radius = data.GetAbilityRadius();
            int speedBoost = data.GetAbilitySpeedBoost(upgLevel);
            int speedBoost2 = data.GetAbilitySpeedBoost2(upgLevel);
            int summonTroopCount = data.GetAbilitySummonTroopCount(upgLevel);
            bool affectsSummonedUnits = data.GetAbilityAffectsSummonedUnits();
            bool boost = damageBoostPercent > 0 && speedBoost > 0 && speedBoost2 > 0;

            for (int i = 0; i < components.Size(); i++)
            {
                LogicMovementComponent movementComponent = (LogicMovementComponent) components[i];
                LogicGameObject parent = movementComponent.GetParent();
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();
                LogicCombatComponent combatComponent = parent.GetCombatComponent();

                if (hitpointComponent == null || combatComponent == null || !parent.IsValidTarget272() || hitpointComponent.GetTeam() != 0 ||
                    parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) parent;
                LogicCharacterData characterData = character.GetCharacterData();

                if (affectsSummonedUnits && character.GetSummoner() != data && abilityAffectsHero != null && character != abilityAffectsHero)
                {
                    continue;
                }

                if (abilityAffectsCharacter != null && characterData != abilityAffectsCharacter && abilityAffectsHero != null && character != abilityAffectsHero)
                {
                    continue;
                }

                if (abilityAffectsHero == null && character.IsHero())
                {
                    continue;
                }

                if (abilityAffectsCharacter == null && characterData.GetDataType() != LogicDataType.HERO && !affectsSummonedUnits)
                {
                    continue;
                }

                if (character.IsHero() && characterData != data)
                {
                    continue;
                }

                if (radius >= 1)
                {
                    int distanceX = x - character.GetMidX();
                    int distanceY = y - character.GetMidY();

                    if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius ||
                        (uint) (distanceX * distanceX + distanceY * distanceY) >= (uint) (radius * radius))
                    {
                        continue;
                    }
                }

                if (hitpointComponent.GetHitpoints() < 1)
                {
                    continue;
                }

                if (boost)
                {
                    if (!character.IsHero())
                    {
                        combatComponent.Boost(damageBoostPercent, 0, time, 2);
                    }
                    else if (damageBoost != 0)
                    {
                        combatComponent.Boost(damageBoost, 0, time, 2);
                    }

                    if (characterData.GetDataType() == LogicDataType.CHARACTER && character.GetAttackerItemData().GetPreferredTargetData() != null)
                    {
                        movementComponent.GetMovementSystem().Boost(speedBoost2, 4 * time, 2);
                    }
                    else
                    {
                        movementComponent.GetMovementSystem().Boost(speedBoost, 4 * time, 2);
                    }
                }
                else if (data.GetAbilityStealth())
                {
                    if (character.IsHero() && damageBoost != 0)
                    {
                        combatComponent.Boost(damageBoost, 0, time, 2);
                    }

                    character.SetStealthTime(time);
                    character.SetOvergrowth(false);
                }

                if (summonTroopCount >= 1 && character.IsHero())
                {
                    int summonTroopLevel = this.m_visitorAvatar.GetUnitUpgradeLevel(summonTroop);
                    LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_homeOwnerAvatar);

                    if (trainerAvatar != null)
                    {
                        summonTroopLevel = trainerAvatar.GetHeroSummonTroopLevel(data, summonTroop);
                    }

                    SpawnEventParams spawnEventParams = new SpawnEventParams(summonTroop, summonTroopCount, summonTroopLevel);

                    spawnEventParams.SetPosition(character.GetMidX(), character.GetMidY());
                    character.SpawnEvent(spawnEventParams);
                }
            }
        }

        public void CheckIfAloneAndBoost(LogicCharacter character, int time)
        {
            LogicCombatComponent combatComponent = character.GetCombatComponent();

            if (combatComponent == null)
            {
                return;
            }

            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
            LogicCharacterData data = character.GetCharacterData();

            int boostRadius = data.GetBoostRadius();
            int boostDamagePerfect = data.GetBoostDamagePerfect();
            int boostAttackSpeed = data.GetBoostAttackSpeed();

            if (data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_RAGE_ALONE && character.GetIsOldSpecialAbilityActive())
            {
                boostDamagePerfect = data.GetSpecialAbilityAttribute(character.GetUpgradeLevel());
                boostAttackSpeed = data.GetSpecialAbilityAttribute2(character.GetUpgradeLevel());
            }

            int team = character.GetHitpointComponent() != null ? character.GetHitpointComponent().GetTeam() : -1;

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (hitpointComponent == null || parent.GetCombatComponent() == null || hitpointComponent.GetTeam() != team ||
                    parent.GetGameObjectType() != LogicGameObjectType.CHARACTER || parent == character || parent.IsFlying() != character.IsFlying() ||
                    ((LogicCharacter) parent).GetSpawnDelay() > 0 || ((LogicCharacter) parent).GetSpawnIdleTime() > 0 || hitpointComponent.GetHitpoints() < 1)
                {
                    continue;
                }

                int distanceX = character.GetX() - parent.GetMidX();
                int distanceY = character.GetY() - parent.GetMidY();

                if (distanceX * distanceX + distanceY * distanceY < boostRadius * boostRadius)
                {
                    return;
                }
            }

            combatComponent.Boost(boostDamagePerfect, boostAttackSpeed, time, 2);
        }

        public void AreaJump(LogicSpell spell, int x, int y, int radius, int time, int housingSpaceLimit, int team)
        {
            LogicArrayList<LogicCharacter> characters = this.m_battleGrid.GetCharactersInRadius(x, y, radius, 0);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicMovementComponent movementComponent = character.GetMovementComponent();
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (movementComponent == null || hitpointComponent == null || character.GetCombatComponent() == null || hitpointComponent.GetTeam() != team ||
                    hitpointComponent.GetHitpoints() == 0 || character.IsSiegeMachine() || spell.GetTeam() == team && character.IsImmuneToFriendlySpells())
                {
                    continue;
                }

                LogicCharacterData characterData = character.GetCharacterData();
                LogicSpecialAbilityComponent specialAbilityComponent = character.GetSpecialAbilityComponent();

                if (characterData.GetHousingSpace() > housingSpaceLimit || characterData.IsJumper() || movementComponent.IsNoClipping() ||
                    specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(12))
                {
                    continue;
                }

                movementComponent.EnableJump(time, true);
            }
        }

        public bool HasFreeWorkers(LogicCommand command, int villageType, bool gearUp = false)
        {
            if (gearUp && this.m_workerManagers[1].IsWorkerFreeByType(2))
            {
                return true;
            }

            if (villageType == -1)
            {
                villageType = this.m_currentVillageType;
            }

            bool hasFreeWorker = this.m_workerManagers[villageType].GetFreeWorkers() > 0 || this.m_workerManagers[villageType].HasFreeTemporaryWorker();

            if (!hasFreeWorker)
            {
                this.m_gameListener.NotEnoughWorkers(command, villageType);
            }

            return hasFreeWorker;
        }

        private void LoadingFinishedForDistrict()
        {
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);

            if (this.m_matchType == 12)
            {
                if (this.m_npcData != null && this.m_npcData.GetCapitalDistrict() != null && this.m_visitorAvatar != null)
                {
                    this.DivideNpcGoldToBuildings(buildings);
                }
            }
            else if (this.m_matchType == 13 || this.GetState() == 4 && this.m_gameMode.GetVisitType() == 11)
            {
                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding building = (LogicBuilding) buildings[i];

                    if (building.IsAlive())
                    {
                        building.SetCapitalGoldLoot(building.GetBuildingData().GetLoot(building.GetUpgradeLevel()));
                    }
                }
            }

            LogicDeployArea deployArea = new LogicDeployArea(this);

            deployArea.Init(this.m_capitalDistrict.GetDeployArea()?.Clone(), false);
            this.m_tileMaps[0].SetDeployArea(deployArea);

            if (this.m_battleLog != null && (this.GetState() == 2 || this.GetState() == 5))
            {
                if (this.m_destructibleBuildingCount >= 1)
                {
                    int destruction = 100 - 100 * this.m_aliveBuildingCount / this.m_destructibleBuildingCount;

                    this.m_battleLog.SetStartDestructionPercentage(destruction);
                    this.m_battleLog.SetDestructionPercentage(destruction);
                }

                LogicBuilding townHall = gameObjectManager.GetTownHall();

                if (townHall != null && !townHall.IsAlive())
                {
                    this.m_battleLog.SetStartTownHallDestroyed(true);
                    this.m_battleLog.SetTownHallDestroyed(true);
                }

                this.m_battleLog.SetStartStars(this.m_battleLog.GetStars());
            }
        }

        private void DivideNpcGoldToBuildings(LogicArrayList<LogicGameObject> buildings)
        {
            int totalWeight = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.IsAlive())
                {
                    totalWeight += building.GetBuildingData().GetLoot(building.GetUpgradeLevel());
                }
            }

            if (totalWeight <= 0)
            {
                return;
            }

            int gold = this.m_npcData.GetGold(this.m_npcData.GetLootMultiplier(this.m_visitorAvatar.GetTownHallLevel()));
            int remainingGold = LogicMath.Max(LogicMath.Min(gold - this.m_visitorAvatar.GetLootedNpcGold(this.m_npcData), gold), 0);
            int dividedGold = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.IsAlive())
                {
                    int share = building.GetBuildingData().GetLoot(building.GetUpgradeLevel()) * remainingGold / totalWeight;

                    dividedGold += share;
                    building.SetCapitalGoldLoot(share);
                }
            }

            for (int i = 0; i < buildings.Size() && dividedGold < remainingGold; i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.IsAlive() && building.GetBuildingData().GetLoot(building.GetUpgradeLevel()) >= 1)
                {
                    building.SetCapitalGoldLoot(building.GetCapitalGoldLoot() + 1);
                    dividedGold += 1;
                }
            }
        }

        public void LoadingFinished()
        {
            this.m_villagerApprenticeManager.LoadingFinished();

            if (this.m_capitalDistrict == null)
            {
                for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
                {
                    this.m_gameObjectManagers[i].GetComponentManager().DivideAvatarResourcesToStorages();
                }

                this.RefreshResourceCaps();

                for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
                {
                    this.m_gameObjectManagers[i].GetComponentManager().CalculateLoot(true);
                }

                int timestamp = this.m_gameMode.GetStartTime();

                LogicProgressTrackEventUtil.InitLootForAttack(this, timestamp);
                LogicHiddenTreasureEventUtil.InitHiddenTreasureForAttack(this, timestamp);
                LogicHeroLootEventUtil.InitHeroLootForAttack(this, timestamp);
                LogicSpecialAbilityEventUtil.InitSpecialAbilities(this, timestamp);

                this.CreateDeployAreaFromDeployAreaMarkerObstacles();
            }
            else
            {
                this.LoadingFinishedForDistrict();
            }

            if (this.m_battleLog != null)
            {
                this.m_battleLog.CalculateAvailableResources(this, this.m_matchType);
                this.SetOwnerInformationToBattleLog();

                if (this.GetState() == 2 || this.GetState() == 5)
                {
                    this.AddDefenderHeroesToBattleLog();
                    this.AddSeasonalDefenseToBattleLog();
                    this.AddDefenderGuardiansToBattleLog();
                }
            }

            if (this.m_gameMode.GetState() == 2)
            {
                if (this.m_matchType == 1)
                {
                    this.m_visitorAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetGlobals().GetAttackResource(),
                                                                    -LogicDataTables.GetTownHallLevel(this.m_visitorAvatar.GetTownHallLevel()).GetAttackCost());
                }
                else if (this.m_matchType == 8 || this.m_matchType == 9)
                {
                    this.m_visitorAvatar.RefreshBuilderBaseUnitCounts();
                    this.m_visitorAvatar.SetupBuilderBaseHeroSlot(this.GetCalendar());
                    this.m_visitorAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetGold2Data(),
                                                                    -LogicDataTables.GetTownHallLevel(this.m_visitorAvatar.GetVillage2TownHallLevel()).GetAttackCostVillage2());
                }

                this.m_waveNumber += 1;
            }

            this.RefreshEnableHeroesWhileUpgradingFlag();
            this.m_guardianManager.LoadingFinished();

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameObjectManagers[i].LoadingFinished();
            }

            this.m_collectionItemManager.LoadingFinished();
            this.m_emoteManager.LoadingFinished();
            this.m_forge.LoadingFinished();
            this.m_miniLevelManager.LoadingFinished();
            this.LoadShopNewItems();

            if (this.m_levelJSON != null)
            {
                this.m_lastAllianceLevel = 1;

                LogicJSONNumber accountFlagObject = this.m_levelJSON.GetJSONNumber("account_flags");

                if (accountFlagObject != null)
                {
                    int value = accountFlagObject.GetIntValue();

                    this.m_helpOpened = (value & 1) != 0;
                    this.m_editModeShown = ((value >> 1) & 1) != 0;
                    this.m_value921 = ((value >> 2) & 1) != 0;
                    this.m_value922 = ((value >> 3) & 1) != 0;
                }

                LogicJSONNumber lastAllianceLevelObject = this.m_levelJSON.GetJSONNumber("last_alliance_level");

                if (lastAllianceLevelObject != null)
                {
                    this.m_lastAllianceLevel = lastAllianceLevelObject.GetIntValue();
                }

                LogicJSONNumber lastSeasonSeenNumber = this.m_levelJSON.GetJSONNumber("last_season_seen");

                if (lastSeasonSeenNumber != null)
                {
                    this.m_lastSeasonSeen = lastSeasonSeenNumber.GetIntValue();
                }

                LogicJSONNumber lastNewsSeenNumber = this.m_levelJSON.GetJSONNumber("last_news_seen");

                if (lastNewsSeenNumber != null)
                {
                    this.m_lastSeenNews = lastNewsSeenNumber.GetIntValue();
                }

                LogicJSONBoolean editModeShown = this.m_levelJSON.GetJSONBoolean("edit_mode_shown");

                if (editModeShown != null)
                {
                    this.m_editModeShown = editModeShown.IsTrue();
                }

                LogicJSONString troopRequestObject = this.m_levelJSON.GetJSONString("troop_req_msg");

                if (troopRequestObject != null)
                {
                    this.m_troopRequestMessage = LogicLevel.GetTextWithoutNullCharacter(troopRequestObject);
                }

                LogicDataSlot.ReadFromJSON(this.m_levelJSON.GetJSONArray("req_units"), this.m_requiredReinforcements);

                for (int i = this.m_requiredReinforcements.Size() - 1; i >= 0; i--)
                {
                    if (this.m_requiredReinforcements[i].GetData() == null)
                    {
                        this.m_requiredReinforcements.Remove(i);
                    }
                }

                LogicJSONBoolean requiredUnitsMaxObject = this.m_levelJSON.GetJSONBoolean("req_units_max");
                this.m_requiredReinforcementsMax = requiredUnitsMaxObject != null && requiredUnitsMaxObject.IsTrue();
                this.m_reinforceUsingGems = LogicJSONHelper.GetBool(this.m_levelJSON, "reinforce_using_gems");

                LogicJSONString warRequestObject = this.m_levelJSON.GetJSONString("war_req_msg");

                if (warRequestObject != null)
                {
                    this.m_warTroopRequestMessage = LogicLevel.GetTextWithoutNullCharacter(warRequestObject);
                }

                LogicJSONArray armyNameArray = this.m_levelJSON.GetJSONArray("army_names");

                if (armyNameArray != null)
                {
                    int size = LogicMath.Min(armyNameArray.Size(), this.m_armyNames.Size());

                    for (int i = 0; i < size; i++)
                    {
                        if (armyNameArray.Get(i).GetJSONNodeType() == LogicJSONNodeType.STRING)
                        {
                            this.m_armyNames[i] = LogicLevel.GetTextWithoutNullCharacter(armyNameArray.GetJSONString(i));
                        }
                    }
                }

                LogicJSONArray armyPresetArray = this.m_levelJSON.GetJSONArray("army_presets");

                if (armyPresetArray != null)
                {
                    int size = LogicMath.Min(armyPresetArray.Size(), this.m_armyPresets.Size());

                    for (int i = 0; i < size; i++)
                    {
                        LogicDataSlot.ReadFromJSON(armyPresetArray.GetJSONArray(i), this.m_armyPresets[i]);
                    }
                }

                if (this.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
                {
                    this.LoadArmyLoadouts();
                }

                LogicJSONBoolean helpOpenedBoolean = this.m_levelJSON.GetJSONBoolean("help_opened");

                if (helpOpenedBoolean != null)
                {
                    this.m_helpOpened = helpOpenedBoolean.IsTrue();
                }

                LogicJSONBoolean layoutEditShownEraseBoolean = this.m_levelJSON.GetJSONBoolean(this.GetPersistentBoolVariableName(0));

                if (layoutEditShownEraseBoolean != null)
                {
                    this.m_layoutEditShownErase = layoutEditShownEraseBoolean.IsTrue();
                }

                this.m_nextTownHallBoostLevel = LogicJSONHelper.GetInt(this.m_levelJSON, "next_th_boost_level", this.GetTownHallLevel(0) + 1);

                this.m_selectedDefensiveLayout = LogicJSONHelper.GetInt(this.m_levelJSON, "selected_defensive_layout", -1);
                this.m_lastLeagueSignupTimestamp = LogicJSONHelper.GetInt(this.m_levelJSON, "last_league_signup_timestamp", 0);
                this.m_lastDefenseSelectionTimestamp = LogicJSONHelper.GetInt(this.m_levelJSON, "last_defense_selection_timestamp", 0);
                LogicJSONArray editTimesV2 = this.m_levelJSON.GetJSONArray("layout_edit_timestamps_v2");
                for (int i = 0; i < LAYOUT_COUNT; i++)
                    this.m_layoutEditTimestampsV2[i] = i < (editTimesV2?.Size() ?? 0) ? editTimesV2.GetJSONNumber(i)?.GetIntValue() ?? 0 : 0;
                LogicJSONArray editTimes = this.m_levelJSON.GetJSONArray("layout_edit_timestamps");
                for (int i = 0; i < LAYOUT_COUNT; i++)
                    this.m_layoutEditTimestamps[i] = editTimes != null && i < editTimes.Size() ? editTimes.GetJSONNumber(i)?.GetIntValue() ?? 0 : 0;
            }

            this.m_achievementManager.RefreshStatus();
            this.m_offerManager.RefreshStatus();

            if (LogicDataTables.GetGlobals().ValidateTroopUpgradeLevels())
            {
                for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
                {
                    this.m_gameObjectManagers[i].GetComponentManager().ValidateTroopUpgradeLevels();
                }
            }

            this.SetDefenderTownHallVariantToBattleLog();
            this.m_expendableCombatItemManager.DrainPending();
            this.m_progressTrackEventManager.LoadingFinished(this.m_gameMode.GetCalendar(), this.m_gameMode.GetCurrentTime());
            this.m_craftingEventManager.LoadingFinished();
            this.m_missionManager.LoadingFinished();
            this.m_seasonalDefenseManager.LoadingFinished(this.m_gameMode.GetState() == 1 || this.m_gameMode.GetState() == 3 ? this.m_homeOwnerAvatar : this.m_visitorAvatar,
                                                          this.m_gameMode.GetCurrentTime());
            this.m_eventBoostManager.LoadingFinished();

            if (this.m_gameMode.GetState() == 4)
            {
                this.m_homeOwnerAvatar.CleanUpCalendarUnits();
            }
            else if (this.m_gameMode.GetState() == 1)
            {
                this.m_homeOwnerAvatar.LoadingHomeFinished();
                this.m_streakEventManager.LoadingFinished();
                this.m_rewardBoxManager.LoadingFinished();
                this.m_consumableManager.LoadingFinished();
                this.ReloadDefencesAndTraps();
                this.MigrateLegacyLootCart();
                this.MigrateLegacyStoredDecos();
                this.RemovePresetArmyCalendarTroops();
                this.m_miniLevelManager.AwardPrestige();
                this.m_seasonalDefenseManager.AwardPrestige();
                this.MigrateOverlappingDecos();
                this.MigrateHeroesGears();
                if (this.m_capitalDistrict == null && LogicDataTables.GetLargeStarBonusData() != null)
                    this.GetPlayerAvatar().MigrateStarBonus();
                this.CleanupExcessAllianceUnits();
                this.CleanupExcessBoosters();

                for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
                {
                    this.m_gameObjectManagers[i].RefundFlags();
                }

                this.m_gameObjectManagers[0].RemoveExtraBarracks();
            }

            if (this.m_gameMode.GetState() == 2 && this.m_matchType == 4 && LogicDataTables.GetGlobals().RemoveRevengeWhenBattleIsLoaded() && this.m_revengeId != null)
            {
                this.GetPlayerAvatar().GetChangeListener().RevengeUsed(this.m_revengeId);
                this.m_revengeId = null;
            }

            this.MigrateHeroBases();

            if (this.m_homeOwnerAvatar != null && this.m_currentVillageType == 0 && this.m_gameMode.GetState() == 2)
            {
                LogicConsumableData lootConsumable = this.m_consumableManager.GetBoostDefenseLootData();

                if (lootConsumable != null)
                {
                    this.m_homeOwnerAvatar.AddActiveConsumable(lootConsumable);
                }
            }

            this.m_gameMode.GetCalendar().LoadingFinished(this.m_homeOwnerAvatar, this);
            this.m_eventRewardTrackManager.LoadingFinished(this);
            this.m_traderManager.LoadingFinished();
            this.m_dailyLoginManager.LoadingFinished();
            this.m_allianceGamesManager.LoadingFinished();
            this.m_battlePassManager.LoadingFinished(this.GetPlayerAvatar(), this.m_gameMode.GetCalendar(), this.m_gameMode.GetState(),
                                                     this.m_gameMode.GetCurrentTime());
            this.m_heroProgressionManager.LoadingFinished(this.m_gameMode.GetCalendar(), this.m_gameMode.GetState(), this.m_gameMode.GetCurrentTime());
            this.m_expendableCombatItemManager.LoadingFinished();
            if (this.GetState() == 1)
                this.m_offerManager.RefreshChainOffers();
            this.m_reengagementManager.LoadingFinished(this.GetPlayerAvatar());
            this.m_reengagementManager.CheckShouldActivateFlow();
            this.m_seasonPassManager.LoadingFinished();

            if (this.m_levelJSON != null)
            {
                this.CleanupRequiredReinforcements();
                this.CleanupClanCastleUnits(this.m_legendLeagueClanCastleUnits);
                this.CleanupClanCastleUnits(this.m_friendlyChallengeClanCastleUnits);
            }

            if (this.m_gameMode.GetState() == 1)
            {
                this.m_lastPlayed = this.m_gameMode.GetCurrentTime();
                this.UpdateAlreadyClaimedAnniversaryRewards();
                this.UpdateAvailableTempTroops();
                this.LoadingFinishedForArmyLoadouts();

                LogicDataTable leagueTiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
                if (leagueTiers?.GetItemCount() > 0 && this.m_homeOwnerAvatar.GetLeagueTier() != leagueTiers.GetItemCount() - 1)
                    this.UpdateLegendLayouts();
            }

            if (this.m_borrowedArmyAttack)
            {
                this.m_reengagementManager.InitBattleArmy();
                this.UnloadDefencesAndTraps();
            }

            if (this.m_gameMode.GetState() == 2 && (this.m_matchType == 1 || this.m_matchType == 4) && this.m_currentVillageType == 0)
            {
                ((LogicClientAvatar) this.m_visitorAvatar).AddEventBonusUnits(this.GetCalendar());
            }

            if ((this.m_gameMode.GetState() == 2 && this.m_matchType is 5 or 10 or 15 || this.m_gameMode.GetState() == 4 && this.m_gameMode.GetVisitType() == 1) &&
                this.m_currentVillageType == 0)
            {
                this.m_visitorAvatar?.RemoveTemporaryUnits();
            }

            if (this.m_capitalDistrict != null)
            {
                this.CalculateCompletedCapitalUpgradeCountAndLoot();
            }

            if (this.m_gameMode.GetState() == 2 || this.m_gameMode.GetState() == 3 || this.m_gameMode.GetState() == 5)
            {
                this.m_battleGrid.Build();
            }

            this.m_levelJSON = null;
        }

        private static string GetTextWithoutNullCharacter(LogicJSONString text)
        {
            return text.GetStringValue().Contains('\0') ? string.Empty : text.GetStringValue();
        }

        public LogicArrayList<int> GetClaimedAnniversaryRewards()
        {
            return this.m_anniversaryRewards;
        }

        public void TrackClaimedAnniversaryReward(int rewardIndex)
        {
            this.m_anniversaryRewards.Add(rewardIndex);
        }

        public void ClearClaimedAnniversaryRewards()
        {
            this.m_anniversaryRewards.Clear();
        }

        private void UpdateAlreadyClaimedAnniversaryRewards()
        {
            LogicAnniversaryEvent anniversaryEvent =
                (LogicAnniversaryEvent) this.m_gameMode.GetCalendar().GetFirstVisibleCalendarEventOfType(LogicAnniversaryEvent.EVENT_TYPE);

            if (anniversaryEvent == null)
            {
                return;
            }

            LogicArrayList<LogicData> rewardTypes = anniversaryEvent.GetRewardTypes();

            for (int i = 0; i < rewardTypes.Size(); i++)
            {
                if (rewardTypes[i]?.GetDataType() == LogicDataType.BUILDING_PART)
                {
                    bool owned = this.m_homeOwnerAvatar.IsBuildingPartOwned((LogicBuildingPartData) rewardTypes[i]);
                    int index = this.m_anniversaryRewards.IndexOf(i);

                    if (owned && index == -1)
                    {
                        this.m_anniversaryRewards.Add(i);
                    }
                    else if (!owned && index != -1)
                    {
                        this.m_anniversaryRewards.Remove(index);
                    }
                }
            }
        }

        private void MigrateHeroBases()
        {
            if (this.m_homeOwnerAvatar == null || !this.m_homeOwnerAvatar.IsClientAvatar() || this.IsNpcReplay())
            {
                return;
            }

            LogicBuildingData heroTavernData = LogicDataTables.GetHeroTavernData();
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[heroTavernData.GetVillageType()];
            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicBuilding> heroBases = new LogicArrayList<LogicBuilding>();

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.GetHeroBaseComponent() != null)
                {
                    heroBases.Add(building);
                }
            }

            if (heroBases.Size() != 0)
            {
                this.RemoveHeroFlags(gameObjectManager);
            }

            LogicArrayList<LogicHeroFlag> flagsOfUpgradedHeroes = new LogicArrayList<LogicHeroFlag>();

            for (int i = 0; i < heroBases.Size(); i++)
            {
                bool upgrading = heroBases[i].GetHeroBaseComponent().IsUpgrading();
                LogicHeroFlag heroFlag = this.ReplaceHeroBaseByFlag(gameObjectManager, heroBases[i]);

                if (upgrading)
                {
                    flagsOfUpgradedHeroes.Add(heroFlag);
                }
            }

            if (!this.UnlockHeroesOfStoredHeroBases(heroTavernData.GetVillageType()) && heroBases.Size() == 0)
            {
                return;
            }

            if (this.IsInCombatState() && this.m_currentVillageType == heroTavernData.GetVillageType())
            {
                this.DefendMigratedHeroFlags(gameObjectManager, flagsOfUpgradedHeroes);
            }

            LogicBuilding heroTavern = this.m_gameObjectManagers[this.m_currentVillageType].GetHeroTavern();

            if (heroTavern != null)
            {
                heroTavern.GetHeroTavernComponent().FinalizeMigration();
            }
            else if (this.GetUnplacedBuildingCountPerData(heroTavernData) == 0)
            {
                int hallLevel = this.m_homeOwnerAvatar.GetMigratedHeroTavernLevel(heroTavernData.GetVillageType());

                if (hallLevel < 0)
                {
                    Debugger.Warning("HERO_TAVERN_MIGRATION_WARNING: player is expected to receive a Hero Tavern at level " + hallLevel);
                    return;
                }

                this.AddUnplacedBuilding(new LogicDataSlot(heroTavernData, hallLevel));
                this.RefreshBuildingCounts();
            }
        }

        private void RemoveHeroFlags(LogicGameObjectManager gameObjectManager)
        {
            LogicArrayList<LogicGameObject> heroFlags = gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG);

            while (heroFlags.Size() != 0)
            {
                gameObjectManager.RemoveGameObject(heroFlags[0]);
            }
        }

        private void DefendMigratedHeroFlags(LogicGameObjectManager gameObjectManager, LogicArrayList<LogicHeroFlag> flagsOfUpgradedHeroes)
        {
            LogicArrayList<LogicGameObject> heroFlags = gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG);

            for (int i = 0; i < heroFlags.Size(); i++)
            {
                ((LogicHeroFlag) heroFlags[i]).RefreshPatrolPath(true);
            }

            for (int i = 0; i < flagsOfUpgradedHeroes.Size() && !this.m_borrowedArmyAttack; i++)
            {
                LogicHeroFlag heroFlag = flagsOfUpgradedHeroes[i];
                LogicHeroBaseComponent.AddDefendingHero(this, heroFlag.GetPatrolPath(), heroFlag.GetDefendingHero(this.GetActiveLayout(heroFlag.GetVillageType()), false), heroFlag);
            }
        }

        private LogicHeroFlag ReplaceHeroBaseByFlag(LogicGameObjectManager gameObjectManager, LogicBuilding heroBase)
        {
            LogicHeroData hero = heroBase.GetHeroBaseComponent().GetHeroData();
            LogicHeroFlagData heroFlagData = LogicDataTables.GetHeroFlagByName("EmptyHeroFlag", null);

            if (heroBase.GetHeroBaseComponent().IsUpgrading())
            {
                heroBase.GetHeroBaseComponent().FinishUpgrading();
            }
            else
            {
                this.UnlockMigratedHero(hero);
            }

            LogicHeroFlag heroFlag = (LogicHeroFlag) LogicGameObjectFactory.CreateGameObject(heroFlagData, this, heroFlagData.GetVillageType());
            LogicLayoutComponent layoutComponent = heroBase.GetLayoutComponent();

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                LogicVector2 draft = layoutComponent.GetEditModePositionLayout(i);
                LogicVector2 position = layoutComponent.GetPositionLayout(i);

                heroFlag.SetPositionLayoutXY(draft.m_x, draft.m_y, layoutComponent.GetEditModeStageLayout(i), i, true);
                heroFlag.SetPositionLayoutXY(position.m_x, position.m_y, layoutComponent.GetStageLayout(i), i, false);
                heroFlag.SetDefendingHero(hero, i, true);
                heroFlag.SetDefendingHero(hero, i, false);
            }

            int x = heroBase.GetX();
            int y = heroBase.GetY();

            gameObjectManager.RemoveGameObject(heroBase);
            heroFlag.SetInitialPosition(x, y);
            gameObjectManager.AddGameObject(heroFlag, -1);

            return heroFlag;
        }

        private void UnlockMigratedHero(LogicHeroData hero)
        {
            this.m_homeOwnerAvatar.SetHeroState(hero, 3);
            this.m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 3);
            this.m_homeOwnerAvatar.SetHeroToFullHealth(hero, true);
        }

        private bool UnlockHeroesOfStoredHeroBases(int villageType)
        {
            LogicArrayList<LogicDataSlot> heroBases = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; this.m_unplacedBuildings != null && i < this.m_unplacedBuildings.Size(); i++)
            {
                if (this.m_unplacedBuildings[i].GetData() is LogicBuildingData buildingData && buildingData.IsHeroBarrack() && buildingData.GetVillageType() == villageType)
                {
                    heroBases.Add(this.m_unplacedBuildings[i]);
                }
            }

            for (int i = 0; i < heroBases.Size(); i++)
            {
                LogicHeroData hero = ((LogicBuildingData) heroBases[i].GetData()).GetHeroData();
                int heroLevel = heroBases[i].GetCount();

                this.UnlockMigratedHero(hero);

                if (this.m_homeOwnerAvatar.GetUnitUpgradeLevel(hero) < heroLevel)
                {
                    this.m_homeOwnerAvatar.SetUnitUpgradeLevel(hero, heroLevel);
                    this.m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(1, hero, heroLevel);
                }

                this.UnplacedBuildingConsumed(heroBases[i].GetData(), heroLevel);
            }

            return heroBases.Size() != 0;
        }


        private void LoadingFinishedForArmyLoadouts()
        {
            if (!this.m_migratedArmyLoadouts)
            {
                this.MigrateHeroesToArmyLoadout();
                this.MigrateUnitsToArmyLoadout();
            }

            for (int i = 0, j = 0; i < this.m_savedArmyLoadouts.Size(); i++)
            {
                LogicArmyLoadout loadout = this.m_savedArmyLoadouts[j];

                if (loadout.IsEmpty())
                {
                    this.m_savedArmyLoadouts.Remove(j);
                    this.m_savedArmyLoadouts.Add(loadout);
                }
                else
                {
                    j += 1;
                }
            }

            if (this.GetPlayerAvatar().IsMissionCompleted(LogicDataTables.GetMissionByName("step3 first attack", null)) || this.m_missionManager.IsTutorialCompleted())
            {
                this.ApplyActiveArmyLoadout(true);
                this.RefreshFriendlyArmyClanCastleUnits();
                this.ApplyFriendlyArmyLoadoutToUnits();
                this.GetPlayerAvatar().SortAvatarActiveArmyToLoadoutOrder();
            }
        }

        private void LoadArmyLoadouts()
        {
            this.m_migratedArmyLoadouts = LogicJSONHelper.GetBool(this.m_levelJSON, "migrated_army_loadouts");

            LogicJSONObject activeLoadoutObject = this.m_levelJSON.GetJSONObject("active_army_loadout");
            LogicJSONObject friendlyLoadoutObject = this.m_levelJSON.GetJSONObject("friendly_army_loadout");

            if (activeLoadoutObject != null)
            {
                this.m_activeArmyLoadout.Load(activeLoadoutObject);
                this.m_activeArmyLoadout.SetType(LogicArmyLoadout.TYPE_ACTIVE);
            }

            if (friendlyLoadoutObject != null)
            {
                this.m_friendlyArmyLoadout.Load(friendlyLoadoutObject);
                this.m_friendlyArmyLoadout.SetType(LogicArmyLoadout.TYPE_FRIENDLY);
            }

            LogicJSONArray savedLoadoutArray = this.m_levelJSON.GetJSONArray("saved_army_loadouts");

            for (int i = 0; savedLoadoutArray != null && i < LogicMath.Min(savedLoadoutArray.Size(), this.m_savedArmyLoadouts.Size()); i++)
            {
                LogicArmyLoadout loadout = this.m_savedArmyLoadouts[i];
                loadout.Load(savedLoadoutArray.GetJSONObject(i));

                if (loadout.GetLoadoutType() <= LogicArmyLoadout.TYPE_FRIENDLY)
                {
                    loadout.SetType(LogicArmyLoadout.TYPE_SAVED);
                }
            }
        }

        private void ReloadDefencesAndTraps()
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = this.m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.TRAP);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                LogicCombatComponent combatComponent = building.GetCombatComponent();

                if (combatComponent != null && combatComponent.UseAmmo() && combatComponent.GetAmmoCount() < combatComponent.GetMaxAmmo() && !building.IsUpgrading())
                {
                    combatComponent.LoadAmmo();
                }
            }

            for (int i = 0; i < traps.Size(); i++)
            {
                LogicTrap trap = (LogicTrap) traps[i];

                if (trap.IsDisarmed() && !trap.IsUpgrading())
                {
                    trap.RepairTrap();
                }
            }
        }

        private void UnloadDefencesAndTraps()
        {
            LogicArrayList<LogicGameObject> buildings = this.m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = this.m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.TRAP);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicCombatComponent combatComponent = buildings[i].GetCombatComponent();

                if (combatComponent != null && combatComponent.UseAmmo())
                {
                    combatComponent.RemoveAmmo();
                }

                buildings[i].GetListener()?.RefreshState();
            }

            for (int i = 0; i < traps.Size(); i++)
            {
                ((LogicTrap) traps[i]).DisarmTrap();
            }
        }

        public int GetTimeUntilReengagementReforcementsArrive()
        {
            return this.m_reinforcementTimer != null ? this.m_reinforcementTimer.GetRemainingSeconds(this.m_time) : 1;
        }

        public void CheckForReengagementReinforcements()
        {
            if (this.m_borrowedArmyAttack && this.m_reinforcementTimer == null &&
                this.GetPlayerAvatar().GetUnitsTotalCapacity() < this.GetComponentManager().GetTotalMaxHousing(0))
            {
                this.m_reinforcementTimer = new LogicTimer();
                this.m_reinforcementTimer.StartTimer(LogicDataTables.GetGlobals().GetReengagementReinforcementCountdown(), this.m_time, false, -1);
            }
        }

        private void MigrateOverlappingDecos()
        {
            LogicArrayList<LogicGameObject> decos = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.DECO);

            for (int i = 0; i < decos.Size(); i++)
            {
                LogicDeco deco = (LogicDeco) decos[i];

                if (!deco.IsStoringAllowed())
                {
                    continue;
                }

                int x = deco.GetTileX();
                int y = deco.GetTileY();

                if ((x != -1 || y != -1) && !this.IsValidPlaceForDecoration(x, y, deco.GetStage(), deco.GetWidthInTiles(), deco.GetHeightInTiles(), deco))
                {
                    Debugger.Warning("Overlapping deco, moving to storage id " + deco.GetGlobalID());

                    deco.SetPositionLayoutXY(-1, -1, 0, this.GetActiveLayout(this.m_currentVillageType), false);
                    deco.SetPositionXY(-1 << 9, -1 << 9, 0);
                }
            }
        }

        private void MigrateLegacyStoredDecos()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DECO);

            foreach (KeyValuePair<int, int> storedDeco in this.m_storedDecos.OrderBy(deco => deco.Key))
            {
                LogicDecoData data = storedDeco.Key >= 0 && storedDeco.Key < table.GetItemCount() ? (LogicDecoData) table.GetItemAt(storedDeco.Key) : null;

                if (data == null)
                {
                    continue;
                }

                for (int i = 0; i < storedDeco.Value; i++)
                {
                    LogicGameObject deco = LogicGameObjectFactory.CreateGameObject(data, this, this.m_currentVillageType);
                    deco.SetInitialPosition(-1 << 9, -1 << 9);
                    this.m_gameObjectManagers[data.GetVillageType()].AddGameObject(deco, -1);
                }
            }

            this.m_storedDecos.Clear();
        }

        internal void UpdateAvailableTempTroops()
        {
            LogicArrayList<LogicData> tempTroops = new LogicArrayList<LogicData>();
            LogicDataTable licenceTable = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);

            for (int i = 0; i < licenceTable.GetItemCount(); i++)
            {
                LogicSuperLicenceData licence = (LogicSuperLicenceData) licenceTable.GetItemAt(i);

                if (this.m_superLicencesManager.IsCurrentlyActivatedFromEvent(licence))
                {
                    tempTroops.Add(licence.GetReplacement());
                }
            }

            this.AddAvailableTempTroops(tempTroops, LogicDataTables.GetTable(LogicDataType.CHARACTER));
            this.AddAvailableTempTroops(tempTroops, LogicDataTables.GetTable(LogicDataType.SPELL));

            for (int i = 0; i < this.m_tempTroopsCurrentlyAvailable.Size(); i++)
            {
                if (tempTroops.IndexOf(this.m_tempTroopsCurrentlyAvailable[i]) == -1 && this.m_expiredTempTroops.IndexOf(this.m_tempTroopsCurrentlyAvailable[i]) == -1)
                {
                    this.m_expiredTempTroops.Add(this.m_tempTroopsCurrentlyAvailable[i]);
                }
            }

            this.m_tempTroopsCurrentlyAvailable.Clear();
            this.m_tempTroopsCurrentlyAvailable.AddAll(tempTroops);
        }

        private void AddAvailableTempTroops(LogicArrayList<LogicData> tempTroops, LogicDataTable table)
        {
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);

                if (data.IsEnableByCalendar() && this.GetCalendar().IsProductionEnabled(data))
                {
                    tempTroops.Add(data);
                }
            }
        }

        public void AddVillageObjects()
        {
            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameObjectManagers[i].AddVillageObjects();
            }
        }

        public void FastForwardTime(int totalSecs)
        {
            totalSecs = LogicMath.Min(totalSecs, LogicLevel.MAX_FAST_FORWARD_SECONDS);

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameMode.GetCalendar().GetFastForwardHelper().ResetFastForwardSeconds();
                this.m_gameObjectManagers[i].FastForwardTime(totalSecs);
            }

            this.m_cooldownManager.FastForwardTime(totalSecs);
            this.m_craftingEventManager.FastForwardTime(totalSecs);
            this.m_collectionItemManager.FastForwardTime(totalSecs);

            for (int i = 0; i < this.m_layoutCooldown.Size(); i++)
            {
                if (this.m_layoutCooldown[i] > 0)
                {
                    this.m_layoutCooldown[i] = LogicMath.Max(0, this.m_layoutCooldown[i] - 15 * totalSecs);
                }
            }
        }

        public void SubTick()
        {
            this.m_subTickCount += 1;

            if (this.m_battleLog != null && this.m_battleLog.GetBattleStartTime() == -1 && this.m_battleLog.HasDeployedUnitsOrSpells())
            {
                this.m_battleLog.SetBattleStartTime(16 * this.m_subTickCount);
            }

            int clockTowerBoostTime = 0;

            if (this.m_gameObjectManagers[1].GetClockTower() != null)
            {
                LogicBuilding clockTower = this.m_gameObjectManagers[1].GetClockTower();

                if (!clockTower.IsBoostPaused())
                {
                    if (!clockTower.IsConstructing())
                    {
                        clockTowerBoostTime = clockTower.GetRemainingBoostTime();
                    }
                }
            }

            this.m_remainingClockTowerBoostTime = clockTowerBoostTime;
            this.m_remainingBuilderBoostTime = this.GetRemainingBuilderBoostSeconds();

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameObjectManagers[i].SubTick();
            }

            for (int i = 0; i < this.m_tileMaps.Length; i++)
            {
                this.m_tileMaps[i].UpdateRoomIndices();
            }
        }

        public void Tick()
        {
            int state = this.GetState();

            if (state == 2 && !this.m_battleStarted && this.m_battleLog.GetBattleStarted())
            {
                this.BattleStarted();
            }

            if (state <= 1)
            {
                for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
                {
                    this.m_gameObjectManagers[i].Tick();
                }
            }
            else
            {
                this.m_gameObjectManagers[this.m_currentVillageType].Tick();
            }

            this.m_missionManager.Tick();
            this.m_offerManager.Tick();
            this.m_traderManager.Tick();
            this.m_battlePassManager.Tick();
            this.m_chainOfferManager.Tick();
            this.m_seasonPassManager.Tick();
            this.m_progressTrackEventManager.Tick();
            this.m_craftingEventManager.Tick();
            this.m_heroProgressionManager.Tick();
            this.m_seasonalDefenseManager.Tick();
            this.m_streakEventManager.Tick();
            this.m_upgradeTaskManager.Tick();
            this.m_superLicencesManager.Tick();
            this.m_forge.Tick();
            this.m_villagerApprenticeManager.Tick();
            this.m_consumableManager.Tick();
            // Expire storage before settling rewards on the same tick.
            this.m_intermediateStorageManager.Tick();
            this.m_expendableCombatItemManager.Tick(this.m_gameMode.GetCurrentTime());
            this.m_eventRewardTrackManager.Tick(this);
            this.m_collectionItemManager.Tick();
            this.m_guardianManager.Tick();
            this.m_eventBoostManager.Tick();
            this.UpdateResourceFest();

            if (this.m_npcAttack != null)
            {
                this.m_npcAttack.Tick();
            }

            this.m_cooldownManager.Tick();
            this.CheckShield(true);

            for (int i = 0; i < this.m_layoutCooldown.Size(); i++)
            {
                int cooldown = this.m_layoutCooldown[i];

                if (cooldown > 0)
                {
                    this.m_layoutCooldown[i] = cooldown - 1;
                }
            }

            if (this.m_borrowedArmyAttack && this.m_reinforcementTimer != null && this.m_reinforcementTimer.GetRemainingSeconds(this.m_time) == 0)
            {
                this.m_reinforcementTimer.Destruct();
                this.m_reinforcementTimer = null;
                this.m_reengagementManager.AddReinforcements(LogicDataTables.GetGlobals().GetReengagementReinforcementMaxHousingFilled());
                this.CheckForReengagementReinforcements();
            }

            if (this.IsInHomeState())
            {
                this.AutoFillClanCastle();
            }

            if (state == 1 && this.m_consumableManager.HasExtraStarBonus() && this.GetPlayerAvatar()?.GetHasUnlockedStarBonus() == true &&
                this.GetPlayerAvatar().IsStarBonusCooldownActive() && this.m_consumableManager.UseExtraStarBonus())
            {
                this.GetPlayerAvatar().SetVariableByName("StarBonusCooldown", 0);
            }

            if (state == 2 && this.m_currentVillageType == 0 && this.m_capitalDistrict == null && (this.m_matchType != 2 || this.m_npcData.GetNpcType() == 0))
            {
                this.CountConsumablesAttack();
            }
        }

        private void CountConsumablesAttack()
        {
            if (this.m_battleLog.HasDeployedAllianceUnitsOrSpells() && this.m_visitorAvatar.GetVariableById(LogicConsumableManager.CLAN_CASTLE_UNITS_DEPLOYED_VARIABLE) == 0)
            {
                this.m_visitorAvatar.SetVariableById(LogicConsumableManager.CLAN_CASTLE_UNITS_DEPLOYED_VARIABLE, 1);
            }

            if (this.m_consumablesAttackCounted || !this.m_battleLog.HasDeployedUnitsOrSpells() && this.m_battleLog.GetFirstSiegeMachine() == null)
            {
                return;
            }

            this.m_consumablesAttackCounted = true;
            this.m_visitorAvatar.SetVariableByName("ConsumablesAttackCount", this.m_visitorAvatar.GetVariableByName("ConsumablesAttackCount") + 1);

            if (!this.IsConsumableLootBoostMatchType())
            {
                this.m_visitorAvatar.SetVariableById(LogicConsumableManager.WAR_ATTACK_COUNT_VARIABLE,
                                                     this.m_visitorAvatar.GetVariableById(LogicConsumableManager.WAR_ATTACK_COUNT_VARIABLE) + 1);
            }

            bool lootBoosted = this.GetConsumableBoostLootPercentage() >= 1;
            LogicArrayList<int> activeConsumables = this.m_visitorAvatar.GetActiveConsumableGlobalIds();
            LogicArrayList<int> usedConsumables = new LogicArrayList<int>();

            for (int i = 0; i < activeConsumables.Size(); i++)
            {
                if (lootBoosted || !(LogicDataTables.GetDataById(activeConsumables[i]) is LogicConsumableData data && data.GetBoostLootPercentage() > 0))
                {
                    usedConsumables.Add(activeConsumables[i]);
                }
            }

            this.m_battleLog.SetAttackerConsumables(usedConsumables);
        }

        private bool IsConsumableLootBoostMatchType()
        {
            return this.m_matchType is 1 or 4 or 10 or 15;
        }

        public int GetConsumableBoostLootPercentage()
        {
            return this.IsConsumableLootBoostMatchType() && this.m_visitorAvatar != null ? this.m_visitorAvatar.GetConsumableBoostLootPercentage() : 0;
        }

        public void AutoFillClanCastle()
        {
            LogicAvatar avatar = this.m_homeOwnerAvatar;

            if (avatar == null)
            {
                return;
            }

            LogicConsumable consumable = this.m_consumableManager.GetAutoFillCCConsumable();

            bool autoFill = this.m_consumableManager.HasAutoFillCCBattlesRemaining();
            bool freeRefill = this.m_consumableManager.GetCCRefillRemainingTime() > 0;

            if (!autoFill && !freeRefill)
            {
                return;
            }

            // The free refill goes first.
            if (autoFill && freeRefill)
            {
                consumable.GetAutoFillCCUnits().Clear();
                consumable.SetAutoFillCCPending(false);
            }

            LogicBuilding allianceCastle = this.m_gameObjectManagers[0].GetAllianceCastle();

            if (allianceCastle == null)
            {
                return;
            }

            if (this.m_requiredReinforcements.Size() > 0 && avatar.HasAnyFreeAllianceCastleCapacity())
            {
                LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

                for (int i = 0; i < this.m_requiredReinforcements.Size(); i++)
                {
                    int count = this.FillAllianceUnits(avatar, this.m_requiredReinforcements[i]);

                    if (count >= 1)
                    {
                        units.Add(new LogicDataSlot(this.m_requiredReinforcements[i].GetData(), count));
                    }
                }

                if (units.Size() > 0)
                {
                    this.GetComponentManagerById(0).AddAvatarAllianceUnitsToCastle();

                    for (int i = 0; i < units.Size(); i++)
                    {
                        if (units[i].GetData() is LogicCharacterData character)
                        {
                            for (int j = 0; j < units[i].GetCount(); j++)
                            {
                                allianceCastle.GetListener()?.ExtraCharacterReceivedFromAlliance(character, character.GetMaxDonationLevel(avatar.GetAllianceCastleLevel()));
                            }
                        }
                    }

                    if (!freeRefill)
                    {
                        consumable.AddAutoFillCCUnits(units);
                    }
                }
            }

            if (!freeRefill)
            {
                bool inCastle = false;
                bool othersInCastle = false;

                for (int i = 0; i < consumable.GetAutoFillCCUnits().Size(); i++)
                {
                    inCastle |= LogicUnitSlot.GetCountAnyLevel(avatar.GetAllianceUnits(), consumable.GetAutoFillCCUnits()[i].GetData()) > 0;
                }

                for (int i = 0; i < avatar.GetAllianceUnits().Size(); i++)
                {
                    LogicUnitSlot unit = avatar.GetAllianceUnits()[i];

                    othersInCastle |= unit.GetCount() >= 1 && LogicUnitSlot.GetCountAnyLevel(avatar.GetAllianceUnits(), unit.GetData()) >
                                      LogicDataSlot.GetCount(consumable.GetAutoFillCCUnitsAtActivation(), unit.GetData());
                }

                consumable.SetAutoFillCCPending(inCastle && othersInCastle);

                if (!inCastle)
                {
                    consumable.GetAutoFillCCUnits().Clear();
                }
            }
        }

        private int FillAllianceUnits(LogicAvatar avatar, LogicDataSlot slot)
        {
            int count = slot.GetCount() - LogicUnitSlot.GetCountAnyLevel(avatar.GetAllianceUnits(), slot.GetData());

            if (count < 1 || slot.GetData() is not LogicCombatItemData data || !data.CanBeDonated() || data.GetVillageType() != 0 ||
                data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
            {
                return 0;
            }

            int level = data.GetMaxDonationLevel(avatar.GetAllianceCastleLevel());
            int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, level);
            int addedCount = 0;

            while (housingSpace >= 1 && addedCount < count && avatar.GetAllianceCastleFreeCapacity(data.GetCombatItemType()) >= housingSpace)
            {
                avatar.AddAllianceUnit(data, level);
                avatar.GetChangeListener().AllianceUnitSelfDonated(data, level);
                addedCount += 1;
            }

            return addedCount;
        }

        private void UpdateResourceFest()
        {
            if (!this.IsInHomeState())
            {
                return;
            }

            LogicCalendarEventResourceFest calendarEvent =
                (LogicCalendarEventResourceFest) this.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventResourceFest.EVENT_TYPE);
            int id = calendarEvent != null && calendarEvent.IsActiveForPlayer(this.m_gameMode.GetCurrentTime(), this.GetTownHallLevel(0)) ? calendarEvent.GetId() : 0;

            if (id == this.m_resourceFestId)
            {
                return;
            }

            if (calendarEvent != null)
            {
                this.m_resourceFestBuildingTypes.Clear();

                for (int i = 0; i < calendarEvent.GetResourceGeneratorBuildingTypes().Size(); i++)
                {
                    this.m_resourceFestBuildingTypes.Add(calendarEvent.GetResourceGeneratorBuildingTypes()[i].GetBuilding().GetGlobalID());
                }
            }

            this.m_resourceFestId = id;
            this.RefreshProductionBuildingsForResourceFest();
        }

        private void RefreshProductionBuildingsForResourceFest()
        {
            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> buildings = this.m_gameObjectManagers[i].GetGameObjects(LogicGameObjectType.BUILDING);

                for (int j = 0; j < buildings.Size(); j++)
                {
                    LogicBuilding building = (LogicBuilding) buildings[j];
                    LogicResourceProductionComponent resourceProductionComponent = building.GetResourceProductionComponent();

                    if (this.m_resourceFestBuildingTypes.IndexOf(building.GetData().GetGlobalID()) != -1 && resourceProductionComponent != null && !building.IsConstructing())
                    {
                        resourceProductionComponent.CollectResources(false);
                        resourceProductionComponent.SetProduction(building.GetResourcePer100Hours(), building.GetResourceMax(), false);
                        building.GetListener()?.RefreshState();
                    }
                }
            }
        }

        public void RefreshEnableHeroesWhileUpgradingFlag()
        {
            this.m_enabledHeros.Clear();
            this.m_enableAllHeros = false;

            if (this.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventEnableHeroes.EVENT_TYPE) is LogicCalendarEventEnableHeroes enableHeroesEvent)
            {
                this.m_enabledHeros.AddAll(enableHeroesEvent.GetEnabledHeros());
                this.m_enableAllHeros = enableHeroesEvent.IsEnableAllHeros();
            }
        }

        public bool CanHeroBeUsedWhileUpgrading(LogicHeroData data)
        {
            return this.m_enableAllHeros || this.m_enabledHeros.IndexOf(data) != -1;
        }

        public void RefreshHeroStates()
        {
            LogicHeroTavernComponent heroTavernComponent = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

            if (heroTavernComponent != null)
            {
                LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

                for (int i = 0; i < heroTable.GetItemCount(); i++)
                {
                    LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);

                    if (this.m_homeOwnerAvatar.GetHeroState(hero) != 0 && hero.GetVillageType() == 0)
                    {
                        this.m_homeOwnerAvatar.RefreshHeroState(hero, heroTavernComponent.GetTimerForHero(hero), true);
                    }
                }
            }

            LogicArrayList<LogicComponent> heroBases = this.m_gameObjectManagers[1].GetComponentManager().GetComponents(LogicComponentType.HERO_BASE);

            for (int i = 0; i < heroBases.Size(); i++)
            {
                LogicHeroBaseComponent heroBase = (LogicHeroBaseComponent) heroBases[i];
                this.m_homeOwnerAvatar.RefreshHeroState(heroBase.GetHeroData(), heroBase.GetUpgradeTimer(), !((LogicBuilding) heroBase.GetParent()).IsLocked());
            }
        }

        private bool LevelExpansionVersionUpgrade(int prevVersion, LogicAvatar homeOwnerAvatar)
        {
            if (prevVersion == 0)
            {
                LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[0];

                for (int i = 0, j = gameObjectManager.GetNumGameObjects(); i < j; i++)
                {
                    LogicGameObject gameObject = gameObjectManager.GetGameObjectByIndex(i);

                    int width = gameObject.GetWidthInTiles();
                    int height = gameObject.GetHeightInTiles();

                    for (int k = 0; k < LogicLevel.LAYOUT_COUNT; k++)
                    {
                        for (int l = 0; l < 2; l++)
                        {
                            int x = 0;
                            int y = 0;

                            if (l != 0 && k == this.m_activeLayout)
                            {
                                LogicVector2 pos = gameObject.GetPosition();

                                if ((pos.m_x & pos.m_y) >> 9 == -1)
                                {
                                    continue;
                                }

                                x = pos.m_x >> 9;
                                y = pos.m_y >> 9;
                            }
                            else
                            {
                                if (gameObject.GetLayoutComponent() == null)
                                {
                                    continue;
                                }

                                LogicVector2 pos = gameObject.GetPositionLayout(k, l == 0);

                                x = pos.m_x;
                                y = pos.m_y;

                                if ((x & y) == -1)
                                {
                                    continue;
                                }
                            }

                            int updatedX = x + 3;
                            int updatedY = y + 3;

                            if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
                            {
                                int corrX = 0;
                                int corrY = 0;

                                if (x < 3)
                                {
                                    corrX -= 3;
                                }

                                if (y < 3)
                                {
                                    corrY -= 3;
                                }

                                if (updatedX + width > 44)
                                {
                                    corrX += 3;
                                }

                                if (updatedY + height > 44)
                                {
                                    corrY += 3;
                                }

                                updatedX += corrX;
                                updatedY += corrY;
                            }

                            if (l != 0 && this.m_activeLayout == k)
                            {
                                gameObject.SetPositionXY(updatedX << 9, updatedY << 9);
                            }
                            else
                            {
                                gameObject.SetPositionLayoutXY(updatedX, updatedY, k, l == 0);
                            }
                        }
                    }
                }

                return true;
            }

            if (prevVersion == 1)
            {
                new LogicLayoutMigrator(this).MigrateLayouts(homeOwnerAvatar);

                if (homeOwnerAvatar != null && !homeOwnerAvatar.GetVariableFlag(4))
                {
                    this.RemoveVisualUnitLevels(homeOwnerAvatar);
                    homeOwnerAvatar.SetVariableFlag(4, true);
                }

                return true;
            }

            return false;
        }

        private void RemoveVisualUnitLevels(LogicAvatar homeOwnerAvatar)
        {
            LogicDataTable characterTable = LogicDataTables.GetTable(LogicDataType.CHARACTER);

            for (int i = 0; i < characterTable.GetItemCount(); i++)
            {
                LogicCharacterData characterData = (LogicCharacterData) characterTable.GetItemAt(i);

                if (!characterData.IsProductionEnabled() || characterData.GetVillageType() != 1 ||
                    characterData.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ||
                    characterData.GetRequiredProductionHouseLevel() > homeOwnerAvatar.GetVillage2BarrackLevel())
                {
                    continue;
                }

                int upgradeLevel = homeOwnerAvatar.GetUnitUpgradeLevelNoClamp(characterData);
                int visualLevel = characterData.GetVisualUpgradeLevel(0);

                if (upgradeLevel < visualLevel)
                {
                    LogicUnitUpgradeComponent unitUpgradeComponent = this.m_gameObjectManagers[1].GetLaboratory()?.GetUnitUpgradeComponent();

                    if (unitUpgradeComponent != null && unitUpgradeComponent.GetCurrentlyUpgradedUnit() == characterData)
                    {
                        unitUpgradeComponent.AbortUpgrade();
                    }
                }

                int newUpgradeLevel = LogicMath.Max(upgradeLevel - visualLevel, 0);

                if (newUpgradeLevel != upgradeLevel)
                {
                    homeOwnerAvatar.SetUnitUpgradeLevel(characterData, newUpgradeLevel);
                    homeOwnerAvatar.GetChangeListener().CommodityCountChanged(1, characterData, newUpgradeLevel);
                }
            }
        }

        public void CheckShield(bool battleRunning)
        {
            if (!this.m_homeOwnerAvatar.IsClientAvatar() || this.m_gameMode.GetState() == 5)
            {
                return;
            }

            switch (this.m_matchType)
            {
                case 3:
                case 5:
                case 7:
                case 10:
                case 13:
                case 15:
                    return;
            }

            int shieldHours = LogicDataTables.GetGlobals().GetShieldHours(this.m_battleLog.GetLostLootPercentage());

            if (shieldHours < 1)
            {
                return;
            }

            if (!battleRunning)
            {
                LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_homeOwnerAvatar;

                if (homeOwnerAvatar.GetCurrentAttackCountSinceShield() != 0)
                {
                    homeOwnerAvatar.SetCurrentAttackCountSinceShield(0);
                    homeOwnerAvatar.GetChangeListener().AttackShieldReduceCounterChanged(0);
                }

                if (homeOwnerAvatar.GetCurrentDefenseCountSinceShield() != 0)
                {
                    homeOwnerAvatar.SetCurrentDefenseCountSinceShield(0);
                    homeOwnerAvatar.GetChangeListener().DefenseVillageGuardCounterChanged(0);
                }

                this.m_home.GetChangeListener().ShieldActivated(3600 * shieldHours, 0);
            }

            if (!this.m_battleShieldKnown)
            {
                this.m_gameListener.ShieldActivated(shieldHours);
                this.m_battleShieldKnown = true;
            }
        }

        public bool IsBattleShieldKnown()
        {
            return this.m_battleShieldKnown;
        }

        public void UpdateBattleStatus()
        {
            int state = this.GetState();
            Debugger.DoAssert(state == 2 || state == 3 || state == 5, "updateBattleStatus in non combat state.");
            int aliveBuildingCount = this.GetBuildingCount(false, true);

            if ((state == 2 || state == 5) && this.m_matchType != 14 && aliveBuildingCount < this.m_aliveBuildingCount)
            {
                int stars = this.m_battleLog.GetStars();
                this.m_battleLog.SetDestructionPercentage(100 - 100 * aliveBuildingCount / this.m_destructibleBuildingCount);

                if (stars < this.m_battleLog.GetStars())
                {
                    this.m_battleLog.StarEarned();
                }

                this.m_battleOptionsManager.StarsChanged(this.m_battleLog.GetStars());
                this.m_battleOptionsManager.DestructionChanged(this.m_battleLog.GetDestructionPercentage());
            }

            this.m_aliveBuildingCount = aliveBuildingCount;

            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_homeOwnerAvatar);
            bool armyUsed = this.m_matchType != 6 && !this.HasAliveAttackers();

            if (this.m_currentVillageType == 1)
            {
                armyUsed = armyUsed && (trainerAvatar ?? this.m_visitorAvatar).GetBuilderBaseUnitCount(this.m_stage) == 0;
            }
            else if (trainerAvatar != null)
            {
                LogicArrayList<LogicUnitSlot> fixedArmyUnits = trainerAvatar.GetFixedArmyUnits();

                for (int i = 0; i < fixedArmyUnits.Size() && armyUsed; i++)
                {
                    LogicUnitSlot slot = fixedArmyUnits[i];

                    if (slot.GetCount() >= 1)
                    {
                        switch (((LogicCombatItemData) slot.GetData()).GetProductionQueueType())
                        {
                            case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                                armyUsed = !((LogicCharacterData) slot.GetData()).IsConsideredAttackingUnit(slot.GetLevel(), true);
                                break;

                            case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                                armyUsed = !((LogicSpellData) slot.GetData()).IsConsideredAttackingSpell(slot.GetLevel(), true);
                                break;

                            default:
                                armyUsed = false;
                                break;
                        }
                    }
                }

                LogicAlliancePortal clanPortal = this.m_gameObjectManagers[0].GetAlliancePortal();
                armyUsed = armyUsed && (clanPortal == null || clanPortal.GetBunkerComponent().GetUsedCapacity() == 0);
            }
            else
            {
                LogicAlliancePortal clanPortal = LogicDataTables.GetGlobals().FixClanPortalBattleNotEnding() ? this.m_gameObjectManagers[0].GetAlliancePortal() : null;
                int clanUnits = clanPortal?.GetBunkerComponent().GetUsedCapacity() ?? this.m_visitorAvatar.GetAllianceCastleUsedCapacity();

                armyUsed = armyUsed && this.m_visitorAvatar.GetDamagingUnitsTotal() == 0 && this.m_visitorAvatar.GetDamagingSpellsTotal() == 0 &&
                           !(this.m_visitorAvatar is LogicClientAvatar client && client.HasAttackingExpendableItems(this.m_matchType)) && clanUnits == 0 &&
                           (this.m_battleLog.GetFirstSiegeMachine() != null || this.m_battleLog.IsAllianceUsed() || this.m_visitorAvatar.GetAllianceCastleUsedCapacity() != 0 ||
                            this.m_visitorAvatar.GetCombatItemTotal(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) == 0 &&
                            this.m_visitorAvatar.GetAllianceCastleUsedSiegeMachineCapacity() == 0);

                LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

                for (int i = 0; i < heroTable.GetItemCount() && armyUsed && this.m_capitalDistrict == null; i++)
                {
                    LogicHeroData heroData = (LogicHeroData) heroTable.GetItemAt(i);

                    armyUsed = heroData.GetVillageType() != this.m_currentVillageType || !this.m_visitorAvatar.IsHeroAvailableForAttack(heroData, this.CanDeployUpgradingHeroes()) ||
                               this.IsAttackerHeroPlaced(heroData);
                }

                LogicArrayList<LogicGameObject> alliancePortals = gameObjectManager.GetGameObjects(LogicGameObjectType.ALLIANCE_PORTAL);

                for (int i = 0; i < alliancePortals.Size() && armyUsed; i++)
                {
                    LogicBunkerComponent bunkerComponent = alliancePortals[i].GetBunkerComponent();
                    armyUsed = bunkerComponent.GetTeam() != 0 || bunkerComponent.IsEmpty();
                }
            }

            LogicArrayList<LogicGameObject> spells = gameObjectManager.GetGameObjects(LogicGameObjectType.SPELL);

            for (int i = 0; i < spells.Size() && armyUsed; i++)
            {
                LogicSpell spell = (LogicSpell) spells[i];
                armyUsed = spell.GetHitsCompleted() || !spell.IsConsideredAttackingSpell();
            }

            if ((this.m_matchType == 5 || this.m_matchType == 8) && state != 5)
            {
                this.UpdateGameEvents();
            }

            armyUsed = armyUsed && !this.m_borrowedArmyAttack;

            LogicArrayList<LogicGameObject> projectiles = gameObjectManager.GetGameObjects(LogicGameObjectType.PROJECTILE);

            for (int i = 0; i < projectiles.Size() && armyUsed; i++)
            {
                armyUsed = ((LogicProjectile) projectiles[i]).GetMyTeam() != 0;
            }

            for (int i = 0; i < 2; i++)
            {
                LogicArrayList<LogicArrayList<LogicCharacter>> recalledUnitLists = gameObjectManager.GetRecalledUnitLists(i == 1);

                for (int j = 0; j < recalledUnitLists.Size() && armyUsed; j++)
                {
                    armyUsed = recalledUnitLists[j].Size() == 0;
                }
            }

            if (aliveBuildingCount == 0 || armyUsed)
            {
                this.EndBattle(false);
            }
        }

        public void UpdateGameEvents()
        {
            LogicAvatarChangeListener avatarChangeListener = this.GetPlayerAvatar().GetChangeListener();

            if (avatarChangeListener != null)
            {
                if (!this.m_feedbackTownHallDestroyed)
                {
                    if (this.m_battleLog.GetTownHallDestroyed())
                    {
                        this.m_feedbackTownHallDestroyed = true;
                        avatarChangeListener.BattleFeedback(3, this.m_battleLog.GetStars());
                    }
                }

                if (!this.m_feedbackDestruction25)
                {
                    if (this.m_battleLog.GetDestructionPercentage() >= 25)
                    {
                        this.m_feedbackDestruction25 = true;
                        avatarChangeListener.BattleFeedback(0, this.m_battleLog.GetStars());
                    }
                }

                if (!this.m_feedbackDestruction50)
                {
                    if (this.m_battleLog.GetDestructionPercentage() >= 50)
                    {
                        this.m_feedbackDestruction50 = true;
                        avatarChangeListener.BattleFeedback(1, this.m_battleLog.GetStars());
                    }
                }

                if (!this.m_feedbackDestruction75)
                {
                    if (this.m_battleLog.GetDestructionPercentage() >= 75)
                    {
                        this.m_feedbackDestruction75 = true;
                        avatarChangeListener.BattleFeedback(2, this.m_battleLog.GetStars());
                    }
                }
            }
        }

        public void GiveReengagementLoot(int secs)
        {
            if (this.GetState() == 1)
            {
                LogicGlobals globals = LogicDataTables.GetGlobals();
                int minSeconds = globals.GetLootCartReengagementMinSeconds();
                int maxSeconds = globals.GetLootCartReengagementMaxSeconds();

                if (minSeconds < secs)
                {
                    int percentage = 100 * (LogicMath.Min(secs, maxSeconds) - minSeconds) / (maxSeconds - minSeconds);

                    if (percentage > 0 && this.m_homeOwnerAvatar != null && this.m_homeOwnerAvatar.GetTownHallLevel() > 0)
                    {
                        this.m_gameObjectManagers[0].GetLootCart()?.AddReenagementLoot(percentage);
                    }
                }
            }
        }

        private void MigrateLegacyLootCart()
        {
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[0];
            LogicArrayList<LogicGameObject> obstacles = gameObjectManager.GetGameObjects(LogicGameObjectType.OBSTACLE);

            for (int i = 0; i < obstacles.Size(); i++)
            {
                LogicObstacle obstacle = (LogicObstacle) obstacles[i];

                if (obstacle.GetObstacleData().IsLegacyLootCart())
                {
                    LogicSafeResourceStorageComponent legacyStorage = obstacle.GetSafeResourceStorageComponent();
                    LogicSafeResourceStorageComponent storage = gameObjectManager.GetLootCart().GetSafeResourceStorageComponent();

                    for (int j = 0; j < legacyStorage.GetResourceTypeCount(); j++)
                    {
                        int count = legacyStorage.GetCount(j);

                        if (count > 0)
                        {
                            storage.SetCount(j, storage.GetCount(j) + count);
                        }
                    }

                    gameObjectManager.RemoveGameObject(obstacle);
                    break;
                }
            }
        }

        public void Destruct()
        {
            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                if (this.m_gameObjectManagers[i] != null)
                {
                    this.m_gameObjectManagers[i].Destruct();
                    this.m_gameObjectManagers[i] = null;
                }

                if (this.m_workerManagers[i] != null)
                {
                    this.m_workerManagers[i].Destruct();
                    this.m_workerManagers[i] = null;
                }
            }

            if (this.m_placedHero != null)
            {
                this.m_placedHero.Destruct();
                this.m_placedHero = null;
                this.m_placedHeroData = null;
            }

            if (this.m_reinforcementTimer != null)
            {
                this.m_reinforcementTimer.Destruct();
                this.m_reinforcementTimer = null;
            }

            for (int i = 0; i < this.m_tileMaps.Length; i++)
            {
                if (this.m_tileMaps[i] != null)
                {
                    this.m_tileMaps[i].Destruct();
                    this.m_tileMaps[i] = null;
                }
            }

            if (this.m_playArea != null)
            {
                this.m_playArea.Destruct();
                this.m_playArea = null;
            }

            if (this.m_offerManager != null)
            {
                this.m_offerManager.Destruct();
                this.m_offerManager = null;
            }

            if (this.m_miniLevelManager != null)
            {
                this.m_miniLevelManager.Destruct();
                this.m_miniLevelManager = null;
            }

            if (this.m_achievementManager != null)
            {
                this.m_achievementManager.Destruct();
                this.m_achievementManager = null;
            }

            if (this.m_cooldownManager != null)
            {
                this.m_cooldownManager.Destruct();
                this.m_cooldownManager = null;
            }

            if (this.m_missionManager != null)
            {
                this.m_missionManager.Destruct();
                this.m_missionManager = null;
            }

            if (this.m_battleLog != null)
            {
                this.m_battleLog.Destruct();
                this.m_battleLog = null;
            }

            if (this.m_gameListener != null)
            {
                this.m_gameListener.Destruct();
                this.m_gameListener = null;
            }

            if (this.m_newShopBuildings != null)
            {
                this.m_newShopBuildings.Destruct();
                this.m_newShopBuildings = null;
            }

            if (this.m_newShopTraps != null)
            {
                this.m_newShopTraps.Destruct();
                this.m_newShopTraps = null;
            }

            if (this.m_newShopDecos != null)
            {
                this.m_newShopDecos.Destruct();
                this.m_newShopDecos = null;
            }

            this.m_layoutState.Destruct();
            this.m_layoutStateVillage2.Destruct();
            this.m_layoutCooldown.Destruct();
            this.m_armyNames.Destruct();
            this.m_armyPresets.Destruct();

            if (this.m_unplacedBuildings != null)
            {
                for (int i = this.m_unplacedBuildings.Size() - 1; i >= 0; i--)
                {
                    this.m_unplacedBuildings[i].Destruct();
                    this.m_unplacedBuildings.Remove(i);
                }

                this.m_unplacedBuildings = null;
            }

            if (this.m_homeOwnerAvatar != null)
            {
                this.m_homeOwnerAvatar.SetLevel(null);
                this.m_homeOwnerAvatar = null;
            }

            this.m_levelJSON = null;
            this.m_gameMode = null;
            this.m_home = null;
            this.m_visitorAvatar = null;
            this.m_revengeId = null;
        }

        public bool GetShopPersonalisation()
        {
            return this.m_shopPersonalisation;
        }

        public void SetShopPersonalisation(bool value)
        {
            this.m_shopPersonalisation = value;
        }

        public bool GetParentalConsent()
        {
            return this.m_parentalConsent;
        }

        public void SetParentalConsent(bool value)
        {
            this.m_parentalConsent = value;
        }

        public LogicCapitalDistrictData GetCapitalDistrict()
        {
            return this.m_capitalDistrict;
        }

        public AllianceCapitalInfo GetCapitalInfo()
        {
            return this.m_capitalInfo;
        }

        public void ApplyContext(CapitalLoadingContext context)
        {
            this.m_capitalDistrict = context.GetDistrict();
            this.m_capitalInfo = context.RemoveCapitalInfo();

            AllianceCapitalHouseInfo capitalHouseInfo = context.RemoveCapitalHouseInfo();

            if (capitalHouseInfo != null)
            {
                this.m_capitalHouseInfo = capitalHouseInfo;
            }

            context.Destruct();

            this.SetCapitalSize();
        }

        public LogicBuilding GetCapitalHouseByAvatar(LogicLong avatarId)
        {
            LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicAllianceMemberHomeComponent homeComponent = buildings[i].GetAllianceMemberHomeComponent();

                if (homeComponent != null && homeComponent.IsOccupied() && LogicLong.Equals(homeComponent.GetAvatarId(), avatarId))
                {
                    return (LogicBuilding) buildings[i];
                }
            }

            return null;
        }

        public LogicBuilding GetOrAssignCapitalHouseByAvatar(LogicLong avatarId)
        {
            LogicBuilding house = this.GetCapitalHouseByAvatar(avatarId);

            if (house != null)
            {
                return house;
            }

            LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicAllianceMemberHomeComponent homeComponent = buildings[i].GetAllianceMemberHomeComponent();

                if (homeComponent != null && !homeComponent.IsOccupied())
                {
                    homeComponent.Occupy(avatarId);
                    return (LogicBuilding) buildings[i];
                }
            }

            return null;
        }

        public void CleanUnoccupiedHouseGameObjects()
        {
            if (this.m_capitalHouseInfo == null)
            {
                return;
            }

            LogicArrayList<AllianceDistrictCapitalHouseData> houses = this.m_capitalHouseInfo.GetHouses();
            LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicAllianceMemberHomeComponent homeComponent = buildings[i].GetAllianceMemberHomeComponent();

                if (homeComponent == null)
                {
                    continue;
                }

                bool inClan = false;

                for (int j = 0; j < houses.Size() && !inClan; j++)
                {
                    inClan = LogicLong.Equals(houses[j].GetAvatarId(), homeComponent.GetAvatarId());
                }

                if (!inClan)
                {
                    homeComponent.ClearOut();
                    buildings[i].GetBuildingCustomizeComponent().ClearParts();
                }
            }
        }

        public void RefreshCapitalPlayerHouseGameObjects()
        {
            if (this.m_capitalHouseInfo == null)
            {
                return;
            }

            this.CleanUnoccupiedHouseGameObjects();

            LogicArrayList<AllianceDistrictCapitalHouseData> houses = this.m_capitalHouseInfo.GetHouses();

            for (int i = 0; i < houses.Size(); i++)
            {
                LogicBuilding house = this.GetOrAssignCapitalHouseByAvatar(houses[i].GetAvatarId());

                if (house != null)
                {
                    house.GetAllianceMemberHomeComponent().SetName(houses[i].GetAvatarName());
                    house.GetBuildingCustomizeComponent().SetParts(houses[i].GetHouseParts());
                }
            }
        }

        public LogicArrayList<LogicBuildingPartData> GetBuildingCustomization(LogicLong avatarId)
        {
            return this.GetCapitalHouseByAvatar(avatarId)?.GetBuildingCustomizeComponent()?.GetParts();
        }

        public void CalculateCompletedCapitalUpgradeCountAndLoot()
        {
            LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.TRAP);
            bool wallCounted = false;

            this.m_numCapitalUpgrades = 0;
            this.m_totalCapitalLoot = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                LogicBuildingClassData buildingClass = building.GetBuildingData().GetBuildingClass();

                this.m_totalCapitalLoot += building.GetBuildingData().GetLoot(building.GetUpgradeLevel());

                if (buildingClass.IsNonFunctional() || buildingClass.IsWall() && wallCounted)
                {
                    continue;
                }

                wallCounted |= buildingClass.IsWall();
                this.m_numCapitalUpgrades += building.GetUpgradeLevel() + 1;
            }

            for (int i = 0; i < traps.Size(); i++)
            {
                this.m_numCapitalUpgrades += ((LogicTrap) traps[i]).GetUpgradeLevel() + 1;
            }
        }

        public void ApplyCapitalUpgrade(AllianceCapitalUpgradeEntry entry, string name, int value)
        {
            if (this.GetState() != 4 || this.m_gameMode.GetVisitType() != 9 && this.m_gameMode.GetVisitType() != 7)
            {
                return;
            }

            LogicGameObject gameObject = this.GetGameObjectManager().GetGameObjectByID(entry.GetGlobalId());
            LogicBuilding wall = gameObject.IsWall() ? (LogicBuilding) gameObject : null;
            LogicGameObject upgradedObject = gameObject.ApplyCapitalUpgradeEntry(entry);

            if (wall != null && !wall.IsUpgrading())
            {
                // All district walls share one level.
                LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding building = (LogicBuilding) buildings[i];

                    if (building == wall || !building.IsWall())
                    {
                        continue;
                    }

                    if (building.GetUpgradeLevel() != wall.GetUpgradeLevel())
                    {
                        building.SetUpgradeLevel(wall.GetUpgradeLevel());
                    }

                    if (building.IsConstructing())
                    {
                        building.CancelConstruction();
                    }

                    building.GetListener()?.RefreshState();
                }
            }

            if (entry.GetPaidResources() >= entry.GetTargetResources())
            {
                this.CalculateCompletedCapitalUpgradeCountAndLoot();
            }

            AllianceDistrictEntry district = this.m_capitalInfo.GetDistrict(this.m_capitalDistrict).Clone();

            district.SetNumCapitalUpgrades(this.m_numCapitalUpgrades);
            district.SetTotalCapitalLoot(this.m_totalCapitalLoot);
            this.m_capitalInfo.UpdateDistrict(district);

            if (value >= 1 && !string.IsNullOrEmpty(name))
            {
                upgradedObject?.GetListener()?.CapitalUpgradeContributionReceived(name, value);
            }
        }

        public void UpdateCapitalInfo(AllianceCapitalInfo capitalInfo)
        {
            LogicArrayList<AllianceDistrictEntry> districts = capitalInfo.GetDistricts();

            for (int i = 0; i < districts.Size(); i++)
            {
                AllianceDistrictEntry district = districts[i];
                AllianceDistrictEntry current = this.m_capitalInfo.GetDistrict(district.GetDistrict());

                if (current == null || (district.GetDistrict() == this.m_capitalDistrict
                        ? (district.GetPrioritizedUpgrades()?.Size() ?? 0) != (current.GetPrioritizedUpgrades()?.Size() ?? 0)
                        : district.GetNumCapitalUpgrades() > current.GetNumCapitalUpgrades()))
                {
                    this.m_capitalInfo.UpdateDistrict(district.Clone());
                }
            }
        }

        public bool RefreshCapitalPlayerHouse(AllianceDistrictCapitalHouseData houseData, int value)
        {
            if (houseData.GetAvatarId() == null || this.m_capitalHouseInfo == null || !this.m_capitalHouseInfo.UpdateCapitalHouseInfo(houseData))
            {
                return false;
            }

            LogicBuilding house = this.GetOrAssignCapitalHouseByAvatar(houseData.GetAvatarId());

            if (house != null)
            {
                house.GetBuildingCustomizeComponent().SetParts(houseData.GetHouseParts());
                house.GetAllianceMemberHomeComponent().Occupy(houseData.GetAvatarId());
                house.GetAllianceMemberHomeComponent().SetName(houseData.GetAvatarName());
                house.GetListener()?.RefreshState();
            }

            this.m_gameListener.CapitalPlayerHouseChanged(houseData.GetAvatarId(), value);
            return true;
        }

        public bool UnoccupyCapitalPlayerHouse(LogicLong avatarId)
        {
            if (this.m_capitalHouseInfo == null || !this.m_capitalHouseInfo.RemoveCapitalHouseData(avatarId))
            {
                return false;
            }

            LogicBuilding house = this.GetCapitalHouseByAvatar(avatarId);

            if (house == null)
            {
                return false;
            }

            house.GetAllianceMemberHomeComponent().ClearOut();
            house.GetBuildingCustomizeComponent().ClearParts();
            house.GetListener()?.RefreshState();
            return true;
        }

        public int GetNextTownHallBoostLevel()
        {
            return this.m_nextTownHallBoostLevel;
        }

        public void SetNextTownHallBoostLevel(int value)
        {
            this.m_nextTownHallBoostLevel = value;
        }

        public int GetLastNameChange()
        {
            return this.m_lastNameChange;
        }

        public void SetLastNameChange(int value)
        {
            this.m_lastNameChange = value;
        }

        public void IncreaseSubTick()
        {
            this.m_time.IncreaseTick();
        }

        public int GetPlayAreaMinX(int villageType)
        {
            return this.m_npcVillage || this.m_capitalDistrict != null ? this.m_playArea.GetStartX() : 3;
        }

        public int GetPlayAreaMinY(int villageType)
        {
            return this.m_npcVillage || this.m_capitalDistrict != null ? this.m_playArea.GetStartY() : 3;
        }

        public int GetPlayAreaWidth(int villageType)
        {
            if (this.m_npcVillage || this.m_capitalDistrict != null)
            {
                return this.m_playArea.GetEndX() - this.m_playArea.GetStartX() + 1;
            }

            return villageType == 1 ? 34 : 44;
        }

        public int GetPlayAreaHeight(int villageType)
        {
            if (this.m_npcVillage || this.m_capitalDistrict != null)
            {
                return this.m_playArea.GetEndY() - this.m_playArea.GetStartY() + 1;
            }

            return villageType == 1 ? 34 : 44;
        }

        public void AreaPushThroughAir(int gameObjectId, int x, int y, int radius, int time, int maxHousingSpace, int team, int targetType, int pushX, int pushY, int distance,
                                       int totalHousingSpace)
        {
            if (time < 1 || this.m_invulnerable)
            {
                return;
            }

            LogicArrayList<LogicCharacter> characters = this.m_battleGrid.GetCharactersInRadius(x, y, radius, 0);
            LogicLevel.SortCharactersByGlobalID(characters);

            int offsetX = (int) ((2 * distance * pushX) & 0xFFFFFE00) / 100;
            int offsetY = (int) ((2 * distance * pushY) & 0xFFFFFE00) / 100;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicMovementComponent movementComponent = character.GetMovementComponent();

                if (hitpointComponent == null || hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == team || movementComponent == null ||
                    character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                {
                    continue;
                }

                int housingSpace = LogicGamePlayUtil.GetHousingSpace(character.GetCharacterData(), character.GetUpgradeLevel());

                if (housingSpace > totalHousingSpace || housingSpace > maxHousingSpace)
                {
                    continue;
                }

                if ((character.IsFlying() ? targetType == 1 : targetType == 0) && !character.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                if (movementComponent.GetMovementSystem().ManualPushBack(new LogicVector2(offsetX, offsetY), time, 0, true, true))
                {
                    movementComponent.GetMovementSystem().SetRetargetAfterPushback(true);
                    totalHousingSpace -= housingSpace;
                }
            }
        }

        // A splash hits only some units of a squad. They wait for the other targets, the nearest unit comes first.
        internal static bool AddSquadMember(LogicGameObject gameObject, int x, int y, int damage, int team, LogicArrayList<LogicGameObject> squadMembers,
                                            LogicArrayList<int> distances)
        {
            if (damage < 1 || gameObject is not LogicCharacter character || character.GetHitpointComponent() == null || character.GetHitpointComponent().GetTeam() == team ||
                character.GetSquadSplashDamageCap() < 1)
            {
                return false;
            }

            LogicCombatComponent combatComponent = character.GetCombatComponent();

            if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null))
            {
                return false;
            }

            int distanceX = x - character.GetMidX();
            int distanceY = y - character.GetMidY();
            int distance = distanceX * distanceX + distanceY * distanceY;
            int index = squadMembers.Size();

            while (index > 0 && (distances[index - 1] > distance || distances[index - 1] == distance && squadMembers[index - 1].GetGlobalID() >= character.GetGlobalID()))
            {
                index -= 1;
            }

            squadMembers.Add(index, character);
            distances.Add(index, distance);

            return true;
        }

        internal static bool CanHitSquadMember(LogicGameObject gameObject, LogicArrayList<int> squads, LogicArrayList<int> hits)
        {
            LogicCharacter character = (LogicCharacter) gameObject;
            int cap = character.GetSquadSplashDamageCap();

            if (cap < 1)
            {
                return true;
            }

            int index = squads.IndexOf(character.m_deploymentGroup);

            if (index == -1)
            {
                squads.Add(character.m_deploymentGroup);
                hits.Add(1);

                return true;
            }

            if (hits[index] >= cap)
            {
                return false;
            }

            hits[index] += 1;

            return true;
        }

        public void AreaDamage(int gameObjectId, int x, int y, int radius, int damage, LogicData preferredTarget, int preferredTargetDamageMod, LogicEffectData hitEffect,
                               int team, LogicVector2 direction, int targetType, int immunityMask, int pushBackForce, int pushBackTime, int pushBackMaxHousingSpace,
                               bool healing, int heroDamageMultiplier, int maxUnitsHit, LogicGameObject attacker, int damageTHPercent, int pauseCombatComponentsMs,
                               int coneAngle, int coneDirection, bool hideImmunityVFX, bool reflects = true)
        {
            LogicArrayList<LogicGameObject> targets = this.m_battleGrid.GetCombatObjectsInRadius(x, y, radius, damage < 1 && (damage == 0 || team != 0) || damage >= 1 && team != 1, true);
            LogicArrayList<LogicGameObject> squadMembers = new LogicArrayList<LogicGameObject>();
            LogicArrayList<int> squadMemberDistances = new LogicArrayList<int>();
            LogicArrayList<int> squads = new LogicArrayList<int>();
            LogicArrayList<int> squadHits = new LogicArrayList<int>();
            LogicVector2 targetDirection = new LogicVector2();

            int maxHits = maxUnitsHit >= 1 ? maxUnitsHit : 0x7FFFFFFF;
            int hits = 0;
            int preferredDamage = preferredTargetDamageMod * damage / 100;
            bool friendlySpell = attacker != null && attacker.GetGameObjectType() == LogicGameObjectType.SPELL && ((LogicSpell) attacker).GetTeam() == team;

            for (int i = 0, size = targets.Size(); i < size + squadMembers.Size(); i++)
            {
                LogicGameObject parent = i < size ? targets[i] : squadMembers[i - size];

                if (i < size && LogicLevel.AddSquadMember(parent, x, y, damage, team, squadMembers, squadMemberDistances))
                {
                    continue;
                }

                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || hitpointComponent == null || hitpointComponent.GetHitpoints() == 0)
                {
                    continue;
                }

                if (hitpointComponent.GetTeam() == team)
                {
                    if (damage > 0 || parent.IsSiegeMachine() || friendlySpell && parent.IsImmuneToFriendlySpells())
                    {
                        continue;
                    }
                }
                else if (damage < 0)
                {
                    continue;
                }

                bool immune = (parent.GetData().GetImmunityType() & immunityMask) != 0;

                if (damage < 0)
                {
                    if (hitpointComponent.IsImmuneToHealing() || immune)
                    {
                        continue;
                    }
                }
                else if (damage == 0)
                {
                    immune = false;
                }
                else if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding) parent).GetBuildingData().IsWall()))
                {
                    continue;
                }

                LogicMovementComponent movementComponent = parent.GetMovementComponent();

                int targetX;
                int targetY;

                if (movementComponent != null || parent.IsFlying())
                {
                    if ((parent.IsFlying() ? targetType == 1 : targetType == 0) && !parent.IsTargetableByGroundAndAir())
                    {
                        continue;
                    }

                    targetX = parent.GetMidX();
                    targetY = parent.GetMidY();
                }
                else
                {
                    targetX = LogicMath.Clamp(x, parent.GetX(), parent.GetX() + (parent.GetWidthInTiles() << 9) - 1);
                    targetY = LogicMath.Clamp(y, parent.GetY(), parent.GetY() + (parent.GetHeightInTiles() << 9) - 1);
                }

                if (immune)
                {
                    if (!hideImmunityVFX)
                    {
                        hitpointComponent.SetImmunityEffectTicks(10);
                    }

                    continue;
                }

                if (coneAngle >= 2 && (x != targetX || y != targetY))
                {
                    targetDirection.Set(targetX - x, targetY - y);

                    if (LogicMath.Abs(LogicMath.NormalizeAngle180(coneDirection - targetDirection.GetAngle())) > coneAngle / 2)
                    {
                        continue;
                    }
                }

                if (i >= size && !LogicLevel.CanHitSquadMember(parent, squads, squadHits))
                {
                    continue;
                }

                int targetDamage = LogicCombatComponent.IsPreferredTarget(preferredTarget, parent) ? preferredDamage : damage;

                if (parent.GetGameObjectType() == LogicGameObjectType.BUILDING && parent.GetData() == LogicDataTables.GetTownHallData())
                {
                    targetDamage = targetDamage * damageTHPercent / 100;
                }

                if (parent.IsHero())
                {
                    targetDamage = targetDamage * heroDamageMultiplier / 100;
                }

                if (attacker != null && attacker.GetCombatComponent() != null)
                {
                    targetDamage = attacker.GetCombatComponent().ApplyDamageReductionToStorages(targetDamage, parent);
                }

                hitpointComponent.CauseDamage(targetDamage, gameObjectId, attacker);
                if (reflects)
                {
                    parent.GetCombatComponent()?.ReflectionHit(attacker, targetDamage);
                }

                if (pauseCombatComponentsMs >= 1)
                {
                    if (parent.GetCombatComponent() != null)
                    {
                        parent.Freeze(pauseCombatComponentsMs >> 6, 0, 100);
                    }

                    if (parent.GetMovementComponent() != null)
                    {
                        parent.Freeze(pauseCombatComponentsMs >> 6, 0, 100);
                    }
                }

                if (movementComponent != null && pushBackForce >= 1 && !this.m_invulnerable)
                {
                    movementComponent.GetMovementSystem().PushbackFromPoint(parent, x, y, attacker != null ? attacker.GetGlobalID() : 0, pushBackForce, pushBackTime,
                                                                            pushBackMaxHousingSpace, false);
                }

                if (++hits >= maxHits)
                {
                    return;
                }
            }
        }

        public void AreaDamageFalloff(int gameObjectId, int x, int y, int radius, int damage, int minDamage, int innerRadius, int outerRadius, LogicData preferredTarget,
                                      int preferredTargetDamageMod, LogicEffectData hitEffect, int team, LogicVector2 direction, int targetType, int immunityMask,
                                      int pushBackForce, int pushBackTime, int pushBackMaxHousingSpace, bool healing, int heroDamageMultiplier, int maxUnitsHit,
                                      LogicGameObject attacker, int coneAngle, int coneDirection, bool hideImmunityVFX, int minRadius, bool reflects = true)
        {
            LogicArrayList<LogicGameObject> targets = this.m_battleGrid.GetCombatObjectsInRadius(x, y, radius, damage < 1 && (damage == 0 || team != 0) || damage >= 1 && team != 1, true);
            LogicArrayList<LogicGameObject> squadMembers = new LogicArrayList<LogicGameObject>();
            LogicArrayList<int> squadMemberDistances = new LogicArrayList<int>();
            LogicArrayList<int> squads = new LogicArrayList<int>();
            LogicArrayList<int> squadHits = new LogicArrayList<int>();
            LogicVector2 targetDirection = new LogicVector2();

            int maxHits = maxUnitsHit >= 1 ? maxUnitsHit : 0x7FFFFFFF;
            int hits = 0;
            uint minRadiusSquared = (uint) (minRadius * minRadius);
            uint innerRadiusSquared = (uint) (innerRadius * innerRadius);
            uint outerRadiusSquared = (uint) (outerRadius * outerRadius);

            for (int i = 0, size = targets.Size(); i < size + squadMembers.Size(); i++)
            {
                LogicGameObject parent = i < size ? targets[i] : squadMembers[i - size];

                if (i < size && LogicLevel.AddSquadMember(parent, x, y, damage, team, squadMembers, squadMemberDistances))
                {
                    continue;
                }

                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || hitpointComponent == null || hitpointComponent.GetHitpoints() == 0)
                {
                    continue;
                }

                if (hitpointComponent.GetTeam() == team)
                {
                    if (damage > 0 || parent.IsSiegeMachine() || damage < 0 && hitpointComponent.IsImmuneToHealing())
                    {
                        continue;
                    }
                }
                else if (damage < 0)
                {
                    continue;
                }

                bool immune = (parent.GetData().GetImmunityType() & immunityMask) != 0 && damage > 0;

                if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding) parent).GetBuildingData().IsWall()))
                {
                    continue;
                }

                LogicMovementComponent movementComponent = parent.GetMovementComponent();

                int targetX;
                int targetY;

                if (movementComponent != null || parent.IsFlying())
                {
                    if ((parent.IsFlying() ? targetType == 1 : targetType == 0) && !parent.IsTargetableByGroundAndAir())
                    {
                        continue;
                    }

                    targetX = parent.GetMidX();
                    targetY = parent.GetMidY();
                }
                else
                {
                    targetX = LogicMath.Clamp(x, parent.GetX(), parent.GetX() + (parent.GetWidthInTiles() << 9) - 1);
                    targetY = LogicMath.Clamp(y, parent.GetY(), parent.GetY() + (parent.GetHeightInTiles() << 9) - 1);
                }

                int distanceX = x - targetX;
                int distanceY = y - targetY;
                uint distanceSquared = (uint) (distanceX * distanceX + distanceY * distanceY);

                if (distanceSquared < minRadiusSquared)
                {
                    continue;
                }

                if (immune)
                {
                    if (!hideImmunityVFX)
                    {
                        hitpointComponent.SetImmunityEffectTicks(10);
                    }

                    continue;
                }

                if (coneAngle >= 2 && (x != targetX || y != targetY))
                {
                    targetDirection.Set(targetX - x, targetY - y);

                    if (LogicMath.Abs(LogicMath.NormalizeAngle180(coneDirection - targetDirection.GetAngle())) > coneAngle / 2)
                    {
                        continue;
                    }
                }

                if (i >= size && !LogicLevel.CanHitSquadMember(parent, squads, squadHits))
                {
                    continue;
                }

                int targetDamage = damage;

                if (distanceSquared > innerRadiusSquared)
                {
                    targetDamage = minDamage;

                    if (distanceSquared < outerRadiusSquared)
                    {
                        ulong permil = 1000UL * (outerRadiusSquared - distanceSquared) / (outerRadiusSquared - innerRadiusSquared);
                        targetDamage = (int) (permil * permil / 1000UL) * (damage - minDamage) / 1000 + minDamage;
                    }
                }

                if (LogicCombatComponent.IsPreferredTarget(preferredTarget, parent))
                {
                    targetDamage = targetDamage * preferredTargetDamageMod / 100;
                }

                if (parent.IsHero())
                {
                    targetDamage = targetDamage * heroDamageMultiplier / 100;
                }

                if (attacker != null && attacker.GetCombatComponent() != null)
                {
                    targetDamage = attacker.GetCombatComponent().ApplyDamageReductionToStorages(targetDamage, parent);
                }

                hitpointComponent.CauseDamage(targetDamage, gameObjectId, attacker);
                if (reflects)
                {
                    parent.GetCombatComponent()?.ReflectionHit(attacker, targetDamage);
                }

                if (movementComponent != null && pushBackForce >= 1 && !this.m_invulnerable)
                {
                    movementComponent.GetMovementSystem().PushbackFromPoint(parent, x, y, attacker != null ? attacker.GetGlobalID() : 0, pushBackForce, pushBackTime,
                                                                            pushBackMaxHousingSpace, false);
                }

                if (++hits >= maxHits)
                {
                    return;
                }
            }
        }

        public void AreaPoison(int x, int y, int radius, int damage, LogicData preferredTarget, int preferredTargetDamageMod, LogicEffectData hitEffect, int team,
                               LogicVector2 direction, int targetType, int immunityMask, bool healing, int heroDamageMultiplier, int guardianDamageMultiplier, bool increaseSlowly,
                               bool affectsSiegeMachines)
        {
            LogicArrayList<LogicGameObject> targets = this.m_battleGrid.GetCombatObjectsInRadius(x, y, radius, damage < 1 && (damage == 0 || team != 0) || damage >= 1 && team != 1, true);
            LogicArrayList<LogicGameObject> squadMembers = new LogicArrayList<LogicGameObject>();
            LogicArrayList<int> squadMemberDistances = new LogicArrayList<int>();
            LogicArrayList<int> squads = new LogicArrayList<int>();
            LogicArrayList<int> squadHits = new LogicArrayList<int>();

            int preferredDamage = preferredTargetDamageMod * damage / 100;

            for (int i = 0, size = targets.Size(); i < size + squadMembers.Size(); i++)
            {
                LogicGameObject parent = i < size ? targets[i] : squadMembers[i - size];

                if (i < size && LogicLevel.AddSquadMember(parent, x, y, damage, team, squadMembers, squadMemberDistances))
                {
                    continue;
                }

                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || !affectsSiegeMachines && parent.IsSiegeMachine() || hitpointComponent == null || hitpointComponent.GetHitpoints() == 0)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = parent.GetCombatComponent();

                if (combatComponent != null && combatComponent.IsUnderground())
                {
                    continue;
                }

                if (hitpointComponent.GetTeam() == team)
                {
                    if (damage > 0 || damage < 0 && hitpointComponent.IsImmuneToHealing())
                    {
                        continue;
                    }
                }
                else if (damage < 0)
                {
                    continue;
                }

                if ((parent.GetData().GetImmunityType() & immunityMask) != 0)
                {
                    continue;
                }

                if ((parent.GetMovementComponent() != null || parent.IsFlying()) && (parent.IsFlying() ? targetType == 1 : targetType == 0) &&
                    !parent.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                if (i >= size && !LogicLevel.CanHitSquadMember(parent, squads, squadHits))
                {
                    continue;
                }

                int targetDamage = LogicCombatComponent.IsPreferredTarget(preferredTarget, parent) ? preferredDamage : damage;

                if (parent.IsHero())
                {
                    targetDamage = targetDamage * heroDamageMultiplier / 100;
                }

                if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) parent).GetCharacterData().IsGuardian())
                {
                    targetDamage = targetDamage * guardianDamageMultiplier / 100;
                }

                hitpointComponent.ApplyPoison(targetDamage, increaseSlowly);
            }
        }

        public void AreaEffect(LogicSpell spell, int offsetX, int offsetY, int time, int team, int effectType)
        {
            LogicSpellData spellData = spell.GetSpellData();
            LogicGameObject spellTarget = spell.GetTarget();

            int x = spell.GetMidX() + offsetX;
            int y = spell.GetMidY() + offsetY;
            int radius = spellData.GetRadius(spell.GetUpgradeLevel());
            LogicArrayList<LogicGameObject> targets;

            if (spellTarget != null)
            {
                targets = new LogicArrayList<LogicGameObject>();
                targets.Add(spellTarget);
            }
            else
            {
                targets = this.m_battleGrid.GetCombatObjectsInRadius(x, y, radius, team != 0, false);
            }

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicGameObject parent = targets[i];
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (hitpointComponent == null || (parent.GetData().GetImmunityType() & spellData.GetImmunityMask()) != 0 || !parent.IsValidTarget272() || hitpointComponent.GetTeam() != team ||
                    hitpointComponent.GetHitpoints() < 1 || !spellData.GetAffectsSiegeMachines() && parent.IsSiegeMachine() ||
                    spell.GetTeam() == team && parent.IsImmuneToFriendlySpells())
                {
                    continue;
                }

                switch (effectType)
                {
                    case 0:
                        hitpointComponent.SetShield(time, spellData.GetShieldProtectionPercent(spell.GetUpgradeLevel()));
                        hitpointComponent.SetHealingImmunityTicks(0);
                        break;
                    case 1:
                        hitpointComponent.SetImmortality(time);
                        hitpointComponent.SetHealingImmunityTicks(0);
                        break;
                    case 2:
                        hitpointComponent.ChangeTeam(1 - team, time);
                        break;
                    case 3:
                        if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && !parent.IsFlying() && parent.GetMovementComponent()?.IsInNotPassablePosition() == false)
                        {
                            ((LogicCharacter) parent).SetNoClipping(time / 64);
                        }

                        break;
                }
            }
        }

        public void BoostCharacter(LogicGameObject gameObject, int speedBoost, int speedBoost2, int damageBoostPercentage, int attackSpeedBoost, int boostTime,
                                   bool boostLinkedToPoison, int speedBoostType, int damageBoostType)
        {
            LogicMovementComponent movementComponent = gameObject.GetMovementComponent();
            LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
            LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

            if (hitpointComponent == null || combatComponent == null)
            {
                return;
            }

            if (boostLinkedToPoison)
            {
                boostTime = LogicMath.Max(60 * hitpointComponent.GetPoisonTimeRemaining() / 1000, boostTime);

                if (boostTime == 0)
                {
                    return;
                }
            }

            if (gameObject.IsHero())
            {
                damageBoostPercentage = LogicDataTables.GetGlobals().GetHeroRageMultiplier() * damageBoostPercentage / 100;
            }

            LogicGameObject boostedObject = combatComponent.GetMaster() ?? gameObject;
            int boost = speedBoost;

            if (boostedObject.IsHero())
            {
                boost = speedBoost <= 0 ? LogicDataTables.GetGlobals().GetHeroRageSpeedMultiplier() * speedBoost / 100 : speedBoost2;
            }
            else if (boostedObject.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                     ((LogicCharacter) boostedObject).GetAttackerItemData().GetPreferredTargetData() != null)
            {
                boost = speedBoost2;
            }

            if (boostLinkedToPoison && gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) gameObject).GetCharacterData().IsGuardian())
            {
                attackSpeedBoost = LogicDataTables.GetGlobals().GetGuardianPoisonAttackSpeedMultiplier() * attackSpeedBoost / 100;
                boost = LogicDataTables.GetGlobals().GetGuardianPoisonSpeedMultiplier() * boost / 100;
            }

            combatComponent.Boost(damageBoostPercentage, attackSpeedBoost, boostTime / 4, damageBoostType);

            if (movementComponent != null)
            {
                movementComponent.GetMovementSystem().Boost(boost, boostTime, speedBoostType);
            }
        }

        public void AreaBoost(LogicSpell spell, int x, int y, int radius, int speedBoost, int speedBoost2, int damageBoostPercentage, int attackSpeedBoost, int boostTime,
                              int team, bool boostLinkedToPoison, int speedBoostType, int damageBoostType, LogicGameObject ignoreCharacter, int immunityMask, int housingSpaceLimit)
        {
            LogicArrayList<LogicCharacter> targets = this.m_battleGrid.GetCharactersInRadius(x, y, radius, 0);
            LogicArrayList<LogicCharacter> characters = new LogicArrayList<LogicCharacter>();
            bool damageOnly = damageBoostPercentage > 0 && speedBoost == 0 && speedBoost2 == 0 && attackSpeedBoost == 0;

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicCharacter parent = targets[i];
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (hitpointComponent == null || hitpointComponent.GetHitpoints() == 0 || parent.GetCombatComponent() == null ||
                    hitpointComponent.GetTeam() != team || parent == ignoreCharacter || (parent.GetData().GetImmunityType() & immunityMask) != 0 ||
                    spell != null && spell.GetTeam() == team && parent.IsImmuneToFriendlySpells() ||
                    damageOnly && parent.GetCharacterData().IgnoresDamageOnlyBoosts())
                {
                    continue;
                }

                characters.Add(parent);
            }

            if (housingSpaceLimit >= 1)
            {
                LogicLevel.SortCharactersByHousingSpace(characters);
            }

            int housingSpace = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                if (housingSpaceLimit >= 1)
                {
                    int characterHousingSpace = LogicLevel.GetHousingSpace(characters[i]);

                    if (housingSpace + characterHousingSpace > housingSpaceLimit)
                    {
                        continue;
                    }

                    housingSpace += characterHousingSpace;
                }

                this.BoostCharacter(characters[i], speedBoost, speedBoost2, damageBoostPercentage, attackSpeedBoost, boostTime, boostLinkedToPoison, speedBoostType,
                                    damageBoostType);
            }
        }

        public static int GetHousingSpace(LogicCharacter character)
        {
            int housingSpace = LogicGamePlayUtil.GetHousingSpace(character.GetCharacterData(), character.GetUpgradeLevel());
            return character.IsSiegeMachine() ? LogicDataTables.GetGlobals().GetSiegeDonateCountMultiplier() * housingSpace : housingSpace;
        }

        // Heroes come first, then the biggest units. Units that are still being spawned come last.
        public static void SortCharactersByHousingSpace(LogicArrayList<LogicCharacter> characters)
        {
            for (int i = 1; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                int index = i;

                for (; index > 0 && LogicLevel.CompareCharactersByHousingSpace(character, characters[index - 1]); index--)
                {
                    characters[index] = characters[index - 1];
                }

                characters[index] = character;
            }
        }

        internal static void SortCharactersByGlobalID(LogicArrayList<LogicCharacter> characters)
        {
            for (int i = 1; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                int index = i;

                for (; index > 0 && character.GetGlobalID() < characters[index - 1].GetGlobalID(); index--)
                {
                    characters[index] = characters[index - 1];
                }

                characters[index] = character;
            }
        }

        private static bool CompareCharactersByHousingSpace(LogicCharacter a, LogicCharacter b)
        {
            bool spawningA = a.GetSpawnDelay() > 0 || a.GetSpawnIdleTime() > 0;
            bool spawningB = b.GetSpawnDelay() > 0 || b.GetSpawnIdleTime() > 0;

            if (spawningA != spawningB)
            {
                return spawningB;
            }

            if (a.IsHero() != b.IsHero())
            {
                return a.IsHero();
            }

            if (!a.IsHero())
            {
                int housingSpaceA = LogicLevel.GetHousingSpace(a);
                int housingSpaceB = LogicLevel.GetHousingSpace(b);

                if (housingSpaceA != housingSpaceB)
                {
                    return housingSpaceA > housingSpaceB;
                }
            }

            return a.GetGlobalID() < b.GetGlobalID();
        }

        public void AreaBoostBuildings(int x, int y, int radius, int damageBoostPercentage, int attackSpeedBoost, int boostTime, int team, int boostType)
        {
            LogicArrayList<LogicGameObject> buildings = this.m_battleGrid.GetStaticObjectsInRadius(LogicGameObjectType.BUILDING, x, y, radius + 1, false);

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = buildings[i].GetHitpointComponent();
                LogicCombatComponent combatComponent = buildings[i].GetCombatComponent();

                if (hitpointComponent != null && combatComponent != null && hitpointComponent.GetTeam() == team && hitpointComponent.GetHitpoints() >= 1 &&
                    combatComponent.IsActivated())
                {
                    combatComponent.Boost(damageBoostPercentage, attackSpeedBoost, boostTime / 4, boostType);
                }
            }
        }

        public void AreaDoShrink(int x, int y, int radius, int speedBoostRatio, int hitpointsRatio, int time, int team, bool affectsSiegeMachines, int immunityMask)
        {
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType) i);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (gameObject == null || !gameObject.IsValidTarget272() || !affectsSiegeMachines && gameObject.IsSiegeMachine() ||
                        (gameObject.GetData().GetImmunityType() & immunityMask) != 0 ||
                        gameObject is LogicCharacter character && character.GetRecalled() && !character.IsRedeploying())
                    {
                        continue;
                    }

                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                    if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null))
                    {
                        continue;
                    }

                    LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                    if (hitpointComponent == null || hitpointComponent.GetTeam() != team)
                    {
                        int distanceX = x - gameObject.GetMidX();
                        int distanceY = y - gameObject.GetMidY();

                        if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius &&
                            (uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                        {
                            gameObject.ReduceSpeed(time, speedBoostRatio);
                        }
                    }
                }
            }
        }

        public void AreaFreeze(LogicSpell spell, int offsetX, int offsetY, int time, int outerTimeReduction, int team, int freezePercent, bool nearestPoint)
        {
            LogicSpellData spellData = spell.GetSpellData();
            LogicGameObject spellTarget = spell.GetTarget();

            int x = spell.GetMidX() + offsetX;
            int y = spell.GetMidY() + offsetY;
            int radius = spellData.GetRadius(spell.GetUpgradeLevel());
            int radiusSquared = radius * radius;
            int minRadius = spellData.GetMinRadius();
            int minFreezePercent = spellData.GetMinFreezePercent(spell.GetUpgradeLevel());
            bool freezeFalloff = minFreezePercent != 0 && minFreezePercent != freezePercent && minRadius < radius;

            LogicArrayList<LogicGameObject> targets;

            if (spellTarget != null)
            {
                targets = new LogicArrayList<LogicGameObject>();
                targets.Add(spellTarget);
            }
            else
            {
                targets = this.m_battleGrid.GetGameObjectsInRadius(x, y, radius, nearestPoint);
            }

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicGameObject gameObject = targets[i];

                if (!spellData.GetAffectsSiegeMachines() && gameObject.IsSiegeMachine() ||
                    (gameObject.GetData().GetImmunityType() & spellData.GetImmunityMask()) != 0)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                if (combatComponent != null && combatComponent.IsUnderground() && spell.GetTeam() != team)
                {
                    continue;
                }

                LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                if (hitpointComponent != null && (hitpointComponent.GetTeam() != team || hitpointComponent.GetHitpoints() < 1 ||
                                                  spell.GetTeam() == team && gameObject.IsImmuneToFriendlySpells()))
                {
                    continue;
                }

                int targetX = gameObject.GetMidX();
                int targetY = gameObject.GetMidY();

                if (nearestPoint && gameObject.GetMovementComponent() == null && !gameObject.IsSiegeMachine())
                {
                    targetX = LogicMath.Clamp(x, gameObject.GetX(), gameObject.GetX() + (gameObject.GetWidthInTiles() << 9) - 1);
                    targetY = LogicMath.Clamp(y, gameObject.GetY(), gameObject.GetY() + (gameObject.GetHeightInTiles() << 9) - 1);
                }

                int distanceX = x - targetX;
                int distanceY = y - targetY;
                int distanceSquared = distanceX * distanceX + distanceY * distanceY;

                int freezeTime = radius != 0 ? time - distanceSquared * outerTimeReduction / radiusSquared : time;

                if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE && ((LogicObstacle) gameObject).GetObstacleData().IsWater() && !nearestPoint)
                {
                    bool frozen = gameObject.IsFrozen();

                    gameObject.Freeze(54000, 0, 100);
                    gameObject.RefreshPassable();
                    this.GetTileMap(this.m_currentStage).GetPathFinder().InvalidateCache();

                    if (!frozen && this.m_capitalDistrict != null)
                    {
                        this.GetTileMap(this.m_currentStage).GetDeployArea().OnGameObjectMadePassable(gameObject);
                    }
                }
                else if (!spellData.GetOvergrowth() || gameObject.GetGameObjectType() is not (LogicGameObjectType.OBSTACLE or LogicGameObjectType.DECO))
                {
                    int percent = freezePercent;

                    if (freezeFalloff && distanceSquared > minRadius * minRadius)
                    {
                        percent = minFreezePercent;

                        if (distanceSquared < radiusSquared)
                        {
                            long permil = 1000L * (radiusSquared - distanceSquared) / (radiusSquared - minRadius * minRadius);
                            percent += (int) (permil * permil / 1000L) * (freezePercent - minFreezePercent) / 1000;
                        }
                    }

                    gameObject.Freeze(freezeTime, (time - freezeTime) / 2, percent);
                }
            }
        }

        public void AreaMakeUntargetable(int x, int y, int radius, int time, int team)
        {
            LogicArrayList<LogicGameObject> targets = this.m_battleGrid.GetCombatObjectsInRadius(x, y, radius, team != 0, false);

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = targets[i].GetHitpointComponent();
                LogicCombatComponent combatComponent = targets[i].GetCombatComponent();

                if (hitpointComponent != null && combatComponent != null && hitpointComponent.GetTeam() == team)
                {
                    combatComponent.SetUntargettable(time / 4);
                }
            }
        }

        public void AreaInvisibility(LogicSpell spell, int offsetX, int offsetY, int time)
        {
            LogicSpellData spellData = spell.GetSpellData();
            LogicGameObject spellTarget = spell.GetTarget();
            LogicArrayList<LogicGameObject> targets;

            if (spellTarget != null)
            {
                targets = new LogicArrayList<LogicGameObject>();
                targets.Add(spellTarget);
            }
            else
            {
                targets = this.m_battleGrid.GetCombatObjectsInRadius(spell.GetMidX() + offsetX, spell.GetMidY() + offsetY, spellData.GetRadius(spell.GetUpgradeLevel()), true, false);
            }

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicGameObject gameObject = targets[i];

                if ((gameObject.GetData().GetImmunityType() & spellData.GetImmunityMask()) != 0 || gameObject.GetHitpointComponent() == null ||
                    gameObject.GetHitpointComponent().GetTeam() == spell.GetTeam() && gameObject.IsImmuneToFriendlySpells())
                {
                    continue;
                }

                gameObject.SetStealthTime(LogicMath.Max(gameObject.GetStealthTime(), time));
                gameObject.SetOvergrowth(spellData.GetOvergrowth());
            }
        }

        public void AreaGrantSpecialAbility(LogicSpell spell, int x, int y, int radius, LogicSpecialAbilityData abilityData, int abilityLevel, int team,
                                            bool affectsSiegeMachines, int immunityMask)
        {
            if (abilityData == null || abilityLevel < 0 || abilityLevel >= abilityData.GetLevelCount())
            {
                return;
            }

            LogicArrayList<LogicCharacter> characters = this.m_battleGrid.GetCharactersInRadius(x, y, radius, 0);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter parent = characters[i];
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (!affectsSiegeMachines && parent.IsSiegeMachine() || hitpointComponent == null || parent.GetCombatComponent() == null || parent.GetMovementComponent() == null ||
                    hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() != team || (parent.GetData().GetImmunityType() & immunityMask) != 0 ||
                    spell.GetTeam() == team && parent.IsImmuneToFriendlySpells() ||
                    parent.GetSpecialAbilityComponent() != null && parent.GetSpecialAbilityComponent().HasOverrideActive(69))
                {
                    continue;
                }

                LogicSpecialAbilityComponent specialAbilityComponent = parent.GetSpecialAbilityComponent();

                if (specialAbilityComponent == null)
                {
                    specialAbilityComponent = new LogicSpecialAbilityComponent(parent);
                    parent.AddComponent(specialAbilityComponent);
                }

                LogicSpecialAbility specialAbility = specialAbilityComponent.GetSpecialAbility(abilityData, abilityLevel);

                if (specialAbility != null)
                {
                    if (specialAbility.IsActive())
                    {
                        specialAbility.RestartActivationTime();
                        continue;
                    }

                    specialAbilityComponent.RemoveSpecialAbility(abilityData);
                }

                specialAbility = new LogicSpecialAbility(abilityData, abilityData.GetCombatData(abilityLevel), specialAbilityComponent, abilityLevel);
                specialAbility.SetValue203(true);
                specialAbilityComponent.AddSpecialAbility(specialAbility);
            }
        }

        public void AreaStun(int x, int y, int radius, int time, int team, int targetType, bool affectsSiegeMachines, int immunityMask)
        {
            LogicArrayList<LogicGameObject> targets = this.m_battleGrid.GetCombatObjectsInRadius(x, y, radius, team != 1, true);

            for (int i = 0; i < targets.Size(); i++)
            {
                LogicGameObject parent = targets[i];
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (parent.GetCombatComponent() == null || parent.IsHidden() || hitpointComponent == null || hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == team)
                {
                    continue;
                }

                bool immune = (parent.GetData().GetImmunityType() & immunityMask) != 0;

                if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding) parent).GetBuildingData().IsWall()))
                {
                    continue;
                }

                if ((parent.GetMovementComponent() != null || parent.IsFlying()) && (parent.IsFlying() ? targetType == 1 : targetType == 0) &&
                    !parent.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                if (immune)
                {
                    hitpointComponent.SetImmunityEffectTicks(10);
                }
                else
                {
                    parent.Stun(time);
                }
            }
        }

        public void CreateDeployAreaFromDeployAreaMarkerObstacles()
        {
            if (this.m_matchType != 0)
            {
                LogicArrayList<LogicGameObject> obstacles = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
                LogicCompoundArea area = null;

                for (int i = 0; i < obstacles.Size(); i++)
                {
                    LogicGameObject obstacle = obstacles[i];

                    if (obstacle.GetData() == LogicDataTables.GetDeployAreaMarker())
                    {
                        if (area == null)
                        {
                            area = new LogicCompoundArea();
                        }

                        area.AddArea(obstacle.GetTileX(), obstacle.GetTileY(), obstacle.GetWidthInTiles(), obstacle.GetHeightInTiles());
                    }
                }

                if (area != null)
                {
                    LogicDeployArea deployArea = new LogicDeployArea(this);

                    deployArea.Init(area, true);
                    this.m_tileMaps[0].SetDeployArea(deployArea);
                }
            }
        }

        public void CharacterDeathEvent(LogicCharacter character)
        {
            LogicCharacterData data = character.GetCharacterData();

            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE || character.GetIsClonedUnit() || character.GetValue403())
            {
                return;
            }

            int team = character.GetHitpointComponent().GetTeam();
            LogicArrayList<LogicGameObject> spells = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.SPELL);

            for (int i = 0; i < spells.Size(); i++)
            {
                LogicSpell spell = (LogicSpell) spells[i];

                if (spell.IsDeployed() && !spell.GetHitsCompleted() && spell.GetTeam() == team)
                {
                    spell.CharacterDeathEvent(data);
                }
            }

            if (LogicGamePlayUtil.GetHousingSpace(data, character.GetUpgradeLevel()) > 0)
            {
                LogicArrayList<LogicGameObject> characters = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjects(LogicGameObjectType.CHARACTER);

                for (int i = 0; i < characters.Size(); i++)
                {
                    LogicCharacter otherCharacter = (LogicCharacter) characters[i];

                    if (otherCharacter != character && otherCharacter.GetHitpointComponent().GetTeam() == team)
                    {
                        otherCharacter.OtherCharacterDied(character);
                    }
                }
            }
        }

        public void ClearAreaIndices(int type)
        {
            this.m_areaIndices[type] = null;
        }

        public void UpdateAreaIndices(int type)
        {
            int width = this.m_levelWidth >> 9;
            int height = this.m_levelHeight >> 9;
            int[] indices = new int[width * height];
            LogicTileMap tileMap = this.m_tileMaps[this.m_currentStage];
            LogicArrayList<int> openTiles = new LogicArrayList<int>();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    LogicTile tile = tileMap.GetTile(x, y);

                    if (tile != null && tile.IsFullyNotPassable() && !tile.HasBuilding() && (!tile.IsJumpable() || type == 0 && !tile.IsJumpSpellActive()))
                    {
                        indices[x + width * y] = -1;
                    }
                }
            }

            int areaIndex = 1;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (indices[x + width * y] != 0)
                    {
                        continue;
                    }

                    indices[x + width * y] = areaIndex;
                    openTiles.Add(x + width * y);

                    while (openTiles.Size() > 0)
                    {
                        int openTile = openTiles[openTiles.Size() - 1];

                        openTiles.Remove(openTiles.Size() - 1);

                        int startX = LogicMath.Max(openTile % width - 1, 0);
                        int startY = LogicMath.Max(openTile / width - 1, 0);
                        int endX = LogicMath.Min(openTile % width + 1, width - 1);
                        int endY = LogicMath.Min(openTile / width + 1, height - 1);

                        for (int i = startX; i <= endX; i++)
                        {
                            for (int j = startY; j <= endY; j++)
                            {
                                if (indices[i + width * j] == 0)
                                {
                                    indices[i + width * j] = areaIndex;
                                    openTiles.Add(i + width * j);
                                }
                            }
                        }
                    }

                    areaIndex += 1;
                }
            }

            this.m_areaIndices[type] = indices;
        }

        public int GetAreaIndex(int type, int x, int y)
        {
            if (this.m_areaIndices[type] == null)
            {
                this.UpdateAreaIndices(type);
            }

            int width = this.m_levelWidth >> 9;

            if (x < 0 || y < 0 || width <= x || this.m_levelHeight >> 9 <= y)
            {
                return 1;
            }

            return this.m_areaIndices[type][x + width * y];
        }

        public virtual int GetEventPassLevel() => this.m_seasonPassManager.GetPassLevel();

        public virtual int CanClaimReward(LogicDataSlot reward, LogicLevel level, bool sell, bool checkAvailability)
            => LogicEventRewardTrackUtil.ValidateReward(reward, level, sell, checkAvailability);

        public virtual bool ClaimReward(int tierIndex, long progress, LogicEventRewardTrack track, LogicLevel level,
            bool sell, int rewardIndex, bool automatic)
            => LogicEventRewardTrackUtil.ClaimReward(tierIndex, progress, track, level, sell, rewardIndex);

        private readonly int[] m_menuFilters = new int[8];
        private readonly int[] m_menuSorting = new int[8];
        private readonly SortedDictionary<int, SortedDictionary<int, int>> m_clickableStates = new();
        private readonly LogicHashSet m_clickedLocations = new LogicHashSet();
        private int m_clickCount;

        public bool SetBuilderMenuSettings(int village, int menu, int filters, int sorting)
        {
            if ((uint) village > 1 || (uint) menu > 3 || filters < 0 || (uint) sorting > 11 || (sorting & 2) != 0)
                return false;
            int index = village * 4 + menu;
            this.m_menuFilters[index] = filters;
            this.m_menuSorting[index] = sorting;
            return true;
        }

        public void SetLeagueNotification(int value) => this.GetPlayerAvatar().SetLeagueChangeReason(value);
        public void SignUpForLeagueGroup() => this.GetGameListener()?.SignUpForLeagueGroup();
        public void StartLeagueGroupMatchmaking() => this.GetPlayerAvatar().GetChangeListener()?.StartLeagueGroupMatchmaking();
        public void StartLegendLeagueMatchmaking() => this.GetPlayerAvatar().GetChangeListener()?.StartLegendLeagueMatchmaking();
        public void LeagueAutoSignupChanged(bool enabled) => this.GetPlayerAvatar().GetChangeListener()?.LeagueAutoSignupChanged(enabled);
        public void ActionEmoteChanged(int slot, LogicEmoteData emote) => this.GetGameListener()?.ActionEmoteChanged(slot, emote);
        public void CollectionRequestSpedUp() => this.GetGameListener()?.CollectionRequestSpedUp();

        public bool HasSeasonalDefenseReset() => this.m_seasonalDefenseManager.HasReset();
        public bool IsSeasonalDefenseResetSeen() => this.m_seasonalDefenseManager.HasResetNotification();
        public void SetSeasonalDefenseResetSeen() => this.m_seasonalDefenseManager.DismissReset(true);
        public void ClearSeasonalDefenseResetSeen() => this.m_seasonalDefenseManager.DismissReset(false);

        private LogicCalendarEventVillageBackground FindScenery(LogicVillageBackgroundData scenery)
        {
            var events = this.GetCalendar().GetActiveCalendarEvents();
            for (int i = 0; i < events.Size(); i++)
                if (events[i] is LogicCalendarEventVillageBackground entry && entry.GetVillageBackground() == scenery)
                    return entry;
            return null;
        }

        public bool HasSceneryEvent(LogicVillageBackgroundData scenery) => this.FindScenery(scenery) != null;

        internal LogicSceneryEvent GetSceneryEvent(LogicVillageBackgroundData scenery, int itemId)
        {
            if (scenery.IsEnableByCalendar())
                return this.FindScenery(scenery)?.FindClickable(itemId);
            var table = LogicDataTables.GetTable(LogicDataType.SCENERY_CLICKABLE);
            for (int i = 0; i < scenery.GetArraySize("Clickables"); i++)
            {
                string name = scenery.GetClickables(i);
                if (!string.IsNullOrEmpty(name) && table.GetDataByName(name, scenery) is LogicSceneryClickableData data)
                {
                    var entry = new LogicSceneryEvent(data, null);
                    if (entry.HasItem(itemId))
                        return entry;
                }
            }
            return null;
        }

        public void SetSceneryEventProgress(int sceneryId, int itemId, int step)
        {
            if (!this.m_clickableStates.TryGetValue(sceneryId, out var items))
                this.m_clickableStates[sceneryId] = items = new SortedDictionary<int, int>();
            items[itemId] = step;
        }

        public void InteractWithSceneryEvent(int itemId)
        {
            if (this.m_clickedLocations.Add(itemId))
            {
                this.m_clickCount++;
                this.GetGameListener()?.SceneryItemInteracted();
            }
        }

        private void LoadHomeSettings(LogicJSONObject json)
        {
            var menu = json.GetJSONObject("builder_menu_settings");
            var filters = menu?.GetJSONArray("filters");
            var sorting = menu?.GetJSONArray("sorting");
            for (int i = 0; i < 8; i++)
            {
                int filter = i < (filters?.Size() ?? 0) ? filters.GetJSONNumber(i)?.GetIntValue() ?? 0 : 0;
                int sort = i < (sorting?.Size() ?? 0) ? sorting.GetJSONNumber(i)?.GetIntValue() ?? 0 : 0;
                this.SetBuilderMenuSettings(i >> 2, i & 3, filter, sort);
            }
            this.m_clickableStates.Clear();
            var states = json.GetJSONObject("scenery_clickables_states");
            for (int i = 0; i < (states?.GetObjectCount() ?? 0); i++)
            {
                string key = states.GetKey(i);
                if (!int.TryParse(key, out int scenery) || states.GetJSONObject(key) is not LogicJSONObject items)
                    continue;
                for (int j = 0; j < items.GetObjectCount(); j++)
                {
                    string id = items.GetKey(j);
                    if (int.TryParse(id, out int item) && items.GetJSONNumber(id) is LogicJSONNumber value)
                        this.SetSceneryEventProgress(scenery, item, value.GetIntValue());
                }
            }
            var counters = json.GetJSONObject("scenery_clickable_counters");
            this.m_clickCount = counters?.GetJSONNumber("count")?.GetIntValue() ?? 0;
            this.m_clickedLocations.Clear();
            var locations = counters?.GetJSONArray("clickedLocations");
            for (int i = 0; i < (locations?.Size() ?? 0); i++)
                if (locations.GetJSONNumber(i) is LogicJSONNumber location)
                    this.m_clickedLocations.Add(location.GetIntValue());
        }

        private void SaveHomeSettings(LogicJSONObject json)
        {
            var menu = new LogicJSONObject();
            var filters = new LogicJSONArray(8);
            var sorting = new LogicJSONArray(8);
            for (int i = 0; i < 8; i++)
            {
                filters.Add(new LogicJSONNumber(this.m_menuFilters[i]));
                sorting.Add(new LogicJSONNumber(this.m_menuSorting[i]));
            }
            menu.Put("filters", filters);
            menu.Put("sorting", sorting);
            json.Put("builder_menu_settings", menu);
            var states = new LogicJSONObject();
            foreach (var scenery in this.m_clickableStates)
            {
                var items = new LogicJSONObject();
                foreach (var item in scenery.Value)
                    items.Put(item.Key.ToString(), new LogicJSONNumber(item.Value));
                states.Put(scenery.Key.ToString(), items);
            }
            json.Put("scenery_clickables_states", states);
            var counters = new LogicJSONObject();
            counters.Put("count", new LogicJSONNumber(this.m_clickCount));
            var locations = new LogicJSONArray();
            for (int i = 0; i < this.m_clickedLocations.Size(); i++)
                locations.Add(new LogicJSONNumber(this.m_clickedLocations[i]));
            counters.Put("clickedLocations", locations);
            json.Put("scenery_clickable_counters", counters);
        }

        public bool IsMiniLevelUnlocked()
        {
            if (this.m_miniLevelManager.GetMiniLevelCount() > 0 || this.m_seasonalDefenseManager.GetUpgradeCount() > 0 ||
                this.GetHomeOwnerAvatar().GetResourceCount(LogicDataTables.GetResourceByName("SparkyStone", null)) > 0)
                return true;
            int townHall = this.GetTownHallLevel(0);
            var table = LogicDataTables.GetTable(LogicDataType.MINI_LEVEL);
            for (int i = 0; i < table.GetItemCount(); i++)
                if (((LogicMiniLevelData) table.GetItemAt(i)).GetRequiredTownHallLevel() <= townHall)
                    return true;
            return false;
        }
    }
}
