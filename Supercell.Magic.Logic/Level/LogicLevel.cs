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

        public const int LAYOUT_COUNT = 13;
        public const int ARMY_PRESET_COUNT = 7;
        public const int SAVED_ARMY_LOADOUT_COUNT = 8;
        public const int BUILDER_BASE_BACKGROUND_COUNT = 2;

        private readonly LogicTime m_time;
        private LogicGameMode m_gameMode;
        private LogicClientHome m_home;
        private LogicAvatar m_homeOwnerAvatar;
        private LogicAvatar m_visitorAvatar;
        private readonly LogicTileMap[] m_tileMaps;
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
        private LogicBattleLog m_battleLog;
        private LogicArrayList<LogicBattleLog> m_value1352; // stacked battle logs
        private LogicArrayList<LogicJSONObject> m_value1376; // remaining maps of the Builder Base trainer
        private LogicGameListener m_gameListener;
        private LogicJSONObject m_levelJSON;

        private readonly LogicArrayList<int> m_layoutState;
        private readonly LogicArrayList<int> m_layoutCooldown;
        private readonly LogicArrayList<int> m_layoutDisabledUntil; // The time until which a district cannot use the layout.
        private readonly LogicArrayList<int> m_layoutStateVillage2;
        private readonly LogicArrayList<string> m_armyNames;
        private readonly LogicArrayList<LogicArrayList<LogicDataSlot>> m_armyPresets;
        private readonly LogicSuperLicencesManager m_superLicencesManager;
        private readonly LogicIntermediateStorageManager m_intermediateStorageManager;
        private readonly LogicConsumableManager m_consumableManager;
        private readonly LogicForge m_forge;
        private readonly LogicUpgradeTaskManager m_upgradeTaskManager;
        private readonly LogicVillagerApprenticeManager m_villagerApprenticeManager;
        private readonly LogicReengagementManager m_reengagementManager;
        private readonly LogicDailyLoginManager m_dailyLoginManager;
        private LogicArrayList<LogicHeroData> m_placedHeroData;
        private LogicArrayList<LogicCharacter> m_placedHero;
        private LogicArrayList<LogicDataSlot> m_unplacedBuildings;

        private readonly LogicBitList m_npcMapsSeen;
        private readonly Dictionary<int, int> m_storedDecos = new Dictionary<int, int>();
        private readonly LogicArrayList<LogicDataSlot> m_upgradesCompletedAway = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<int> m_resourceFestBuildingTypes = new LogicArrayList<int>();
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
        /// <summary>Temporary units that were available the last time and are not any more.</summary>
        private readonly LogicArrayList<LogicData> m_value1272 = new LogicArrayList<LogicData>();
        private LogicArrayList<LogicUnitSlot> m_legendLeagueClanCastleUnits;
        private LogicArrayList<LogicUnitSlot> m_friendlyChallengeClanCastleUnits;
        private readonly LogicArmyLoadout m_activeArmyLoadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_ACTIVE);
        private LogicArmyLoadout m_friendlyArmyLoadout = new LogicArmyLoadout(LogicArmyLoadout.TYPE_FRIENDLY);
        private readonly LogicArrayList<LogicArmyLoadout> m_savedArmyLoadouts = new LogicArrayList<LogicArmyLoadout>(LogicLevel.SAVED_ARMY_LOADOUT_COUNT);

        private LogicArrayList<int> m_newShopBuildings;
        private LogicArrayList<int> m_newShopTraps;
        private LogicArrayList<int> m_newShopDecos;


        private int m_currentVillageType;
        private int m_warLayout;
        private int m_activeLayout;
        private int m_activeLayoutVillage2;
        private int m_defensiveLayout;
        private int m_unlockedGemLayoutCount;
        private int m_homeOwnerLeagueType;
        private int m_lastLeagueRank;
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
        private bool m_value456; // the client knows about the shield of this battle
        private int m_value736; // stars of the best attack before this one in a clan war
        private int m_warType;
        private LogicNpcData m_npcData;
        private int m_maxUnlockedStage;
        private int m_currentStage;
        private LogicCapitalDistrictData m_value1296; // the district of the Clan Capital
        private LogicArrayList<LogicVillageBackgroundData> m_npcReplaySceneries; // per stage: how the village of the trainer looks in a replay
        private AllianceCapitalInfo m_capitalInfo;
        private AllianceCapitalHouseInfo m_capitalHouseInfo;
        private int m_numCapitalUpgrades; // the levels of all buildings and traps of the district
        private int m_totalCapitalLoot;
        private bool m_loadState; // The district comes from an earlier attack.
        private bool m_value472;
        private int m_value944;
        private int m_stage;
        internal int m_lastPlayed;
        private int m_nextTownHallBoostLevel;
        private int m_lastNameChange;
        private int m_creatorExpiration;
        private int m_lastAdvisedPrivacy;
        private int m_sceneryRandomMode;

        private bool m_helpOpened;
        private bool m_warBase;
        private bool m_editModeShown;
        private bool m_npcVillage;
        private bool m_shadow;
        private bool m_value1216; // an attack with a borrowed army and no clock (attack type 2 of loadDirectAttackState)
        private LogicTimer m_value1224; // until reinforcements for the borrowed army arrive
        private bool m_battleStarted;
        private bool m_battleEndPending;
        private bool m_value471;
        private bool m_value666;
        private bool m_value1184; // the player wants to see the deploy steps
        private bool m_arrangedWarBase;
        private bool m_value923; // debug: no unit loses hitpoints and the clock stands still
        private bool m_lastLeagueShuffle;
        private bool m_value921;
        private bool m_value922;
        private bool m_layoutEditShownErase;
        private bool m_readyForAttack;
        private bool m_shopPersonalisation;
        private bool m_parentalConsent;
        private bool m_resourceFestActive;
        private bool m_enableHeroesWhileUpgrading;
        private bool m_autoTrain = true;
        private bool m_migratedArmyLoadouts;

        // The home came from a battle snapshot.
        private bool m_value920;

        private bool m_feedbackTownHallDestroyed;
        private bool m_feedbackDestruction25;
        private bool m_feedbackDestruction50;
        private bool m_feedbackDestruction75;

        private string m_warTroopRequestMessage;
        private string m_troopRequestMessage;
        private string m_creatorTag = string.Empty;
        private readonly int[][] m_areaIndices = new int[2][]; // per tile the number of the area it belongs to; the second one is for units that jump over walls

        private LogicArrayList<LogicDataSlot> m_requiredReinforcements = new LogicArrayList<LogicDataSlot>();
        private bool m_requiredReinforcementsMax;
        private int m_value1392;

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
            this.m_intermediateStorageManager = new LogicIntermediateStorageManager(this);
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
                this.m_tileMaps[i].GetPathFinder().SetValue18(true);
            }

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

        /// <summary>The event resource that the attack has taken from the buildings.</summary>
        public int GetValue1392()
        {
            return this.m_value1392;
        }

        public void SetValue1392(int value)
        {
            this.m_value1392 = value;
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

        public bool GetValue923()
        {
            return this.m_value923;
        }

        public void SetValue923(bool state)
        {
            this.m_value923 = state;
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

        public int GetValue736()
        {
            return this.m_value736;
        }

        public void SetValue736(int stars)
        {
            this.m_value736 = stars;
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

        /// <summary>The player can watch an attack with the army of a trainer again.</summary>
        public bool RecordNpcReplay()
        {
            return (this.m_matchType == 12 || this.m_matchType == 2) && LogicNpcAvatar.GetTrainerAvatar(this.m_homeOwnerAvatar) != null;
        }

        /// <summary>v17.360.13 LogicLevel::isNpcReplay (0x100BB4CE0)</summary>
        public bool IsNpcReplay()
        {
            return this.m_matchType == 2 && this.GetState() == 5;
        }

        /// <summary>The player is in their own home. v17.360.13 LogicLevel::isInHomeState (0x100BA05A8).</summary>
        public bool IsInHomeState()
        {
            return this.GetState() == 1 || this.GetState() == 4 && (this.m_gameMode.GetVisitType() == 7 || this.m_gameMode.GetVisitType() == 9);
        }

        /// <summary>A visitor of the own Clan Capital, who only looks at it. v17.360.13 LogicLevel::isCapitalScout (0x100BA09B4).</summary>
        public bool IsCapitalScout()
        {
            return this.GetState() == 4 && (this.m_gameMode.GetVisitType() == 10 || this.m_gameMode.GetVisitType() == 11);
        }

        /// <summary>v17.360.13 LogicLevel::allowLayoutChanges (0x100BBC4A0).</summary>
        /// <param name="value">Whether the change is allowed on a district that is shown without its layout editor.</param>
        public bool AllowLayoutChanges(bool value)
        {
            if (this.GetState() == 4 && this.m_value1296 != null)
            {
                return this.m_gameMode.GetVisitType() == 9 || this.m_gameMode.GetVisitType() == 7 && value;
            }

            return this.GetState() == 1;
        }

        /// <summary>The layout that is shown, and the war layout of a war base. v17.360.13 LogicLevel::isActiveLayout (0x100BBC4F0).</summary>
        public bool IsActiveLayout(int layoutId)
        {
            return this.GetActiveLayout(this.m_currentVillageType) == layoutId || this.m_currentVillageType == 0 && this.m_value1296 == null && this.m_warBase && this.m_warLayout == layoutId;
        }

        /// <summary>The buildings of a special event fight in this battle. v17.360.13 LogicLevel::getAllowSpecialBuildings (0x100BBCDC8).</summary>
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

        /// <summary>Part of LogicLevel::setHome (0x100BA3E34): the replay of a battle against a trainer has a player as the owner and says itself which map it is played on.</summary>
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

        /// <summary>The units the clan is asked to fill the castle with.</summary>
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

        /// <summary>The boost of the builders as it was at the start of the sub tick.</summary>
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

        /// <summary>The layout that is in use now. 7 is the one for friendly wars.</summary>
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
            // v17.360.13 LogicLevel::setLayoutCooldown (0x100BBAB4C)
            if (this.m_value1296 != null)
            {
                this.m_layoutDisabledUntil[layout] = layout == sourceLayout ? this.GetEndOfCapitalRaid() : this.m_layoutDisabledUntil[sourceLayout];
                return;
            }

            if (this.m_homeOwnerAvatar != null && this.m_currentVillageType == 0 && (layout & 0xFFFFFFFE) != 6 && layout != 12)
            {
                LogicGlobals globals = LogicDataTables.GetGlobals();

                if (this.m_homeOwnerAvatar.GetTownHallLevel() >= globals.GetChallengeBaseCooldownEnabledTownHall())
                {
                    this.m_layoutCooldown[layout] = layout == sourceLayout ? 15 * globals.GetChallengeBaseSaveCooldown() : this.m_layoutCooldown[sourceLayout] / 15 * 15;
                }
            }
        }

        /// <summary>0 without a raid.</summary>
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

        /// <summary>Layouts 8 to 11 are bought with gems.</summary>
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

        /// <summary>The layout the builder base defends with; the same as the active one unless the player chose another.</summary>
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

            if (this.m_value1296 != null)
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

        public void SaveLayout(int inputLayoutId, int outputLayoutId)
        {
            LogicArrayList<LogicComponent> layoutComponents = this.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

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

            return cnt < (this.m_value1296 != null ? 150 : 80);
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

        /// <summary>v17.360.13 LogicLevel::getStoredDecorationCount (0x100BB30D0)</summary>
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

        /// <summary>v17.360.13 LogicLevel::getLegacyStoredDecorationCount (0x100BB2EF8)</summary>
        public int GetLegacyStoredDecorationCount(LogicDecoData data)
        {
            return this.m_storedDecos.TryGetValue(data.GetInstanceID(), out int count) ? count : 0;
        }

        /// <summary>v17.360.13 LogicLevel::moveAllDecosToLegacyStorage (0x100BB4B50)</summary>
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

        public bool GetValue920()
        {
            return this.m_value920;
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

            return this.m_npcVillage || this.m_value1296 != null ? this.m_levelWidth >> 9 : LogicLevel.TILEMAP_SIZE_X;
        }

        public int GetHeightInTiles(int villageType)
        {
            if (villageType == 1)
            {
                return LogicLevel.VILLAGE2_TILEMAP_SIZE_Y;
            }

            return this.m_npcVillage || this.m_value1296 != null ? this.m_levelHeight >> 9 : LogicLevel.TILEMAP_SIZE_Y;
        }

        /// <summary>Whether the home was saved before the Builder Base had stages.</summary>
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

        /// <param name="byPlayer">no further stage follows, even after a complete destruction</param>
        public void EndBattle(bool byPlayer)
        {
            this.m_battleEndPending = true;
            this.m_value666 = byPlayer;

            if (LogicDataTables.GetGlobals().UseDeployStep3StarsWarningPopup() && this.m_npcVillage && this.m_value1184 && this.m_npcData.GetNpcType() != LogicNpcData.TYPE_CHALLENGE &&
                this.m_npcData.GetDeployStepCount() >= 1 && this.m_battleLog.GetStars() == 3)
            {
                this.m_battleEndPending = false;
                this.m_value471 = true;
            }

            this.GetGameObjectManager().ClearRecalledUnits();
        }

        /// <summary>The battle is won with the help of deploy steps and the player still has to say how to go on.</summary>
        public bool GetValue471()
        {
            return this.m_value471;
        }

        public void EndNpcTutorial()
        {
            // v17.360.13 LogicLevel::endNpcTutorial (0x100BB2770)
            if (this.m_value471)
            {
                this.m_battleEndPending = true;
                this.m_value471 = false;
            }
        }

        public bool GetValue666()
        {
            return this.m_value666;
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

        /// <summary>Drops the units of a finished event from the saved armies.</summary>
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
            // v17.360.13 LogicLevel::getArmyLoadout (0x100BB68E8). 4 to 7 are saved armies that came from elsewhere.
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

        /// <summary>Takes over the units and heroes of the loadout. The clan castle can keep what it had.</summary>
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

        /// <summary>The clan castle troops of the loadout become the troops that the player asks the clan for.</summary>
        public void SetRequiredReinforcementsFromLoadout(LogicArmyLoadout loadout)
        {
            this.m_requiredReinforcements = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                LogicClanCastleArmySlot slot = loadout.GetClanCastleSlotAt(i);
                this.m_requiredReinforcements.Add(new LogicDataSlot(slot.GetCombatItemData(), slot.GetCount()));
            }
        }

        /// <summary>Drops from the loadout what the home cannot use, and cuts what does not fit.</summary>
        /// <param name="flags">
        ///     What to allow anyway. 2: units without building or licence. 4: more heroes than hero slots. 8: locked heroes, items and pets.
        ///     16: units of an event that does not run. 32: any number of troops and siege machines. 64: do not move locked heroes to the end.
        /// </param>
        public void ValidateArmyLoadout(LogicArmyLoadout loadout, int flags)
        {
            // v17.360.13 LogicLevel::validateArmyLoadout (0x100BB6DA0)
            this.ValidateArmyHeroesLoadout(loadout, flags);
            this.ValidateArmyUnitsLoadout(loadout, flags);
            this.ValidateArmyCCLoadout(loadout, flags);
        }

        public void ValidateArmyHeroesLoadout(LogicArmyLoadout loadout, int flags)
        {
            // v17.360.13 LogicLevel::validateArmyHeroesLoadout (0x100BB73F0)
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

        /// <summary>One place for each hero slot of the hall.</summary>
        private void FillHeroesToArmyPresets(LogicArmyLoadout loadout, int flags)
        {
            // v17.360.13 LogicLevel::fillHeroesToArmyPresets (0x100BB5770)
            int count = this.m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent()?.GetNumHeroSlots() ?? 0;

            if (count == 0)
            {
                count = this.m_homeOwnerAvatar.GetHomeVillageHeroLineUp().Size();
            }

            if ((flags & 4) != 0)
            {
                count = LogicMath.Max(count, loadout.GetSlotsCount(LogicArmySlotType.HERO));
            }

            LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();

            for (int i = 0; i < count; i++)
            {
                slots.Add(i < loadout.GetSlotsCount(LogicArmySlotType.HERO) ? loadout.GetHeroSlotAt(i) : new LogicHeroArmySlot());
            }

            loadout.SetSlots(LogicArmySlotType.HERO, slots);
        }

        /// <summary>Places without a usable item get the items that the hero starts with.</summary>
        private LogicArrayList<LogicData> ValidateHeroItemsAndFallbackToDefaultItems(int flags, LogicHeroArmySlot slot)
        {
            // v17.360.13 LogicLevel::validateHeroItemsAndFallbackToDefaultItems (0x100BB8AD8)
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
            // v17.360.13 LogicLevel::validateHeroPetsAndReplaceWithAvailable (0x100BB90A4). No other pet takes the free place.
            for (int i = 0; i < slots.Size(); i++)
            {
                LogicHeroArmySlot slot = (LogicHeroArmySlot) slots[i];
                LogicPetData pet = slot.GetPetData();

                if (pet != null && (flags & 8) == 0 && pet.GetRequiredLaboratoryLevel(0) > this.m_homeOwnerAvatar.GetPetShopLevel())
                {
                    slot.TrySetPetData(null);
                }
            }
        }

        public void ValidateArmyUnitsLoadout(LogicArmyLoadout loadout, int flags)
        {
            // v17.360.13 LogicLevel::validateArmyUnitsLoadout (0x100BB7C50)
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

                int count = LogicMath.Min(slot.GetCount(), freeCapacity / data.GetHousingSpace());

                if (count > 0)
                {
                    slots.Add(LogicArmySlot.TryCreate(slotType, data, count, 0));
                    freeCapacity -= slot.GetCount() * data.GetHousingSpace();
                }
            }

            loadout.SetSlots(slotType, slots);
        }

        private bool IsValidArmyUnit(int slotType, LogicCombatItemData data, int flags)
        {
            if (data.GetVillageType() != 0 || (flags & 16) == 0 && !this.GetCalendar().IsProductionEnabled(data))
            {
                return false;
            }

            bool needsLicence = slotType == LogicArmySlotType.SPELL || (flags & 2) == 0;

            // The player can plan an army with a super troop before the licence is bought.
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
                   (slotType == LogicArmySlotType.SIEGE || this.m_value1272.IndexOf(data) == -1);
        }

        public void ValidateArmyCCLoadout(LogicArmyLoadout loadout, int flags)
        {
            // v17.360.13 LogicLevel::validateArmyCCLoadout (0x100BB8508)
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

                if (data == null || (flags & 16) == 0 && !this.GetCalendar().IsProductionEnabled(data))
                {
                    continue;
                }

                if ((flags & 2) == 0 && (data.GetVillageType() != 0 || data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()) ||
                                         data.IsEnabledBySuperLicence() && !LogicSuperLicenceData.FindLicenceGivingItem(data).IsEnabled(this.GetCalendar())))
                {
                    continue;
                }

                int queueType = data.GetProductionQueueType();
                int count = slot.GetCount();

                if ((flags & 32) == 0)
                {
                    count = LogicMath.Min(count, freeCapacity[queueType] / data.GetHousingSpace());
                    freeCapacity[queueType] -= slot.GetCount() * data.GetHousingSpace();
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

        /// <summary>Makes the ready units and the attacking heroes those of the active army.</summary>
        public void ApplyActiveArmyLoadout(bool loading)
        {
            // v17.360.13 LogicLevel::applyActiveArmyLoadout (0x100BB0100)
            if (this.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                this.ValidateArmyLoadout(this.m_activeArmyLoadout, 0);
                this.ApplyActiveArmyLoadoutToUnits();
                this.ApplyActiveArmyLoadoutToHeroes(loading);
                this.ApplyRequiredReinforcementsToActiveLoadout();
            }
        }

        public void ApplyActiveArmyLoadoutToUnits()
        {
            // v17.360.13 LogicLevel::applyActiveArmyLoadoutToUnits (0x100BB6DF4)
            this.ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            this.ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            this.ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
        }

        /// <summary>Units need no training: the army camps take over the units of the loadout at once.</summary>
        public void ApplyActiveArmyLoadoutToUnits(int combatItemType)
        {
            // v17.360.13 LogicLevel::applyActiveArmyLoadoutToUnits (0x100BB9384)
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicArrayList<LogicDataSlot> units = playerAvatar.GetCombatItemCount(combatItemType);
            LogicArrayList<LogicDataSlot> newUnits = new LogicArrayList<LogicDataSlot>();
            int slotType = LogicArmySlotType.GetUnitSlotType(combatItemType);

            playerAvatar.SetActiveArmyLoadoutType(this.m_activeArmyLoadout.GetLoadoutType());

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
                    playerAvatar.CommodityCountChangeHelper(0, data, delta);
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
                int delta = slot.GetCount() - playerAvatar.GetUnitCount(slot.GetCombatItemData());

                if (delta != 0 && this.m_superLicencesManager.IsAllowed(slot.GetCombatItemData()))
                {
                    playerAvatar.CommodityCountChangeHelper(0, slot.GetCombatItemData(), delta);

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
            // v17.360.13 LogicLevel::applyActiveArmyLoadoutToHeroes (0x100BB6E2C)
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
            // v17.360.13 LogicLevel::applyFriendlyArmyLoadoutToHeroes (0x100BB9920)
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

                // The challenge changes the mode for one battle only.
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

        /// <summary>The heroes of the loadout attack, with its pets and items.</summary>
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

        /// <summary>The army for friendly challenges is kept as a list of units on the avatar.</summary>
        public void ApplyFriendlyArmyLoadoutToUnits()
        {
            // v17.360.13 LogicLevel::applyFriendlyArmyLoadoutToUnits (0x100BB02A4)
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

        /// <summary>The troops of a friendly challenge have the highest level that the clan castle takes.</summary>
        public void RefreshFriendlyArmyClanCastleUnits()
        {
            // v17.360.13 LogicLevel::refreshFriendlyArmyClanCastleUnits (0x100BB01A4)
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

        /// <summary>Shows in the active army what the player asks the clan for.</summary>
        public void ApplyRequiredReinforcementsToActiveLoadout()
        {
            // v17.360.13 LogicLevel::applyRequiredReinforcementsToActiveLoadout (0x100BB7308)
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

        /// <summary>A new hero slot of the hall gives each army one more place.</summary>
        public void FixNewHeroSlotsToPresetArmyLoadouts()
        {
            // v17.360.13 LogicLevel::fixNewHeroSlotsToPresetArmyLoadouts (0x100BB985C)
            for (int i = 0; i < this.m_savedArmyLoadouts.Size(); i++)
            {
                this.FillHeroesToArmyPresets(this.m_savedArmyLoadouts[i], -1);
            }

            this.FillHeroesToArmyPresets(this.m_friendlyArmyLoadout, 0);
        }

        /// <summary>The attacking heroes with their pets and items, for a loadout that has no heroes.</summary>
        private void FillActiveHeroesToArmyLoadout(LogicArmyLoadout loadout)
        {
            // v17.360.13 LogicLevel::fillActiveHeroesToArmyLoadout (0x100BB501C)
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

            for (int i = 0; i < heroTavernComponent.GetNumHeroSlots(); i++)
            {
                LogicHeroData hero = heroTavernComponent.GetHeroFromAttackingLineUp(i);
                LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();

                if (hero != null)
                {
                    this.m_homeOwnerAvatar.AddEquippedCharacterItems(hero, items);
                }

                loadout.GetSlots(LogicArmySlotType.HERO).Add(hero != null
                                                                 ? new LogicHeroArmySlot(hero, this.m_homeOwnerAvatar.GetPet(hero, false), items,
                                                                                         this.m_homeOwnerAvatar.GetHeroMode(hero))
                                                                 : new LogicHeroArmySlot());
            }
        }

        /// <summary>Homes from before the army loadouts keep their attacking heroes in every army.</summary>
        private void MigrateHeroesToArmyLoadout()
        {
            // v17.360.13 LogicLevel::migrateHeroesToArmyLoadout (0x100BAEB3C)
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

        /// <summary>Homes from before the army loadouts: the trained units and the saved armies become loadouts.</summary>
        private void MigrateUnitsToArmyLoadout()
        {
            // v17.360.13 LogicLevel::migrateUnitsToArmyLoadout (0x100BAEF44)
            if (this.m_gameMode.GetState() != 1 || this.m_homeOwnerAvatar == null || !this.m_homeOwnerAvatar.IsClientAvatar() || this.m_migratedArmyLoadouts ||
                !this.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return;
            }

            this.m_migratedArmyLoadouts = true;
            this.m_gameObjectManagers[0].GetUnitProduction().SpeedUp();

            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            int minHousing = 70 * this.m_gameObjectManagers[this.m_currentVillageType].GetComponentManager().GetTotalMaxHousing(0) / 100;

            if (playerAvatar.GetUnitsTotalCapacity() < minHousing && this.GetPreviousArmyTotalHousingCount() > minHousing)
            {
                this.CopyPreviousArmyToCurrent();
            }

            LogicArrayList<LogicDataSlot> friendlyUnits = playerAvatar.GetPresetUnitList(1);
            LogicLevel.SetArmyLoadoutUnits(this.m_friendlyArmyLoadout, friendlyUnits);

            for (int i = 0; i <= LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE; i++)
            {
                if (i == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                {
                    continue;
                }

                LogicArrayList<LogicDataSlot> units = playerAvatar.GetCombatItemCount(i);
                LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();
                int slotType = LogicArmySlotType.GetUnitSlotType(i);

                for (int j = 0; j < units.Size(); j++)
                {
                    LogicArmySlot slot = LogicArmySlot.TryCreate(slotType, (LogicCombatItemData) units[j].GetData(), units[j].GetCount(), 0);

                    if (slot != null && slot.GetCount() != 0)
                    {
                        slots.Add(slot);
                    }
                }

                this.m_activeArmyLoadout.SetSlots(slotType, slots);

                if (friendlyUnits.Size() == 0)
                {
                    this.m_friendlyArmyLoadout.SetSlots(slotType, slots);
                }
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
            for (int i = 0; i < LogicArmySlotType.CLAN_CASTLE; i++)
            {
                loadout.ClearSlots(i);
            }

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();
                int slotType = LogicArmySlotType.GetUnitSlotType(data.GetProductionQueueType());
                LogicArmySlot slot = LogicArmySlot.TryCreate(slotType, data, units[i].GetCount(), 0);

                if (slot != null)
                {
                    loadout.GetSlots(slotType).Add(slot);
                }
            }
        }

        /// <summary>The housing of the last army that every home can make, without event and super troops.</summary>
        public int GetPreviousArmyTotalHousingCount()
        {
            // v17.360.13 LogicLevel::getPreviousArmyTotalHousingCount (0x100BB5B58)
            LogicArrayList<LogicDataSlot> units = this.GetPlayerAvatar().GetPresetUnitList(0);
            int housing = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();

                if (data.GetDataType() == LogicDataType.CHARACTER && data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
                    !data.IsEnableByCalendar() && !data.IsEnabledBySuperLicence() && data.IsProductionEnabled())
                {
                    housing += data.GetHousingSpace() * units[i].GetCount();
                }
            }

            return housing;
        }

        public void CopyPreviousArmyToCurrent()
        {
            // v17.360.13 LogicLevel::copyPreviousArmyToCurrent (0x100BB5C48)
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

        /// <summary>Every hero wears an item in each of its places. New heroes get the items that they start with.</summary>
        private void MigrateHeroesGears()
        {
            // v17.360.13 LogicLevel::migrateHeroesGears (0x100BACE18)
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
            // v17.360.13 LogicLevel::fillCharacterItemsWithDefault (0x100BB4E8C)
            LogicClientAvatar playerAvatar = this.GetPlayerAvatar();
            LogicAvatarChangeListener listener = playerAvatar.GetChangeListener();

            for (int i = 0; i < hero.GetItemSlotCount(); i++)
            {
                LogicCharacterItemData item = (LogicCharacterItemData) hero.GetDefaultItems()[i];
                int upgradeLevel = LogicMath.Max(0, hero.GetMigrationGearLevel(playerAvatar.GetUnitUpgradeLevel(hero)));

                playerAvatar.SetCharacterItemEquippedCharacter(item, hero);
                playerAvatar.SetCharacterItemEquippedSlot(item, i);
                playerAvatar.SetCharacterItemUpgradeLevel(item, upgradeLevel);
                listener.CommodityCountChanged(1, item, upgradeLevel);
                listener.CommodityCountChanged(2, item, hero.GetGlobalID());
                listener.CommodityCountChanged(3, item, i);
            }
        }

        /// <summary>Takes away the clan troops that the clan castle has no room for.</summary>
        private void CleanupExcessAllianceUnits()
        {
            // v17.360.13 LogicLevel::cleanupExcessAllianceUnits (0x100BAD0F8)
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
                int queueType = data.GetProductionQueueType();
                int maxCount = freeCapacity[queueType] / data.GetHousingSpace();

                while (units[i].GetCount() > maxCount)
                {
                    playerAvatar.RemoveAllianceUnit(data, units[i].GetLevel());
                    playerAvatar.GetChangeListener().AllianceUnitRemoved(data, units[i].GetLevel());
                }

                freeCapacity[queueType] -= units[i].GetCount() * data.GetHousingSpace();
            }
        }

        /// <summary>Without training the training potions are worth nothing. The player gets gems for them.</summary>
        private void CleanupExcessBoosters()
        {
            // v17.360.13 LogicLevel::cleanupExcessBoosters (0x100BAD2D0)
            if (this.m_gameMode.GetState() != 1 || !this.GetLiveGlobalManager().IsArmyLoadoutsEnabled() || this.m_homeOwnerAvatar == null ||
                !this.m_homeOwnerAvatar.IsClientAvatar())
            {
                return;
            }

            LogicBoosterData booster = LogicDataTables.GetBoosterByName("BoostProduction", null);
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

        public LogicIntermediateStorageManager GetIntermediateStorageManager()
        {
            return this.m_intermediateStorageManager;
        }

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

        /// <summary>The home has a layout for friendly wars.</summary>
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

        /// <summary>The attacker of a clan war, the Legend League or a raid gets the hidden towers and the traps when the attack starts.</summary>
        public void StripAndStoreHiddenObjects()
        {
            if (this.m_matchType != 5 && this.m_matchType != 10 && this.m_matchType != 13)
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

        /// <summary>Puts back what StripAndStoreHiddenObjects took out. The defending units walk around it from now on.</summary>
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

            for (int i = 0; i < buildings.Size(); i++)
            {
                buildings[i].GetHeroBaseComponent()?.RefreshPatrolPath();
                buildings[i].GetBunkerComponent()?.RefreshPatrolPath();
                buildings[i].GetDefenceUnitProduction()?.RefreshPatrolPath();
            }

            LogicArrayList<LogicGameObject> heroFlags = gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG);

            for (int i = 0; i < heroFlags.Size(); i++)
            {
                ((LogicHeroFlag) heroFlags[i]).RefreshPatrolPath();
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

        /// <summary>Whether the player has seen the practice map, which opens with its town hall. v17.360.13 LogicLevel::setNpcUnlockSeen (0x100BB2CFC).</summary>
        public bool SetNpcUnlockSeen(LogicNpcData data)
        {
            if (data.GetNpcType() != LogicNpcData.TYPE_TUTORIAL || data.GetTutorialUnlockTownHallLevel() > this.GetTownHallLevel(0) + 1)
            {
                return false;
            }

            this.m_npcMapsSeen.Set(data.GetInstanceID(), true);
            return true;
        }

        /// <summary>v17.360.13 LogicLevel::isNpcUnlockSeen (0x100BB2C90)</summary>
        public bool IsNpcUnlockSeen(LogicNpcData data)
        {
            return data.GetNpcType() != LogicNpcData.TYPE_TUTORIAL || this.m_npcMapsSeen.Get(data.GetInstanceID());
        }

        /// <summary>v17.360.13 LogicLevel::setSupportedCreator (0x100BB4B24)</summary>
        public void SetSupportedCreator(string tag, int expiration)
        {
            this.m_creatorTag = tag;
            this.m_creatorExpiration = expiration;
        }

        /// <summary>v17.360.13 LogicLevel::hasCurrentSupportedCreator (0x100BB4AD4)</summary>
        public bool HasCurrentSupportedCreator()
        {
            return this.m_gameMode.GetCurrentTime() < this.m_creatorExpiration && this.m_creatorTag.Length != 0;
        }

        /// <summary>Remembers an upgrade that finished while the owner was not in the village. v17.360.13 LogicLevel::upgradeCompleted (0x100BBBE78).</summary>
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

        public bool GetValue1216()
        {
            return this.m_value1216;
        }

        public void SetValue1216(bool value)
        {
            this.m_value1216 = value;
        }

        /// <summary>The seconds that the data of a goblin village gives for the attack, 0 for any other village.</summary>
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

        /// <summary>The master builder of the Builder Base does the gear ups of the village. v17.360.13 LogicLevel::allocateGearUpWorker (0x100BA2578).</summary>
        public void AllocateGearUpWorker(LogicGameObject gameObject)
        {
            this.m_workerManagers[1].AllocateWorker(gameObject, true);
        }

        /// <summary>v17.360.13 LogicLevel::deallocateGearUpWorker (0x100BA2584)</summary>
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

        /// <summary>The map battles and commands play on. Only the first Builder Base stage is simulated.</summary>
        public bool GetAllowDirectHeroControls()
        {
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

        /// <summary>In a battle, the league that the owner had at its start.</summary>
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
            this.m_offerManager.Init(homeOwnerAvatar is LogicClientAvatar homeOwnerClientAvatar ? homeOwnerClientAvatar.GetStoreGroup() : 100);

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

            LogicJSONObject eventRewardTrackObject = this.m_levelJSON.GetJSONObject("event_reward_track_manager");

            if (eventRewardTrackObject != null)
            {
                this.m_eventRewardTrackManager.Load(eventRewardTrackObject);
            }

            if (this.m_npcData?.GetCapitalDistrict() != null)
            {
                this.m_value1296 = this.m_npcData.GetCapitalDistrict();
                this.m_capitalInfo = AllianceCapitalInfo.MakeDefaultCapitalInfo(this.m_value1296);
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
                this.m_value1296 != null ? this.m_activeLayout : this.m_activeLayoutVillage2;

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

            if (this.m_unplacedBuildings != null)
            {
                this.m_unplacedBuildings.Clear();
            }

            LogicJSONArray unplacedArray = this.m_levelJSON.GetJSONArray("unplaced");

            if (unplacedArray != null)
            {
                int arraySize = unplacedArray.Size();

                for (int i = 0; i < arraySize; i++)
                {
                    LogicDataSlot dataSlot = new LogicDataSlot(null, 0);
                    dataSlot.ReadFromJSON(unplacedArray.GetJSONObject(i));
                    this.AddUnplacedBuilding(dataSlot);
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

            if (LogicJSONHelper.GetBool(this.m_levelJSON, "arrWar"))
            {
                this.m_warType = 1;
            }

            bool war = LogicJSONHelper.GetBool(this.m_levelJSON, "war");
            bool direct = LogicJSONHelper.GetBool(this.m_levelJSON, "direct");

            if (LogicJSONHelper.GetBool(this.m_levelJSON, "legendary"))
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

            bool ownPlayArea = this.m_npcVillage || this.m_value1296 != null;

            this.m_gameObjectManagers[0].SetPlayArea(ownPlayArea ? this.m_playArea : new LogicRect(3, 3, 47, 47));
            this.m_gameObjectManagers[1].SetPlayArea(ownPlayArea ? this.m_playArea : new LogicRect(3, 3, 37, 37));

            if (this.m_matchType == 9 && LogicJSONHelper.GetInt(this.m_levelJSON, "unlocked_stages", 0) >= 1)
            {
                // LogicLevel::setHome (0x100BA5C0C) splits the trainer map before loading stage zero.
                int last = LogicJSONHelper.GetInt(this.m_levelJSON, "unlocked_stages", 0);
                this.m_value1376 = new LogicArrayList<LogicJSONObject>(last + 1);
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
                    this.m_value1376.Add(map);
                }
                this.m_levelJSON = this.GetBuilderBaseChallengeNextStage();
            }

            if (this.m_matchType == 8 || this.m_matchType == 9)
            {
                this.m_gameObjectManagers[0].LoadFromSnapshot(this.m_levelJSON);
                this.m_gameObjectManagers[1].LoadFromSnapshot(this.m_levelJSON);
                this.m_value920 = true;
                this.m_stage = LogicJSONHelper.GetInt(this.m_levelJSON, "stage", 0);
            }
            else if (this.m_matchType == 3 || this.m_matchType == 5 || this.m_matchType == 7 || this.m_matchType == 10 ||
                     this.m_matchType == 11 || this.m_matchType == 12 || this.m_matchType == 13 ||
                     this.m_gameMode.GetVisitType() == 1 ||
                     this.m_gameMode.GetVisitType() == 2 ||
                     this.m_gameMode.GetVisitType() == 3 ||
                     this.m_gameMode.GetVisitType() == 4 ||
                     this.m_gameMode.GetVisitType() == 5 ||
                     this.IsCapitalScout())
            {
                this.m_loadState = LogicJSONHelper.GetBool(this.m_levelJSON, "load_state");
                this.m_gameObjectManagers[0].LoadFromSnapshot(this.m_levelJSON, this.m_loadState);
                this.m_value920 = true;

                if ((this.m_matchType == 5 || this.m_matchType == 10) && LogicDataTables.GetGlobals().ReadyForWarAttackCheck())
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
                this.m_resourceFestActive = LogicJSONHelper.GetBool(this.m_levelJSON, "resourceFestActive");
                LogicJSONHelper.CopyIntArray(this.m_levelJSON.GetJSONArray("resourceFestBuildingTypes"), this.m_resourceFestBuildingTypes);
                this.m_lastAdvisedPrivacy = LogicJSONHelper.GetInt(this.m_levelJSON, "lastAdvisedPrivacy", 0);
                this.m_autoTrain = this.m_levelJSON.GetJSONBoolean("autoTrain")?.IsTrue() ?? true;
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

        /// <summary>The sceneries that the home owns, saw, shows, and shows at random.</summary>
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

        /// <summary>
        ///     The state of a district between two attacks, or at the start of a replay. v17.360.13 LogicLevel::saveClanCapitalToJSON (0x100BB2658).
        /// </summary>
        /// <param name="layoutId">-1 for the layout in use</param>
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

        public void SaveToJSON(LogicJSONObject jsonObject)
        {
            if (this.m_value1296 != null)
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

                if (this.m_shadow)
                {
                    jsonObject.Put("shadow", new LogicJSONBoolean(true));
                }

                if (this.GetArrangedWar())
                {
                    jsonObject.Put("arrWar", new LogicJSONBoolean(true));
                }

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

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameObjectManagers[i].Save(jsonObject);
            }

            if (!this.m_npcVillage)
            {
                this.m_cooldownManager.Save(jsonObject);
                this.SaveShopNewItems(jsonObject);
                this.m_offerManager.Save(jsonObject);
                this.m_gameMode.GetCalendar().GetFastForwardHelper().Save(jsonObject, this.m_gameMode.GetCurrentTime());
                jsonObject.Put("last_league_rank", new LogicJSONNumber(this.m_lastLeagueRank));
                jsonObject.Put("last_alliance_level", new LogicJSONNumber(this.m_lastAllianceLevel));
                jsonObject.Put("last_league_shuffle", new LogicJSONNumber(this.m_lastLeagueShuffle ? 1 : 0));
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

                if (this.m_unplacedBuildings != null)
                {
                    if (this.m_unplacedBuildings.Size() > 0)
                    {
                        LogicJSONArray unplacedArray = new LogicJSONArray();

                        for (int i = 0; i < this.m_unplacedBuildings.Size(); i++)
                        {
                            LogicJSONObject obj = new LogicJSONObject();
                            this.m_unplacedBuildings[i].WriteToJSON(obj);
                            unplacedArray.Add(obj);
                        }

                        jsonObject.Put("unplaced", unplacedArray);
                    }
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
                jsonObject.Put("seasonal_defense", this.m_seasonalDefenseManager.Save());
                jsonObject.Put("reengage", this.m_reengagementManager.Save());
                jsonObject.Put("dailylogin", this.m_dailyLoginManager.Save());
                jsonObject.Put("superlicences", this.m_superLicencesManager.Save());
                jsonObject.Put("reward_boxes", this.m_rewardBoxManager.Save());
                jsonObject.Put("intermediate_storage", this.m_intermediateStorageManager.Save());
                jsonObject.Put("consumable", this.m_consumableManager.Save());
                this.m_villagerApprenticeManager.Save(jsonObject);
                jsonObject.Put("mini_level_manager", this.m_miniLevelManager.Save());
                jsonObject.Put("last_event_id_store", this.m_lastEventIdStore.Save());
                jsonObject.Put("last_seen_manager", this.m_lastSeenManager.Save());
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

                jsonObject.Put("resourceFestActive", new LogicJSONBoolean(this.m_resourceFestActive));
                jsonObject.Put("lastAdvisedPrivacy", new LogicJSONNumber(this.m_lastAdvisedPrivacy));

                if (!this.m_autoTrain)
                {
                    jsonObject.Put("autoTrain", new LogicJSONBoolean(false));
                }

                jsonObject.Put("anniversaryRewards", LogicJSONHelper.CreateJSONArray(this.m_anniversaryRewards));

                this.SaveCommon(jsonObject, false);
            }
        }

        /// <summary>What every kind of level saves last. v17.360.13 LogicLevel::saveCommon (0x100BB1CD8).</summary>
        /// <param name="snapshot">Whether only the backgrounds in use are saved, not all that the player owns.</param>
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
            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
            LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);
            LogicDataTable decoTable = LogicDataTables.GetTable(LogicDataType.DECO);

            int townHallLevelVillage2 = this.m_homeOwnerAvatar.GetVillage2TownHallLevel();
            int townHallLevel = this.m_homeOwnerAvatar.GetTownHallLevel();
            int expLevel = this.m_homeOwnerAvatar.GetExpLevel();

            LogicJSONArray newShopBuildingArray = new LogicJSONArray();

            for (int i = 0; i < this.m_newShopBuildings.Size(); i++)
            {
                LogicGameObjectData data = (LogicGameObjectData) buildingTable.GetItemAt(i);

                int currentNewItemCount = this.m_newShopBuildings[i];
                int unlockedShopItemCount = this.GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

                newShopBuildingArray.Add(new LogicJSONNumber(unlockedShopItemCount - currentNewItemCount));
            }

            jsonObject.Put("newShopBuildings", newShopBuildingArray);

            LogicJSONArray newShopTrapArray = new LogicJSONArray();

            for (int i = 0; i < this.m_newShopTraps.Size(); i++)
            {
                LogicGameObjectData data = (LogicGameObjectData) trapTable.GetItemAt(i);

                int currentNewItemCount = this.m_newShopTraps[i];
                int unlockedShopItemCount = this.GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

                newShopTrapArray.Add(new LogicJSONNumber(unlockedShopItemCount - currentNewItemCount));
            }

            jsonObject.Put("newShopTraps", newShopTrapArray);

            LogicJSONArray newShopDecoArray = new LogicJSONArray();

            for (int i = 0; i < this.m_newShopDecos.Size(); i++)
            {
                int currentNewItemCount = this.m_newShopDecos[i];
                int unlockedShopItemCount = this.GetShopUnlockCount(decoTable.GetItemAt(i), expLevel);

                newShopDecoArray.Add(new LogicJSONNumber(unlockedShopItemCount - currentNewItemCount));
            }

            jsonObject.Put("newShopDecos", newShopDecoArray);
        }

        public void LoadShopNewItems()
        {
            if (this.m_levelJSON != null)
            {
                for (int i = 0; i < this.m_newShopBuildings.Size(); i++)
                {
                    this.m_newShopBuildings[i] = 0;
                }

                for (int i = 0; i < this.m_newShopTraps.Size(); i++)
                {
                    this.m_newShopTraps[i] = 0;
                }

                for (int i = 0; i < this.m_newShopDecos.Size(); i++)
                {
                    this.m_newShopDecos[i] = 0;
                }

                LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
                LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);
                LogicDataTable decoTable = LogicDataTables.GetTable(LogicDataType.DECO);

                int townHallLevelVillage2 = this.m_homeOwnerAvatar.GetVillage2TownHallLevel();
                int townHallLevel = this.m_homeOwnerAvatar.GetTownHallLevel();
                int expLevel = this.m_homeOwnerAvatar.GetExpLevel();

                LogicJSONArray buildingArray = this.m_levelJSON.GetJSONArray("newShopBuildings");

                if (buildingArray != null)
                {
                    for (int i = 0; i < this.m_newShopBuildings.Size(); i++)
                    {
                        LogicGameObjectData data = (LogicGameObjectData) buildingTable.GetItemAt(i);

                        if (!((LogicBuildingData) data).GetBuildingClass().CanBuy())
                        {
                            continue;
                        }

                        int unlockedShopItemCount = this.GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

                        if (i < buildingArray.Size())
                        {
                            unlockedShopItemCount -= buildingArray.GetJSONNumber(i).GetIntValue();

                            if (unlockedShopItemCount < 0)
                            {
                                unlockedShopItemCount = 0;
                            }
                        }

                        this.m_newShopBuildings[i] = unlockedShopItemCount;
                    }
                }

                LogicJSONArray trapArray = this.m_levelJSON.GetJSONArray("newShopTraps");

                if (trapArray != null)
                {
                    for (int i = 0; i < this.m_newShopTraps.Size(); i++)
                    {
                        LogicGameObjectData data = (LogicGameObjectData) trapTable.GetItemAt(i);

                        int unlockedShopItemCount = this.GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

                        if (i < trapArray.Size())
                        {
                            unlockedShopItemCount -= trapArray.GetJSONNumber(i).GetIntValue();

                            if (unlockedShopItemCount < 0)
                            {
                                unlockedShopItemCount = 0;
                            }
                        }

                        this.m_newShopTraps[i] = unlockedShopItemCount;
                    }
                }

                LogicJSONArray decoArray = this.m_levelJSON.GetJSONArray("newShopDecos");

                if (decoArray != null)
                {
                    for (int i = 0; i < this.m_newShopDecos.Size(); i++)
                    {
                        int unlockedShopItemCount = this.GetShopUnlockCount(decoTable.GetItemAt(i), expLevel);

                        if (i < decoArray.Size())
                        {
                            unlockedShopItemCount -= decoArray.GetJSONNumber(i).GetIntValue();

                            if (unlockedShopItemCount < 0)
                            {
                                unlockedShopItemCount = 0;
                            }
                        }

                        this.m_newShopDecos[i] = unlockedShopItemCount;
                    }
                }
            }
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

        public int GetLastLeagueRank()
        {
            return this.m_lastLeagueRank;
        }

        public void SetLastSeenLeague(int value)
        {
            this.m_lastLeagueRank = value;
        }

        public bool IsLastLeagueShuffle()
        {
            return this.m_lastLeagueShuffle;
        }

        public void SetLeagueShuffleInfoPending(bool state)
        {
            this.m_lastLeagueShuffle = state;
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

        /// <summary>v17.360.13 LogicLevel::townhallUpgraded (0x100BB642C)</summary>
        public void TownhallUpgraded(int villageType)
        {
            this.RefreshNewShopUnlocksTH(villageType);

            LogicArrayList<LogicGameObject> obstacles = this.m_gameObjectManagers[villageType].GetGameObjects(LogicGameObjectType.OBSTACLE);

            for (int i = 0; i < obstacles.Size(); i++)
            {
                obstacles[i].GetListener()?.RefreshState();
            }
        }

        /// <summary>v17.360.13 LogicLevel::refreshNewShopUnlocksTH (0x100BB64A0)</summary>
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
                        int perkAmount = clientAvatar.GetVariableByName(data.GetVillageType() == 1 ? "PassPerkSavingsPayoutBB" : "PassPerkSavingsPayout");

                        cnt = data == LogicDataTables.GetBankedDarkElixirData()
                            ? perkAmount
                            : perkAmount * LogicDataTables.GetGlobals().GetDarkElixirToElixirValueMultiplier();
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

                if (this.m_value1296 != null)
                {
                    return;
                }

                if (avatar.IsClientAvatar())
                {
                    LogicClientAvatar clientAvatar = (LogicClientAvatar) avatar;

                    if (this.GetState() == 1)
                    {
                        if (clientAvatar.GetMaxArmyRemainingSeconds() >= 1)
                        {
                            clientAvatar.SetMaxedOutArmy(true);
                        }

                        if (clientAvatar.GetStarBonusMultiplierSeconds() >= 1)
                        {
                            clientAvatar.SetStarBonusMultiplier(LogicDataTables.GetGlobals().GetThUpgradeStarBonusBoostMultiplier());
                        }

                        clientAvatar.SetVariableFlag(2, false);
                    }

                    int visitType = this.m_gameMode.GetVisitType();
                    bool withoutHeroPotion = this.m_matchType == 5 || this.m_matchType == 7 || this.m_matchType == 10 ||
                                             visitType == 1 || visitType == 3 || visitType == 4 || visitType == 5 ||
                                             this.GetState() == 1 && this.m_gameMode.GetVillageType() == 1;

                    if (!withoutHeroPotion && clientAvatar.GetHeroPotionRemainingSeconds() >= 1)
                    {
                        clientAvatar.SetBoosterHp(true);
                    }
                }

                this.m_gameObjectManagers[0].GetComponentManager().DivideAvatarUnitsToStorages(0);
                this.m_gameObjectManagers[1].GetComponentManager().DivideAvatarUnitsToStorages(1);

                if (this.m_matchType == 5 || this.m_matchType == 10)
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

                bool friendlyArmy = this.m_currentVillageType == 0 && !this.m_value1216 &&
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

                    // The client crashes here without data, as in a visit to an NPC village.
                    if (this.m_npcVillage && this.m_npcData != null)
                    {
                        this.m_value1184 = clientAvatar.GetDeployStepEnable(this.m_npcData);
                    }

                    if (this.m_value1296 == null)
                    {
                        if (clientAvatar.GetMaxArmyRemainingSeconds() >= 1)
                        {
                            clientAvatar.SetMaxedOutArmy(true);
                        }

                        if (clientAvatar.GetHeroPotionRemainingSeconds() >= 1)
                        {
                            clientAvatar.SetBoosterHp(true);
                        }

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
                    if (this.m_value1296 != null && (this.m_matchType == 11 || this.m_matchType == 13))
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

        /// <summary>The army that the player chose for friendly challenges or for the Capital takes the place of the trained one.</summary>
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

        /// <summary>v17.360.13 LogicLevel::addDefenderHeroesToBattleLog (0x100BAA178)</summary>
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

        /// <summary>v17.360.13 LogicLevel::addSeasonalDefenseToBattleLog (0x100BAA35C)</summary>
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

        /// <summary>Stores an object until the owner places it. The last one is the first in the list, and the shop shows it as new.</summary>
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

        public int GetShopUnlockCount(LogicData data, int arg)
        {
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

                    if (decoData.GetRequiredExpLevel() <= arg && decoData.IsInShop() && this.GetTownHallLevel(decoData.GetVillageType()) >= decoData.GetRequiredTownHallLevel())
                    {
                        unlock = decoData.GetMaxCount();
                    }

                    break;
            }

            return unlock;
        }

        /// <summary>The first unit is in the field. v17.360.13 LogicLevel::battleStarted (0x100B9FF58).</summary>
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

        /// <summary>A real attack on the home of another player: a matched one, a revenge, or one in the Legend League.</summary>
        public bool IsHomePvpBattle()
        {
            return this.m_matchType == 1 || this.m_matchType == 4 || this.m_matchType == 10;
        }

        /// <summary>A versus battle in the Builder Base that is no friendly one.</summary>
        public bool IsBuilderPvpBattle()
        {
            return this.m_matchType == 8 && !this.m_gameMode.GetValue116();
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

        /// <summary>v17.360.13 LogicLevel::isGearUpCapReached (0x100B9FC98)</summary>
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

            bool reached = this.m_gameObjectManagers[this.m_currentVillageType].GetGameObjectCountByData(data) + this.GetUnplacedBuildingCountPerData(data) +
                           this.GetMergedBuildingsCountPerData(data, this.m_currentVillageType) >=
                           LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(data);

            if (reached && canCallListener)
            {
                this.m_gameListener.BuildingCapReached(data);
            }

            return reached;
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
            // v17.360.13 LogicLevel::isDecoCapReached (0x100B9F9F0)
            bool reached = this.m_homeOwnerAvatar.GetExpLevel() < data.GetRequiredExpLevel() ||
                           this.GetTownHallLevel(data.GetVillageType()) < data.GetRequiredTownHallLevel() ||
                           this.GetPurchasedDecoCountPerData(data, this.m_currentVillageType) >= data.GetMaxCount();

            if (reached && canCallListener)
            {
                this.m_gameListener.DecoCapReached(data);
            }

            return reached;
        }

        /// <summary>Whether something would stand where the attackers of a district enter, or too near to it. v17.360.13 LogicLevel::blocksCapitalDeployArea (0x100BA0CFC).</summary>
        public bool BlocksCapitalDeployArea(int x, int y, int width, int height)
        {
            if (this.m_value1296 == null)
            {
                return false;
            }

            LogicCompoundArea deployArea = this.m_value1296.GetDeployArea();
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

        /// <summary>v17.360.13 LogicLevel::getPurchasedDecoCountPerData (0x100B9FB98)</summary>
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
                    for (int k = 0; k < requirements[j].Buildings.Size(); k++)
                    {
                        if (requirements[j].Buildings[k] == data && requirements[j].UpgradeLevel <= upgradeLevel)
                        {
                            count += 1;
                        }
                    }
                }
            }

            return count;
        }

        public void SetAutomaticTraining(bool enabled)
        {
            this.m_autoTrain = enabled;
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

        /// <summary>Takes a skin away. Who wears it gets the default skin back.</summary>
        public bool RemoveSkin(LogicSkinData data)
        {
            // v17.360.13 LogicLevel::removeSkin (0x100BB355C)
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
            if (this.HasSkin(data))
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

        /// <summary>Dresses every hero in another one of the skins that the player chose for it.</summary>
        public void RefreshHeroesRandomSkins(LogicAvatar avatar)
        {
            // v17.360.13 LogicLevel::refreshHeroesRandomSkins (0x100BA8DD8)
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

                // Not in Game.i64: it never ends when a client chose the skin of the hero twice and nothing else.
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

        /// <param name="ownedOnly">Leaves out the sceneries that players can use without owning them.</param>
        public bool HasVillageBackground(LogicVillageBackgroundData data, bool ownedOnly)
        {
            // v17.360.13 LogicLevel::hasVillageBackground (0x100BA8D04)
            return data != null &&
                   (data.IsDefaultBackground() || !ownedOnly && this.GetCalendar().IsFreeVillageBackground(data) || this.m_villageBackgrounds.IndexOf(data) != -1);
        }

        /// <summary>Takes a scenery away. Every village that shows it gets its default scenery back.</summary>
        public bool RemoveVillageBackground(LogicVillageBackgroundData data)
        {
            // v17.360.13 LogicLevel::removeVillageBackground (0x100BB42B8)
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

        /// <returns>false when the player has seen the scenery before.</returns>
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
            // v17.360.13 LogicLevel::getCurrentVillageBackground (0x100BB3D00)
            if (this.m_npcReplaySceneries != null && this.m_npcReplaySceneries.Size() > stage && this.m_npcReplaySceneries[stage] != null)
            {
                return this.m_npcReplaySceneries[stage];
            }

            if (this.m_npcVillage)
            {
                LogicVillageBackgroundData npcBackground = this.m_npcData != null && this.m_npcData.GetVillageBackgrounds().Size() > stage ? this.m_npcData.GetVillageBackgrounds()[stage] : null;

                return npcBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE ? homeType : LogicVillageBackgroundData.HOME_TYPE_NPC, stage);
            }

            if (this.m_value1296 != null && homeType != LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
            {
                return this.m_homeBackground ?? (this.IsCapitalScout() || this.IsInCombatState() ? this.m_value1296.GetRaidVillageBackground() : this.m_value1296.GetVillageBackground());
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
            // v17.360.13 LogicLevel::setCurrentVillageBackground (0x100BB3E2C)
            if (this.m_value1296 != null && homeType != LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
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

        /// <summary>Gives every village another one of the sceneries that the player chose for it.</summary>
        public void RefreshVillagesRandomBackgrounds(LogicAvatar avatar)
        {
            // v17.360.13 LogicLevel::refreshVillagesRandomBackgrounds (0x100BA92BC)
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

        // LogicLevel::getBuilderBaseChallengeNextStage (0x100BBCB98)
        public LogicJSONObject GetBuilderBaseChallengeNextStage()
        {
            if (this.m_value1376 == null || this.m_value1376.Size() == 0)
                return null;

            LogicJSONObject next = this.m_value1376[0];
            this.m_value1376.Remove(0);
            return next;
        }

        // LogicLevel::setNextStageAttack (0x100BA17FC)
        public void SetNextStageAttack(LogicJSONObject home)
        {
            this.m_tileMaps[this.m_stage].RemoveAllGameObjects();
            this.m_stage++;
            this.m_placedHeroData?.Clear();
            this.m_placedHero?.Clear();
            this.GetGameObjectManager().SetNextStageAttack(home);
            this.m_gameListener.RefreshVillageLights();
            this.m_battleEndPending = false;
            this.RefreshBuildingCounts();
            this.m_value1352 ??= new LogicArrayList<LogicBattleLog>(this.m_maxUnlockedStage + 1);
            this.m_value1352.Add(this.m_battleLog);
            this.m_battleLog = this.m_battleLog.CloneForNextStage();
            this.m_battleLog.SetStage(this.m_stage);
            this.m_gameListener.NextStageAttackLoaded();
            this.m_readyForAttack = true;
        }

        // LogicLevel::combineStackedBattleLogs (0x100BAA7F0)
        public void CombineStackedBattleLogs()
        {
            if (this.m_value1352 == null)
                return;

            LogicBattleLog last = this.m_battleLog;
            this.m_value1352.Add(last);
            this.m_battleLog = last.CloneForNextStage();
            this.m_battleLog.SetStage(this.m_stage);
            this.m_battleLog.SetDestructionPercentage(last.GetDestructionPercentage());
            this.m_battleLog.SetTownHallDestroyed(last.GetTownHallDestroyed());

            int battleTime = 0, prepTime = 0, tacticalViewTime = 0;
            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < this.m_value1352.Size(); i++)
            {
                LogicBattleLog log = this.m_value1352[i];
                for (int j = 0; j < heroes.GetItemCount(); j++)
                {
                    LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(j);
                    if (hero.GetVillageType() != 1 || log.GetDeployedUnitCountByData(hero) < 1)
                        continue;

                    if (this.m_battleLog.GetDeployedUnitCountByData(hero) == 0)
                    {
                        this.m_battleLog.IncrementDeployedAttackerUnits(hero, 1);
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

            // Count each troop once even if the same survivor fought on both maps.
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(this.m_homeOwnerAvatar);
            LogicArrayList<LogicBuilderBaseUnitSlot> slots = (trainer ?? this.m_visitorAvatar).GetBuilderBaseUnitSlots();
            for (int i = 0; i < slots.Size(); i++)
            {
                LogicBuilderBaseUnitSlot slot = slots[i];
                int count = slot.TotalUnitCount - slot.UnitCount;
                if (slot.IsHeroSlot() || count < 1)
                    continue;

                LogicCharacterData unit = (LogicCharacterData) slot.Unit;
                this.m_battleLog.IncrementDeployedAttackerUnits(unit, count);
                this.m_battleLog.SetCombatItemLevel(unit, trainer != null ? trainer.GetFixedArmyUnitSlot(unit).GetLevel() : this.m_visitorAvatar.GetUnitUpgradeLevelWithBooster(unit));
            }

            this.m_battleLog.SetBattleEnded(battleTime);
            this.m_battleLog.SetPrepTime(prepTime);
            this.m_battleLog.SetTacticalViewTime(tacticalViewTime);
        }

        public bool IsStageUnlocked(int villageType, int stage)
        {
            return stage >= 0 && stage <= this.GetMaxUnlockedStage(villageType);
        }

        /// <summary>The last open stage. Only the Builder Base has more than one.</summary>
        public int GetMaxUnlockedStage(int villageType)
        {
            return villageType == 1 ? this.m_maxUnlockedStage : 0;
        }

        /// <summary>The Builder Base stage of the battle.</summary>
        public int GetStage()
        {
            return this.m_stage;
        }

        /// <summary>The Builder Base stage that the player looks at.</summary>
        public int GetCurrentStage()
        {
            return this.m_currentStage;
        }

        public void SetCurrentStage(int stage)
        {
            this.m_currentStage = stage;
            this.m_battleLog.SetStage(stage);
        }

        /// <summary>The stage that the player returns to when they enter the Builder Base again.</summary>
        public int GetValue944()
        {
            return this.m_value944;
        }

        public void SetValue944(int stage)
        {
            this.m_value944 = stage;
        }

        /// <summary>The next login starts in the village and on the stage that the player looks at now.</summary>
        public void SaveCurrentVillageType()
        {
            if (this.GetState() == 1)
            {
                this.m_homeOwnerAvatar.SetVariableByName("VillageToGoTo", this.m_currentVillageType + 16 * this.m_value944);
            }
        }

        public void SetMaxUnlockedStage(int stage)
        {
            this.m_maxUnlockedStage = stage;
        }

        /// <summary>Decorations and obstacles may stand on the edge of the map, everything else only inside the play area.</summary>
        public bool IsAllowedPositionForObject(LogicGameObject gameObject, int x, int y)
        {
            int endX = x + gameObject.GetWidthInTiles();
            int endY = y + gameObject.GetHeightInTiles();

            if (gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE && this.BlocksCapitalDeployArea(x, y, gameObject.GetWidthInTiles(), gameObject.GetHeightInTiles()))
            {
                return false;
            }

            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.OBSTACLE:
                case LogicGameObjectType.DECO:
                    return x >= 0 && y >= 0 && endX <= this.m_levelWidth >> 9 && endY <= this.m_levelHeight >> 9;
                default:
                    return this.m_playArea.IsInside(x, y) && this.m_playArea.IsInside(endX, endY);
            }
        }

        public bool IsValidPlaceForDecoration(int x, int y, int stage, int width, int height, LogicGameObject gameObject)
        {
            return this.IsValidPlaceForDecorationWithIgnoreList(x, y, stage, width, height, new[] { gameObject }, 1);
        }

        public bool IsValidPlaceForDecorationWithIgnoreList(int x, int y, int stage, int width, int height, LogicGameObject[] gameObjects, int count)
        {
            if (x < 0 || y < 0 || x + width > this.m_levelWidth >> 9 || y + height > this.m_levelHeight >> 9 || this.BlocksCapitalDeployArea(x, y, width, height))
            {
                return false;
            }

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

        // v17.360.13 LogicLevel::isValidPlaceForCompoundBuilding (0x100BA13FC).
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
                if (width + x <= this.m_levelWidth >> 9 && height + y <= this.m_levelHeight >> 9)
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

        /// <summary>v17.360.13 LogicLevel::isAnyAttackerHeroPlaced (0x100BA26A4)</summary>
        public bool IsAnyAttackerHeroPlaced()
        {
            return this.m_placedHeroData != null && this.m_placedHeroData.Size() > 0;
        }

        /// <summary>v17.360.13 LogicLevel::hasAliveAttackers (0x100BA258C)</summary>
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
                    if (character.GetRecalled() && !character.GetValue394() && character.IsHero() && this.IsAnyAttackerHeroPlaced() &&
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

            switch (hero.GetValue344())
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
                    character.SetValue269(false);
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

        /// <summary>v17.360.13 LogicLevel::checkIfAloneAndBoost (0x100BB9E7C)</summary>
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

        public void AreaJump(int x, int y, int radius, int time, int housingSpaceLimit, int team)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicMovementComponent movementComponent = (LogicMovementComponent) components[i];
                LogicGameObject parent = movementComponent.GetParent();
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (hitpointComponent == null || parent.GetCombatComponent() == null || hitpointComponent.GetTeam() != team || parent.IsSiegeMachine())
                {
                    continue;
                }

                if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacterData characterData = ((LogicCharacter) parent).GetCharacterData();

                    if (characterData.GetHousingSpace() > housingSpaceLimit || characterData.IsJumper() || movementComponent.GetValue410())
                    {
                        continue;
                    }
                }

                int distanceX = x - parent.GetMidX();
                int distanceY = y - parent.GetMidY();

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && hitpointComponent.GetHitpoints() >= 1 &&
                    (uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                {
                    movementComponent.EnableJump(time);
                }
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

        /// <summary>Part of LogicLevel::loadingFinished (0x100BAAD14): the loot of the buildings, where the attackers may come and what the attacks before this one have reached.</summary>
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
                        building.SetValue404(building.GetBuildingData().GetLoot(building.GetUpgradeLevel()));
                    }
                }
            }

            LogicDeployArea deployArea = new LogicDeployArea(this);

            deployArea.Init(this.m_value1296.GetDeployArea()?.Clone(), false);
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
                    building.SetValue404(share);
                }
            }

            for (int i = 0; i < buildings.Size() && dividedGold < remainingGold; i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.IsAlive() && building.GetBuildingData().GetLoot(building.GetUpgradeLevel()) >= 1)
                {
                    building.SetValue404(building.GetValue404() + 1);
                    dividedGold += 1;
                }
            }
        }

        public void LoadingFinished()
        {
            if (this.m_value1296 == null)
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

            for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
            {
                this.m_gameObjectManagers[i].LoadingFinished();
            }

            this.m_miniLevelManager.LoadingFinished();
            this.LoadShopNewItems();

            if (this.m_levelJSON != null)
            {
                this.m_lastLeagueRank = 0;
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

                LogicJSONNumber lastLeagueRankObject = this.m_levelJSON.GetJSONNumber("last_league_rank");

                if (lastLeagueRankObject != null)
                {
                    this.m_lastLeagueRank = lastLeagueRankObject.GetIntValue();
                }

                LogicJSONNumber lastAllianceLevelObject = this.m_levelJSON.GetJSONNumber("last_alliance_level");

                if (lastAllianceLevelObject != null)
                {
                    this.m_lastAllianceLevel = lastAllianceLevelObject.GetIntValue();
                }

                // The game asks for the shuffle, but then reads the league.
                this.m_lastLeagueShuffle = this.m_levelJSON.GetJSONNumber("last_league_shuffle") != null && this.m_lastLeagueRank != 0;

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

            this.m_progressTrackEventManager.LoadingFinished(this.m_gameMode.GetCalendar(), this.m_gameMode.GetCurrentTime());
            this.m_missionManager.LoadingFinished();
            this.m_seasonalDefenseManager.LoadingFinished(this.m_gameMode.GetState() == 1 || this.m_gameMode.GetState() == 3 ? this.m_homeOwnerAvatar : this.m_visitorAvatar,
                                                          this.m_gameMode.GetCurrentTime());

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
                this.MigrateOverlappingDecos();
                this.MigrateHeroesGears();
                this.CleanupExcessAllianceUnits();
                this.CleanupExcessBoosters();

                if (this.m_seenVillageBackgrounds.Size() == 0)
                {
                    this.m_seenVillageBackgrounds.AddAll(this.m_villageBackgrounds);
                }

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
            this.m_gameMode.GetCalendar().LoadingFinished(this.m_homeOwnerAvatar, this);
            this.m_eventRewardTrackManager.LoadingFinished(this);
            this.m_traderManager.LoadingFinished();
            this.m_dailyLoginManager.LoadingFinished();
            this.m_allianceGamesManager.LoadingFinished();
            this.m_battlePassManager.LoadingFinished(this.GetPlayerAvatar(), this.m_gameMode.GetCalendar(), this.m_gameMode.GetState(),
                                                     this.m_gameMode.GetCurrentTime());
            this.m_reengagementManager.CheckShouldActivateFlow();

            if (this.m_gameMode.GetState() == 1)
            {
                this.m_lastPlayed = this.m_gameMode.GetCurrentTime();
                this.UpdateAlreadyClaimedAnniversaryRewards();
                this.UpdateAvailableTempTroops();
                this.LoadingFinishedForArmyLoadouts();
            }

            if (this.m_value1216)
            {
                this.m_reengagementManager.InitBattleArmy();
                this.UnloadDefencesAndTraps();
            }

            if (this.m_gameMode.GetState() == 2 && (this.m_matchType == 1 || this.m_matchType == 4 || this.m_matchType == 10) && this.m_currentVillageType == 0)
            {
                ((LogicClientAvatar) this.m_visitorAvatar).AddEventBonusUnits(this.GetCalendar());
            }

            if (this.m_value1296 != null)
            {
                this.CalculateCompletedCapitalUpgradeCountAndLoot();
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

        /// <summary>A building part counts as claimed exactly when the player has it.</summary>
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
                if (rewardTypes[i].GetDataType() == LogicDataType.BUILDING_PART)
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

        /// <summary>Homes from before the Hero Hall have an altar for each hero. The altars become hero flags, and the home gets a hall.</summary>
        private void MigrateHeroBases()
        {
            // v17.360.13 LogicLevel::migrateHeroBases (0x100BAD3F8)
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
                this.AddUnplacedBuilding(new LogicDataSlot(heroTavernData, hallLevel));
            }
        }

        /// <summary>A home with altars should have no flags yet. Those that are there would double the new ones.</summary>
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
                ((LogicHeroFlag) heroFlags[i]).RefreshPatrolPath();
            }

            // An upgrading hero did not defend its altar, but the migration finishes the upgrade.
            for (int i = 0; i < flagsOfUpgradedHeroes.Size() && !this.m_value1216; i++)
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

        /// <summary>A stored altar counts the level of its hero.</summary>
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

            // Empty armies go to the end.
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

            if (this.GetPlayerAvatar().IsMissionCompleted(LogicDataTables.GetMissionByName("step3 first attack", null)))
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

                // Higher types stand for armies that came from elsewhere.
                if (loadout.GetLoadoutType() <= LogicArmyLoadout.TYPE_FRIENDLY)
                {
                    loadout.SetType(LogicArmyLoadout.TYPE_SAVED);
                }
            }
        }

        /// <summary>Defences and traps work again after an attack. Those that are being upgraded get ready with their upgrade.</summary>
        private void ReloadDefencesAndTraps()
        {
            // v17.360.13 LogicLevel::reloadDefencesAndTraps (0x100BAC310)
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

        /// <summary>The village that a returning player attacks first can not defend itself well.</summary>
        private void UnloadDefencesAndTraps()
        {
            // v17.360.13 LogicLevel::unloadDefencesAndTraps (0x100BB0420)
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
            // v17.360.13 LogicLevel::getTimeUntilReengagementReforcementsArrive (0x100BBBD9C)
            return this.m_value1224 != null ? this.m_value1224.GetRemainingSeconds(this.m_time) : 1;
        }

        /// <summary>A borrowed army that lost troops gets more of them after some seconds.</summary>
        public void CheckForReengagementReinforcements()
        {
            // v17.360.13 LogicLevel::checkForReengagementReinforcements (0x100BBBDB8)
            if (this.m_value1216 && this.m_value1224 == null &&
                this.GetPlayerAvatar().GetUnitsTotalCapacity() < this.GetComponentManager().GetTotalMaxHousing(0))
            {
                this.m_value1224 = new LogicTimer();
                this.m_value1224.StartTimer(LogicDataTables.GetGlobals().GetReengagementReinforcementCountdown(), this.m_time, false, -1);
            }
        }

        /// <summary>A decoration that stands on something else goes to the storage, in the active layout only.</summary>
        private void MigrateOverlappingDecos()
        {
            // v17.360.13 LogicLevel::migrateOverlappingDecos (0x100BACC64), which runs a LogicStoreDecoCommand (0x100928D08) for each decoration
            LogicArrayList<LogicGameObject> decos = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.DECO);

            for (int i = 0; i < decos.Size(); i++)
            {
                LogicGameObject deco = decos[i];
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

        /// <summary>Homes used to count stored decorations. Each one becomes an object without a place.</summary>
        private void MigrateLegacyStoredDecos()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DECO);

            foreach (KeyValuePair<int, int> storedDeco in this.m_storedDecos)
            {
                if (storedDeco.Key < 0 || storedDeco.Key >= table.GetItemCount())
                {
                    continue;
                }

                LogicDecoData data = (LogicDecoData) table.GetItemAt(storedDeco.Key);

                for (int i = 0; i < storedDeco.Value; i++)
                {
                    LogicGameObject deco = LogicGameObjectFactory.CreateGameObject(data, this, this.m_currentVillageType);
                    deco.SetInitialPosition(-1 << 9, -1 << 9);
                    this.m_gameObjectManagers[data.GetVillageType()].AddGameObject(deco, -1);
                }
            }

            this.m_storedDecos.Clear();
        }

        /// <summary>Super troops, troops and spells that the home can only use while an event runs.</summary>
        private void UpdateAvailableTempTroops()
        {
            // v17.360.13 LogicLevel::updateAvailableTempTroops (0x100BAE444)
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
                if (tempTroops.IndexOf(this.m_tempTroopsCurrentlyAvailable[i]) == -1 && this.m_value1272.IndexOf(this.m_tempTroopsCurrentlyAvailable[i]) == -1)
                {
                    this.m_value1272.Add(this.m_tempTroopsCurrentlyAvailable[i]);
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
            this.m_villagerApprenticeManager.FastForwardTime(totalSecs);
            this.m_consumableManager.FastForwardTime(totalSecs);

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
            this.m_progressTrackEventManager.Tick();
            this.m_seasonalDefenseManager.Tick();
            this.m_streakEventManager.Tick();
            this.m_upgradeTaskManager.Tick();
            this.m_superLicencesManager.Tick();
            this.m_forge.Tick();
            this.m_villagerApprenticeManager.Tick();
            this.m_consumableManager.Tick();
            this.m_intermediateStorageManager.Tick();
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

            if (this.m_value1216 && this.m_value1224 != null && this.m_value1224.GetRemainingSeconds(this.m_time) == 0)
            {
                this.m_value1224.Destruct();
                this.m_value1224 = null;
                this.m_reengagementManager.AddReinforcements(LogicDataTables.GetGlobals().GetReengagementReinforcementMaxHousingFilled());
                this.CheckForReengagementReinforcements();
            }

            if (state == 2 && this.m_currentVillageType == 0 && this.m_value1296 == null && (this.m_matchType != 2 || this.m_npcData.GetNpcType() == 0) && !this.m_value472 && this.m_battleLog.HasDeployedUnitsOrSpells())
            {
                this.m_value472 = true;
                this.m_visitorAvatar.SetVariableByName("ConsumablesAttackCount", this.m_visitorAvatar.GetVariableByName("ConsumablesAttackCount") + 1);
            }
        }

        /// <summary>Looks if a Resource Fest started or ended. Part of LogicLevel::tick (0x100BA00BC).</summary>
        private void UpdateResourceFest()
        {
            if (!this.IsInHomeState())
            {
                return;
            }

            LogicCalendarEventResourceFest calendarEvent =
                (LogicCalendarEventResourceFest) this.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventResourceFest.EVENT_TYPE);
            bool active = calendarEvent != null && calendarEvent.IsActiveForPlayer(this.m_gameMode.GetCurrentTime(), this.GetTownHallLevel(0));

            if (active == this.m_resourceFestActive)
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

            this.m_resourceFestActive = active;
            this.RefreshProductionBuildingsForResourceFest();
        }

        /// <summary>v17.360.13 LogicLevel::refreshProductionBuildingsForResourceFest (0x100BA05F4).</summary>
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

        /// <summary>v17.360.13 LogicLevel::refreshEnableHeroesWhileUpgradingFlag (0x100BAC024).</summary>
        public void RefreshEnableHeroesWhileUpgradingFlag()
        {
            this.m_enableHeroesWhileUpgrading = this.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventEnableHeroes.EVENT_TYPE) != null;
        }

        /// <summary>The same for every hero. v17.360.13 LogicLevel::canHeroBeUsedWhileUpgrading (0x100BBCC8C).</summary>
        public bool CanHeroBeUsedWhileUpgrading(LogicHeroData data)
        {
            return this.m_enableHeroesWhileUpgrading;
        }

        /// <summary>v17.360.13 LogicLevel::refreshHeroStates (0x100BBCC94).</summary>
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

        /// <summary>Moves the objects of a home saved with an older map. v17.360.13 LogicLevel::levelExpansionVersionUpgrade (0x100BA9C58).</summary>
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

        /// <summary>The level of a Builder Base unit used to include the levels that the unit skips.</summary>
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

        /// <summary>The defender gets a shield once enough of an army was used and enough was destroyed. During the battle only the screen is told.</summary>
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
                    return;
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            int shieldHours = this.m_battleLog.GetArmyDeploymentPercentage() >= globals.GetShieldTriggerPercentageHousingSpace()
                ? globals.GetShieldHours(this.m_battleLog.GetDestructionPercentage())
                : 0;

            if (shieldHours < 1)
            {
                return;
            }

            if (!battleRunning)
            {
                LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_homeOwnerAvatar;
                LogicLeagueData leagueData = homeOwnerAvatar.GetLeagueTypeData();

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

                this.m_home.GetChangeListener().ShieldActivated(3600 * LogicMath.Max(shieldHours - leagueData.GetShieldReductionInHours(), 1), 60 * leagueData.GetVillageGuardInMins());
            }

            if (!this.m_value456)
            {
                this.m_gameListener.ShieldActivated(shieldHours);
                this.m_value456 = true;
            }
        }

        public bool GetValue456()
        {
            return this.m_value456;
        }

        /// <summary>
        ///     Counts the destruction and ends the battle when nothing is left to fight with. v17.360.13 LogicLevel::updateBattleStatus (0x100BA26C4).
        /// </summary>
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

                // Clan troops that have not been called yet do not keep the battle going.
                LogicAlliancePortal clanPortal = this.m_gameObjectManagers[0].GetAlliancePortal();
                armyUsed = armyUsed && (clanPortal == null || clanPortal.GetBunkerComponent().GetUsedCapacity() == 0);
            }
            else
            {
                LogicAlliancePortal clanPortal = LogicDataTables.GetGlobals().FixClanPortalBattleNotEnding() ? this.m_gameObjectManagers[0].GetAlliancePortal() : null;
                int clanUnits = clanPortal?.GetBunkerComponent().GetUsedCapacity() ?? this.m_visitorAvatar.GetAllianceCastleUsedCapacity();

                armyUsed = armyUsed && this.m_visitorAvatar.GetDamagingUnitsTotal() == 0 && this.m_visitorAvatar.GetDamagingSpellsTotal() == 0 && clanUnits == 0 &&
                           (this.m_battleLog.GetValue456() != null || this.m_battleLog.IsAllianceUsed() || this.m_visitorAvatar.GetAllianceCastleUsedCapacity() != 0 ||
                            this.m_visitorAvatar.GetCombatItemTotal(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) == 0 &&
                            this.m_visitorAvatar.GetAllianceCastleUsedSiegeMachineCapacity() == 0);

                LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

                for (int i = 0; i < heroTable.GetItemCount() && armyUsed && this.m_value1296 == null; i++)
                {
                    LogicHeroData heroData = (LogicHeroData) heroTable.GetItemAt(i);

                    armyUsed = heroData.GetVillageType() != this.m_currentVillageType || !this.m_visitorAvatar.IsHeroAvailableForAttack(heroData) || this.IsAttackerHeroPlaced(heroData);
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

            // Reinforcements for a borrowed army still come.
            armyUsed = armyUsed && !this.m_value1216;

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

        /// <summary>The loot cart was an obstacle in the village before it became an object beside it.</summary>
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

            if (this.m_value1224 != null)
            {
                this.m_value1224.Destruct();
                this.m_value1224 = null;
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

        public int GetLastAdvisedPrivacy()
        {
            return this.m_lastAdvisedPrivacy;
        }

        public void SetLastAdvisedPrivacy(int value)
        {
            this.m_lastAdvisedPrivacy = value;
        }

        /// <summary>The district of the Clan Capital that this level shows, or null.</summary>
        public LogicCapitalDistrictData GetValue1296()
        {
            return this.m_value1296;
        }

        public AllianceCapitalInfo GetCapitalInfo()
        {
            return this.m_capitalInfo;
        }

        /// <summary>Takes over the Clan Capital that the context brings. v17.360.13 LogicLevel::applyContext (0x100BBC068).</summary>
        public void ApplyContext(CapitalLoadingContext context)
        {
            this.m_value1296 = context.GetValue0();
            this.m_capitalInfo = context.RemoveCapitalInfo();

            AllianceCapitalHouseInfo capitalHouseInfo = context.RemoveCapitalHouseInfo();

            if (capitalHouseInfo != null)
            {
                this.m_capitalHouseInfo = capitalHouseInfo;
            }

            context.Destruct();

            this.SetCapitalSize();
        }

        /// <summary>The house of a member, null when the district shows none. v17.360.13 LogicLevel::getCapitalHouseByAvatar (0x100BBC6AC).</summary>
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

        /// <summary>A member without a house gets the first free one. v17.360.13 LogicLevel::getOrAssignCapitalHouseByAvatar (0x100BBC748).</summary>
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

        /// <summary>The houses of players who have left the clan become free. v17.360.13 LogicLevel::cleanUnoccupiedHouseGameObjects (0x100BBC85C).</summary>
        public void CleanUnoccupiedHouseGameObjects()
        {
            if (this.m_capitalHouseInfo == null)
            {
                return;
            }

            LogicArrayList<AllianceDistrictCapitalHouseData> houses = this.m_capitalHouseInfo.GetValue0();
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
                    inClan = LogicLong.Equals(houses[j].GetValue32(), homeComponent.GetAvatarId());
                }

                if (!inClan)
                {
                    homeComponent.ClearOut();
                    buildings[i].GetBuildingCustomizeComponent().ClearParts();
                }
            }
        }

        /// <summary>Gives every member of the clan a house with its parts. v17.360.13 LogicLevel::refreshCapitalPlayerHouseGameObjects (0x100BAA0D0).</summary>
        public void RefreshCapitalPlayerHouseGameObjects()
        {
            if (this.m_capitalHouseInfo == null)
            {
                return;
            }

            this.CleanUnoccupiedHouseGameObjects();

            LogicArrayList<AllianceDistrictCapitalHouseData> houses = this.m_capitalHouseInfo.GetValue0();

            for (int i = 0; i < houses.Size(); i++)
            {
                LogicBuilding house = this.GetOrAssignCapitalHouseByAvatar(houses[i].GetValue32());

                if (house != null)
                {
                    house.GetAllianceMemberHomeComponent().SetName(houses[i].GetValue24());
                    house.GetBuildingCustomizeComponent().SetParts(houses[i].GetValue8());
                }
            }
        }

        /// <summary>The parts of the house of a member, null without a house. v17.360.13 LogicLevel::getBuildingCustomization (0x100BBCAF4).</summary>
        public LogicArrayList<LogicBuildingPartData> GetBuildingCustomization(LogicLong avatarId)
        {
            return this.GetCapitalHouseByAvatar(avatarId)?.GetBuildingCustomizeComponent()?.GetParts();
        }

        /// <summary>
        ///     Counts the levels of the finished buildings and traps, the walls as one building, and what the buildings are worth in a raid.
        ///     v17.360.13 LogicLevel::calculateCompletedCapitalUpgradeCountAndLoot (0x100BB04EC).
        /// </summary>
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

        /// <summary>
        ///     The clan has paid for an upgrade in the district that the player visits. v17.360.13 LogicLevel::applyCapitalUpgrade (0x100BBC174).
        /// </summary>
        /// <param name="name">The member who has paid.</param>
        /// <param name="value">What the member has paid.</param>
        public void ApplyCapitalUpgrade(AllianceCapitalUpgradeEntry entry, string name, int value)
        {
            if (this.GetState() != 4 || this.m_gameMode.GetVisitType() != 9 && this.m_gameMode.GetVisitType() != 7)
            {
                return;
            }

            LogicGameObject gameObject = this.GetGameObjectManager().GetGameObjectByID(entry.GetValue16());
            LogicBuilding wall = gameObject.IsWall() ? (LogicBuilding) gameObject : null;
            LogicGameObject upgradedObject = gameObject.ApplyCapitalUpgradeEntry(entry);

            if (wall != null && !wall.IsUpgrading())
            {
                // All walls of a district have the same level.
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

            if (entry.GetValue40() >= entry.GetTargetResources())
            {
                this.CalculateCompletedCapitalUpgradeCountAndLoot();
            }

            AllianceDistrictEntry district = this.m_capitalInfo.GetDistrict(this.m_value1296).Clone();

            district.SetValue24(this.m_numCapitalUpgrades);
            district.SetValue28(this.m_totalCapitalLoot);
            this.m_capitalInfo.UpdateDistrict(district);

            if (value >= 1 && !string.IsNullOrEmpty(name))
            {
                upgradedObject?.GetListener()?.Slot808(name, value);
            }
        }

        /// <summary>
        ///     Takes over the news about the districts of the clan. v17.360.13 LogicLevel::updateCapitalInfo (0x100BBC3D8): this level counts the upgrades of its own
        ///     district itself.
        /// </summary>
        public void UpdateCapitalInfo(AllianceCapitalInfo capitalInfo)
        {
            LogicArrayList<AllianceDistrictEntry> districts = capitalInfo.GetDistricts();

            for (int i = 0; i < districts.Size(); i++)
            {
                AllianceDistrictEntry district = districts[i];
                AllianceDistrictEntry current = this.m_capitalInfo.GetDistrict(district.GetValue8());

                if (current == null || (district.GetValue8() == this.m_value1296
                        ? (district.GetValue40()?.Size() ?? 0) != (current.GetValue40()?.Size() ?? 0)
                        : district.GetValue24() > current.GetValue24()))
                {
                    this.m_capitalInfo.UpdateDistrict(district.Clone());
                }
            }
        }

        /// <summary>
        ///     A member of the clan has changed the own house in the Clan Capital. v17.360.13 LogicLevel::refreshCapitalPlayerHouse (0x100BBC930).
        /// </summary>
        public bool RefreshCapitalPlayerHouse(AllianceDistrictCapitalHouseData houseData, int value)
        {
            if (houseData.GetValue32() == null || this.m_capitalHouseInfo == null || !this.m_capitalHouseInfo.UpdateCapitalHouseInfo(houseData))
            {
                return false;
            }

            LogicBuilding house = this.GetOrAssignCapitalHouseByAvatar(houseData.GetValue32());

            if (house != null)
            {
                house.GetBuildingCustomizeComponent().SetParts(houseData.GetValue8());
                house.GetAllianceMemberHomeComponent().Occupy(houseData.GetValue32());
                house.GetAllianceMemberHomeComponent().SetName(houseData.GetValue24());
                house.GetListener()?.RefreshState();
            }

            this.m_gameListener.CapitalPlayerHouseChanged(houseData.GetValue32(), value);
            return true;
        }

        /// <summary>
        ///     A member has left the clan. v17.360.13 LogicLevel::unoccupyCapitalPlayerHouse (0x100BBCA04): false when no house of the
        ///     Clan Capital belongs to the member.
        /// </summary>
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
            return this.m_npcVillage || this.m_value1296 != null ? this.m_playArea.GetStartX() : 3;
        }

        public int GetPlayAreaMinY(int villageType)
        {
            return this.m_npcVillage || this.m_value1296 != null ? this.m_playArea.GetStartY() : 3;
        }

        public int GetPlayAreaWidth(int villageType)
        {
            if (this.m_npcVillage || this.m_value1296 != null)
            {
                return this.m_playArea.GetEndX() - this.m_playArea.GetStartX() + 1;
            }

            return villageType == 1 ? 34 : 44;
        }

        public int GetPlayAreaHeight(int villageType)
        {
            if (this.m_npcVillage || this.m_value1296 != null)
            {
                return this.m_playArea.GetEndY() - this.m_playArea.GetStartY() + 1;
            }

            return villageType == 1 ? 34 : 44;
        }

        public void AreaPushThroughAir(int gameObjectId, int x, int y, int radius, int time, int maxHousingSpace, int team, int targetType, int pushX, int pushY, int distance,
                                       int totalHousingSpace)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);

            int offsetX = (int) ((2 * distance * pushX) & 0xFFFFFE00) / 100;
            int offsetY = (int) ((2 * distance * pushY) & 0xFFFFFE00) / 100;
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject parent = hitpointComponent.GetParent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == team)
                {
                    continue;
                }

                LogicMovementComponent movementComponent = parent.GetMovementComponent();

                if (movementComponent == null || parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                int housingSpace = ((LogicCharacter) parent).GetCharacterData().GetHousingSpace();

                if (housingSpace > totalHousingSpace || housingSpace > maxHousingSpace)
                {
                    continue;
                }

                if (parent.IsFlying() ? targetType == 1 : targetType == 0)
                {
                    continue;
                }

                int distanceX = x - parent.GetMidX();
                int distanceY = y - parent.GetMidY();

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius &&
                    (uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared &&
                    time >= 1 && !this.m_value923)
                {
                    if (movementComponent.GetMovementSystem().ManualPushBack(new LogicVector2(offsetX, offsetY), time, 0, true, true))
                    {
                        movementComponent.GetMovementSystem().SetValue77(true);
                        totalHousingSpace -= housingSpace;
                    }
                }
            }
        }

        public void AreaDamage(int gameObjectId, int x, int y, int radius, int damage, LogicData preferredTarget, int preferredTargetDamageMod, LogicEffectData hitEffect,
                               int team, LogicVector2 direction, int targetType, int immunityMask, int pushBackForce, int pushBackTime, int pushBackMaxHousingSpace,
                               bool healing, int heroDamageMultiplier, int maxUnitsHit, LogicGameObject attacker, int damageTHPercent, int pauseCombatComponentsMs,
                               int coneAngle, int coneDirection, bool hideImmunityVFX)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);
            LogicVector2 targetDirection = new LogicVector2();

            int maxHits = maxUnitsHit >= 1 ? maxUnitsHit : 0x7FFFFFFF;
            int hits = 0;
            int preferredDamage = preferredTargetDamageMod * damage / 100;
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0, size = components.Size(); i < size && i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject parent = hitpointComponent.GetParent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || hitpointComponent.GetHitpoints() == 0)
                {
                    continue;
                }

                if (hitpointComponent.GetTeam() == team)
                {
                    if (damage > 0 || parent.IsSiegeMachine())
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
                    if (parent.IsFlying() ? targetType == 1 : targetType == 0)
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

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius ||
                    (uint) (distanceX * distanceX + distanceY * distanceY) >= radiusSquared)
                {
                    continue;
                }

                if (immune)
                {
                    if (!hideImmunityVFX)
                    {
                        hitpointComponent.SetValue280(10);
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
                parent.GetCombatComponent()?.ReflectionHit(attacker);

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

                if (movementComponent != null && pushBackForce >= 1 && !this.m_value923)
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
                                      LogicGameObject attacker, int coneAngle, int coneDirection, bool hideImmunityVFX, int minRadius)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);
            LogicVector2 targetDirection = new LogicVector2();

            int maxHits = maxUnitsHit >= 1 ? maxUnitsHit : 0x7FFFFFFF;
            int hits = 0;
            uint radiusSquared = (uint) (radius * radius);
            uint minRadiusSquared = (uint) (minRadius * minRadius);
            uint innerRadiusSquared = (uint) (innerRadius * innerRadius);
            uint outerRadiusSquared = (uint) (outerRadius * outerRadius);

            for (int i = 0, size = components.Size(); i < size && i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject parent = hitpointComponent.GetParent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || hitpointComponent.GetHitpoints() == 0)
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
                    if (parent.IsFlying() ? targetType == 1 : targetType == 0)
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

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || distanceSquared >= radiusSquared || distanceSquared < minRadiusSquared)
                {
                    continue;
                }

                if (immune)
                {
                    if (!hideImmunityVFX)
                    {
                        hitpointComponent.SetValue280(10);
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
                parent.GetCombatComponent()?.ReflectionHit(attacker);

                if (movementComponent != null && pushBackForce >= 1 && !this.m_value923)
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
                               LogicVector2 direction, int targetType, int immunityMask, bool healing, int heroDamageMultiplier, bool increaseSlowly, bool affectsSiegeMachines)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);

            int preferredDamage = preferredTargetDamageMod * damage / 100;
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0, size = components.Size(); i < size && i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject parent = hitpointComponent.GetParent();

                if (!parent.IsValidTarget272() || parent.IsHidden() || !affectsSiegeMachines && parent.IsSiegeMachine() || hitpointComponent.GetHitpoints() == 0)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = parent.GetCombatComponent();

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) &&
                    parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) parent).GetCharacterData().IsUnderground())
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

                int targetX;
                int targetY;

                if (parent.GetMovementComponent() != null || parent.IsFlying())
                {
                    if (parent.IsFlying() ? targetType == 1 : targetType == 0)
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

                if ((uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                {
                    int targetDamage = LogicCombatComponent.IsPreferredTarget(preferredTarget, parent) ? preferredDamage : damage;

                    if (parent.IsHero())
                    {
                        targetDamage = targetDamage * heroDamageMultiplier / 100;
                    }

                    hitpointComponent.ApplyPoison(targetDamage, increaseSlowly);
                }
            }
        }

        /// <param name="effectType">0 shield, 1 immortality, 2 change of team, 3 walking through walls</param>
        public void AreaEffect(LogicSpell spell, int offsetX, int offsetY, int time, int team, int effectType)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);
            LogicSpellData spellData = spell.GetSpellData();
            LogicGameObject spellTarget = spell.GetValue448();

            int x = spell.GetMidX() + offsetX;
            int y = spell.GetMidY() + offsetY;
            int radius = spellData.GetRadius(spell.GetUpgradeLevel());
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject parent = hitpointComponent.GetParent();

                if ((parent.GetData().GetImmunityType() & spellData.GetValue1012()) != 0 || !parent.IsValidTarget272() || hitpointComponent.GetTeam() != team ||
                    hitpointComponent.GetHitpoints() < 1 || !spellData.GetAffectsSiegeMachines() && parent.IsSiegeMachine())
                {
                    continue;
                }

                if (spellTarget == null)
                {
                    int distanceX = x - parent.GetMidX();
                    int distanceY = y - parent.GetMidY();

                    if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius ||
                        (uint) (distanceX * distanceX + distanceY * distanceY) >= radiusSquared)
                    {
                        continue;
                    }
                }
                else if (parent != spellTarget)
                {
                    continue;
                }

                switch (effectType)
                {
                    case 0:
                        hitpointComponent.SetShield(time, spellData.GetShieldProtectionPercent(spell.GetUpgradeLevel()));
                        hitpointComponent.SetValue276(0);
                        break;
                    case 1:
                        hitpointComponent.SetImmortality(time);
                        hitpointComponent.SetValue276(0);
                        break;
                    case 2:
                        hitpointComponent.ChangeTeam(1 - team, time);
                        break;
                    case 3:
                        if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && !parent.IsFlying() && !parent.GetMovementComponent().IsInNotPassablePosition())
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

            combatComponent.Boost(damageBoostPercentage, attackSpeedBoost, boostTime / 4, damageBoostType);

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

            if (movementComponent != null)
            {
                movementComponent.GetMovementSystem().Boost(boost, boostTime, speedBoostType);
            }
        }

        public void AreaBoost(int x, int y, int radius, int speedBoost, int speedBoost2, int damageBoostPercentage, int attackSpeedBoost, int boostTime, int team,
                              bool boostLinkedToPoison, bool affectsSiegeMachines, int speedBoostType, int damageBoostType, LogicCharacter ignoreCharacter)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (hitpointComponent == null || parent.GetCombatComponent() == null || hitpointComponent.GetTeam() != team || parent == ignoreCharacter ||
                    !affectsSiegeMachines && parent.IsSiegeMachine())
                {
                    continue;
                }

                int distanceX = x - parent.GetMidX();
                int distanceY = y - parent.GetMidY();

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && hitpointComponent.GetHitpoints() >= 1 &&
                    (uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                {
                    this.BoostCharacter(parent, speedBoost, speedBoost2, damageBoostPercentage, attackSpeedBoost, boostTime, boostLinkedToPoison, speedBoostType,
                                        damageBoostType);
                }
            }
        }

        public void AreaBoostBuildings(int x, int y, int radius, int damageBoostPercentage, int attackSpeedBoost, int boostTime, int team, int boostType)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.COMBAT);
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicCombatComponent combatComponent = (LogicCombatComponent) components[i];
                LogicGameObject parent = combatComponent.GetParent();

                if (parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                    if (hitpointComponent != null)
                    {
                        int distanceX = x - parent.GetMidX();
                        int distanceY = y - parent.GetMidY();

                        if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && hitpointComponent.GetHitpoints() >= 1 &&
                            combatComponent.GetValue685() && (uint) (distanceX * distanceX + distanceY * distanceY) <= radiusSquared)
                        {
                            combatComponent.Boost(damageBoostPercentage, attackSpeedBoost, boostTime / 4, boostType);
                        }
                    }
                }
            }
        }

        public void AreaDoShrink(int x, int y, int radius, int speedBoostRatio, int hitpointsRatio, int time, int team, bool affectsSiegeMachines)
        {
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType) i);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (gameObject == null || !gameObject.IsValidTarget272() || !affectsSiegeMachines && gameObject.IsSiegeMachine())
                    {
                        continue;
                    }

                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                    if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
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
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            LogicSpellData spellData = spell.GetSpellData();
            LogicGameObject spellTarget = spell.GetValue448();

            int x = spell.GetMidX() + offsetX;
            int y = spell.GetMidY() + offsetY;
            int radius = spellData.GetRadius(spell.GetUpgradeLevel());
            int radiusSquared = radius * radius;

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                if (i == (int) LogicGameObjectType.PROJECTILE || i == (int) LogicGameObjectType.COMPOUND_BUILDING)
                {
                    continue;
                }

                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType) i);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (gameObject == null || !spellData.GetAffectsSiegeMachines() && gameObject.IsSiegeMachine() ||
                        (gameObject.GetData().GetImmunityType() & spellData.GetValue1012()) != 0)
                    {
                        continue;
                    }

                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                    if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) &&
                        gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) gameObject).GetCharacterData().IsUnderground())
                    {
                        continue;
                    }

                    LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                    if (hitpointComponent != null && hitpointComponent.GetTeam() != team)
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

                    if (spellTarget == null)
                    {
                        if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || (uint) distanceSquared >= (uint) radiusSquared)
                        {
                            continue;
                        }
                    }
                    else if (gameObject != spellTarget)
                    {
                        continue;
                    }

                    int freezeTime = radius != 0 ? time - distanceSquared * outerTimeReduction / radiusSquared : time;

                    if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE && ((LogicObstacle) gameObject).GetObstacleData().IsWater() && !nearestPoint)
                    {
                        bool frozen = gameObject.IsFrozen();

                        gameObject.Freeze(54000, 0, 100);
                        gameObject.RefreshPassable();
                        this.GetTileMap(this.m_currentStage).GetPathFinder().InvalidateCache();

                        if (!frozen && this.m_value1296 != null)
                        {
                            this.GetTileMap(this.m_currentStage).GetDeployArea().OnGameObjectMadePassable(gameObject);
                        }
                    }
                    else
                    {
                        gameObject.Freeze(freezeTime, (time - freezeTime) / 2, freezePercent);
                    }
                }
            }
        }

        public void AreaMakeUntargetable(int x, int y, int radius, int time, int team)
        {
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType) i);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (gameObject == null)
                    {
                        continue;
                    }

                    LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();
                    LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                    if (hitpointComponent != null && combatComponent != null && hitpointComponent.GetTeam() == team)
                    {
                        int distanceX = x - gameObject.GetMidX();
                        int distanceY = y - gameObject.GetMidY();

                        if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius &&
                            (uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                        {
                            combatComponent.SetUntargettable(time / 4);
                        }
                    }
                }
            }
        }

        public void AreaInvisibility(LogicSpell spell, int offsetX, int offsetY, int time)
        {
            LogicGameObjectManager gameObjectManager = this.m_gameObjectManagers[this.m_currentVillageType];
            LogicSpellData spellData = spell.GetSpellData();
            LogicGameObject spellTarget = spell.GetValue448();

            int x = spell.GetMidX() + offsetX;
            int y = spell.GetMidY() + offsetY;
            int radius = spellData.GetRadius(spell.GetUpgradeLevel());
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType) i);

                for (int j = 0; j < gameObjects.Size(); j++)
                {
                    LogicGameObject gameObject = gameObjects[j];

                    if (gameObject == null || (gameObject.GetData().GetImmunityType() & spellData.GetValue1012()) != 0 || gameObject.GetHitpointComponent() == null)
                    {
                        continue;
                    }

                    if (spellTarget == null)
                    {
                        int distanceX = x - gameObject.GetMidX();
                        int distanceY = y - gameObject.GetMidY();

                        if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius ||
                            (uint) (distanceX * distanceX + distanceY * distanceY) >= radiusSquared)
                        {
                            continue;
                        }
                    }
                    else if (gameObject != spellTarget)
                    {
                        continue;
                    }

                    gameObject.SetStealthTime(LogicMath.Max(gameObject.GetStealthTime(), time));
                    gameObject.SetValue269(spellData.GetOvergrowth());
                }
            }
        }

        public void AreaGrantSpecialAbility(int x, int y, int radius, LogicSpecialAbilityData abilityData, int abilityLevel, int team, bool affectsSiegeMachines,
                                            int immunityMask)
        {
            if (abilityData == null || abilityLevel < 0 || abilityLevel >= abilityData.GetLevelCount())
            {
                return;
            }

            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.COMBAT);
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (!affectsSiegeMachines && parent.IsSiegeMachine() || hitpointComponent == null || parent.GetMovementComponent() == null ||
                    hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() != team || (parent.GetData().GetImmunityType() & immunityMask) != 0)
                {
                    continue;
                }

                int distanceX = x - parent.GetMidX();
                int distanceY = y - parent.GetMidY();

                if ((uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = parent.GetSpecialAbilityComponent();

                    if (specialAbilityComponent == null)
                    {
                        specialAbilityComponent = new LogicSpecialAbilityComponent(parent);
                        parent.AddComponent(specialAbilityComponent);
                    }

                    specialAbilityComponent.AddSpecialAbility(abilityData, abilityLevel);
                }
            }
        }

        public void AreaStun(int x, int y, int radius, int time, int team, int targetType, bool affectsSiegeMachines, int immunityMask)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManagerById(this.m_currentVillageType).GetComponents(LogicComponentType.COMBAT);
            uint radiusSquared = (uint) (radius * radius);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();
                LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

                if (parent.IsHidden() || hitpointComponent == null || hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == team)
                {
                    continue;
                }

                bool immune = (parent.GetData().GetImmunityType() & immunityMask) != 0;

                if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding) parent).GetBuildingData().IsWall()))
                {
                    continue;
                }

                int targetX;
                int targetY;

                if (parent.GetMovementComponent() != null || parent.IsFlying())
                {
                    if (parent.IsFlying() ? targetType == 1 : targetType == 0)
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

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius &&
                    (uint) (distanceX * distanceX + distanceY * distanceY) < radiusSquared)
                {
                    if (immune)
                    {
                        hitpointComponent.SetValue280(10);
                    }
                    else
                    {
                        parent.Stun(time);
                    }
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

            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE || character.GetIsClonedUnit())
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

            if (data.GetHousingSpace() > 0)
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
    }
}
