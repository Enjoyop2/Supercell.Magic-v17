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
using Supercell.Magic.Logic.Message.Alliance;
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

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Level
{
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
			m_gameMode = gameMode;

			m_troopRequestMessage = string.Empty;
			m_warTroopRequestMessage = string.Empty;
			m_lastSeenNews = -1;
			m_readyForAttack = true;

			m_time = new LogicTime();
			m_gameListener = new LogicGameListener();
			m_achievementManager = new LogicAchievementManager(this);
			m_traderManager = new LogicTraderManager(this);
			m_actionsTracker.AddListener(m_achievementManager);
			m_taskManager = new LogicTaskManager(this);
			m_actionsTracker.AddListener(m_taskManager);
			m_allianceGamesManager = new LogicAllianceGamesManager(this);
			m_battlePassManager = new LogicBattlePassManager(this);
			m_progressTrackEventManager = new LogicProgressTrackEventManager(this);
			m_streakEventManager = new LogicStreakEventManager(this);
			m_layoutState = new LogicArrayList<int>();
			m_npcMapsSeen = new LogicBitList(LogicDataTables.GetTable(LogicDataType.NPC).GetItemCount());
			m_armyNames = new LogicArrayList<string>(LogicLevel.ARMY_PRESET_COUNT);
			m_armyPresets = new LogicArrayList<LogicArrayList<LogicDataSlot>>(LogicLevel.ARMY_PRESET_COUNT);
			m_superLicencesManager = new LogicSuperLicencesManager(this);
			m_rewardBoxManager = new LogicRewardBoxManager(this);
			m_intermediateStorageManager = new LogicIntermediateStorageManager(this);
			m_consumableManager = new LogicConsumableManager(this);
			m_forge = new LogicForge(this);
			m_upgradeTaskManager = new LogicUpgradeTaskManager(this);
			m_villagerApprenticeManager = new LogicVillagerApprenticeManager(this);
			m_reengagementManager = new LogicReengagementManager(this);
			m_dailyLoginManager = new LogicDailyLoginManager(this);
			m_gameObjectManagers = new LogicGameObjectManager[LogicLevel.VILLAGE_COUNT];
			m_workerManagers = new LogicWorkerManager[LogicLevel.VILLAGE_COUNT];
			m_tileMaps = new[]
			{
				new LogicTileMap(LogicLevel.TILEMAP_SIZE_X, LogicLevel.TILEMAP_SIZE_Y),
				new LogicTileMap(LogicLevel.VILLAGE2_TILEMAP_SIZE_X, LogicLevel.VILLAGE2_TILEMAP_SIZE_Y)
			};

			for (int i = 0; i < m_tileMaps.Length; i++)
			{
				m_tileMaps[i].GetPathFinder().SetValue18(true);
			}

			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				m_workerManagers[i] = new LogicWorkerManager(this);
				m_gameObjectManagers[i] = new LogicGameObjectManager(this, i);
			}

			m_levelWidth = LogicLevel.LEVEL_WIDTH;
			m_levelHeight = LogicLevel.LEVEL_HEIGHT;
			m_offerManager = new LogicOfferManager(this);
			m_miniLevelManager = new LogicMiniLevelManager(this);
			m_seasonalDefenseManager = new LogicSeasonalDefenseManager(this);
			m_playArea = new LogicRect(3, 3, 47, 47);
			m_cooldownManager = new LogicCooldownManager();
			m_battleLog = new LogicBattleLog(this);
			m_missionManager = new LogicMissionManager(this);
			m_layoutState = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
			m_layoutCooldown = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
			m_layoutDisabledUntil = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
			m_layoutStateVillage2 = new LogicArrayList<int>(LogicLevel.LAYOUT_COUNT);
			m_unplacedBuildings = new LogicArrayList<LogicDataSlot>();
			m_newShopBuildings = new LogicArrayList<int>();
			m_newShopTraps = new LogicArrayList<int>();
			m_newShopDecos = new LogicArrayList<int>();

			LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
			LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);
			LogicDataTable decoTable = LogicDataTables.GetTable(LogicDataType.DECO);

			m_newShopBuildings.EnsureCapacity(buildingTable.GetItemCount());

			for (int i = 0; i < buildingTable.GetItemCount(); i++)
			{
				m_newShopBuildings.Add(0);
			}

			m_newShopBuildings.EnsureCapacity(trapTable.GetItemCount());

			for (int i = 0; i < trapTable.GetItemCount(); i++)
			{
				m_newShopTraps.Add(0);
			}

			m_newShopBuildings.EnsureCapacity(decoTable.GetItemCount());

			for (int i = 0; i < decoTable.GetItemCount(); i++)
			{
				m_newShopDecos.Add(0);
			}

			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				m_layoutState.Add(0);
			}

			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				m_layoutCooldown.Add(0);
				m_layoutDisabledUntil.Add(0);
			}

			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				m_layoutStateVillage2.Add(0);
			}

			for (int i = 0; i < LogicLevel.ARMY_PRESET_COUNT; i++)
			{
				m_armyNames.Add(string.Empty);
				m_armyPresets.Add(new LogicArrayList<LogicDataSlot>());
			}

			for (int i = 0; i < LogicLevel.SAVED_ARMY_LOADOUT_COUNT; i++)
			{
				m_savedArmyLoadouts.Add(new LogicArmyLoadout(LogicArmyLoadout.TYPE_SAVED));
			}
		}

		public LogicGameMode GetGameMode()
		{
			return m_gameMode;
		}

		/// <summary>The event resource that the attack has taken from the buildings.</summary>
		public int GetValue1392()
		{
			return m_value1392;
		}

		public void SetValue1392(int value)
		{
			m_value1392 = value;
		}

		public LogicCalendar GetCalendar()
		{
			return m_gameMode.GetCalendar();
		}

		public LogicConfiguration GetLiveGlobalManager()
		{
			return m_gameMode.GetConfiguration();
		}

		public LogicGameListener GetGameListener()
		{
			return m_gameListener;
		}

		public void SetGameListener(LogicGameListener listener)
		{
			m_gameListener = listener;
		}

		public bool GetValue923()
		{
			return m_value923;
		}

		public void SetValue923(bool state)
		{
			m_value923 = state;
		}

		public void SetEditModeShown()
		{
			m_editModeShown = true;
		}

		public void SetValue921(bool seen)
		{
			m_value921 = seen;
		}

		public void SetHelpOpened(bool opened)
		{
			m_helpOpened = opened;
		}

		public void SetValue922(bool opened)
		{
			m_value922 = opened;
		}

		public int GetValue736()
		{
			return m_value736;
		}

		public void SetValue736(int stars)
		{
			m_value736 = stars;
		}

		public int GetState()
		{
			if (m_gameMode != null)
				return m_gameMode.GetState();
			return 0;
		}

		public LogicReplay GetReplay()
		{
			return m_gameMode.GetReplay();
		}

		/// <summary>The player can watch an attack with the army of a trainer again.</summary>
		public bool RecordNpcReplay()
		{
			return (m_matchType == 12 || m_matchType == 2) && LogicNpcAvatar.GetTrainerAvatar(m_homeOwnerAvatar) != null;
		}

		/// <summary>v17.360.13 LogicLevel::isNpcReplay (0x100BB4CE0)</summary>
		public bool IsNpcReplay()
		{
			return m_matchType == 2 && GetState() == 5;
		}

		/// <summary>The player is in their own home. v17.360.13 LogicLevel::isInHomeState (0x100BA05A8).</summary>
		public bool IsInHomeState()
		{
			return GetState() == 1 || GetState() == 4 && (m_gameMode.GetVisitType() == 7 || m_gameMode.GetVisitType() == 9);
		}

		/// <summary>A visitor of the own Clan Capital, who only looks at it. v17.360.13 LogicLevel::isCapitalScout (0x100BA09B4).</summary>
		public bool IsCapitalScout()
		{
			return GetState() == 4 && (m_gameMode.GetVisitType() == 10 || m_gameMode.GetVisitType() == 11);
		}

		/// <summary>v17.360.13 LogicLevel::allowLayoutChanges (0x100BBC4A0).</summary>
		/// <param name="value">Whether the change is allowed on a district that is shown without its layout editor.</param>
		public bool AllowLayoutChanges(bool value)
		{
			if (GetState() == 4 && m_value1296 != null)
			{
				return m_gameMode.GetVisitType() == 9 || m_gameMode.GetVisitType() == 7 && value;
			}

			return GetState() == 1;
		}

		/// <summary>The layout that is shown, and the war layout of a war base. v17.360.13 LogicLevel::isActiveLayout (0x100BBC4F0).</summary>
		public bool IsActiveLayout(int layoutId)
		{
			return GetActiveLayout(m_currentVillageType) == layoutId || m_currentVillageType == 0 && m_value1296 == null && m_warBase && m_warLayout == layoutId;
		}

		/// <summary>The buildings of a special event fight in this battle. v17.360.13 LogicLevel::getAllowSpecialBuildings (0x100BBCDC8).</summary>
		public bool GetAllowSpecialBuildings()
		{
			int state = GetState();
			int visitType = m_gameMode.GetVisitType();
			bool warVisit = state == 4 && (visitType == 1 || visitType == 3 || visitType == 4 || visitType == 5);

			if (state != 1 && (m_matchType == 5 || m_matchType == 7 || warVisit))
			{
				return false;
			}

			if (m_matchType == 3)
			{
				return m_gameMode.GetBattleModifierData() == null;
			}

			return m_matchType != 2 || m_npcData == null || m_npcData.GetAllowSpecialBuildings();
		}

		public void RemoveComponentFromComponentManager(LogicComponent component)
		{
			m_gameObjectManagers[component.GetParent().GetVillageType()].GetComponentManager().RemoveComponent(component);
		}

		public int GetMatchType()
		{
			return m_matchType;
		}

		public void SetMatchType(int matchType, LogicLong revengeId)
		{
			m_matchType = matchType;
			m_revengeId = revengeId;

			if (matchType == 2 || matchType == 9 || matchType == 12)
			{
				SetNpcVillage(true);
			}
			else
			{
				m_npcData = null;
			}
		}

		public LogicNpcData GetNpcData()
		{
			return m_npcData;
		}

		public void SetNpcData(LogicNpcData data)
		{
			m_npcData = data;
		}

		public void SetNpcVillageSize(LogicNpcAvatar npcAvatar)
		{
			if (m_currentVillageType == 1)
			{
				m_levelWidth = LogicLevel.VILLAGE2_LEVEL_WIDTH;
				m_levelHeight = LogicLevel.VILLAGE2_LEVEL_HEIGHT;
				m_playArea = new LogicRect(3, 3, 37, 37);
			}
			else if (npcAvatar.GetNpcData().GetCapitalDistrict() != null)
			{
				SetCapitalSize();
			}
			else if (npcAvatar.GetNpcData().UseFullMapSize())
			{
				m_levelWidth = LogicLevel.LEVEL_WIDTH;
				m_levelHeight = LogicLevel.LEVEL_HEIGHT;
				m_playArea = new LogicRect(3, 3, 47, 47);
			}
			else
			{
				m_levelWidth = LogicLevel.NPC_LEVEL_WIDTH;
				m_levelHeight = LogicLevel.NPC_LEVEL_HEIGHT;
				m_playArea = new LogicRect(0, 0, 44, 44);
			}
		}

		/// <summary>Part of LogicLevel::setHome (0x100BA3E34): the replay of a battle against a trainer has a player as the owner and says itself which map it is played on.</summary>
		private void LoadNpcReplayMap()
		{
			LogicJSONNumber homeTypeNumber = m_levelJSON.GetJSONNumber("npc_home_type");

			if (homeTypeNumber == null)
			{
				return;
			}

			int homeType = homeTypeNumber.GetIntValue();

			if (homeType == LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
			{
				m_matchType = 12;
				SetCapitalSize();
			}
			else
			{
				m_matchType = 2;
				m_levelWidth = homeType != 0 ? LogicLevel.NPC_LEVEL_WIDTH : LogicLevel.LEVEL_WIDTH;
				m_levelHeight = homeType != 0 ? LogicLevel.NPC_LEVEL_HEIGHT : LogicLevel.LEVEL_HEIGHT;
				m_playArea = homeType != 0 ? new LogicRect(0, 0, 44, 44) : new LogicRect(3, 3, 47, 47);
			}

			LogicJSONArray sceneryArray = m_levelJSON.GetJSONArray("npc_replay_sceneries");

			m_npcReplaySceneries = new LogicArrayList<LogicVillageBackgroundData>();
			m_npcReplaySceneries.Add(sceneryArray != null
											  ? (LogicVillageBackgroundData)LogicDataTables.GetDataById(sceneryArray.GetJSONNumber(0).GetIntValue(), LogicDataType.VILLAGE_BACKGROUND)
											  : LogicDataTables.GetDefaultVillageBackground(homeType, 0));
		}

		private void SetCapitalSize()
		{
			m_levelWidth = LogicLevel.LEVEL_WIDTH;
			m_levelHeight = LogicLevel.LEVEL_HEIGHT;
			m_playArea = new LogicRect(0, 0, 50, 50);
		}

		/// <summary>The units the clan is asked to fill the castle with.</summary>
		public void SetRequiredReinforcements(LogicArrayList<LogicDataSlot> units, bool max)
		{
			m_requiredReinforcements = units;
			m_requiredReinforcementsMax = max;
		}

		public void SetRequiredReinforcements(LogicArrayList<LogicDataSlot> units)
		{
			m_requiredReinforcements = units;
		}

		public void SetTroopRequestMessage(string message)
		{
			m_troopRequestMessage = message;
		}

		public void SetWarTroopRequestMessage(string message)
		{
			m_warTroopRequestMessage = message;
		}

		public int GetRemainingClockTowerBoostTime()
		{
			return m_remainingClockTowerBoostTime;
		}

		/// <summary>The boost of the builders as it was at the start of the sub tick.</summary>
		public int GetRemainingBuilderBoostTime()
		{
			return m_remainingBuilderBoostTime;
		}

		public int GetRemainingBuilderBoostSeconds()
		{
			return m_workerManagers[0].GetBoostTimeRemaining();
		}

		public int GetWarLayout()
		{
			return m_warLayout;
		}

		public int GetActiveLayout(int villageType)
		{
			return villageType == 0 ? m_activeLayout : m_activeLayoutVillage2;
		}

		/// <summary>The layout that is in use now. 7 is the one for friendly wars.</summary>
		public int GetLayoutIndex()
		{
			return GetLayoutIndex(m_currentVillageType);
		}

		public int GetLayoutIndex(int villageType)
		{
			int visitType = m_gameMode.GetVisitType();

			if (GetArrangedWar() && visitType != 5 && m_arrangedWarBase)
			{
				return 7;
			}

			if (m_matchType == 5 || m_matchType == 7 || visitType == 1 || visitType >= 3 && visitType <= 5 || m_gameMode.GetVillageType() == 1)
			{
				return m_warLayout;
			}

			return GetActiveLayout(villageType);
		}

		public void SetActiveLayout(int layout, int villageType)
		{
			if (villageType == 0)
			{
				m_activeLayout = layout;
			}
			else
			{
				m_activeLayoutVillage2 = layout;
			}
		}

		public void SetActiveWarLayout(int layout)
		{
			m_warLayout = layout;
		}

		public void SetLayoutCooldown(int layout, int sourceLayout)
		{
			// v17.360.13 LogicLevel::setLayoutCooldown (0x100BBAB4C)
			if (m_value1296 != null)
			{
				m_layoutDisabledUntil[layout] = layout == sourceLayout ? GetEndOfCapitalRaid() : m_layoutDisabledUntil[sourceLayout];
				return;
			}

			if (m_homeOwnerAvatar != null && m_currentVillageType == 0 && (layout & 0xFFFFFFFE) != 6 && layout != 12)
			{
				LogicGlobals globals = LogicDataTables.GetGlobals();

				if (m_homeOwnerAvatar.GetTownHallLevel() >= globals.GetChallengeBaseCooldownEnabledTownHall())
				{
					m_layoutCooldown[layout] = layout == sourceLayout ? 15 * globals.GetChallengeBaseSaveCooldown() : m_layoutCooldown[sourceLayout] / 15 * 15;
				}
			}
		}

		/// <summary>0 without a raid.</summary>
		private int GetEndOfCapitalRaid()
		{
			LogicArrayList<LogicCalendarEvent> events = m_gameMode.GetCalendar().GetActiveCalendarEvents();
			int currentTime = m_gameMode.GetCurrentTime();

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
			return layoutId < 12 && m_unlockedGemLayoutCount + 8 <= layoutId;
		}

		public int GetUnlockedGemLayoutCount()
		{
			return m_unlockedGemLayoutCount;
		}

		public void NewLayoutBought()
		{
			if (m_unlockedGemLayoutCount >= LogicDataTables.GetGlobals().GetLayoutCountWithGemPrice())
			{
				Debugger.Error("All layouts are already unlocked.");
			}

			m_unlockedGemLayoutCount += 1;
		}

		/// <summary>The layout the builder base defends with; the same as the active one unless the player chose another.</summary>
		public int GetDefensiveLayout()
		{
			return m_defensiveLayout;
		}

		public void SetDefensiveLayout(int layout)
		{
			m_defensiveLayout = layout;
		}

		public int GetLayoutCooldownEditTicks(int index)
		{
			return GetLiveGlobalManager().IsDynamicFeatureFlagOn("SkipCooldownCheckForFC") ? 0 : m_layoutCooldown[index];
		}

		public int GetLayoutState(int idx, int villageType)
		{
			return villageType != 1 ? m_layoutState[idx] : m_layoutStateVillage2[idx];
		}

		public void SetLayoutState(int layoutId, int villageType, int state)
		{
			(villageType == 0 ? m_layoutState : m_layoutStateVillage2)[layoutId] = state;
		}

		public int GetTownHallLevel(int villageType)
		{
			LogicBuilding townHall = m_gameObjectManagers[villageType].GetTownHall();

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
				villageType = m_currentVillageType;
			}

			if (m_value1296 != null)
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
			if (avatar != null && avatar.GetHasBeenInArrangedWar() && !m_arrangedWarBase)
			{
				SaveLayout(m_warBase ? m_warLayout : m_activeLayout, 7);
				m_arrangedWarBase = true;
			}
		}

		public void SaveLayout(int inputLayoutId, int outputLayoutId)
		{
			LogicArrayList<LogicComponent> layoutComponents = GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

			for (int i = 0; i < layoutComponents.Size(); i++)
			{
				LogicGameObject gameObject = layoutComponents[i].GetParent();
				LogicVector2 layoutPosition = gameObject.GetPositionLayout(inputLayoutId, false);
				LogicVector2 editModePosition = gameObject.GetPositionLayout(inputLayoutId, true);

				gameObject.SetPositionLayoutXY(layoutPosition.m_x, layoutPosition.m_y, gameObject.GetStageLayout(inputLayoutId, false), outputLayoutId, false);
				gameObject.SetPositionLayoutXY(editModePosition.m_x, editModePosition.m_y, gameObject.GetStageLayout(inputLayoutId, true), outputLayoutId, true);

				if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					LogicBuilding building = (LogicBuilding)gameObject;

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
					LogicTrap trap = (LogicTrap)gameObject;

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
					LogicHeroFlag heroFlag = (LogicHeroFlag)gameObject;

					heroFlag.SetDefendingHero(heroFlag.GetDefendingHero(inputLayoutId, false), outputLayoutId, false);
					heroFlag.SetDefendingHero(heroFlag.GetDefendingHero(inputLayoutId, true), outputLayoutId, true);
				}
			}
		}

		public int GetBuildingCount(bool includeDestructed, bool includeLocked)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.BUILDING);
			int cnt = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)gameObjects[i];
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
			m_aliveBuildingCount = GetBuildingCount(false, true);
			m_destructibleBuildingCount = GetBuildingCount(true, false);
		}

		public int GetTombStoneCnt()
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
			int cnt = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (((LogicObstacle)gameObjects[i]).GetObstacleData().IsTombstone())
				{
					++cnt;
				}
			}

			return cnt;
		}

		public bool CanAddTombstone(bool countGrassTombstones)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
			int cnt = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicObstacle obstacle = (LogicObstacle)gameObjects[i];

				if (countGrassTombstones && obstacle.IsGrassTombstone() || obstacle.IsTombstone())
				{
					++cnt;
				}
			}

			return cnt < (m_value1296 != null ? 150 : 80);
		}

		public int GetTallgrassCnt()
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
			int cnt = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (((LogicObstacle)gameObjects[i]).GetObstacleData().IsTallGrass())
				{
					++cnt;
				}
			}

			return cnt;
		}

		public void DefenseStateEnded()
		{
			if (m_npcAttack != null)
			{
				m_npcAttack.Destruct();
				m_npcAttack = null;
			}

			SetVisitorAvatar(null);
		}

		public void DefenseStateStarted(LogicAvatar avatar)
		{
			SetVisitorAvatar(avatar);

			if (m_npcAttack != null)
			{
				m_npcAttack.Destruct();
				m_npcAttack = null;
			}

			m_npcAttack = new LogicNpcAttack(this);
			RefreshBuildingCounts();

			if (m_battleLog != null)
			{
				m_battleLog.Destruct();
				m_battleLog = null;
			}

			m_battleLog = new LogicBattleLog(this);
			m_battleLog.CalculateAvailableResources(this, m_matchType);

			SetOwnerInformationToBattleLog();
		}

		public int GetRemainingClockTowerBoostSeconds()
		{
			LogicBuilding clockTower = m_gameObjectManagers[1].GetClockTower();

			if (clockTower != null && !clockTower.IsConstructing())
			{
				return clockTower.GetRemainingBoostTime();
			}

			return 0;
		}

		public LogicArrayList<LogicDataSlot> GetUnplacedBuildings()
		{
			return m_unplacedBuildings;
		}

		public int GetUnplacedBuildingCountPerData(LogicData data)
		{
			if (m_unplacedBuildings != null)
			{
				int cnt = 0;

				for (int i = 0; i < m_unplacedBuildings.Size(); i++)
				{
					if (m_unplacedBuildings[i].GetData() == data)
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
			if (m_unplacedBuildings != null)
			{
				int cnt = 0;

				for (int i = 0; i < m_unplacedBuildings.Size(); i++)
				{
					if (m_unplacedBuildings[i].GetData() == data && m_unplacedBuildings[i].GetCount() == upgradeLevel)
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
			for (int i = 0; m_unplacedBuildings != null && i < m_unplacedBuildings.Size(); i++)
			{
				if (m_unplacedBuildings[i].GetData() == data)
				{
					return m_unplacedBuildings[i];
				}
			}

			return null;
		}

		public bool UnplacedBuildingConsumed(LogicData data, int upgradeLevel)
		{
			if (m_unplacedBuildings != null)
			{
				for (int i = 0; i < m_unplacedBuildings.Size(); i++)
				{
					LogicDataSlot slot = m_unplacedBuildings[i];

					if (slot.GetData() == data && slot.GetCount() == upgradeLevel)
					{
						slot.SetCount(slot.GetCount() - 1);
						m_unplacedBuildings.Remove(i);

						return true;
					}
				}
			}

			return false;
		}

		public LogicDeco GetFirstStoredDecoration(LogicDecoData data)
		{
			LogicArrayList<LogicGameObject> decos = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.DECO);

			for (int i = 0; i < decos.Size(); i++)
			{
				if (decos[i].GetData() == data && decos[i].GetTileX() == -1 && decos[i].GetTileY() == -1)
				{
					return (LogicDeco)decos[i];
				}
			}

			return null;
		}

		/// <summary>v17.360.13 LogicLevel::getStoredDecorationCount (0x100BB30D0)</summary>
		public int GetStoredDecorationCount(LogicDecoData data)
		{
			LogicArrayList<LogicGameObject> decos = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.DECO);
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
			return m_storedDecos.TryGetValue(data.GetInstanceID(), out int count) ? count : 0;
		}

		/// <summary>v17.360.13 LogicLevel::moveAllDecosToLegacyStorage (0x100BB4B50)</summary>
		public void MoveAllDecosToLegacyStorage()
		{
			LogicArrayList<LogicGameObject> decos = new LogicArrayList<LogicGameObject>();
			decos.AddAll(m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.DECO));

			for (int i = 0; i < decos.Size(); i++)
			{
				LogicDecoData data = (LogicDecoData)decos[i].GetData();

				m_storedDecos[data.GetInstanceID()] = GetLegacyStoredDecorationCount(data) + 1;
				m_gameObjectManagers[m_currentVillageType].RemoveGameObject(decos[i]);
			}
		}

		public LogicOfferManager GetOfferManager()
		{
			return m_offerManager;
		}

		public bool GetValue920()
		{
			return m_value920;
		}

		public LogicAllianceGamesManager GetAllianceGamesManager()
		{
			return m_allianceGamesManager;
		}

		public LogicTraderManager GetTraderManager()
		{
			return m_traderManager;
		}

		public LogicProgressTrackEventManager GetProgressTrackEventManager()
		{
			return m_progressTrackEventManager;
		}

		public LogicStreakEventManager GetStreakEventManager()
		{
			return m_streakEventManager;
		}

		public LogicBattlePassManager GetBattlePassManager()
		{
			return m_battlePassManager;
		}

		public LogicSeasonalDefenseManager GetSeasonalDefenseManager()
		{
			return m_seasonalDefenseManager;
		}

		public LogicMiniLevelManager GetMiniLevelManager()
		{
			return m_miniLevelManager;
		}

		public int GetWidth()
		{
			return m_levelWidth;
		}

		public int GetHeight()
		{
			return m_levelHeight;
		}

		public int GetWidthInTiles(int villageType)
		{
			if (villageType == 1)
			{
				return LogicLevel.VILLAGE2_TILEMAP_SIZE_X;
			}

			return m_npcVillage || m_value1296 != null ? m_levelWidth >> 9 : LogicLevel.TILEMAP_SIZE_X;
		}

		public int GetHeightInTiles(int villageType)
		{
			if (villageType == 1)
			{
				return LogicLevel.VILLAGE2_TILEMAP_SIZE_Y;
			}

			return m_npcVillage || m_value1296 != null ? m_levelHeight >> 9 : LogicLevel.TILEMAP_SIZE_Y;
		}

		/// <summary>Whether the home was saved before the Builder Base had stages.</summary>
		public bool IsBeforeBuilderBaseStages()
		{
			return !m_npcVillage && m_levelExpansionVersion < LogicLevel.LEVEL_EXPANSION_VERSION;
		}

		public int GetLevelExpansionVersion()
		{
			return m_levelExpansionVersion;
		}

		public void SetLevelExpansionVersion(int version)
		{
			m_levelExpansionVersion = version;
		}

		public bool GetBattleEndPending()
		{
			return m_battleEndPending;
		}

		/// <param name="byPlayer">no further stage follows, even after a complete destruction</param>
		public void EndBattle(bool byPlayer)
		{
			m_battleEndPending = true;
			m_value666 = byPlayer;

			if (LogicDataTables.GetGlobals().UseDeployStep3StarsWarningPopup() && m_npcVillage && m_value1184 && m_npcData.GetNpcType() != LogicNpcData.TYPE_CHALLENGE &&
				m_npcData.GetDeployStepCount() >= 1 && m_battleLog.GetStars() == 3)
			{
				m_battleEndPending = false;
				m_value471 = true;
			}

			GetGameObjectManager().ClearRecalledUnits();
		}

		/// <summary>The battle is won with the help of deploy steps and the player still has to say how to go on.</summary>
		public bool GetValue471()
		{
			return m_value471;
		}

		public void EndNpcTutorial()
		{
			// v17.360.13 LogicLevel::endNpcTutorial (0x100BB2770)
			if (m_value471)
			{
				m_battleEndPending = true;
				m_value471 = false;
			}
		}

		public bool GetValue666()
		{
			return m_value666;
		}

		public int GetVillageType()
		{
			return m_currentVillageType;
		}

		public void SetCurrentVillageType(int villageType)
		{
			int previousVillageType = m_currentVillageType;
			int stageCount = previousVillageType == 1 ? m_maxUnlockedStage + 1 : 1;

			m_currentVillageType = villageType;
			m_battleLog.SetVillageType(villageType);

			m_levelWidth = villageType == 1 ? LogicLevel.VILLAGE2_LEVEL_WIDTH : LogicLevel.LEVEL_WIDTH;
			m_levelHeight = villageType == 1 ? LogicLevel.VILLAGE2_LEVEL_HEIGHT : LogicLevel.LEVEL_HEIGHT;
			m_playArea = villageType == 1 ? new LogicRect(3, 3, 37, 37) : new LogicRect(3, 3, 47, 47);

			for (int i = 0; i < stageCount; i++)
			{
				m_tileMaps[i].RemoveAllGameObjects();
			}

			m_gameObjectManagers[previousVillageType].SetVillageVisible(false);
			m_gameObjectManagers[villageType].SetVillageVisible(true);
		}

		public string GetArmyName(int armyId)
		{
			return m_armyNames[armyId];
		}

		public LogicArrayList<LogicDataSlot> GetArmyPreset(int id)
		{
			return m_armyPresets[id];
		}

		public void SetArmyPreset(int id, LogicArrayList<LogicDataSlot> slots)
		{
			LogicDataSlot.CopyArray(slots, m_armyPresets[id]);
		}

		/// <summary>Drops the units of a finished event from the saved armies.</summary>
		public void RemovePresetArmyCalendarTroops()
		{
			if (LogicDataTables.GetGlobals().CleanUpPresetArmiesFromCalendarUnits())
			{
				for (int i = 0; i < m_armyPresets.Size(); i++)
				{
					LogicArrayList<LogicDataSlot> slots = m_armyPresets[i];

					for (int j = slots.Size() - 1; j >= 0; j--)
					{
						if (!m_gameMode.GetCalendar().IsProductionEnabled((LogicCombatItemData)slots[j].GetData()))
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
					return m_savedArmyLoadouts[index];
				case LogicArmyLoadout.TYPE_FRIENDLY:
					return m_friendlyArmyLoadout;
				case LogicArmyLoadout.TYPE_ACTIVE:
					return m_activeArmyLoadout;
				default:
					Debugger.Warning("unknown loadoutType in getArmyLoadout");
					return m_activeArmyLoadout;
			}
		}

		public LogicArmyLoadout GetActiveArmyLoadout()
		{
			return m_activeArmyLoadout;
		}

		public LogicArmyLoadout GetFriendlyArmyLoadout()
		{
			return m_friendlyArmyLoadout;
		}

		public LogicArrayList<LogicArmyLoadout> GetSavedArmyLoadouts()
		{
			return m_savedArmyLoadouts;
		}

		/// <summary>Takes over the units and heroes of the loadout. The clan castle can keep what it had.</summary>
		public void SetActiveArmyLoadout(LogicArmyLoadout loadout, bool keepClanCastle)
		{
			for (int i = 0; i < LogicArmySlotType.COUNT; i++)
			{
				if (!keepClanCastle || i != LogicArmySlotType.CLAN_CASTLE)
				{
					m_activeArmyLoadout.SetSlots(i, loadout.GetSlots(i));
				}
			}

			if (!keepClanCastle)
			{
				SetRequiredReinforcementsFromLoadout(m_activeArmyLoadout);
			}
		}

		public void SetSavedArmyLoadout(LogicArmyLoadout loadout, int index)
		{
			m_savedArmyLoadouts[index] = new LogicArmyLoadout(loadout);
		}

		public void SetSavedArmyLoadout(LogicArmyLoadout loadout, int index, string name)
		{
			SetSavedArmyLoadout(loadout, index);
			m_savedArmyLoadouts[index].SetCustomName(name);
		}

		public void SetFriendlyArmyLoadout(LogicArmyLoadout loadout)
		{
			m_friendlyArmyLoadout = new LogicArmyLoadout(loadout);
		}

		/// <summary>The clan castle troops of the loadout become the troops that the player asks the clan for.</summary>
		public void SetRequiredReinforcementsFromLoadout(LogicArmyLoadout loadout)
		{
			m_requiredReinforcements = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
			{
				LogicClanCastleArmySlot slot = loadout.GetClanCastleSlotAt(i);
				m_requiredReinforcements.Add(new LogicDataSlot(slot.GetCombatItemData(), slot.GetCount()));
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
			ValidateArmyHeroesLoadout(loadout, flags);
			ValidateArmyUnitsLoadout(loadout, flags);
			ValidateArmyCCLoadout(loadout, flags);
		}

		public void ValidateArmyHeroesLoadout(LogicArmyLoadout loadout, int flags)
		{
			// v17.360.13 LogicLevel::validateArmyHeroesLoadout (0x100BB73F0)
			LogicHeroTavernComponent heroTavernComponent = m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

			if (heroTavernComponent == null && (flags & 12) != 12)
			{
				if ((flags & 8) == 0)
				{
					loadout.ClearSlots(LogicArmySlotType.HERO);
				}

				return;
			}

			if (m_homeOwnerAvatar == null)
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

			FillHeroesToArmyPresets(loadout, flags);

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
					slots.Add(new LogicHeroArmySlot(hero, slot.GetPetData(), ValidateHeroItemsAndFallbackToDefaultItems(flags, slot),
													LogicHeroArmySlot.IsModeAllowedForHero(slot.GetHeroMode(), hero)
														? slot.GetHeroMode()
														: m_homeOwnerAvatar.GetHeroMode(hero)));
				}
			}

			ValidateHeroPetsAndReplaceWithAvailable(flags, slots);
			loadout.SetSlots(LogicArmySlotType.HERO, slots);
		}

		/// <summary>One place for each hero slot of the hall.</summary>
		private void FillHeroesToArmyPresets(LogicArmyLoadout loadout, int flags)
		{
			// v17.360.13 LogicLevel::fillHeroesToArmyPresets (0x100BB5770)
			int count = m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent()?.GetNumHeroSlots() ?? 0;

			if (count == 0)
			{
				count = m_homeOwnerAvatar.GetHomeVillageHeroLineUp().Size();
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
				LogicCharacterItemData item = i < slot.GetItemDatas().Size() ? (LogicCharacterItemData)slot.GetItemDatas()[i] : null;

				items.Add(item != null && ((flags & 8) != 0 || m_homeOwnerAvatar.IsCharacterItemUnlocked(item)) &&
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
				LogicHeroArmySlot slot = (LogicHeroArmySlot)slots[i];
				LogicPetData pet = slot.GetPetData();

				if (pet != null && (flags & 8) == 0 && pet.GetRequiredLaboratoryLevel(0) > m_homeOwnerAvatar.GetPetShopLevel())
				{
					slot.TrySetPetData(null);
				}
			}
		}

		public void ValidateArmyUnitsLoadout(LogicArmyLoadout loadout, int flags)
		{
			// v17.360.13 LogicLevel::validateArmyUnitsLoadout (0x100BB7C50)
			if (m_homeOwnerAvatar != null)
			{
				ValidateArmyUnitSlots(loadout, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, flags);
				ValidateArmyUnitSlots(loadout, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL, flags);
				ValidateArmyUnitSlots(loadout, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE, flags);
			}
		}

		private void ValidateArmyUnitSlots(LogicArmyLoadout loadout, int combatItemType, int flags)
		{
			int slotType = LogicArmySlotType.GetUnitSlotType(combatItemType);
			LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();
			int freeCapacity = (flags & (slotType == LogicArmySlotType.SPELL ? 2 : 32)) != 0
				? 1000
				: m_gameObjectManagers[0].GetUnitProduction(combatItemType).GetMaxArmyCapacity();

			for (int i = 0; i < loadout.GetSlotsCount(slotType) && freeCapacity > 0; i++)
			{
				LogicArmySlot slot = loadout.GetSlotAt(slotType, i);
				LogicCombatItemData data = slot.GetCombatItemData();

				if (data == null || !IsValidArmyUnit(slotType, data, flags))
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
			if (data.GetVillageType() != 0 || (flags & 16) == 0 && !GetCalendar().IsProductionEnabled(data))
			{
				return false;
			}

			bool needsLicence = slotType == LogicArmySlotType.SPELL || (flags & 2) == 0;

			// The player can plan an army with a super troop before the licence is bought.
			if (needsLicence && !m_superLicencesManager.IsAllowed(data) &&
				(slotType != LogicArmySlotType.TROOP || !m_superLicencesManager.CouldBeAllowed(data)))
			{
				return false;
			}

			if ((flags & 2) != 0)
			{
				return true;
			}

			LogicBuilding productionHouse = m_gameObjectManagers[0].GetHighestBuilding(data.GetProductionHouseData());

			return productionHouse != null && data.IsUnlockedForProductionHouseLevel(productionHouse.GetUpgradeLevel(), this) &&
				   (slotType == LogicArmySlotType.SIEGE || m_value1272.IndexOf(data) == -1);
		}

		public void ValidateArmyCCLoadout(LogicArmyLoadout loadout, int flags)
		{
			// v17.360.13 LogicLevel::validateArmyCCLoadout (0x100BB8508)
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicBuilding allianceCastle = m_gameObjectManagers[0].GetAllianceCastle();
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

				if (data == null || (flags & 16) == 0 && !GetCalendar().IsProductionEnabled(data))
				{
					continue;
				}

				if ((flags & 2) == 0 && (data.GetVillageType() != 0 || data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()) ||
										 data.IsEnabledBySuperLicence() && !LogicSuperLicenceData.FindLicenceGivingItem(data).IsEnabled(GetCalendar())))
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
				SetRequiredReinforcementsFromLoadout(loadout);
			}
		}

		/// <summary>Makes the ready units and the attacking heroes those of the active army.</summary>
		public void ApplyActiveArmyLoadout(bool loading)
		{
			// v17.360.13 LogicLevel::applyActiveArmyLoadout (0x100BB0100)
			if (GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				ValidateArmyLoadout(m_activeArmyLoadout, 0);
				ApplyActiveArmyLoadoutToUnits();
				ApplyActiveArmyLoadoutToHeroes(loading);
				ApplyRequiredReinforcementsToActiveLoadout();
			}
		}

		public void ApplyActiveArmyLoadoutToUnits()
		{
			// v17.360.13 LogicLevel::applyActiveArmyLoadoutToUnits (0x100BB6DF4)
			ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
			ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
			ApplyActiveArmyLoadoutToUnits(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
		}

		/// <summary>Units need no training: the army camps take over the units of the loadout at once.</summary>
		public void ApplyActiveArmyLoadoutToUnits(int combatItemType)
		{
			// v17.360.13 LogicLevel::applyActiveArmyLoadoutToUnits (0x100BB9384)
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicArrayList<LogicDataSlot> units = playerAvatar.GetCombatItemCount(combatItemType);
			LogicArrayList<LogicDataSlot> newUnits = new LogicArrayList<LogicDataSlot>();
			int slotType = LogicArmySlotType.GetUnitSlotType(combatItemType);

			playerAvatar.SetActiveArmyLoadoutType(m_activeArmyLoadout.GetLoadoutType());

			for (int i = 0; i < units.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();

				if (data.GetVillageType() != 0)
				{
					continue;
				}

				int delta = (m_superLicencesManager.IsAllowed(data) ? m_activeArmyLoadout.GetSlotsItemCount(slotType, data) : 0) - units[i].GetCount();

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
					m_gameObjectManagers[0].GetComponentManager().RemoveUnitsFromStorages(data, -delta);
				}
			}

			for (int i = 0; i < m_activeArmyLoadout.GetSlotsCount(slotType); i++)
			{
				LogicArmySlot slot = m_activeArmyLoadout.GetSlotAt(slotType, i);
				int delta = slot.GetCount() - playerAvatar.GetUnitCount(slot.GetCombatItemData());

				if (delta != 0 && m_superLicencesManager.IsAllowed(slot.GetCombatItemData()))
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
				LogicCombatItemData data = (LogicCombatItemData)newUnits[i].GetData();
				LogicBuilding productionHouse = m_gameObjectManagers[0].GetHighestBuilding(data.GetProductionHouseData());

				for (int j = 0; productionHouse != null && j < newUnits[i].GetCount(); j++)
				{
					m_gameObjectManagers[0].UnitFinished(data, productionHouse);
				}
			}
		}

		public void ApplyActiveArmyLoadoutToHeroes(bool loading)
		{
			// v17.360.13 LogicLevel::applyActiveArmyLoadoutToHeroes (0x100BB6E2C)
			LogicHeroTavernComponent heroTavernComponent = m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

			if (heroTavernComponent == null || m_homeOwnerAvatar == null)
			{
				return;
			}

			ApplyArmyLoadoutToHeroes(m_activeArmyLoadout, heroTavernComponent);

			for (int i = 0; i < m_activeArmyLoadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
			{
				LogicHeroArmySlot slot = m_activeArmyLoadout.GetHeroSlotAt(i);
				LogicHeroData hero = slot.GetHeroData();

				if (hero == null || slot.GetHeroMode() == m_homeOwnerAvatar.GetHeroMode(hero))
				{
					continue;
				}

				if (loading)
				{
					slot.TrySetHeroMode(m_homeOwnerAvatar.GetHeroMode(hero));
				}
				else
				{
					m_homeOwnerAvatar.SetHeroMode(hero, slot.GetHeroMode());
					m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, hero, slot.GetHeroMode());
				}
			}
		}

		public void ApplyFriendlyArmyLoadoutToHeroes()
		{
			// v17.360.13 LogicLevel::applyFriendlyArmyLoadoutToHeroes (0x100BB9920)
			LogicHeroTavernComponent heroTavernComponent = m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

			if (heroTavernComponent == null || m_homeOwnerAvatar == null)
			{
				return;
			}

			ValidateArmyHeroesLoadout(m_friendlyArmyLoadout, 0);
			ApplyArmyLoadoutToHeroes(m_friendlyArmyLoadout, heroTavernComponent);

			for (int i = 0; i < m_friendlyArmyLoadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
			{
				LogicHeroArmySlot slot = m_friendlyArmyLoadout.GetHeroSlotAt(i);
				LogicHeroData hero = slot.GetHeroData();

				if (hero == null)
				{
					continue;
				}

				// The challenge changes the mode for one battle only.
				int heroMode = m_homeOwnerAvatar.GetHeroMode(hero);
				m_homeOwnerAvatar.SetPreviousHeroMode(hero, heroMode);
				m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(6, hero, heroMode);

				if (slot.GetHeroMode() != heroMode)
				{
					m_homeOwnerAvatar.SetHeroMode(hero, slot.GetHeroMode());
					m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, hero, slot.GetHeroMode());
				}
			}
		}

		/// <summary>The heroes of the loadout attack, with its pets and items.</summary>
		private void ApplyArmyLoadoutToHeroes(LogicArmyLoadout loadout, LogicHeroTavernComponent heroTavernComponent)
		{
			LogicAvatarChangeListener listener = m_homeOwnerAvatar.GetChangeListener();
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

				if (pet != m_homeOwnerAvatar.GetPet(hero, false))
				{
					LogicHeroData previousHero = pet != null ? m_homeOwnerAvatar.GetHeroForPet(pet) : null;

					if (previousHero != null)
					{
						m_homeOwnerAvatar.SetPet(previousHero, 0);
						listener.CommodityCountChanged(112, previousHero, 0);
					}

					m_homeOwnerAvatar.SetPet(hero, pet != null ? pet.GetGlobalID() : 0);
					listener.CommodityCountChanged(112, hero, pet != null ? pet.GetGlobalID() : 0);
				}

				LogicArrayList<LogicData> items = loadout.GetHeroSlotAt(i).GetItemDatas();

				for (int j = 0; j < items.Size(); j++)
				{
					LogicCharacterItemData item = (LogicCharacterItemData)items[j];
					LogicCharacterItemData previousItem = m_homeOwnerAvatar.GetEquippedCharacterItemInSlot(hero, j);

					if (item == previousItem)
					{
						continue;
					}

					if (previousItem != null)
					{
						m_homeOwnerAvatar.SetCharacterItemEquippedCharacter(previousItem, null);
						m_homeOwnerAvatar.SetCharacterItemEquippedSlot(previousItem, -1);
						listener.CommodityCountChanged(2, previousItem, 0);
						listener.CommodityCountChanged(3, previousItem, -1);
					}

					m_homeOwnerAvatar.SetCharacterItemEquippedCharacter(item, hero);
					m_homeOwnerAvatar.SetCharacterItemEquippedSlot(item, j);
					listener.CommodityCountChanged(2, item, hero.GetGlobalID());
					listener.CommodityCountChanged(3, item, j);
				}
			}
		}

		/// <summary>The army for friendly challenges is kept as a list of units on the avatar.</summary>
		public void ApplyFriendlyArmyLoadoutToUnits()
		{
			// v17.360.13 LogicLevel::applyFriendlyArmyLoadoutToUnits (0x100BB02A4)
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicArrayList<LogicDataSlot> units = playerAvatar.GetPresetUnitList(1);

			for (int i = 0; i < units.Size(); i++)
			{
				if (units[i].GetCount() > 0)
				{
					playerAvatar.CommodityCountChangeHelper(10, units[i].GetData(), -units[i].GetCount());
				}
			}

			playerAvatar.ClearPresetUnitList(1);
			ValidateArmyUnitsLoadout(m_friendlyArmyLoadout, 0);
			playerAvatar.SetFriendlyArmyLoadoutType(m_friendlyArmyLoadout.GetLoadoutType());

			for (int i = 0; i < LogicArmySlotType.CLAN_CASTLE; i++)
			{
				for (int j = 0; j < m_friendlyArmyLoadout.GetSlotsCount(i); j++)
				{
					LogicArmySlot slot = m_friendlyArmyLoadout.GetSlotAt(i, j);
					playerAvatar.CommodityCountChangeHelper(10, slot.GetCombatItemData(), slot.GetCount());
				}
			}
		}

		/// <summary>The troops of a friendly challenge have the highest level that the clan castle takes.</summary>
		public void RefreshFriendlyArmyClanCastleUnits()
		{
			// v17.360.13 LogicLevel::refreshFriendlyArmyClanCastleUnits (0x100BB01A4)
			if (m_homeOwnerAvatar == null)
			{
				return;
			}

			ValidateArmyLoadout(m_friendlyArmyLoadout, 0);

			for (int i = 0; i < m_friendlyArmyLoadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
			{
				LogicClanCastleArmySlot slot = m_friendlyArmyLoadout.GetClanCastleSlotAt(i);
				slot.TrySetLevel(slot.GetCombatItemData().GetMaxDonationLevel(m_homeOwnerAvatar.GetAllianceCastleLevel()));
			}

			GetPlayerAvatar().SetFriendlyAllianceUnits(m_friendlyArmyLoadout);
		}

		/// <summary>Shows in the active army what the player asks the clan for.</summary>
		public void ApplyRequiredReinforcementsToActiveLoadout()
		{
			// v17.360.13 LogicLevel::applyRequiredReinforcementsToActiveLoadout (0x100BB7308)
			m_activeArmyLoadout.ClearSlots(LogicArmySlotType.CLAN_CASTLE);

			for (int i = 0; i < m_requiredReinforcements.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)m_requiredReinforcements[i].GetData();
				int level = m_requiredReinforcementsMax
					? data.GetMaxDonationLevel(m_gameObjectManagers[0].GetAllianceCastle()?.GetUpgradeLevel() ?? -1)
					: 0;

				m_activeArmyLoadout.TryAddSlot(new LogicClanCastleArmySlot(data, m_requiredReinforcements[i].GetCount(), level));
			}
		}

		/// <summary>A new hero slot of the hall gives each army one more place.</summary>
		public void FixNewHeroSlotsToPresetArmyLoadouts()
		{
			// v17.360.13 LogicLevel::fixNewHeroSlotsToPresetArmyLoadouts (0x100BB985C)
			for (int i = 0; i < m_savedArmyLoadouts.Size(); i++)
			{
				FillHeroesToArmyPresets(m_savedArmyLoadouts[i], -1);
			}

			FillHeroesToArmyPresets(m_friendlyArmyLoadout, 0);
		}

		/// <summary>The attacking heroes with their pets and items, for a loadout that has no heroes.</summary>
		private void FillActiveHeroesToArmyLoadout(LogicArmyLoadout loadout)
		{
			// v17.360.13 LogicLevel::fillActiveHeroesToArmyLoadout (0x100BB501C)
			LogicBuilding heroTavern = m_gameObjectManagers[0].GetHeroTavern();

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
					m_homeOwnerAvatar.AddEquippedCharacterItems(hero, items);
				}

				loadout.GetSlots(LogicArmySlotType.HERO).Add(hero != null
																 ? new LogicHeroArmySlot(hero, m_homeOwnerAvatar.GetPet(hero, false), items,
																						 m_homeOwnerAvatar.GetHeroMode(hero))
																 : new LogicHeroArmySlot());
			}
		}

		/// <summary>Homes from before the army loadouts keep their attacking heroes in every army.</summary>
		private void MigrateHeroesToArmyLoadout()
		{
			// v17.360.13 LogicLevel::migrateHeroesToArmyLoadout (0x100BAEB3C)
			if (m_gameMode.GetState() != 1 || m_homeOwnerAvatar == null || !m_homeOwnerAvatar.IsClientAvatar())
			{
				return;
			}

			LogicHeroTavernComponent heroTavernComponent = m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();
			bool armyLoadoutsEnabled = GetLiveGlobalManager().IsArmyLoadoutsEnabled();

			for (int i = 0; heroTavernComponent != null && !armyLoadoutsEnabled && i < heroTavernComponent.GetNumHeroSlots(); i++)
			{
				if (heroTavernComponent.GetHeroFromAttackingLineUp(i) == null)
				{
					heroTavernComponent.FinalizeMigration();
					break;
				}
			}

			if (m_migratedArmyLoadouts || !armyLoadoutsEnabled)
			{
				return;
			}

			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

				if (m_homeOwnerAvatar.GetHeroState(hero) != 0 && hero.GetVillageType() == 0)
				{
					m_homeOwnerAvatar.SetHeroToFullHealth(hero, true);
				}
			}

			FillActiveHeroesToArmyLoadout(m_activeArmyLoadout);

			for (int i = 0; i < m_savedArmyLoadouts.Size(); i++)
			{
				if (m_savedArmyLoadouts[i].GetCustomName().Length == 0 && i < m_armyNames.Size())
				{
					m_savedArmyLoadouts[i].SetCustomName(m_armyNames[i]);
				}

				FillHeroesToArmyPresets(m_savedArmyLoadouts[i], 0);
			}
		}

		/// <summary>Homes from before the army loadouts: the trained units and the saved armies become loadouts.</summary>
		private void MigrateUnitsToArmyLoadout()
		{
			// v17.360.13 LogicLevel::migrateUnitsToArmyLoadout (0x100BAEF44)
			if (m_gameMode.GetState() != 1 || m_homeOwnerAvatar == null || !m_homeOwnerAvatar.IsClientAvatar() || m_migratedArmyLoadouts ||
				!GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return;
			}

			m_migratedArmyLoadouts = true;
			m_gameObjectManagers[0].GetUnitProduction().SpeedUp();

			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			int minHousing = 70 * m_gameObjectManagers[m_currentVillageType].GetComponentManager().GetTotalMaxHousing(0) / 100;

			if (playerAvatar.GetUnitsTotalCapacity() < minHousing && GetPreviousArmyTotalHousingCount() > minHousing)
			{
				CopyPreviousArmyToCurrent();
			}

			LogicArrayList<LogicDataSlot> friendlyUnits = playerAvatar.GetPresetUnitList(1);
			LogicLevel.SetArmyLoadoutUnits(m_friendlyArmyLoadout, friendlyUnits);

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
					LogicArmySlot slot = LogicArmySlot.TryCreate(slotType, (LogicCombatItemData)units[j].GetData(), units[j].GetCount(), 0);

					if (slot != null && slot.GetCount() != 0)
					{
						slots.Add(slot);
					}
				}

				m_activeArmyLoadout.SetSlots(slotType, slots);

				if (friendlyUnits.Size() == 0)
				{
					m_friendlyArmyLoadout.SetSlots(slotType, slots);
				}
			}

			if (!m_friendlyArmyLoadout.IsEmpty())
			{
				m_friendlyArmyLoadout.ClearSlots(LogicArmySlotType.HERO);
				FillActiveHeroesToArmyLoadout(m_friendlyArmyLoadout);
			}

			for (int i = 0; i < m_armyPresets.Size(); i++)
			{
				LogicArmyLoadout loadout = m_savedArmyLoadouts[i];
				LogicLevel.SetArmyLoadoutUnits(loadout, m_armyPresets[i]);

				if (!loadout.IsEmpty())
				{
					loadout.ClearSlots(LogicArmySlotType.HERO);
					FillActiveHeroesToArmyLoadout(loadout);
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
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();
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
			LogicArrayList<LogicDataSlot> units = GetPlayerAvatar().GetPresetUnitList(0);
			int housing = 0;

			for (int i = 0; i < units.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();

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
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicDataTable[] tables = { LogicDataTables.GetTable(LogicDataType.CHARACTER), LogicDataTables.GetTable(LogicDataType.SPELL) };

			for (int i = 0; i < tables.Length; i++)
			{
				for (int j = 0; j < tables[i].GetItemCount(); j++)
				{
					LogicCombatItemData data = (LogicCombatItemData)tables[i].GetItemAt(j);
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
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
			LogicDataTable itemTable = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

				if (hero.GetVillageType() != 0)
				{
					continue;
				}

				LogicArrayList<LogicCharacterItemData> items = new LogicArrayList<LogicCharacterItemData>();

				for (int j = 0; j < itemTable.GetItemCount(); j++)
				{
					LogicCharacterItemData item = (LogicCharacterItemData)itemTable.GetItemAt(j);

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

				FillCharacterItemsWithDefault(hero);
			}
		}

		internal void FillCharacterItemsWithDefault(LogicHeroData hero)
		{
			// v17.360.13 LogicLevel::fillCharacterItemsWithDefault (0x100BB4E8C)
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicAvatarChangeListener listener = playerAvatar.GetChangeListener();

			for (int i = 0; i < hero.GetItemSlotCount(); i++)
			{
				LogicCharacterItemData item = (LogicCharacterItemData)hero.GetDefaultItems()[i];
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
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
			LogicArrayList<LogicUnitSlot> units = playerAvatar.GetAllianceUnits();
			int[] freeCapacity = new int[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE + 1];

			for (int i = 0; i < freeCapacity.Length; i++)
			{
				freeCapacity[i] = playerAvatar.GetAllianceCastleTotalCapacity(i);
			}

			for (int i = 0; i < units.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();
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
			if (m_gameMode.GetState() != 1 || !GetLiveGlobalManager().IsArmyLoadoutsEnabled() || m_homeOwnerAvatar == null ||
				!m_homeOwnerAvatar.IsClientAvatar())
			{
				return;
			}

			LogicBoosterData booster = LogicDataTables.GetBoosterByName("BoostProduction", null);
			LogicClientAvatar playerAvatar = GetPlayerAvatar();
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
			return m_upgradeTaskManager;
		}

		public LogicForge GetForge()
		{
			return m_forge;
		}

		public LogicVillagerApprenticeManager GetVillagerApprenticeManager()
		{
			return m_villagerApprenticeManager;
		}

		public LogicLastSeenManager GetLastSeenManager()
		{
			return m_lastSeenManager;
		}

		public LogicEventRewardTrackManager GetEventRewardTrackManager()
		{
			return m_eventRewardTrackManager;
		}

		public LogicLastEventIdStore GetLastEventIdStore()
		{
			return m_lastEventIdStore;
		}

		public int GetLastPlayed()
		{
			return m_lastPlayed;
		}

		public LogicReengagementManager GetReengagementManager()
		{
			return m_reengagementManager;
		}

		public LogicDailyLoginManager GetDailyLoginManager()
		{
			return m_dailyLoginManager;
		}

		public LogicRewardBoxManager GetRewardBoxManager()
		{
			return m_rewardBoxManager;
		}

		public LogicIntermediateStorageManager GetIntermediateStorageManager()
		{
			return m_intermediateStorageManager;
		}

		public LogicConsumableManager GetConsumableManager()
		{
			return m_consumableManager;
		}

		public LogicSuperLicencesManager GetSuperLicencesManager()
		{
			return m_superLicencesManager;
		}

		public bool GetArrangedWar()
		{
			return m_warType == 1;
		}

		public int GetWarType()
		{
			return m_warType;
		}

		/// <summary>The home has a layout for friendly wars.</summary>
		public bool GetArrangedWarBase()
		{
			return m_arrangedWarBase;
		}

		public void SetArrangedWarBase(bool value)
		{
			m_arrangedWarBase = value;
		}

		public void SetWarType(int warType)
		{
			m_warType = warType;
		}

		public void SetShadow(bool shadow)
		{
			m_shadow = shadow;
		}

		/// <summary>The attacker of a clan war, the Legend League or a raid gets the hidden towers and the traps when the attack starts.</summary>
		public void StripAndStoreHiddenObjects()
		{
			if (m_matchType != 5 && m_matchType != 10 && m_matchType != 13)
			{
				return;
			}

			LogicGameObjectManager gameObjectManager = GetGameObjectManager();

			LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);

			m_warBuildings = new LogicJSONArray(buildings.Size());
			m_warTraps = new LogicJSONArray(traps.Size());

			for (int i = 0; i < buildings.Size();)
			{
				if (((LogicBuildingData)buildings[i].GetData()).IsHidden())
				{
					StripAndStoreGameObject(gameObjectManager, buildings[i], m_warBuildings);
				}
				else
				{
					i += 1;
				}
			}

			for (int i = traps.Size() - 1; i >= 0; i--)
			{
				if (!((LogicTrapData)traps[i].GetData()).IsVisible())
				{
					StripAndStoreGameObject(gameObjectManager, traps[i], m_warTraps);
				}
			}

			RefreshBuildingCounts();
		}

		private void StripAndStoreGameObject(LogicGameObjectManager gameObjectManager, LogicGameObject gameObject, LogicJSONArray jsonArray)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("data", new LogicJSONNumber(gameObject.GetData().GetGlobalID()));
			jsonObject.Put("id", new LogicJSONNumber(gameObject.GetGlobalID()));
			gameObject.SaveToSnapshot(jsonObject, 0, m_loadState);
			jsonArray.Add(jsonObject);
			gameObjectManager.RemoveGameObject(gameObject);
		}

		public LogicJSONArray GetWarBuildings()
		{
			return m_warBuildings;
		}

		public LogicJSONArray GetWarTraps()
		{
			return m_warTraps;
		}

		public LogicArrayList<LogicUnitSlot> GetWarCastleUnits()
		{
			return m_warCastleUnits;
		}

		public void SetWarBuildings(LogicJSONArray buildingArray)
		{
			m_warBuildings = buildingArray;
		}

		public void SetWarTraps(LogicJSONArray trapArray)
		{
			m_warTraps = trapArray;
		}

		public void SetWarCastleUnits(LogicArrayList<LogicUnitSlot> units)
		{
			m_warCastleUnits = units;
		}

		public LogicJSONArray RemoveWarBuildings()
		{
			LogicJSONArray warBuildings = m_warBuildings;
			m_warBuildings = null;
			return warBuildings;
		}

		public LogicJSONArray RemoveWarTraps()
		{
			LogicJSONArray warTraps = m_warTraps;
			m_warTraps = null;
			return warTraps;
		}

		public LogicArrayList<LogicUnitSlot> RemoveWarCastleUnits()
		{
			LogicArrayList<LogicUnitSlot> warCastleUnits = m_warCastleUnits;
			m_warCastleUnits = null;
			return warCastleUnits;
		}

		/// <summary>Puts back what StripAndStoreHiddenObjects took out. The defending units walk around it from now on.</summary>
		public void AddHiddenGameObjects(LogicJSONArray buildingArray, LogicJSONArray trapArray)
		{
			LogicGameObjectManager gameObjectManager = GetGameObjectManager();

			gameObjectManager.LoadGameObjectsJsonArray(buildingArray, true);
			gameObjectManager.LoadGameObjectsJsonArray(trapArray, true);

			LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (((LogicBuildingData)buildings[i].GetData()).IsHidden())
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
				((LogicHeroFlag)heroFlags[i]).RefreshPatrolPath();
			}
		}

		public void SetFriendlyChallengeClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
		{
			m_friendlyChallengeClanCastleUnits = units != null ? LogicLevel.CloneUnitSlots(units) : null;
		}

		public void SetLegendLeagueClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
		{
			m_legendLeagueClanCastleUnits = units != null ? LogicLevel.CloneUnitSlots(units) : null;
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
			m_upgradesCompletedAway.Clear();
		}

		/// <summary>Whether the player has seen the practice map, which opens with its town hall. v17.360.13 LogicLevel::setNpcUnlockSeen (0x100BB2CFC).</summary>
		public bool SetNpcUnlockSeen(LogicNpcData data)
		{
			if (data.GetNpcType() != LogicNpcData.TYPE_TUTORIAL || data.GetTutorialUnlockTownHallLevel() > GetTownHallLevel(0) + 1)
			{
				return false;
			}

			m_npcMapsSeen.Set(data.GetInstanceID(), true);
			return true;
		}

		/// <summary>v17.360.13 LogicLevel::isNpcUnlockSeen (0x100BB2C90)</summary>
		public bool IsNpcUnlockSeen(LogicNpcData data)
		{
			return data.GetNpcType() != LogicNpcData.TYPE_TUTORIAL || m_npcMapsSeen.Get(data.GetInstanceID());
		}

		/// <summary>v17.360.13 LogicLevel::setSupportedCreator (0x100BB4B24)</summary>
		public void SetSupportedCreator(string tag, int expiration)
		{
			m_creatorTag = tag;
			m_creatorExpiration = expiration;
		}

		/// <summary>v17.360.13 LogicLevel::hasCurrentSupportedCreator (0x100BB4AD4)</summary>
		public bool HasCurrentSupportedCreator()
		{
			return m_gameMode.GetCurrentTime() < m_creatorExpiration && m_creatorTag.Length != 0;
		}

		/// <summary>Remembers an upgrade that finished while the owner was not in the village. v17.360.13 LogicLevel::upgradeCompleted (0x100BBBE78).</summary>
		public void UpgradeCompleted(LogicData data, int upgradeLevel, bool force)
		{
			if (GetState() != 1 || force)
			{
				m_upgradesCompletedAway.Add(new LogicDataSlot(data, upgradeLevel));
			}
		}

		public void ClearUnplacedBuildings()
		{
			m_unplacedBuildings?.Clear();
		}

		public void ClearVillageBackgrounds()
		{
			m_villageBackgrounds.Clear();
			m_homeBackground = null;
			m_warBackground = null;

			for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
			{
				m_builderBaseBackgrounds[i] = null;
			}
		}

		public void ClearSeenVillageBackgrounds()
		{
			m_seenVillageBackgrounds.Clear();
		}

		public void ClearSkins()
		{
			m_skins.Clear();
		}

		public bool GetValue1216()
		{
			return m_value1216;
		}

		public void SetValue1216(bool value)
		{
			m_value1216 = value;
		}

		/// <summary>The seconds that the data of a goblin village gives for the attack, 0 for any other village.</summary>
		public int GetNpcLevelAttackTime()
		{
			return m_homeOwnerAvatar.IsNpcAvatar() ? ((LogicNpcAvatar)m_homeOwnerAvatar).GetNpcData().GetAttackTimeSeconds() : 0;
		}

		public void SetArmyPresetName(int armyId, string name)
		{
			m_armyNames[armyId] = string.Concat(name.EnumerateRunes().Take(16));
		}

		public bool IsReadyForAttack()
		{
			return m_readyForAttack;
		}

		public void SetReadyForAttack(bool ready)
		{
			m_readyForAttack = ready;
		}

		public LogicBattleLog GetBattleLog()
		{
			return m_battleLog;
		}

		public LogicTime GetLogicTime()
		{
			return m_time;
		}

		public LogicRect GetPlayArea()
		{
			return m_playArea;
		}

		public LogicAchievementManager GetAchievementManager()
		{
			return m_achievementManager;
		}

		public LogicActionsTracker GetActionsTracker()
		{
			return m_actionsTracker;
		}

		public LogicTaskManager GetTaskManager()
		{
			return m_taskManager;
		}

		public LogicMissionManager GetMissionManager()
		{
			return m_missionManager;
		}

		public LogicWorkerManager GetWorkerManagerById(int index)
		{
			return m_workerManagers[index];
		}

		/// <summary>The master builder of the Builder Base does the gear ups of the village. v17.360.13 LogicLevel::allocateGearUpWorker (0x100BA2578).</summary>
		public void AllocateGearUpWorker(LogicGameObject gameObject)
		{
			m_workerManagers[1].AllocateWorker(gameObject, true);
		}

		/// <summary>v17.360.13 LogicLevel::deallocateGearUpWorker (0x100BA2584)</summary>
		public void DeallocateGearUpWorker(LogicGameObject gameObject)
		{
			m_workerManagers[1].DeallocateWorker(gameObject);
		}

		public LogicGameObjectManager GetGameObjectManager()
		{
			return m_gameObjectManagers[m_currentVillageType];
		}

		public LogicGameObjectManager GetGameObjectManagerAt(int index)
		{
			return m_gameObjectManagers[index];
		}

		public LogicComponentManager GetComponentManager()
		{
			return m_gameObjectManagers[m_currentVillageType].GetComponentManager();
		}

		public LogicComponentManager GetComponentManagerById(int villageType)
		{
			return m_gameObjectManagers[villageType].GetComponentManager();
		}

		public LogicCooldownManager GetCooldownManager()
		{
			return m_cooldownManager;
		}

		/// <summary>The map battles and commands play on. Only the first Builder Base stage is simulated.</summary>
		public bool GetAllowDirectHeroControls()
		{
			return m_homeOwnerAvatar != null && m_homeOwnerAvatar.GetAllowDirectHeroControlWhenAttacked();
		}

		public LogicTileMap GetTileMap()
		{
			return m_tileMaps[0];
		}

		public LogicTileMap GetTileMap(int stage)
		{
			return m_tileMaps[stage];
		}

		public LogicClientAvatar GetPlayerAvatar()
		{
			if (GetState() != 1 && GetState() != 3)
			{
				return (LogicClientAvatar)m_visitorAvatar;
			}

			return (LogicClientAvatar)m_homeOwnerAvatar;
		}

		public int GetHomeOwnerStoreGroup()
		{
			return m_homeOwnerAvatar is LogicClientAvatar homeOwnerAvatar ? homeOwnerAvatar.GetStoreGroup() : 100;
		}

		public LogicAvatar GetHomeOwnerAvatar()
		{
			return m_homeOwnerAvatar;
		}

		public LogicAvatarChangeListener GetHomeOwnerAvatarChangeListener()
		{
			return m_homeOwnerAvatar.GetChangeListener();
		}

		/// <summary>In a battle, the league that the owner had at its start.</summary>
		public int GetHomeOwnerLeagueType()
		{
			if (m_gameMode.GetState() == 1 && m_homeOwnerAvatar.IsClientAvatar())
			{
				return ((LogicClientAvatar)m_homeOwnerAvatar).GetLeagueType();
			}

			return m_homeOwnerLeagueType;
		}

		public LogicAvatar GetVisitorAvatar()
		{
			return m_visitorAvatar;
		}

		public LogicClientHome GetHome()
		{
			return m_home;
		}

		public void SetHome(LogicClientHome home, bool replay, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar)
		{
			m_home = home;
			m_levelJSON = (LogicJSONObject)LogicJSONParser.Parse(home.GetHomeJSON());
			m_offerManager.Init(homeOwnerAvatar is LogicClientAvatar homeOwnerClientAvatar ? homeOwnerClientAvatar.GetStoreGroup() : 100);

			LogicJSONBoolean warBaseBoolean = m_levelJSON.GetJSONBoolean("war_base");

			if (warBaseBoolean != null)
			{
				m_warBase = warBaseBoolean.IsTrue();
			}

			LogicJSONBoolean arrangedWarBoolean = m_levelJSON.GetJSONBoolean("arr_war_base");

			if (arrangedWarBoolean != null)
			{
				m_arrangedWarBase = arrangedWarBoolean.IsTrue();
			}

			LogicJSONObject allianceGamesObject = m_levelJSON.GetJSONObject("alliance_games");

			if (allianceGamesObject != null)
			{
				m_allianceGamesManager.Load(allianceGamesObject);
			}

			LogicJSONObject traderObject = m_levelJSON.GetJSONObject("trader");

			if (traderObject != null)
			{
				m_traderManager.Load(traderObject);
			}

			LogicJSONObject battlePassObject = m_levelJSON.GetJSONObject("battlepass");

			if (battlePassObject != null)
			{
				m_battlePassManager.Load(battlePassObject);
			}

			LogicJSONObject progressTrackEventObject = m_levelJSON.GetJSONObject("progress_track_event");

			if (progressTrackEventObject != null)
			{
				m_progressTrackEventManager.Load(progressTrackEventObject);
			}

			LogicJSONObject seasonalDefenseObject = m_levelJSON.GetJSONObject("seasonal_defense");

			if (seasonalDefenseObject != null)
			{
				m_seasonalDefenseManager.Load(seasonalDefenseObject);
			}

			LogicJSONObject streakEventObject = m_levelJSON.GetJSONObject("streak_event");

			if (streakEventObject != null)
			{
				m_streakEventManager.Load(streakEventObject);
			}

			LogicJSONObject intermediateStorageObject = m_levelJSON.GetJSONObject("intermediate_storage");

			if (intermediateStorageObject != null)
			{
				m_intermediateStorageManager.Load(intermediateStorageObject);
			}

			LogicJSONObject rewardBoxesObject = m_levelJSON.GetJSONObject("reward_boxes");

			if (rewardBoxesObject != null)
			{
				m_rewardBoxManager.Load(rewardBoxesObject);
			}

			LogicJSONObject consumableObject = m_levelJSON.GetJSONObject("consumable");

			if (consumableObject != null)
			{
				m_consumableManager.Load(consumableObject);
			}

			LogicJSONObject reengageObject = m_levelJSON.GetJSONObject("reengage");

			if (reengageObject != null)
			{
				m_reengagementManager.Load(reengageObject, homeOwnerAvatar);
			}

			LogicJSONObject dailyLoginObject = m_levelJSON.GetJSONObject("dailylogin");

			if (dailyLoginObject != null)
			{
				m_dailyLoginManager.Load(dailyLoginObject);
			}

			LogicJSONObject superLicencesObject = m_levelJSON.GetJSONObject("superlicences");

			if (superLicencesObject != null)
			{
				m_superLicencesManager.Load(superLicencesObject);
			}

			LogicJSONObject miniLevelManagerObject = m_levelJSON.GetJSONObject("mini_level_manager");

			if (miniLevelManagerObject != null)
			{
				m_miniLevelManager.Load(miniLevelManagerObject);
			}

			LogicJSONObject lastEventIdStoreObject = m_levelJSON.GetJSONObject("last_event_id_store");

			if (lastEventIdStoreObject != null)
			{
				m_lastEventIdStore.Load(lastEventIdStoreObject);
			}

			LogicJSONObject lastSeenObject = m_levelJSON.GetJSONObject("last_seen_manager");

			if (lastSeenObject != null)
			{
				m_lastSeenManager.Load(lastSeenObject);
			}

			LogicJSONObject eventRewardTrackObject = m_levelJSON.GetJSONObject("event_reward_track_manager");

			if (eventRewardTrackObject != null)
			{
				m_eventRewardTrackManager.Load(eventRewardTrackObject);
			}

			if (m_npcData?.GetCapitalDistrict() != null)
			{
				m_value1296 = m_npcData.GetCapitalDistrict();
				m_capitalInfo = AllianceCapitalInfo.MakeDefaultCapitalInfo(m_value1296);
				SetCapitalSize();
			}

			LogicJSONNumber unlockedGemLayoutsNumber = m_levelJSON.GetJSONNumber("unlocked_gem_layouts");
			m_unlockedGemLayoutCount = unlockedGemLayoutsNumber != null ? unlockedGemLayoutsNumber.GetIntValue() : 0;
			m_maxUnlockedStage = LogicJSONHelper.GetInt(m_levelJSON, "unlocked_stages", 0) > 0 ? 1 : 0;
			m_npcMapsSeen.ReadFromJSON(m_levelJSON.GetJSONObject("npc_maps_seen"), LogicDataTables.GetTable(LogicDataType.NPC).GetItemCount());

			LogicJSONNumber activeLayoutNumber = m_levelJSON.GetJSONNumber("active_layout");

			if (activeLayoutNumber != null)
			{
				m_activeLayout = activeLayoutNumber.GetIntValue();
			}

			LogicJSONNumber activeLayout2Number = m_levelJSON.GetJSONNumber("act_l2");

			if (activeLayout2Number != null)
			{
				m_activeLayoutVillage2 = activeLayout2Number.GetIntValue();
			}

			if (m_activeLayout < 0)
			{
				m_activeLayout = 0;
			}

			if (m_activeLayoutVillage2 < 0)
			{
				m_activeLayoutVillage2 = 0;
			}

			LogicJSONNumber warLayoutNumber = m_levelJSON.GetJSONNumber("war_layout");

			if (warLayoutNumber != null)
			{
				m_warLayout = warLayoutNumber.GetIntValue();
			}
			else
			{
				m_warLayout = m_warBase ? 1 : m_activeLayout;
			}

			LogicJSONNumber defensiveLayoutNumber = m_levelJSON.GetJSONNumber("defensive_layout");
			m_defensiveLayout = defensiveLayoutNumber != null ? defensiveLayoutNumber.GetIntValue() :
				m_value1296 != null ? m_activeLayout : m_activeLayoutVillage2;

			if (m_warLayout < 0)
			{
				m_warLayout = 0;
			}

			for (int i = 0; i < m_layoutState.Size(); i++)
			{
				m_layoutState[i] = 0;
			}

			LogicJSONArray layoutStateArray = m_levelJSON.GetJSONArray("layout_state");

			if (layoutStateArray != null)
			{
				int arraySize = layoutStateArray.Size();

				for (int i = 0; i < m_layoutState.Size(); i++)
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
							m_layoutState[i] = num;
						}
					}
				}
			}

			for (int i = 0; i < m_layoutStateVillage2.Size(); i++)
			{
				m_layoutStateVillage2[i] = 0;
			}

			LogicJSONArray layoutState2Array = m_levelJSON.GetJSONArray("layout_state2");

			if (layoutState2Array != null)
			{
				int arraySize = layoutState2Array.Size();

				for (int i = 0; i < m_layoutStateVillage2.Size(); i++)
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
							m_layoutStateVillage2[i] = num;
						}
					}
				}
			}

			for (int i = 0; i < m_layoutCooldown.Size(); i++)
			{
				m_layoutCooldown[i] = 0;
			}

			LogicJSONArray layoutCooldownArray = m_levelJSON.GetJSONArray("layout_cooldown");

			if (layoutCooldownArray != null)
			{
				int arraySize = layoutCooldownArray.Size();

				for (int i = 0; i < m_layoutCooldown.Size(); i++)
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
							m_layoutCooldown[i] = num;
						}
					}
				}
			}

			LogicJSONArray layoutDisabledUntilArray = m_levelJSON.GetJSONArray("layout_disabled_until");

			for (int i = 0; i < m_layoutDisabledUntil.Size(); i++)
			{
				m_layoutDisabledUntil[i] = layoutDisabledUntilArray != null && i < layoutDisabledUntilArray.Size() ?
					LogicMath.Max(layoutDisabledUntilArray.GetJSONNumber(i)?.GetIntValue() ?? 0, 0) : 0;
			}

			if (m_unplacedBuildings != null)
			{
				m_unplacedBuildings.Clear();
			}

			LogicJSONArray unplacedArray = m_levelJSON.GetJSONArray("unplaced");

			if (unplacedArray != null)
			{
				int arraySize = unplacedArray.Size();

				for (int i = 0; i < arraySize; i++)
				{
					LogicDataSlot dataSlot = new LogicDataSlot(null, 0);
					dataSlot.ReadFromJSON(unplacedArray.GetJSONObject(i));
					AddUnplacedBuilding(dataSlot);
				}
			}

			LogicJSONHelper.CopyMapFromJSON(m_levelJSON.GetJSONArray("stored_decos"), m_storedDecos);

			m_gameMode.GetCalendar().LoadProgress(m_levelJSON);
			m_lastPlayed = LogicJSONHelper.GetInt(m_levelJSON, "last_played", 0);
			LoadSkins();
			LoadVillageBackgrounds();

			if (m_gameMode.GetState() == 1)
			{
				RefreshHeroesRandomSkins(homeOwnerAvatar);
				RefreshVillagesRandomBackgrounds(homeOwnerAvatar);
			}

			LogicLevel.LoadOwnedData(m_levelJSON.GetJSONArray("temp_troops_currently_available"), m_tempTroopsCurrentlyAvailable, data => data is LogicCombatItemData);
			m_legendLeagueClanCastleUnits = LogicLevel.LoadUnitSlots(m_levelJSON.GetJSONArray("leg_cc"));
			m_friendlyChallengeClanCastleUnits = LogicLevel.LoadUnitSlots(m_levelJSON.GetJSONArray("fc_cc"));

			LogicJSONNumber waveNumObject = m_levelJSON.GetJSONNumber("wave_num");

			if (waveNumObject != null)
			{
				if (GetState() != 1)
				{
					m_waveNumber = waveNumObject.GetIntValue();
				}
			}

			if (LogicJSONHelper.GetBool(m_levelJSON, "arrWar"))
			{
				m_warType = 1;
			}

			bool war = LogicJSONHelper.GetBool(m_levelJSON, "war");
			bool direct = LogicJSONHelper.GetBool(m_levelJSON, "direct");

			if (LogicJSONHelper.GetBool(m_levelJSON, "legendary"))
			{
				SetMatchType(10, null);
			}
			else if (LogicJSONHelper.GetBool(m_levelJSON, "direct2"))
			{
				SetMatchType(8, null);
			}
			else if (direct)
			{
				SetMatchType(war ? 7 : 3, null);
			}
			else if (war)
			{
				SetMatchType(5, null);
			}
			else if (LogicJSONHelper.GetBool(m_levelJSON, "capitalRaid"))
			{
				SetMatchType(13, null);
			}
			else if (LogicJSONHelper.GetBool(m_levelJSON, "capitalFriendly"))
			{
				SetMatchType(11, null);
			}

			if (homeOwnerAvatar.IsNpcAvatar())
			{
				SetNpcVillageSize((LogicNpcAvatar)homeOwnerAvatar);
			}
			else if (GetState() == 5)
			{
				LoadNpcReplayMap();
			}

			if (!m_npcVillage)
			{
				LogicJSONNumber expVerNumber = m_levelJSON.GetJSONNumber("exp_ver");

				if (expVerNumber != null)
				{
					m_levelExpansionVersion = expVerNumber.GetIntValue();
				}
				else
				{
					m_levelExpansionVersion = 0;
				}
			}

			bool ownPlayArea = m_npcVillage || m_value1296 != null;

			m_gameObjectManagers[0].SetPlayArea(ownPlayArea ? m_playArea : new LogicRect(3, 3, 47, 47));
			m_gameObjectManagers[1].SetPlayArea(ownPlayArea ? m_playArea : new LogicRect(3, 3, 37, 37));

			if (m_matchType == 9 && LogicJSONHelper.GetInt(m_levelJSON, "unlocked_stages", 0) >= 1)
			{
				// LogicLevel::setHome (0x100BA5C0C) splits the trainer map before loading stage zero.
				int last = LogicJSONHelper.GetInt(m_levelJSON, "unlocked_stages", 0);
				m_value1376 = new LogicArrayList<LogicJSONObject>(last + 1);
				string village = LogicJSONParser.CreateJSONString(m_levelJSON);
				for (int stage = 0; stage <= last; stage++)
				{
					LogicJSONObject map = LogicJSONParser.ParseObject(village);
					LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("buildings2"));
					LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("traps2"));
					LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("decos2"));
					LogicLevel.RemoveObjectsNotInStage(stage, map.GetJSONArray("obstacles2"));
					if (stage > 0)
						map.Put("stage", new LogicJSONNumber(stage));
					m_value1376.Add(map);
				}
				m_levelJSON = GetBuilderBaseChallengeNextStage();
			}

			if (m_matchType == 8 || m_matchType == 9)
			{
				m_gameObjectManagers[0].LoadFromSnapshot(m_levelJSON);
				m_gameObjectManagers[1].LoadFromSnapshot(m_levelJSON);
				m_value920 = true;
				m_stage = LogicJSONHelper.GetInt(m_levelJSON, "stage", 0);
			}
			else if (m_matchType == 3 || m_matchType == 5 || m_matchType == 7 || m_matchType == 10 ||
					 m_matchType == 11 || m_matchType == 12 || m_matchType == 13 ||
					 m_gameMode.GetVisitType() == 1 ||
					 m_gameMode.GetVisitType() == 2 ||
					 m_gameMode.GetVisitType() == 3 ||
					 m_gameMode.GetVisitType() == 4 ||
					 m_gameMode.GetVisitType() == 5 ||
					 IsCapitalScout())
			{
				m_loadState = LogicJSONHelper.GetBool(m_levelJSON, "load_state");
				m_gameObjectManagers[0].LoadFromSnapshot(m_levelJSON, m_loadState);
				m_value920 = true;

				if ((m_matchType == 5 || m_matchType == 10) && LogicDataTables.GetGlobals().ReadyForWarAttackCheck())
				{
					m_readyForAttack = false;
				}
			}
			else
			{
				m_gameObjectManagers[0].Load(m_levelJSON);
				m_gameObjectManagers[1].Load(m_levelJSON);
				m_cooldownManager.Load(m_levelJSON);
				m_offerManager.Load(m_levelJSON);
				m_upgradeTaskManager.Load(m_levelJSON);
			}

			if (m_matchType != 8 && m_matchType != 9)
			{
				m_gameMode.GetCalendar().GetFastForwardHelper().Load(m_levelJSON);
			}

			if (!m_npcVillage && GetState() != 4)
			{
				if (GetState() != 5)
				{
					while (m_levelExpansionVersion < LogicLevel.LEVEL_EXPANSION_VERSION && LevelExpansionVersionUpgrade(m_levelExpansionVersion, homeOwnerAvatar))
					{
						m_levelExpansionVersion += 1;
					}
				}

				m_shopPersonalisation = !LogicJSONHelper.GetBool(m_levelJSON, "disableShopPersonalisation");
				m_lastNewsStorySeen = LogicJSONHelper.GetInt(m_levelJSON, "lastNewsStorySeen", 0);
				m_lastNameChange = LogicJSONHelper.GetInt(m_levelJSON, "last_name_change", 0);
				m_creatorTag = LogicJSONHelper.GetString(m_levelJSON, "creator_tag", string.Empty, false);
				m_creatorExpiration = LogicJSONHelper.GetInt(m_levelJSON, "creator_expiration", 0);
				LogicDataSlot.ReadFromJSON(m_levelJSON.GetJSONArray("upgradesCompletedAway"), m_upgradesCompletedAway);
				m_numCapitalUpgrades = LogicJSONHelper.GetInt(m_levelJSON, "num_capital_upgrades", 0);
				m_totalCapitalLoot = LogicJSONHelper.GetInt(m_levelJSON, "total_capital_loot", 0);
				m_forge.Load(m_levelJSON);
				m_parentalConsent = LogicJSONHelper.GetBool(m_levelJSON, "parentalConsent");
				m_resourceFestActive = LogicJSONHelper.GetBool(m_levelJSON, "resourceFestActive");
				LogicJSONHelper.CopyIntArray(m_levelJSON.GetJSONArray("resourceFestBuildingTypes"), m_resourceFestBuildingTypes);
				m_lastAdvisedPrivacy = LogicJSONHelper.GetInt(m_levelJSON, "lastAdvisedPrivacy", 0);
				m_autoTrain = m_levelJSON.GetJSONBoolean("autoTrain")?.IsTrue() ?? true;
				LogicJSONHelper.CopyIntArray(m_levelJSON.GetJSONArray("anniversaryRewards"), m_anniversaryRewards);
			}

			if (!m_npcVillage)
			{
				m_villagerApprenticeManager.Load(m_levelJSON);
			}

			RefreshBuildingCounts();
			RefreshCapitalPlayerHouseGameObjects();

			SetHomeOwnerAvatar(homeOwnerAvatar);
			SetVisitorAvatar(visitorAvatar);
		}

		private void LoadSkins()
		{
			LogicLevel.LoadOwnedData(m_levelJSON.GetJSONArray("skins"), m_skins, data => data is LogicSkinData skin && !skin.IsDefaultSkin());
			LogicLevel.LoadOwnedData(m_levelJSON.GetJSONArray("selected_random_skins"), m_selectedRandomSkins, data => data is LogicSkinData);
			LogicJSONHelper.CopyMapFromJSON(m_levelJSON.GetJSONArray("selected_random_mode"), m_selectedRandomSkinModes);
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

			LogicLevel.LoadOwnedData(m_levelJSON.GetJSONArray("vbgs"), m_villageBackgrounds, notDefault);
			LogicLevel.LoadOwnedData(m_levelJSON.GetJSONArray("sbgs"), m_seenVillageBackgrounds, notDefault);
			LogicLevel.LoadOwnedData(m_levelJSON.GetJSONArray("selected_random_background"), m_selectedRandomBackgrounds,
									 data => data is LogicVillageBackgroundData);

			LogicJSONArray backgroundArray = m_levelJSON.GetJSONArray("bg");
			LogicVillageBackgroundData homeBackground = GetUsableBackground(backgroundArray, 0, LogicVillageBackgroundData.HOME_TYPE_HOME);
			LogicVillageBackgroundData warBackground = GetUsableBackground(backgroundArray, 1, LogicVillageBackgroundData.HOME_TYPE_WAR);

			m_homeBackground = homeBackground != null && !homeBackground.IsDefaultBackground() ? homeBackground : null;
			m_warBackground = warBackground != null && !warBackground.IsDefaultBackground() ? warBackground : null;

			LogicJSONArray builderBaseArray = backgroundArray != null && backgroundArray.Size() > 2 ? backgroundArray.GetJSONArray(2) : null;

			for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
			{
				m_builderBaseBackgrounds[i] = GetUsableBackground(builderBaseArray, i, LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE);
			}

			LogicJSONNumber randomModeNumber = m_levelJSON.GetJSONNumber("scenery_random_mode");

			if (randomModeNumber != null)
			{
				m_sceneryRandomMode = randomModeNumber.GetIntValue();
			}
			else
			{
				Dictionary<int, int> randomModes = new Dictionary<int, int>();
				LogicJSONHelper.CopyMapFromJSON(m_levelJSON.GetJSONArray("selected_random_background_mode"), randomModes);

				foreach (KeyValuePair<int, int> randomMode in randomModes)
				{
					if (randomMode.Key <= LogicVillageBackgroundData.HOME_TYPE_CAPITAL && randomMode.Value >= 1)
					{
						m_sceneryRandomMode |= 1 << randomMode.Key;
					}
				}
			}
		}

		private LogicVillageBackgroundData GetUsableBackground(LogicJSONArray backgroundArray, int index, int homeType)
		{
			LogicJSONNumber idNumber = backgroundArray != null && index < backgroundArray.Size() ? backgroundArray.GetJSONNumber(index) : null;
			LogicVillageBackgroundData data = idNumber != null
				? (LogicVillageBackgroundData)LogicDataTables.GetDataById(idNumber.GetIntValue(), LogicDataType.VILLAGE_BACKGROUND)
				: null;

			if (data == null || !data.IsEnableByCalendar() && data.GetHomeType() != homeType)
			{
				return null;
			}

			return HasVillageBackground(data, false) ? data : null;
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
				m_gameObjectManagers[0].SaveToSnapshot(jsonObject, true, 0);
			}
			else
			{
				m_gameObjectManagers[0].SaveToSnapshot(jsonObject, layoutId, true, true, false, true, 0, false);
			}

			jsonObject.Put("load_state", new LogicJSONBoolean(true));

			if (m_matchType == 13)
			{
				jsonObject.Put("capitalRaid", new LogicJSONBoolean(true));
			}
			else if (m_matchType == 11)
			{
				jsonObject.Put("capitalFriendly", new LogicJSONBoolean(true));
			}

			SaveCommon(jsonObject, true);
		}

		private void SaveDistrictToJSON(LogicJSONObject jsonObject)
		{
			jsonObject.Put("active_layout", new LogicJSONNumber(m_activeLayout));

			LogicJSONArray layoutStateArray = new LogicJSONArray(m_layoutState.Size());

			for (int i = 0; i < m_layoutState.Size(); i++)
			{
				layoutStateArray.Add(new LogicJSONNumber(m_layoutState[i]));
			}

			jsonObject.Put("layout_state", layoutStateArray);
			m_gameObjectManagers[0].Save(jsonObject);
			jsonObject.Put("num_capital_upgrades", new LogicJSONNumber(m_numCapitalUpgrades));
			jsonObject.Put("total_capital_loot", new LogicJSONNumber(m_totalCapitalLoot));

			LogicJSONArray layoutDisabledUntilArray = new LogicJSONArray(m_layoutDisabledUntil.Size());
			int currentTime = m_gameMode.GetCurrentTime();
			bool layoutDisabled = false;

			for (int i = 0; i < m_layoutDisabledUntil.Size(); i++)
			{
				bool disabled = currentTime < m_layoutDisabledUntil[i];

				layoutDisabledUntilArray.Add(new LogicJSONNumber(disabled ? m_layoutDisabledUntil[i] : 0));
				layoutDisabled |= disabled;
			}

			if (layoutDisabled)
			{
				jsonObject.Put("layout_disabled_until", layoutDisabledUntilArray);
			}

			if (m_defensiveLayout != m_activeLayout)
			{
				jsonObject.Put("defensive_layout", new LogicJSONNumber(m_defensiveLayout));
			}

			SaveCommon(jsonObject, false);
		}

		public void SaveToJSON(LogicJSONObject jsonObject)
		{
			if (m_value1296 != null)
			{
				SaveDistrictToJSON(jsonObject);
				return;
			}

			if (!m_npcVillage)
			{
				if (m_waveNumber > 0)
				{
					jsonObject.Put("wave_num", new LogicJSONNumber(m_waveNumber));
				}

				if (m_matchType == 5 || m_matchType == 7)
				{
					jsonObject.Put("war", new LogicJSONBoolean(true));
				}

				if (m_matchType == 3 || m_matchType == 7)
				{
					jsonObject.Put("direct", new LogicJSONBoolean(true));
				}

				if (m_matchType == 8)
				{
					jsonObject.Put("direct2", new LogicJSONBoolean(true));
				}

				if (m_matchType == 10)
				{
					jsonObject.Put("legendary", new LogicJSONBoolean(true));
				}

				if (m_shadow)
				{
					jsonObject.Put("shadow", new LogicJSONBoolean(true));
				}

				if (GetArrangedWar())
				{
					jsonObject.Put("arrWar", new LogicJSONBoolean(true));
				}

				jsonObject.Put("npc_maps_seen", m_npcMapsSeen.WriteToJSON());
				jsonObject.Put("unlocked_gem_layouts", new LogicJSONNumber(m_unlockedGemLayoutCount));
				jsonObject.Put("active_layout", new LogicJSONNumber(m_activeLayout));
				jsonObject.Put("act_l2", new LogicJSONNumber(m_activeLayoutVillage2));

				if (m_defensiveLayout != m_activeLayoutVillage2)
				{
					jsonObject.Put("defensive_layout", new LogicJSONNumber(m_defensiveLayout));
				}

				if (m_warBase && LogicDataTables.GetGlobals().RevertBrokenWarLayouts() && !m_gameObjectManagers[0].IsWarLayoutValid())
				{
					m_warBase = false;
				}

				if (m_warBase)
				{
					jsonObject.Put("war_layout", new LogicJSONNumber(m_warLayout));
				}

				LogicJSONArray layoutStateArray = new LogicJSONArray();

				for (int i = 0; i < m_layoutState.Size(); i++)
				{
					layoutStateArray.Add(new LogicJSONNumber(m_layoutState[i]));
				}

				jsonObject.Put("layout_state", layoutStateArray);

				LogicJSONArray layoutState2Array = new LogicJSONArray();

				for (int i = 0; i < m_layoutStateVillage2.Size(); i++)
				{
					layoutState2Array.Add(new LogicJSONNumber(m_layoutStateVillage2[i]));
				}

				jsonObject.Put("layout_state2", layoutState2Array);

				LogicJSONArray layoutCooldownArray = new LogicJSONArray();

				for (int i = 0; i < m_layoutCooldown.Size(); i++)
				{
					layoutCooldownArray.Add(new LogicJSONNumber(m_layoutCooldown[i]));
				}

				jsonObject.Put("layout_cooldown", layoutCooldownArray);
				LogicLevel.SaveUnitSlots(jsonObject, "leg_cc", m_legendLeagueClanCastleUnits);
				LogicLevel.SaveUnitSlots(jsonObject, "fc_cc", m_friendlyChallengeClanCastleUnits);
			}

			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				m_gameObjectManagers[i].Save(jsonObject);
			}

			if (!m_npcVillage)
			{
				m_cooldownManager.Save(jsonObject);
				SaveShopNewItems(jsonObject);
				m_offerManager.Save(jsonObject);
				m_gameMode.GetCalendar().GetFastForwardHelper().Save(jsonObject, m_gameMode.GetCurrentTime());
				jsonObject.Put("last_league_rank", new LogicJSONNumber(m_lastLeagueRank));
				jsonObject.Put("last_alliance_level", new LogicJSONNumber(m_lastAllianceLevel));
				jsonObject.Put("last_league_shuffle", new LogicJSONNumber(m_lastLeagueShuffle ? 1 : 0));
				jsonObject.Put("last_season_seen", new LogicJSONNumber(m_lastSeasonSeen));
				jsonObject.Put("last_news_seen", new LogicJSONNumber(m_lastSeenNews));

				if (m_troopRequestMessage.Length > 0)
				{
					jsonObject.Put("troop_req_msg", new LogicJSONString(m_troopRequestMessage));
				}

				if (m_requiredReinforcements.Size() > 0)
				{
					jsonObject.Put("req_units", LogicDataSlot.WriteToJSON(m_requiredReinforcements, true));
				}

				if (m_requiredReinforcementsMax)
				{
					jsonObject.Put("req_units_max", new LogicJSONBoolean(true));
				}

				if (m_warTroopRequestMessage.Length > 0)
				{
					jsonObject.Put("war_req_msg", new LogicJSONString(m_warTroopRequestMessage));
				}

				jsonObject.Put("war_base", new LogicJSONBoolean(m_warBase));
				jsonObject.Put("arr_war_base", new LogicJSONBoolean(m_arrangedWarBase));

				LogicJSONArray armyNameArray = new LogicJSONArray();

				for (int i = 0; i < m_armyNames.Size(); i++)
				{
					armyNameArray.Add(new LogicJSONString(m_armyNames[i]));
				}

				jsonObject.Put("army_names", armyNameArray);

				LogicJSONArray armyPresetArray = new LogicJSONArray();

				for (int i = 0; i < m_armyPresets.Size(); i++)
				{
					armyPresetArray.Add(LogicDataSlot.WriteToJSON(m_armyPresets[i], true));
				}

				jsonObject.Put("army_presets", armyPresetArray);

				if (GetLiveGlobalManager().IsArmyLoadoutsEnabled())
				{
					jsonObject.Put("active_army_loadout", m_activeArmyLoadout.Save());
					jsonObject.Put("friendly_army_loadout", m_friendlyArmyLoadout.Save());

					LogicJSONArray savedLoadoutArray = new LogicJSONArray(m_savedArmyLoadouts.Size());

					for (int i = 0; i < m_savedArmyLoadouts.Size(); i++)
					{
						savedLoadoutArray.Add(m_savedArmyLoadouts[i].Save());
					}

					jsonObject.Put("saved_army_loadouts", savedLoadoutArray);
				}

				int accountFlags = 0;

				if (m_helpOpened)
				{
					accountFlags |= 1 << 0;
				}

				if (m_editModeShown)
				{
					accountFlags |= 1 << 1;
				}

				if (m_value921)
				{
					accountFlags |= 1 << 2;
				}

				if (m_value922)
				{
					accountFlags |= 1 << 3;
				}

				jsonObject.Put("account_flags", new LogicJSONNumber(accountFlags));
				jsonObject.Put(GetPersistentBoolVariableName(0), new LogicJSONBoolean(m_layoutEditShownErase));

				if (m_unplacedBuildings != null)
				{
					if (m_unplacedBuildings.Size() > 0)
					{
						LogicJSONArray unplacedArray = new LogicJSONArray();

						for (int i = 0; i < m_unplacedBuildings.Size(); i++)
						{
							LogicJSONObject obj = new LogicJSONObject();
							m_unplacedBuildings[i].WriteToJSON(obj);
							unplacedArray.Add(obj);
						}

						jsonObject.Put("unplaced", unplacedArray);
					}
				}

				if (m_storedDecos.Count > 0)
				{
					Dictionary<int, int> storedDecos = m_storedDecos.Where(deco => deco.Value >= 1).ToDictionary(deco => deco.Key, deco => deco.Value);
					jsonObject.Put("stored_decos", LogicJSONHelper.CreateJSONFromMap(storedDecos));
				}

				m_gameMode.GetCalendar().SaveProgress(jsonObject);

				jsonObject.Put("alliance_games", m_allianceGamesManager.Save());
				jsonObject.Put("trader", m_traderManager.Save());
				jsonObject.Put("battlepass", m_battlePassManager.Save());
				jsonObject.Put("streak_event", m_streakEventManager.Save());
				jsonObject.Put("progress_track_event", m_progressTrackEventManager.Save());
				jsonObject.Put("seasonal_defense", m_seasonalDefenseManager.Save());
				jsonObject.Put("reengage", m_reengagementManager.Save());
				jsonObject.Put("dailylogin", m_dailyLoginManager.Save());
				jsonObject.Put("superlicences", m_superLicencesManager.Save());
				jsonObject.Put("reward_boxes", m_rewardBoxManager.Save());
				jsonObject.Put("intermediate_storage", m_intermediateStorageManager.Save());
				jsonObject.Put("consumable", m_consumableManager.Save());
				m_villagerApprenticeManager.Save(jsonObject);
				jsonObject.Put("mini_level_manager", m_miniLevelManager.Save());
				jsonObject.Put("last_event_id_store", m_lastEventIdStore.Save());
				jsonObject.Put("last_seen_manager", m_lastSeenManager.Save());
				jsonObject.Put("event_reward_track_manager", m_eventRewardTrackManager.Save());
				jsonObject.Put("resourceFestBuildingTypes", LogicJSONHelper.CreateJSONArray(m_resourceFestBuildingTypes));
				LogicLevel.SaveOwnedData(jsonObject, "skins", m_skins);
				LogicLevel.SaveOwnedData(jsonObject, "selected_random_skins", m_selectedRandomSkins);

				if (m_selectedRandomSkinModes.Count > 0)
				{
					Dictionary<int, int> randomModes = m_selectedRandomSkinModes.Where(mode => mode.Value >= 1).ToDictionary(mode => mode.Key, mode => 1);
					jsonObject.Put("selected_random_mode", LogicJSONHelper.CreateJSONFromMap(randomModes));
				}

				LogicLevel.SaveOwnedData(jsonObject, "selected_random_background", m_selectedRandomBackgrounds);
				LogicLevel.SaveOwnedData(jsonObject, "temp_troops_currently_available", m_tempTroopsCurrentlyAvailable);

				if (m_sceneryRandomMode != 0)
				{
					jsonObject.Put("scenery_random_mode", new LogicJSONNumber(m_sceneryRandomMode));
				}

				jsonObject.Put("disableShopPersonalisation", new LogicJSONBoolean(!m_shopPersonalisation));
				jsonObject.Put("lastNewsStorySeen", new LogicJSONNumber(m_lastNewsStorySeen));
				jsonObject.Put("last_name_change", new LogicJSONNumber(m_lastNameChange));
				jsonObject.Put("creator_tag", new LogicJSONString(m_creatorTag));
				jsonObject.Put("creator_expiration", new LogicJSONNumber(m_creatorExpiration));
				m_upgradeTaskManager.Save(jsonObject);
				jsonObject.Put("last_played", new LogicJSONNumber(m_lastPlayed));
				jsonObject.Put("next_th_boost_level", new LogicJSONNumber(m_nextTownHallBoostLevel));
				jsonObject.Put("upgradesCompletedAway", LogicDataSlot.WriteToJSON(m_upgradesCompletedAway, true));
				m_forge.Save(jsonObject);

				if (m_parentalConsent)
				{
					jsonObject.Put("parentalConsent", new LogicJSONBoolean(true));
				}

				jsonObject.Put("resourceFestActive", new LogicJSONBoolean(m_resourceFestActive));
				jsonObject.Put("lastAdvisedPrivacy", new LogicJSONNumber(m_lastAdvisedPrivacy));

				if (!m_autoTrain)
				{
					jsonObject.Put("autoTrain", new LogicJSONBoolean(false));
				}

				jsonObject.Put("anniversaryRewards", LogicJSONHelper.CreateJSONArray(m_anniversaryRewards));

				SaveCommon(jsonObject, false);
			}
		}

		/// <summary>What every kind of level saves last. v17.360.13 LogicLevel::saveCommon (0x100BB1CD8).</summary>
		/// <param name="snapshot">Whether only the backgrounds in use are saved, not all that the player owns.</param>
		private void SaveCommon(LogicJSONObject jsonObject, bool snapshot)
		{
			if (m_levelExpansionVersion > 0)
			{
				jsonObject.Put("exp_ver", new LogicJSONNumber(m_levelExpansionVersion));
			}

			if (m_migratedArmyLoadouts)
			{
				jsonObject.Put("migrated_army_loadouts", new LogicJSONBoolean(true));
			}

			if (m_maxUnlockedStage >= 1)
			{
				jsonObject.Put("unlocked_stages", new LogicJSONNumber(m_maxUnlockedStage));
			}

			if (!snapshot)
			{
				LogicLevel.SaveOwnedData(jsonObject, "sbgs", m_seenVillageBackgrounds);
			}

			LogicJSONArray backgroundArray = new LogicJSONArray(3);
			LogicJSONArray builderBaseArray = new LogicJSONArray(LogicLevel.BUILDER_BASE_BACKGROUND_COUNT);

			backgroundArray.Add(LogicLevel.CreateBackgroundNumber(m_homeBackground?.IsDefaultBackground() == true ? null : m_homeBackground, LogicVillageBackgroundData.HOME_TYPE_HOME));
			backgroundArray.Add(LogicLevel.CreateBackgroundNumber(m_warBackground?.IsDefaultBackground() == true ? null : m_warBackground, LogicVillageBackgroundData.HOME_TYPE_WAR));
			backgroundArray.Add(builderBaseArray);

			for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
			{
				builderBaseArray.Add(LogicLevel.CreateBackgroundNumber(m_builderBaseBackgrounds[i], LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE));
			}

			jsonObject.Put("bg", backgroundArray);
			LogicLevel.SaveOwnedData(jsonObject, "vbgs", snapshot ? LogicLevel.GetUsedBackgrounds(backgroundArray, builderBaseArray) : m_villageBackgrounds);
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

			int townHallLevelVillage2 = m_homeOwnerAvatar.GetVillage2TownHallLevel();
			int townHallLevel = m_homeOwnerAvatar.GetTownHallLevel();
			int expLevel = m_homeOwnerAvatar.GetExpLevel();

			LogicJSONArray newShopBuildingArray = new LogicJSONArray();

			for (int i = 0; i < m_newShopBuildings.Size(); i++)
			{
				LogicGameObjectData data = (LogicGameObjectData)buildingTable.GetItemAt(i);

				int currentNewItemCount = m_newShopBuildings[i];
				int unlockedShopItemCount = GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

				newShopBuildingArray.Add(new LogicJSONNumber(unlockedShopItemCount - currentNewItemCount));
			}

			jsonObject.Put("newShopBuildings", newShopBuildingArray);

			LogicJSONArray newShopTrapArray = new LogicJSONArray();

			for (int i = 0; i < m_newShopTraps.Size(); i++)
			{
				LogicGameObjectData data = (LogicGameObjectData)trapTable.GetItemAt(i);

				int currentNewItemCount = m_newShopTraps[i];
				int unlockedShopItemCount = GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

				newShopTrapArray.Add(new LogicJSONNumber(unlockedShopItemCount - currentNewItemCount));
			}

			jsonObject.Put("newShopTraps", newShopTrapArray);

			LogicJSONArray newShopDecoArray = new LogicJSONArray();

			for (int i = 0; i < m_newShopDecos.Size(); i++)
			{
				int currentNewItemCount = m_newShopDecos[i];
				int unlockedShopItemCount = GetShopUnlockCount(decoTable.GetItemAt(i), expLevel);

				newShopDecoArray.Add(new LogicJSONNumber(unlockedShopItemCount - currentNewItemCount));
			}

			jsonObject.Put("newShopDecos", newShopDecoArray);
		}

		public void LoadShopNewItems()
		{
			if (m_levelJSON != null)
			{
				for (int i = 0; i < m_newShopBuildings.Size(); i++)
				{
					m_newShopBuildings[i] = 0;
				}

				for (int i = 0; i < m_newShopTraps.Size(); i++)
				{
					m_newShopTraps[i] = 0;
				}

				for (int i = 0; i < m_newShopDecos.Size(); i++)
				{
					m_newShopDecos[i] = 0;
				}

				LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
				LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);
				LogicDataTable decoTable = LogicDataTables.GetTable(LogicDataType.DECO);

				int townHallLevelVillage2 = m_homeOwnerAvatar.GetVillage2TownHallLevel();
				int townHallLevel = m_homeOwnerAvatar.GetTownHallLevel();
				int expLevel = m_homeOwnerAvatar.GetExpLevel();

				LogicJSONArray buildingArray = m_levelJSON.GetJSONArray("newShopBuildings");

				if (buildingArray != null)
				{
					for (int i = 0; i < m_newShopBuildings.Size(); i++)
					{
						LogicGameObjectData data = (LogicGameObjectData)buildingTable.GetItemAt(i);

						if (!((LogicBuildingData)data).GetBuildingClass().CanBuy())
						{
							continue;
						}

						int unlockedShopItemCount = GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

						if (i < buildingArray.Size())
						{
							unlockedShopItemCount -= buildingArray.GetJSONNumber(i).GetIntValue();

							if (unlockedShopItemCount < 0)
							{
								unlockedShopItemCount = 0;
							}
						}

						m_newShopBuildings[i] = unlockedShopItemCount;
					}
				}

				LogicJSONArray trapArray = m_levelJSON.GetJSONArray("newShopTraps");

				if (trapArray != null)
				{
					for (int i = 0; i < m_newShopTraps.Size(); i++)
					{
						LogicGameObjectData data = (LogicGameObjectData)trapTable.GetItemAt(i);

						int unlockedShopItemCount = GetShopUnlockCount(data, data.GetVillageType() == 0 ? townHallLevel : townHallLevelVillage2);

						if (i < trapArray.Size())
						{
							unlockedShopItemCount -= trapArray.GetJSONNumber(i).GetIntValue();

							if (unlockedShopItemCount < 0)
							{
								unlockedShopItemCount = 0;
							}
						}

						m_newShopTraps[i] = unlockedShopItemCount;
					}
				}

				LogicJSONArray decoArray = m_levelJSON.GetJSONArray("newShopDecos");

				if (decoArray != null)
				{
					for (int i = 0; i < m_newShopDecos.Size(); i++)
					{
						int unlockedShopItemCount = GetShopUnlockCount(decoTable.GetItemAt(i), expLevel);

						if (i < decoArray.Size())
						{
							unlockedShopItemCount -= decoArray.GetJSONNumber(i).GetIntValue();

							if (unlockedShopItemCount < 0)
							{
								unlockedShopItemCount = 0;
							}
						}

						m_newShopDecos[i] = unlockedShopItemCount;
					}
				}
			}
		}

		public int GetUnlockedShopItemCount(LogicGameObjectData data, int villageType)
		{
			if (!data.IsEnabledInVillageType(villageType) || !m_gameMode.GetCalendar().IsEnabled(data))
			{
				return 0;
			}

			switch (data.GetDataType())
			{
				case LogicDataType.BUILDING:
					return m_newShopBuildings[data.GetInstanceID()];
				case LogicDataType.TRAP:
					return m_newShopTraps[data.GetInstanceID()];
				case LogicDataType.DECO:
					return m_newShopDecos[data.GetInstanceID()];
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
						m_newShopBuildings[index] = count;
						break;
					case LogicDataType.TRAP:
						m_newShopTraps[index] = count;
						break;
					case LogicDataType.DECO:
						m_newShopDecos[index] = count;
						break;
					default:
						return false;
				}

				return true;
			}

			return false;
		}

		public void SetLastSeenAllianceLevel(int value)
		{
			m_lastAllianceLevel = value;
		}

		public int GetLastNewsStorySeen()
		{
			return m_lastNewsStorySeen;
		}

		public void SetLastNewsStorySeen(int value)
		{
			m_lastNewsStorySeen = value;
		}

		public int GetLastSeasonSeen()
		{
			return m_lastSeasonSeen;
		}

		public void SetLastSeenSeason(int value)
		{
			m_lastSeasonSeen = value;
		}

		public int GetLastLeagueRank()
		{
			return m_lastLeagueRank;
		}

		public void SetLastSeenLeague(int value)
		{
			m_lastLeagueRank = value;
		}

		public bool IsLastLeagueShuffle()
		{
			return m_lastLeagueShuffle;
		}

		public void SetLeagueShuffleInfoPending(bool state)
		{
			m_lastLeagueShuffle = state;
		}

		public void RefreshNewShopUnlocksExp()
		{
			int expLevel = m_homeOwnerAvatar.GetExpLevel();

			if (m_homeOwnerAvatar.GetExpLevel() > 0)
			{
				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DECO);

				for (int i = 0; i < m_newShopDecos.Size(); i++)
				{
					LogicData data = table.GetItemAt(i);

					int totalShopUnlock = GetShopUnlockCount(data, expLevel);
					int shopUnlockCount = totalShopUnlock - GetShopUnlockCount(data, expLevel - 1);

					if (shopUnlockCount > 0)
					{
						m_newShopDecos[i] += shopUnlockCount;
					}
				}
			}
		}

		/// <summary>v17.360.13 LogicLevel::townhallUpgraded (0x100BB642C)</summary>
		public void TownhallUpgraded(int villageType)
		{
			RefreshNewShopUnlocksTH(villageType);

			LogicArrayList<LogicGameObject> obstacles = m_gameObjectManagers[villageType].GetGameObjects(LogicGameObjectType.OBSTACLE);

			for (int i = 0; i < obstacles.Size(); i++)
			{
				obstacles[i].GetListener()?.RefreshState();
			}
		}

		/// <summary>v17.360.13 LogicLevel::refreshNewShopUnlocksTH (0x100BB64A0)</summary>
		public void RefreshNewShopUnlocksTH(int villageType)
		{
			int townHallLevel = GetTownHallLevel(villageType);

			if (townHallLevel > 0)
			{
				LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

				for (int i = 0; i < m_newShopBuildings.Size(); i++)
				{
					LogicBuildingData data = (LogicBuildingData)buildingTable.GetItemAt(i);

					if (data.IsEnabledInVillageType(villageType) && data.GetBuildingClass().CanBuy())
					{
						m_newShopBuildings[i] += LogicMath.Max(GetShopUnlockCount(data, townHallLevel) - GetShopUnlockCount(data, townHallLevel - 1), 0);
					}
				}

				LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);

				for (int i = 0; i < m_newShopTraps.Size(); i++)
				{
					LogicTrapData data = (LogicTrapData)trapTable.GetItemAt(i);

					if (data.IsEnabledInVillageType(villageType))
					{
						m_newShopTraps[i] += LogicMath.Max(GetShopUnlockCount(data, townHallLevel) - GetShopUnlockCount(data, townHallLevel - 1), 0);
					}
				}
			}
		}

		public void RefreshResourceCaps()
		{
			if (m_homeOwnerAvatar != null && m_homeOwnerAvatar.IsClientAvatar())
			{
				LogicClientAvatar clientAvatar = (LogicClientAvatar)m_homeOwnerAvatar;
				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

				for (int i = 0, cnt = 0; i < table.GetItemCount(); i++, cnt = 0)
				{
					LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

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
								m_gameObjectManagers[j].GetComponentManager().GetComponents(LogicComponentType.WAR_RESOURCE_STORAGE);

							for (int k = 0; k < components.Size(); k++)
							{
								LogicWarResourceStorageComponent resourceWarStorageComponent = (LogicWarResourceStorageComponent)components[k];

								if (resourceWarStorageComponent.IsEnabled())
								{
									cnt += resourceWarStorageComponent.GetMax(i);
								}
							}
						}
						else
						{
							LogicArrayList<LogicComponent> components =
								m_gameObjectManagers[j].GetComponentManager().GetComponents(LogicComponentType.RESOURCE_STORAGE);

							for (int k = 0; k < components.Size(); k++)
							{
								LogicResourceStorageComponent resourceStorageComponent = (LogicResourceStorageComponent)components[k];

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
			m_homeOwnerAvatar = avatar;

			if (avatar != null)
			{
				avatar.SetLevel(this);

				if (avatar.IsClientAvatar())
				{
					m_homeOwnerLeagueType = ((LogicClientAvatar)avatar).GetLeagueType();
				}

				if (m_battleLog != null)
				{
					if (avatar.GetName() != null)
					{
						m_battleLog.SetDefenderName(avatar.GetName());
					}

					if (avatar.IsNpcAvatar() && avatar.GetAllianceName() != null)
					{
						m_battleLog.SetDefenderAllianceName(avatar.GetAllianceName());
						m_battleLog.SetDefenderAllianceBadge(avatar.GetAllianceBadgeInfo());
					}
				}

				if (m_value1296 != null)
				{
					return;
				}

				if (avatar.IsClientAvatar())
				{
					LogicClientAvatar clientAvatar = (LogicClientAvatar)avatar;

					if (GetState() == 1)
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

					int visitType = m_gameMode.GetVisitType();
					bool withoutHeroPotion = m_matchType == 5 || m_matchType == 7 || m_matchType == 10 ||
											 visitType == 1 || visitType == 3 || visitType == 4 || visitType == 5 ||
											 GetState() == 1 && m_gameMode.GetVillageType() == 1;

					if (!withoutHeroPotion && clientAvatar.GetHeroPotionRemainingSeconds() >= 1)
					{
						clientAvatar.SetBoosterHp(true);
					}
				}

				m_gameObjectManagers[0].GetComponentManager().DivideAvatarUnitsToStorages(0);
				m_gameObjectManagers[1].GetComponentManager().DivideAvatarUnitsToStorages(1);

				if (m_matchType == 5 || m_matchType == 10)
				{
					HideWarCastleUnits();
				}
				else
				{
					m_gameObjectManagers[0].GetComponentManager().AddAvatarAllianceUnitsToCastle();
				}
			}
		}

		private void HideWarCastleUnits()
		{
			LogicBuilding allianceCastle = m_gameObjectManagers[0].GetAllianceCastle();

			if (allianceCastle != null)
			{
				allianceCastle.GetBunkerComponent()?.RemoveAllUnits();
				m_warCastleUnits = LogicLevel.CloneUnitSlots(m_homeOwnerAvatar.GetAllianceUnits());
				m_homeOwnerAvatar.ClearAllianceUnits();
			}
		}

		public void SetVisitorAvatar(LogicAvatar avatar)
		{
			if (m_visitorAvatar != avatar && m_visitorAvatar != null)
			{
				m_visitorAvatar.Destruct();
				m_visitorAvatar = null;
			}

			m_visitorAvatar = avatar;

			if (avatar != null)
			{
				avatar.SetLevel(this);

				if (m_battleLog != null && avatar.IsClientAvatar())
				{
					LogicClientAvatar clientAvatar = (LogicClientAvatar)m_visitorAvatar;

					m_battleLog.SetAttackerBonusStarsPreBattle(clientAvatar.GetStarBonusStarCount());
					m_battleLog.SetAttackerBuilderHallLevel(clientAvatar.GetVillage2TownHallLevel());
					m_battleLog.SetAttackerHomeId(clientAvatar.GetCurrentHomeId());
					m_battleLog.SetAttackerName(clientAvatar.GetName());

					if (avatar.IsInAlliance())
					{
						m_battleLog.SetAttackerAllianceId(clientAvatar.GetAllianceId());
						m_battleLog.SetAttackerAllianceBadge(clientAvatar.GetAllianceBadgeInfo());
						m_battleLog.SetAttackerAllianceLevel(clientAvatar.GetAllianceExpLevel());

						string allianceName = clientAvatar.GetAllianceName();

						if (allianceName != null)
						{
							m_battleLog.SetAttackerAllianceName(allianceName);
						}
					}
					else
					{
						m_battleLog.SetAttackerAllianceBadge(-1);
					}
				}

				bool friendlyArmy = m_currentVillageType == 0 && !m_value1216 &&
									(m_matchType == 3 || m_matchType == 7 || m_matchType == 5 && GetArrangedWar());
				bool friendlyAllianceUnits = friendlyArmy && GetLiveGlobalManager().IsArmyLoadoutsEnabled();

				if (friendlyAllianceUnits)
				{
					avatar.RefreshFriendlyBattleAllianceUnits();
				}

				if (GetState() != 2 && GetState() != 4)
				{
					return;
				}

				if (avatar.IsClientAvatar())
				{
					LogicClientAvatar clientAvatar = (LogicClientAvatar)avatar;

					// The client crashes here without data, as in a visit to an NPC village.
					if (m_npcVillage && m_npcData != null)
					{
						m_value1184 = clientAvatar.GetDeployStepEnable(m_npcData);
					}

					if (m_value1296 == null)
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

				if (m_matchType >= 11 && m_matchType <= 13)
				{
					avatar.ClearAllianceUnits();
				}
				else if (!friendlyAllianceUnits)
				{
					avatar.RefreshBattleAllianceUnits();
				}

				if (GetState() == 2)
				{
					if (m_value1296 != null && (m_matchType == 11 || m_matchType == 13))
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
					LogicLevel.SetArmyUnitCount(avatar, (LogicCombatItemData)army[i].GetData(), army[i].GetCount());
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
			if (m_homeOwnerAvatar.IsClientAvatar())
			{
				LogicClientAvatar clientAvatar = (LogicClientAvatar)m_homeOwnerAvatar;

				if (clientAvatar.IsInAlliance())
				{
					m_battleLog.SetDefenderAllianceId(clientAvatar.GetAllianceId());

					string allianceName = clientAvatar.GetAllianceName();

					if (allianceName != null)
					{
						m_battleLog.SetDefenderAllianceName(allianceName);
					}

					m_battleLog.SetDefenderAllianceBadge(clientAvatar.GetAllianceBadgeInfo());
					m_battleLog.SetDefenderAllianceLevel(clientAvatar.GetAllianceExpLevel());
				}
				else
				{
					m_battleLog.SetDefenderAllianceBadge(-1);
				}

				m_battleLog.SetDefenderHomeId(clientAvatar.GetCurrentHomeId());
				m_battleLog.SetDefenderBuilderHallLevel(clientAvatar.GetVillage2TownHallLevel());
			}
		}

		/// <summary>v17.360.13 LogicLevel::addDefenderHeroesToBattleLog (0x100BAA178)</summary>
		private void AddDefenderHeroesToBattleLog()
		{
			LogicArrayList<LogicGameObject> heroFlags = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.HERO_FLAG);
			LogicArrayList<LogicDataSlot> heroes = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < heroFlags.Size(); i++)
			{
				LogicHeroData heroData = ((LogicHeroFlag)heroFlags[i]).GetDefendingHero(m_activeLayout, false);

				if (heroData != null)
				{
					heroes.Add(new LogicDataSlot(heroData, 1));
				}
			}

			m_battleLog.SetDefenderHeroes(heroes);
		}

		/// <summary>v17.360.13 LogicLevel::addSeasonalDefenseToBattleLog (0x100BAA35C)</summary>
		private void AddSeasonalDefenseToBattleLog()
		{
			LogicArrayList<LogicGameObject> buildings = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<int> archetypes = new LogicArrayList<int>();
			LogicArrayList<LogicDataSlot> moduleSlots = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicSeasonalDefenseComponent component = (LogicSeasonalDefenseComponent)buildings[i].GetComponent(LogicComponentType.SEASONAL_DEFENSE);
				LogicSeasonalDefenseArchetype archetype = component?.GetLogicArchetype(component.GetCurrentArchetype(GetActiveLayout(m_currentVillageType), false));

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

			m_battleLog.SetSeasonalArchetypes(archetypes);
			m_battleLog.SetSeasonalModules(moduleSlots);
		}

		public void SetPersistentBool(int idx, bool value)
		{
			switch (idx)
			{
				case 0:
					m_layoutEditShownErase = value;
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
			if (m_unplacedBuildings == null)
			{
				m_unplacedBuildings = new LogicArrayList<LogicDataSlot>();
			}

			if (obj.GetData() is LogicGameObjectData data)
			{
				int villageType = data.GetVillageType();
				SetUnlockedShopItemCount(data, data.GetInstanceID(), GetUnlockedShopItemCount(data, villageType) + 1, villageType);
			}

			m_unplacedBuildings.Add(0, obj);
		}

		public int GetShopUnlockCount(LogicData data, int arg)
		{
			int unlock = 0;

			switch (data.GetDataType())
			{
				case LogicDataType.BUILDING:
					LogicBuildingData buildingData = (LogicBuildingData)data;

					if (!buildingData.IsLocked())
					{
						unlock = LogicDataTables.GetTownHallLevel(arg).GetUnlockedBuildingCount(buildingData) - buildingData.GetStartingHomeCount();

						if (unlock < 0)
							unlock = 0;
					}

					break;
				case LogicDataType.TRAP:
					unlock = LogicDataTables.GetTownHallLevel(arg).GetUnlockedTrapCount((LogicTrapData)data);
					break;
				case LogicDataType.DECO:
					LogicDecoData decoData = (LogicDecoData)data;

					if (decoData.GetRequiredExpLevel() <= arg && decoData.IsInShop() && GetTownHallLevel(decoData.GetVillageType()) >= decoData.GetRequiredTownHallLevel())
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
			m_battleStarted = true;

			if (m_matchType == 4 && m_revengeId != null && !LogicDataTables.GetGlobals().RemoveRevengeWhenBattleIsLoaded())
			{
				GetPlayerAvatar().GetChangeListener().RevengeUsed(m_revengeId);
				m_revengeId = null;
			}

			if (GetState() != 5)
			{
				switch (m_matchType)
				{
					case 1:
					case 3:
					case 4:
					case 7:
					case 11:
					case 13:
						m_readyForAttack = true;
						goto case 10;
					case 10:
						m_homeOwnerAvatar.GetChangeListener()?.AttackStarted();
						GetPlayerAvatar().GetChangeListener()?.AttackStarted();
						break;
					case 5:
					case 8:
						GetPlayerAvatar().GetChangeListener()?.BattleFeedback(4, 0);
						break;
				}
			}
		}

		public bool GetClockTowerBoostPaused()
		{
			LogicBuilding clockTower = m_gameObjectManagers[1].GetClockTower();

			if (clockTower != null)
			{
				return clockTower.IsBoostPaused();
			}

			return false;
		}

		public bool IsInCombatState()
		{
			int state = GetState();
			return state == 2 || state == 3 || state == 5;
		}

		/// <summary>A real attack on the home of another player: a matched one, a revenge, or one in the Legend League.</summary>
		public bool IsHomePvpBattle()
		{
			return m_matchType == 1 || m_matchType == 4 || m_matchType == 10;
		}

		/// <summary>A versus battle in the Builder Base that is no friendly one.</summary>
		public bool IsBuilderPvpBattle()
		{
			return m_matchType == 8 && !m_gameMode.GetValue116();
		}

		public bool IsWarBase()
		{
			return m_warBase;
		}

		public void SetWarBase(bool enabled)
		{
			m_warBase = enabled;
		}

		public bool IsNpcVillage()
		{
			return m_npcVillage;
		}

		public void SetNpcVillage(bool enabled)
		{
			m_npcVillage = enabled;

			if (m_currentVillageType == 1)
			{
				m_levelWidth = LogicLevel.VILLAGE2_LEVEL_WIDTH;
				m_levelHeight = LogicLevel.VILLAGE2_LEVEL_HEIGHT;
				m_playArea = new LogicRect(3, 3, 37, 37);
			}
			else if (!enabled || m_npcData != null && m_npcData.UseFullMapSize())
			{
				m_levelWidth = LogicLevel.LEVEL_WIDTH;
				m_levelHeight = LogicLevel.LEVEL_HEIGHT;
				m_playArea = new LogicRect(3, 3, 47, 47);
			}
			else
			{
				m_levelWidth = LogicLevel.NPC_LEVEL_WIDTH;
				m_levelHeight = LogicLevel.NPC_LEVEL_HEIGHT;
				m_playArea = new LogicRect(0, 0, 44, 44);
			}
		}

		/// <summary>v17.360.13 LogicLevel::isGearUpCapReached (0x100B9FC98)</summary>
		public bool IsGearUpCapReached(LogicBuildingData data, bool canCallListener)
		{
			int unlockedCount = LogicDataTables.GetTownHallLevel(GetTownHallLevel(m_currentVillageType)).GetUnlockedBuildingGearupCount(data);
			bool reached = unlockedCount != 0 && m_gameObjectManagers[m_currentVillageType].GetGearUpBuildingCount(data) >= unlockedCount;

			if (reached && canCallListener)
			{
				m_gameListener.BuildingGearUpCapReached(data);
			}

			return reached;
		}

		public bool IsBuildingCapReached(LogicBuildingData data, bool canCallListener)
		{
			int townHallLevel = 0;

			if (m_gameObjectManagers[m_currentVillageType].GetTownHall() != null)
			{
				townHallLevel = m_gameObjectManagers[m_currentVillageType].GetTownHall().GetUpgradeLevel();
			}

			bool reached = m_gameObjectManagers[m_currentVillageType].GetGameObjectCountByData(data) + GetUnplacedBuildingCountPerData(data) +
						   GetMergedBuildingsCountPerData(data, m_currentVillageType) >=
						   LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(data);

			if (reached && canCallListener)
			{
				m_gameListener.BuildingCapReached(data);
			}

			return reached;
		}

		public bool IsTrapCapReached(LogicTrapData data, bool canCallListener)
		{
			int townHallLevel = 0;

			if (m_gameObjectManagers[m_currentVillageType].GetTownHall() != null)
			{
				townHallLevel = m_gameObjectManagers[m_currentVillageType].GetTownHall().GetUpgradeLevel();
			}

			bool reached = m_gameObjectManagers[m_currentVillageType].GetGameObjectCountByData(data) + GetUnplacedBuildingCountPerData(data) +
						   GetMergedBuildingsCountPerData(data, m_currentVillageType) >=
						   LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedTrapCount(data);

			if (reached && canCallListener)
			{
				m_gameListener.TrapCapReached(data);
			}

			return reached;
		}

		public bool IsDecoCapReached(LogicDecoData data, bool canCallListener)
		{
			// v17.360.13 LogicLevel::isDecoCapReached (0x100B9F9F0)
			bool reached = m_homeOwnerAvatar.GetExpLevel() < data.GetRequiredExpLevel() ||
						   GetTownHallLevel(data.GetVillageType()) < data.GetRequiredTownHallLevel() ||
						   GetPurchasedDecoCountPerData(data, m_currentVillageType) >= data.GetMaxCount();

			if (reached && canCallListener)
			{
				m_gameListener.DecoCapReached(data);
			}

			return reached;
		}

		/// <summary>Whether something would stand where the attackers of a district enter, or too near to it. v17.360.13 LogicLevel::blocksCapitalDeployArea (0x100BA0CFC).</summary>
		public bool BlocksCapitalDeployArea(int x, int y, int width, int height)
		{
			if (m_value1296 == null)
			{
				return false;
			}

			LogicCompoundArea deployArea = m_value1296.GetDeployArea();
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
			if (m_playArea.IsInside(x, y) && m_playArea.IsInside(x + width, y + height) && !BlocksCapitalDeployArea(x, y, width, height))
			{
				for (int i = 0; i < width; i++)
				{
					for (int j = 0; j < height; j++)
					{
						if (!m_tileMaps[stage].GetTile(x + i, y + j).IsBuildable(gameObject))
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
			return m_gameObjectManagers[villageType].GetGameObjectCountByData(data) + GetUnplacedBuildingCountPerData(data) +
				   GetMergedBuildingsCountPerData(data, villageType);
		}

		/// <summary>v17.360.13 LogicLevel::getPurchasedDecoCountPerData (0x100B9FB98)</summary>
		public int GetPurchasedDecoCountPerData(LogicDecoData data, int villageType)
		{
			return GetPurchasedBuildingCountPerData(data, villageType);
		}

		public int GetMergedBuildingsCountPerData(LogicData data, int villageType)
		{
			LogicArrayList<LogicGameObject> buildings = m_gameObjectManagers[villageType].GetGameObjects(LogicGameObjectType.BUILDING);
			int count = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];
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
			m_autoTrain = enabled;
		}

		public void AddSkin(LogicSkinData data)
		{
			if (data != null && !data.IsDefaultSkin() && m_skins.IndexOf(data) == -1)
			{
				m_skins.Add(data);
			}
		}

		public bool HasSkin(LogicSkinData data)
		{
			return data != null && (data.IsDefaultSkin() || m_skins.IndexOf(data) != -1);
		}

		/// <summary>Takes a skin away. Who wears it gets the default skin back.</summary>
		public bool RemoveSkin(LogicSkinData data)
		{
			// v17.360.13 LogicLevel::removeSkin (0x100BB355C)
			if (data == null || m_skins.IndexOf(data) == -1)
			{
				return false;
			}

			m_skins.Remove(m_skins.IndexOf(data));

			if (m_selectedRandomSkins.IndexOf(data) != -1)
			{
				m_selectedRandomSkins.Remove(m_selectedRandomSkins.IndexOf(data));
			}

			LogicAvatar avatar = GetPlayerAvatar();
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
			m_selectedRandomSkinModes[data.GetGlobalID()] = enabled ? 1 : 0;
		}

		public bool GetSelectRandomSkinsMode(LogicCharacterData data)
		{
			return m_selectedRandomSkinModes.TryGetValue(data.GetGlobalID(), out int mode) && mode != 0;
		}

		public void AddSelectedSkin(LogicSkinData data)
		{
			if (HasSkin(data))
			{
				m_selectedRandomSkins.Add(data);
			}
		}

		public void RemoveSelectedRandomSkinsForHero(LogicHeroData data)
		{
			for (int i = m_selectedRandomSkins.Size() - 1; i >= 0; i--)
			{
				if (((LogicSkinData)m_selectedRandomSkins[i]).GetCharacter() == data)
				{
					m_selectedRandomSkins.Remove(i);
				}
			}
		}

		private void GetSelectedRandomSkins(LogicCharacterData data, LogicArrayList<LogicSkinData> skins)
		{
			for (int i = 0; i < m_selectedRandomSkins.Size(); i++)
			{
				LogicSkinData skinData = (LogicSkinData)m_selectedRandomSkins[i];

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
			LogicRandom random = new LogicRandom(m_lastPlayed);
			LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

			for (int i = 0; i < heroTable.GetItemCount(); i++)
			{
				LogicHeroData heroData = (LogicHeroData)heroTable.GetItemAt(i);

				if (!GetSelectRandomSkinsMode(heroData) || !heroData.IsProductionEnabled() || avatar.GetHeroState(heroData) == 0)
				{
					continue;
				}

				LogicArrayList<LogicSkinData> skins = new LogicArrayList<LogicSkinData>();
				GetSelectedRandomSkins(heroData, skins);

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

				if (HasSkin(skinData))
				{
					avatar.SetSkin(heroData, skinData);
					avatar.GetChangeListener().CommodityCountChanged(111, heroData, skinData.GetGlobalID());
				}
			}
		}

		public void AddVillageBackground(LogicVillageBackgroundData data)
		{
			if (data != null && !data.IsDefaultBackground() && m_villageBackgrounds.IndexOf(data) == -1)
			{
				m_villageBackgrounds.Add(data);
			}
		}

		/// <param name="ownedOnly">Leaves out the sceneries that players can use without owning them.</param>
		public bool HasVillageBackground(LogicVillageBackgroundData data, bool ownedOnly)
		{
			// v17.360.13 LogicLevel::hasVillageBackground (0x100BA8D04)
			return data != null &&
				   (data.IsDefaultBackground() || !ownedOnly && GetCalendar().IsFreeVillageBackground(data) || m_villageBackgrounds.IndexOf(data) != -1);
		}

		/// <summary>Takes a scenery away. Every village that shows it gets its default scenery back.</summary>
		public bool RemoveVillageBackground(LogicVillageBackgroundData data)
		{
			// v17.360.13 LogicLevel::removeVillageBackground (0x100BB42B8)
			if (data == null || m_villageBackgrounds.IndexOf(data) == -1)
			{
				return false;
			}

			m_villageBackgrounds.Remove(m_villageBackgrounds.IndexOf(data));
			RemoveSelectedRandomBackground(data);

			if (m_homeBackground == data)
			{
				m_homeBackground = null;
			}

			if (m_warBackground == data)
			{
				m_warBackground = null;
			}

			for (int i = 0; i < LogicLevel.BUILDER_BASE_BACKGROUND_COUNT; i++)
			{
				if (m_builderBaseBackgrounds[i] == data)
				{
					m_builderBaseBackgrounds[i] = null;
				}
			}

			return true;
		}

		/// <returns>false when the player has seen the scenery before.</returns>
		public bool AddSeenVillageBackground(LogicVillageBackgroundData data)
		{
			if (data.IsDefaultBackground() || m_seenVillageBackgrounds.IndexOf(data) != -1)
			{
				return false;
			}

			m_seenVillageBackgrounds.Add(data);
			return true;
		}

		public LogicVillageBackgroundData GetCurrentVillageBackground(int homeType, int stage)
		{
			// v17.360.13 LogicLevel::getCurrentVillageBackground (0x100BB3D00)
			if (m_npcReplaySceneries != null && m_npcReplaySceneries.Size() > stage && m_npcReplaySceneries[stage] != null)
			{
				return m_npcReplaySceneries[stage];
			}

			if (m_npcVillage)
			{
				LogicVillageBackgroundData npcBackground = m_npcData != null && m_npcData.GetVillageBackgrounds().Size() > stage ? m_npcData.GetVillageBackgrounds()[stage] : null;

				return npcBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE ? homeType : LogicVillageBackgroundData.HOME_TYPE_NPC, stage);
			}

			if (m_value1296 != null && homeType != LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
			{
				return m_homeBackground ?? (IsCapitalScout() || IsInCombatState() ? m_value1296.GetRaidVillageBackground() : m_value1296.GetVillageBackground());
			}

			switch (homeType)
			{
				case LogicVillageBackgroundData.HOME_TYPE_HOME:
					return m_homeBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType, 0);
				case LogicVillageBackgroundData.HOME_TYPE_WAR:
					return m_warBackground ?? LogicDataTables.GetDefaultVillageBackground(homeType, 0);
				case LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE:
					return m_builderBaseBackgrounds[stage] ?? LogicDataTables.GetDefaultVillageBackground(homeType, stage);
				default:
					return LogicDataTables.GetDefaultVillageBackground(homeType, 0);
			}
		}

		public void SetCurrentVillageBackground(LogicVillageBackgroundData data, int homeType, int stage)
		{
			// v17.360.13 LogicLevel::setCurrentVillageBackground (0x100BB3E2C)
			if (m_value1296 != null && homeType != LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE)
			{
				m_homeBackground = data;
				return;
			}

			switch (homeType)
			{
				case LogicVillageBackgroundData.HOME_TYPE_HOME:
					m_homeBackground = data;
					break;
				case LogicVillageBackgroundData.HOME_TYPE_WAR:
					m_warBackground = data;
					break;
				case LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE:
					m_builderBaseBackgrounds[stage] = data;
					break;
			}
		}

		public void ToggleSelectBackgroundRandomMode(int homeType, bool enabled)
		{
			if (homeType >= LogicVillageBackgroundData.HOME_TYPE_HOME && homeType <= LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
			{
				m_sceneryRandomMode = enabled ? m_sceneryRandomMode | 1 << homeType : m_sceneryRandomMode & ~(1 << homeType);
			}
		}

		public bool GetSelectedBackgroundRandomMode(int homeType)
		{
			return homeType >= LogicVillageBackgroundData.HOME_TYPE_HOME && homeType <= LogicVillageBackgroundData.HOME_TYPE_CAPITAL &&
				   (m_sceneryRandomMode & 1 << homeType) != 0;
		}

		public void AddSelectedRandomBackground(LogicVillageBackgroundData data)
		{
			if (HasVillageBackground(data, false) && m_selectedRandomBackgrounds.IndexOf(data) == -1)
			{
				m_selectedRandomBackgrounds.Add(data);
			}
		}

		private void RemoveSelectedRandomBackground(LogicVillageBackgroundData data)
		{
			int index = m_selectedRandomBackgrounds.IndexOf(data);

			if (index != -1)
			{
				m_selectedRandomBackgrounds.Remove(index);
			}
		}

		public void RemoveSelectedRandomBackgroundForHomeType(int homeType)
		{
			for (int i = m_selectedRandomBackgrounds.Size() - 1; i >= 0; i--)
			{
				if (((LogicVillageBackgroundData)m_selectedRandomBackgrounds[i]).GetHomeType() == homeType)
				{
					m_selectedRandomBackgrounds.Remove(i);
				}
			}
		}

		private void GetSelectedRandomBackgrounds(int homeType, LogicArrayList<LogicVillageBackgroundData> backgrounds)
		{
			for (int i = 0; i < m_selectedRandomBackgrounds.Size(); i++)
			{
				LogicVillageBackgroundData backgroundData = (LogicVillageBackgroundData)m_selectedRandomBackgrounds[i];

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
			LogicRandom random = new LogicRandom(m_lastPlayed);

			for (int homeType = LogicVillageBackgroundData.HOME_TYPE_HOME; homeType <= LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE; homeType++)
			{
				bool isBuilderBase = homeType == LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;
				int townHallLevel = isBuilderBase ? avatar.GetVillage2TownHallLevel() : avatar.GetTownHallLevel();
				int stageCount = GetMaxUnlockedStage(isBuilderBase ? 1 : 0) + 1;
				bool failed = false;

				for (int stage = 0; stage < stageCount; stage++)
				{
					LogicVillageBackgroundData currentBackground = GetCurrentVillageBackground(homeType, stage);

					if (currentBackground.GetRequiredTownHallLevel() > townHallLevel)
					{
						SetCurrentVillageBackground(LogicDataTables.GetDefaultVillageBackground(homeType, stage), homeType, stage);
						RemoveSelectedRandomBackground(currentBackground);
						failed = stageCount != 1;
					}
				}

				if (!GetSelectedBackgroundRandomMode(homeType))
				{
					continue;
				}

				LogicArrayList<LogicVillageBackgroundData> backgrounds = new LogicArrayList<LogicVillageBackgroundData>();
				GetSelectedRandomBackgrounds(homeType, backgrounds);

				if (backgrounds.Size() < stageCount)
				{
					continue;
				}

				for (int stage = 0; stage < stageCount; stage++)
				{
					LogicVillageBackgroundData currentBackground = GetCurrentVillageBackground(homeType, stage);
					int index = random.Rand(backgrounds.Size());

					for (int i = 0; i < 4 && backgrounds.Size() >= 2 && backgrounds[index] == currentBackground; i++)
					{
						index = random.Rand(backgrounds.Size());
					}

					LogicVillageBackgroundData backgroundData = backgrounds[index];

					if (HasVillageBackground(backgroundData, false) && backgroundData.GetRequiredTownHallLevel() <= townHallLevel)
					{
						SetCurrentVillageBackground(backgroundData, homeType, stage);

						if (stageCount != 1)
						{
							backgrounds.Remove(index);
						}
					}
					else
					{
						RemoveSelectedRandomBackground(backgroundData);
						failed = stageCount != 1;
					}
				}

				for (int stage = 0; failed && stage < stageCount; stage++)
				{
					SetCurrentVillageBackground(LogicDataTables.GetDefaultVillageBackground(homeType, stage), homeType, stage);
				}
			}
		}

		// LogicLevel::getBuilderBaseChallengeNextStage (0x100BBCB98)
		public LogicJSONObject GetBuilderBaseChallengeNextStage()
		{
			if (m_value1376 == null || m_value1376.Size() == 0)
				return null;

			LogicJSONObject next = m_value1376[0];
			m_value1376.Remove(0);
			return next;
		}

		// LogicLevel::setNextStageAttack (0x100BA17FC)
		public void SetNextStageAttack(LogicJSONObject home)
		{
			m_tileMaps[m_stage].RemoveAllGameObjects();
			m_stage++;
			m_placedHeroData?.Clear();
			m_placedHero?.Clear();
			GetGameObjectManager().SetNextStageAttack(home);
			m_gameListener.RefreshVillageLights();
			m_battleEndPending = false;
			RefreshBuildingCounts();
			m_value1352 ??= new LogicArrayList<LogicBattleLog>(m_maxUnlockedStage + 1);
			m_value1352.Add(m_battleLog);
			m_battleLog = m_battleLog.CloneForNextStage();
			m_battleLog.SetStage(m_stage);
			m_gameListener.NextStageAttackLoaded();
			m_readyForAttack = true;
		}

		// LogicLevel::combineStackedBattleLogs (0x100BAA7F0)
		public void CombineStackedBattleLogs()
		{
			if (m_value1352 == null)
				return;

			LogicBattleLog last = m_battleLog;
			m_value1352.Add(last);
			m_battleLog = last.CloneForNextStage();
			m_battleLog.SetStage(m_stage);
			m_battleLog.SetDestructionPercentage(last.GetDestructionPercentage());
			m_battleLog.SetTownHallDestroyed(last.GetTownHallDestroyed());

			int battleTime = 0, prepTime = 0, tacticalViewTime = 0;
			LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
			for (int i = 0; i < m_value1352.Size(); i++)
			{
				LogicBattleLog log = m_value1352[i];
				for (int j = 0; j < heroes.GetItemCount(); j++)
				{
					LogicHeroData hero = (LogicHeroData)heroes.GetItemAt(j);
					if (hero.GetVillageType() != 1 || log.GetDeployedUnitCountByData(hero) < 1)
						continue;

					if (m_battleLog.GetDeployedUnitCountByData(hero) == 0)
					{
						m_battleLog.IncrementDeployedAttackerUnits(hero, 1);
						m_battleLog.SetCombatItemLevel(hero, log.GetCombatItemLevel(hero));
						LogicSkinData skin = log.GetSkin(hero);
						if (skin != null)
							m_battleLog.AddSkin(hero, skin);
					}
					break;
				}

				battleTime += log.GetBattleTime();
				prepTime += log.GetPrepTime();
				tacticalViewTime += log.GetTacticalViewTime();
			}

			// Count each troop once even if the same survivor fought on both maps.
			LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(m_homeOwnerAvatar);
			LogicArrayList<LogicBuilderBaseUnitSlot> slots = (trainer ?? m_visitorAvatar).GetBuilderBaseUnitSlots();
			for (int i = 0; i < slots.Size(); i++)
			{
				LogicBuilderBaseUnitSlot slot = slots[i];
				int count = slot.TotalUnitCount - slot.UnitCount;
				if (slot.IsHeroSlot() || count < 1)
					continue;

				LogicCharacterData unit = (LogicCharacterData)slot.Unit;
				m_battleLog.IncrementDeployedAttackerUnits(unit, count);
				m_battleLog.SetCombatItemLevel(unit, trainer != null ? trainer.GetFixedArmyUnitSlot(unit).GetLevel() : m_visitorAvatar.GetUnitUpgradeLevelWithBooster(unit));
			}

			m_battleLog.SetBattleEnded(battleTime);
			m_battleLog.SetPrepTime(prepTime);
			m_battleLog.SetTacticalViewTime(tacticalViewTime);
		}

		public bool IsStageUnlocked(int villageType, int stage)
		{
			return stage >= 0 && stage <= GetMaxUnlockedStage(villageType);
		}

		/// <summary>The last open stage. Only the Builder Base has more than one.</summary>
		public int GetMaxUnlockedStage(int villageType)
		{
			return villageType == 1 ? m_maxUnlockedStage : 0;
		}

		/// <summary>The Builder Base stage of the battle.</summary>
		public int GetStage()
		{
			return m_stage;
		}

		/// <summary>The Builder Base stage that the player looks at.</summary>
		public int GetCurrentStage()
		{
			return m_currentStage;
		}

		public void SetCurrentStage(int stage)
		{
			m_currentStage = stage;
			m_battleLog.SetStage(stage);
		}

		/// <summary>The stage that the player returns to when they enter the Builder Base again.</summary>
		public int GetValue944()
		{
			return m_value944;
		}

		public void SetValue944(int stage)
		{
			m_value944 = stage;
		}

		/// <summary>The next login starts in the village and on the stage that the player looks at now.</summary>
		public void SaveCurrentVillageType()
		{
			if (GetState() == 1)
			{
				m_homeOwnerAvatar.SetVariableByName("VillageToGoTo", m_currentVillageType + 16 * m_value944);
			}
		}

		public void SetMaxUnlockedStage(int stage)
		{
			m_maxUnlockedStage = stage;
		}

		/// <summary>Decorations and obstacles may stand on the edge of the map, everything else only inside the play area.</summary>
		public bool IsAllowedPositionForObject(LogicGameObject gameObject, int x, int y)
		{
			int endX = x + gameObject.GetWidthInTiles();
			int endY = y + gameObject.GetHeightInTiles();

			if (gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE && BlocksCapitalDeployArea(x, y, gameObject.GetWidthInTiles(), gameObject.GetHeightInTiles()))
			{
				return false;
			}

			switch (gameObject.GetGameObjectType())
			{
				case LogicGameObjectType.OBSTACLE:
				case LogicGameObjectType.DECO:
					return x >= 0 && y >= 0 && endX <= m_levelWidth >> 9 && endY <= m_levelHeight >> 9;
				default:
					return m_playArea.IsInside(x, y) && m_playArea.IsInside(endX, endY);
			}
		}

		public bool IsValidPlaceForDecoration(int x, int y, int stage, int width, int height, LogicGameObject gameObject)
		{
			return IsValidPlaceForDecorationWithIgnoreList(x, y, stage, width, height, new[] { gameObject }, 1);
		}

		public bool IsValidPlaceForDecorationWithIgnoreList(int x, int y, int stage, int width, int height, LogicGameObject[] gameObjects, int count)
		{
			if (x < 0 || y < 0 || x + width > m_levelWidth >> 9 || y + height > m_levelHeight >> 9 || BlocksCapitalDeployArea(x, y, width, height))
			{
				return false;
			}

			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					if (!m_tileMaps[stage].GetTile(x + i, y + j).IsBuildableWithIgnoreList(gameObjects, count))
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
			if (x < 0 || y < 0 || x > (m_levelWidth >> 9) - data.GetWidth() || y > (m_levelHeight >> 9) - data.GetHeight())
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
					if (m_tileMaps[stage].GetTile(tileX, tileY)?.IsBuildable(gameObject) == false ||
						(!(part.GetData() is LogicDecoData) && !m_playArea.IsInside(tileX, tileY)) ||
						BlocksCapitalDeployArea(tileX, tileY, 1, 1))
						return false;
				}
			}

			return true;
		}

		public bool IsValidPlaceForObstacle(int x, int y, int stage, int width, int height, bool edge, bool ignoreTallGrass, LogicGameObject gameObject = null)
		{
			if (x >= 0 && y >= 0)
			{
				if (width + x <= m_levelWidth >> 9 && height + y <= m_levelHeight >> 9)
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
							LogicTile tile = m_tileMaps[stage].GetTile(x + i, y + j);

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
			if (m_playArea.IsInside(x, y) && !BlocksCapitalDeployArea(x, y, width, height))
			{
				if (m_playArea.IsInside(x + width, y + height))
				{
					for (int i = 0; i < width; i++)
					{
						for (int j = 0; j < height; j++)
						{
							if (!m_tileMaps[stage].GetTile(x + i, y + j).IsBuildableWithIgnoreList(gameObjects, count))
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
			if (m_placedHeroData != null)
			{
				for (int i = 0; i < m_placedHeroData.Size(); i++)
				{
					if (m_placedHeroData[i] == data)
					{
						return true;
					}
				}
			}

			return false;
		}

		public void SetAttackerHeroPlaced(LogicHeroData data, LogicCharacter hero)
		{
			if (m_placedHeroData == null)
			{
				m_placedHeroData = new LogicArrayList<LogicHeroData>();
				m_placedHero = new LogicArrayList<LogicCharacter>();
			}

			int index = m_placedHeroData.IndexOf(data);

			if (index == -1)
			{
				m_placedHero.Add(hero);
				m_placedHeroData.Add(data);
			}
			else
			{
				Debugger.Warning("setAttackerHeroPlaced called twice for same hero");
			}
		}

		/// <summary>v17.360.13 LogicLevel::isAnyAttackerHeroPlaced (0x100BA26A4)</summary>
		public bool IsAnyAttackerHeroPlaced()
		{
			return m_placedHeroData != null && m_placedHeroData.Size() > 0;
		}

		/// <summary>v17.360.13 LogicLevel::hasAliveAttackers (0x100BA258C)</summary>
		public bool HasAliveAttackers()
		{
			LogicArrayList<LogicGameObject> characters = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.CHARACTER);

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicCharacter character = (LogicCharacter)characters[i];
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

				if (hitpointComponent != null && hitpointComponent.GetTeam() == 0 && character.IsConsideredAttackingUnit() &&
					(hitpointComponent.GetHitpoints() > 0 || character.GetWaitingForDieDamage() || character.GetWaitingForHeal() || character.IsWaitingToSpawnUnits()))
				{
					if (character.GetRecalled() && !character.GetValue394() && character.IsHero() && IsAnyAttackerHeroPlaced() &&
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
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.SPELL);

			int speed = 0x7FFFFFFF;
			int damage = 100;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicSpell spell = (LogicSpell)gameObjects[i];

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
							if (distanceX * distanceX + distanceY * distanceY < (uint)(radius * radius))
							{
								speed = LogicMath.Min(speed, spellData.GetShieldProjectileSpeed(spell.GetUpgradeLevel()));
								damage = 100 - spellData.GetShieldProjectileDamageMod(spell.GetUpgradeLevel());
							}
						}
					}
				}
			}

			if (m_placedHero != null)
			{
				for (int i = 0; i < m_placedHero.Size(); i++)
				{
					LogicCharacter hero = m_placedHero[i];

					if (hero.GetAbilityTime() > 0 && hero.IsAlive())
					{
						LogicHeroData heroData = m_placedHeroData[i];

						int upgLevel = hero.GetUpgradeLevel();
						int abilityShieldProjectileSpeed = heroData.GetAbilityShieldProjectileSpeed(upgLevel);

						if (abilityShieldProjectileSpeed != 0)
						{
							int radius = heroData.GetAbilityRadius();
							int distanceX = hero.GetMidX() - midX;
							int distanceY = hero.GetMidY() - midY;

							if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius)
							{
								if (abilityShieldProjectileSpeed < speed && distanceX * distanceX + distanceY * distanceY < (uint)(radius * radius))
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

			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
			LogicHeroData data = (LogicHeroData)hero.GetData();

			int upgLevel = hero.GetUpgradeLevel();
			int damageBoostPercent = data.GetAbilityDamageBoostPercent(upgLevel);
			int damageBoost = data.GetAbilityDamageBoost(upgLevel);

			switch (hero.GetValue344())
			{
				case 1:
					damageBoostPercent = (int)(damageBoostPercent * 2.2f);
					damageBoost = (int)(damageBoost * 2.2f);
					break;
				case 2:
					damageBoostPercent = (int)(damageBoostPercent * 3.5f);
					damageBoost = (int)(damageBoost * 3.5f);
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
				LogicMovementComponent movementComponent = (LogicMovementComponent)components[i];
				LogicGameObject parent = movementComponent.GetParent();
				LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();
				LogicCombatComponent combatComponent = parent.GetCombatComponent();

				if (hitpointComponent == null || combatComponent == null || !parent.IsValidTarget272() || hitpointComponent.GetTeam() != 0 ||
					parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
				{
					continue;
				}

				LogicCharacter character = (LogicCharacter)parent;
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
						(uint)(distanceX * distanceX + distanceY * distanceY) >= (uint)(radius * radius))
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
					int summonTroopLevel = m_visitorAvatar.GetUnitUpgradeLevel(summonTroop);
					LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_homeOwnerAvatar);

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

			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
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
					((LogicCharacter)parent).GetSpawnDelay() > 0 || ((LogicCharacter)parent).GetSpawnIdleTime() > 0 || hitpointComponent.GetHitpoints() < 1)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < components.Size(); i++)
			{
				LogicMovementComponent movementComponent = (LogicMovementComponent)components[i];
				LogicGameObject parent = movementComponent.GetParent();
				LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

				if (hitpointComponent == null || parent.GetCombatComponent() == null || hitpointComponent.GetTeam() != team || parent.IsSiegeMachine())
				{
					continue;
				}

				if (parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacterData characterData = ((LogicCharacter)parent).GetCharacterData();

					if (characterData.GetHousingSpace() > housingSpaceLimit || characterData.IsJumper() || movementComponent.GetValue410())
					{
						continue;
					}
				}

				int distanceX = x - parent.GetMidX();
				int distanceY = y - parent.GetMidY();

				if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && hitpointComponent.GetHitpoints() >= 1 &&
					(uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
				{
					movementComponent.EnableJump(time);
				}
			}
		}

		public bool HasFreeWorkers(LogicCommand command, int villageType, bool gearUp = false)
		{
			if (gearUp && m_workerManagers[1].IsWorkerFreeByType(2))
			{
				return true;
			}

			if (villageType == -1)
			{
				villageType = m_currentVillageType;
			}

			bool hasFreeWorker = m_workerManagers[villageType].GetFreeWorkers() > 0 || m_workerManagers[villageType].HasFreeTemporaryWorker();

			if (!hasFreeWorker)
			{
				m_gameListener.NotEnoughWorkers(command, villageType);
			}

			return hasFreeWorker;
		}

		/// <summary>Part of LogicLevel::loadingFinished (0x100BAAD14): the loot of the buildings, where the attackers may come and what the attacks before this one have reached.</summary>
		private void LoadingFinishedForDistrict()
		{
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[m_currentVillageType];
			LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);

			if (m_matchType == 12)
			{
				if (m_npcData != null && m_npcData.GetCapitalDistrict() != null && m_visitorAvatar != null)
				{
					DivideNpcGoldToBuildings(buildings);
				}
			}
			else if (m_matchType == 13 || GetState() == 4 && m_gameMode.GetVisitType() == 11)
			{
				for (int i = 0; i < buildings.Size(); i++)
				{
					LogicBuilding building = (LogicBuilding)buildings[i];

					if (building.IsAlive())
					{
						building.SetValue404(building.GetBuildingData().GetLoot(building.GetUpgradeLevel()));
					}
				}
			}

			LogicDeployArea deployArea = new LogicDeployArea(this);

			deployArea.Init(m_value1296.GetDeployArea()?.Clone(), false);
			m_tileMaps[0].SetDeployArea(deployArea);

			if (m_battleLog != null && (GetState() == 2 || GetState() == 5))
			{
				if (m_destructibleBuildingCount >= 1)
				{
					int destruction = 100 - 100 * m_aliveBuildingCount / m_destructibleBuildingCount;

					m_battleLog.SetStartDestructionPercentage(destruction);
					m_battleLog.SetDestructionPercentage(destruction);
				}

				LogicBuilding townHall = gameObjectManager.GetTownHall();

				if (townHall != null && !townHall.IsAlive())
				{
					m_battleLog.SetStartTownHallDestroyed(true);
					m_battleLog.SetTownHallDestroyed(true);
				}

				m_battleLog.SetStartStars(m_battleLog.GetStars());
			}
		}

		private void DivideNpcGoldToBuildings(LogicArrayList<LogicGameObject> buildings)
		{
			int totalWeight = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];

				if (building.IsAlive())
				{
					totalWeight += building.GetBuildingData().GetLoot(building.GetUpgradeLevel());
				}
			}

			if (totalWeight <= 0)
			{
				return;
			}

			int gold = m_npcData.GetGold(m_npcData.GetLootMultiplier(m_visitorAvatar.GetTownHallLevel()));
			int remainingGold = LogicMath.Max(LogicMath.Min(gold - m_visitorAvatar.GetLootedNpcGold(m_npcData), gold), 0);
			int dividedGold = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];

				if (building.IsAlive())
				{
					int share = building.GetBuildingData().GetLoot(building.GetUpgradeLevel()) * remainingGold / totalWeight;

					dividedGold += share;
					building.SetValue404(share);
				}
			}

			for (int i = 0; i < buildings.Size() && dividedGold < remainingGold; i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];

				if (building.IsAlive() && building.GetBuildingData().GetLoot(building.GetUpgradeLevel()) >= 1)
				{
					building.SetValue404(building.GetValue404() + 1);
					dividedGold += 1;
				}
			}
		}

		public void LoadingFinished()
		{
			if (m_value1296 == null)
			{
				for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
				{
					m_gameObjectManagers[i].GetComponentManager().DivideAvatarResourcesToStorages();
				}

				RefreshResourceCaps();

				for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
				{
					m_gameObjectManagers[i].GetComponentManager().CalculateLoot(true);
				}

				CreateDeployAreaFromDeployAreaMarkerObstacles();
			}
			else
			{
				LoadingFinishedForDistrict();
			}

			if (m_battleLog != null)
			{
				m_battleLog.CalculateAvailableResources(this, m_matchType);
				SetOwnerInformationToBattleLog();

				if (GetState() == 2 || GetState() == 5)
				{
					AddDefenderHeroesToBattleLog();
					AddSeasonalDefenseToBattleLog();
				}
			}

			if (m_gameMode.GetState() == 2)
			{
				if (m_matchType == 1)
				{
					m_visitorAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetGlobals().GetAttackResource(),
																	-LogicDataTables.GetTownHallLevel(m_visitorAvatar.GetTownHallLevel()).GetAttackCost());
				}
				else if (m_matchType == 8 || m_matchType == 9)
				{
					m_visitorAvatar.RefreshBuilderBaseUnitCounts();
					m_visitorAvatar.SetupBuilderBaseHeroSlot(GetCalendar());
					m_visitorAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetGold2Data(),
																	-LogicDataTables.GetTownHallLevel(m_visitorAvatar.GetVillage2TownHallLevel()).GetAttackCostVillage2());
				}

				m_waveNumber += 1;
			}

			RefreshEnableHeroesWhileUpgradingFlag();

			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				m_gameObjectManagers[i].LoadingFinished();
			}

			m_miniLevelManager.LoadingFinished();
			LoadShopNewItems();

			if (m_levelJSON != null)
			{
				m_lastLeagueRank = 0;
				m_lastAllianceLevel = 1;

				LogicJSONNumber accountFlagObject = m_levelJSON.GetJSONNumber("account_flags");

				if (accountFlagObject != null)
				{
					int value = accountFlagObject.GetIntValue();

					m_helpOpened = (value & 1) != 0;
					m_editModeShown = ((value >> 1) & 1) != 0;
					m_value921 = ((value >> 2) & 1) != 0;
					m_value922 = ((value >> 3) & 1) != 0;
				}

				LogicJSONNumber lastLeagueRankObject = m_levelJSON.GetJSONNumber("last_league_rank");

				if (lastLeagueRankObject != null)
				{
					m_lastLeagueRank = lastLeagueRankObject.GetIntValue();
				}

				LogicJSONNumber lastAllianceLevelObject = m_levelJSON.GetJSONNumber("last_alliance_level");

				if (lastAllianceLevelObject != null)
				{
					m_lastAllianceLevel = lastAllianceLevelObject.GetIntValue();
				}

				// The game asks for the shuffle, but then reads the league.
				m_lastLeagueShuffle = m_levelJSON.GetJSONNumber("last_league_shuffle") != null && m_lastLeagueRank != 0;

				LogicJSONNumber lastSeasonSeenNumber = m_levelJSON.GetJSONNumber("last_season_seen");

				if (lastSeasonSeenNumber != null)
				{
					m_lastSeasonSeen = lastSeasonSeenNumber.GetIntValue();
				}

				LogicJSONNumber lastNewsSeenNumber = m_levelJSON.GetJSONNumber("last_news_seen");

				if (lastNewsSeenNumber != null)
				{
					m_lastSeenNews = lastNewsSeenNumber.GetIntValue();
				}

				LogicJSONBoolean editModeShown = m_levelJSON.GetJSONBoolean("edit_mode_shown");

				if (editModeShown != null)
				{
					m_editModeShown = editModeShown.IsTrue();
				}

				LogicJSONString troopRequestObject = m_levelJSON.GetJSONString("troop_req_msg");

				if (troopRequestObject != null)
				{
					m_troopRequestMessage = LogicLevel.GetTextWithoutNullCharacter(troopRequestObject);
				}

				LogicDataSlot.ReadFromJSON(m_levelJSON.GetJSONArray("req_units"), m_requiredReinforcements);

				for (int i = m_requiredReinforcements.Size() - 1; i >= 0; i--)
				{
					if (m_requiredReinforcements[i].GetData() == null)
					{
						m_requiredReinforcements.Remove(i);
					}
				}

				LogicJSONBoolean requiredUnitsMaxObject = m_levelJSON.GetJSONBoolean("req_units_max");
				m_requiredReinforcementsMax = requiredUnitsMaxObject != null && requiredUnitsMaxObject.IsTrue();

				LogicJSONString warRequestObject = m_levelJSON.GetJSONString("war_req_msg");

				if (warRequestObject != null)
				{
					m_warTroopRequestMessage = LogicLevel.GetTextWithoutNullCharacter(warRequestObject);
				}

				LogicJSONArray armyNameArray = m_levelJSON.GetJSONArray("army_names");

				if (armyNameArray != null)
				{
					int size = LogicMath.Min(armyNameArray.Size(), m_armyNames.Size());

					for (int i = 0; i < size; i++)
					{
						if (armyNameArray.Get(i).GetJSONNodeType() == LogicJSONNodeType.STRING)
						{
							m_armyNames[i] = LogicLevel.GetTextWithoutNullCharacter(armyNameArray.GetJSONString(i));
						}
					}
				}

				LogicJSONArray armyPresetArray = m_levelJSON.GetJSONArray("army_presets");

				if (armyPresetArray != null)
				{
					int size = LogicMath.Min(armyPresetArray.Size(), m_armyPresets.Size());

					for (int i = 0; i < size; i++)
					{
						LogicDataSlot.ReadFromJSON(armyPresetArray.GetJSONArray(i), m_armyPresets[i]);
					}
				}

				if (GetLiveGlobalManager().IsArmyLoadoutsEnabled())
				{
					LoadArmyLoadouts();
				}

				LogicJSONBoolean helpOpenedBoolean = m_levelJSON.GetJSONBoolean("help_opened");

				if (helpOpenedBoolean != null)
				{
					m_helpOpened = helpOpenedBoolean.IsTrue();
				}

				LogicJSONBoolean layoutEditShownEraseBoolean = m_levelJSON.GetJSONBoolean(GetPersistentBoolVariableName(0));

				if (layoutEditShownEraseBoolean != null)
				{
					m_layoutEditShownErase = layoutEditShownEraseBoolean.IsTrue();
				}

				m_nextTownHallBoostLevel = LogicJSONHelper.GetInt(m_levelJSON, "next_th_boost_level", GetTownHallLevel(0) + 1);
			}

			m_achievementManager.RefreshStatus();
			m_offerManager.RefreshStatus();

			if (LogicDataTables.GetGlobals().ValidateTroopUpgradeLevels())
			{
				for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
				{
					m_gameObjectManagers[i].GetComponentManager().ValidateTroopUpgradeLevels();
				}
			}

			m_progressTrackEventManager.LoadingFinished(m_gameMode.GetCalendar(), m_gameMode.GetCurrentTime());
			m_missionManager.LoadingFinished();
			m_seasonalDefenseManager.LoadingFinished(m_gameMode.GetState() == 1 || m_gameMode.GetState() == 3 ? m_homeOwnerAvatar : m_visitorAvatar,
														  m_gameMode.GetCurrentTime());

			if (m_gameMode.GetState() == 4)
			{
				m_homeOwnerAvatar.CleanUpCalendarUnits();
			}
			else if (m_gameMode.GetState() == 1)
			{
				m_homeOwnerAvatar.LoadingHomeFinished();
				m_streakEventManager.LoadingFinished();
				m_rewardBoxManager.LoadingFinished();
				m_consumableManager.LoadingFinished();
				ReloadDefencesAndTraps();
				MigrateLegacyLootCart();
				MigrateLegacyStoredDecos();
				RemovePresetArmyCalendarTroops();
				MigrateOverlappingDecos();
				MigrateHeroesGears();
				CleanupExcessAllianceUnits();
				CleanupExcessBoosters();

				if (m_seenVillageBackgrounds.Size() == 0)
				{
					m_seenVillageBackgrounds.AddAll(m_villageBackgrounds);
				}

				for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
				{
					m_gameObjectManagers[i].RefundFlags();
				}

				m_gameObjectManagers[0].RemoveExtraBarracks();
			}

			if (m_gameMode.GetState() == 2 && m_matchType == 4 && LogicDataTables.GetGlobals().RemoveRevengeWhenBattleIsLoaded() && m_revengeId != null)
			{
				GetPlayerAvatar().GetChangeListener().RevengeUsed(m_revengeId);
				m_revengeId = null;
			}

			MigrateHeroBases();
			m_gameMode.GetCalendar().LoadingFinished(m_homeOwnerAvatar, this);
			m_eventRewardTrackManager.LoadingFinished(this);
			m_traderManager.LoadingFinished();
			m_dailyLoginManager.LoadingFinished();
			m_allianceGamesManager.LoadingFinished();
			m_battlePassManager.LoadingFinished(GetPlayerAvatar(), m_gameMode.GetCalendar(), m_gameMode.GetState(),
													 m_gameMode.GetCurrentTime());
			m_reengagementManager.CheckShouldActivateFlow();

			if (m_gameMode.GetState() == 1)
			{
				m_lastPlayed = m_gameMode.GetCurrentTime();
				UpdateAlreadyClaimedAnniversaryRewards();
				UpdateAvailableTempTroops();
				LoadingFinishedForArmyLoadouts();
			}

			if (m_value1216)
			{
				m_reengagementManager.InitBattleArmy();
				UnloadDefencesAndTraps();
			}

			if (m_gameMode.GetState() == 2 && (m_matchType == 1 || m_matchType == 4 || m_matchType == 10) && m_currentVillageType == 0)
			{
				((LogicClientAvatar)m_visitorAvatar).AddEventBonusUnits(GetCalendar());
			}

			if (m_value1296 != null)
			{
				CalculateCompletedCapitalUpgradeCountAndLoot();
			}

			m_levelJSON = null;
		}

		private static string GetTextWithoutNullCharacter(LogicJSONString text)
		{
			return text.GetStringValue().Contains('\0') ? string.Empty : text.GetStringValue();
		}

		public LogicArrayList<int> GetClaimedAnniversaryRewards()
		{
			return m_anniversaryRewards;
		}

		public void TrackClaimedAnniversaryReward(int rewardIndex)
		{
			m_anniversaryRewards.Add(rewardIndex);
		}

		public void ClearClaimedAnniversaryRewards()
		{
			m_anniversaryRewards.Clear();
		}

		/// <summary>A building part counts as claimed exactly when the player has it.</summary>
		private void UpdateAlreadyClaimedAnniversaryRewards()
		{
			LogicAnniversaryEvent anniversaryEvent =
				(LogicAnniversaryEvent)m_gameMode.GetCalendar().GetFirstVisibleCalendarEventOfType(LogicAnniversaryEvent.EVENT_TYPE);

			if (anniversaryEvent == null)
			{
				return;
			}

			LogicArrayList<LogicData> rewardTypes = anniversaryEvent.GetRewardTypes();

			for (int i = 0; i < rewardTypes.Size(); i++)
			{
				if (rewardTypes[i].GetDataType() == LogicDataType.BUILDING_PART)
				{
					bool owned = m_homeOwnerAvatar.IsBuildingPartOwned((LogicBuildingPartData)rewardTypes[i]);
					int index = m_anniversaryRewards.IndexOf(i);

					if (owned && index == -1)
					{
						m_anniversaryRewards.Add(i);
					}
					else if (!owned && index != -1)
					{
						m_anniversaryRewards.Remove(index);
					}
				}
			}
		}

		/// <summary>Homes from before the Hero Hall have an altar for each hero. The altars become hero flags, and the home gets a hall.</summary>
		private void MigrateHeroBases()
		{
			// v17.360.13 LogicLevel::migrateHeroBases (0x100BAD3F8)
			if (m_homeOwnerAvatar == null || !m_homeOwnerAvatar.IsClientAvatar() || IsNpcReplay())
			{
				return;
			}

			LogicBuildingData heroTavernData = LogicDataTables.GetHeroTavernData();
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[heroTavernData.GetVillageType()];
			LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicBuilding> heroBases = new LogicArrayList<LogicBuilding>();

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];

				if (building.GetHeroBaseComponent() != null)
				{
					heroBases.Add(building);
				}
			}

			if (heroBases.Size() != 0)
			{
				RemoveHeroFlags(gameObjectManager);
			}

			LogicArrayList<LogicHeroFlag> flagsOfUpgradedHeroes = new LogicArrayList<LogicHeroFlag>();

			for (int i = 0; i < heroBases.Size(); i++)
			{
				bool upgrading = heroBases[i].GetHeroBaseComponent().IsUpgrading();
				LogicHeroFlag heroFlag = ReplaceHeroBaseByFlag(gameObjectManager, heroBases[i]);

				if (upgrading)
				{
					flagsOfUpgradedHeroes.Add(heroFlag);
				}
			}

			if (!UnlockHeroesOfStoredHeroBases(heroTavernData.GetVillageType()) && heroBases.Size() == 0)
			{
				return;
			}

			if (IsInCombatState() && m_currentVillageType == heroTavernData.GetVillageType())
			{
				DefendMigratedHeroFlags(gameObjectManager, flagsOfUpgradedHeroes);
			}

			LogicBuilding heroTavern = m_gameObjectManagers[m_currentVillageType].GetHeroTavern();

			if (heroTavern != null)
			{
				heroTavern.GetHeroTavernComponent().FinalizeMigration();
			}
			else if (GetUnplacedBuildingCountPerData(heroTavernData) == 0)
			{
				int hallLevel = m_homeOwnerAvatar.GetMigratedHeroTavernLevel(heroTavernData.GetVillageType());
				AddUnplacedBuilding(new LogicDataSlot(heroTavernData, hallLevel));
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
				((LogicHeroFlag)heroFlags[i]).RefreshPatrolPath();
			}

			// An upgrading hero did not defend its altar, but the migration finishes the upgrade.
			for (int i = 0; i < flagsOfUpgradedHeroes.Size() && !m_value1216; i++)
			{
				LogicHeroFlag heroFlag = flagsOfUpgradedHeroes[i];
				LogicHeroBaseComponent.AddDefendingHero(this, heroFlag.GetPatrolPath(), heroFlag.GetDefendingHero(GetActiveLayout(heroFlag.GetVillageType()), false), heroFlag);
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
				UnlockMigratedHero(hero);
			}

			LogicHeroFlag heroFlag = (LogicHeroFlag)LogicGameObjectFactory.CreateGameObject(heroFlagData, this, heroFlagData.GetVillageType());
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
			m_homeOwnerAvatar.SetHeroState(hero, 3);
			m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 3);
			m_homeOwnerAvatar.SetHeroToFullHealth(hero, true);
		}

		/// <summary>A stored altar counts the level of its hero.</summary>
		private bool UnlockHeroesOfStoredHeroBases(int villageType)
		{
			LogicArrayList<LogicDataSlot> heroBases = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; m_unplacedBuildings != null && i < m_unplacedBuildings.Size(); i++)
			{
				if (m_unplacedBuildings[i].GetData() is LogicBuildingData buildingData && buildingData.IsHeroBarrack() && buildingData.GetVillageType() == villageType)
				{
					heroBases.Add(m_unplacedBuildings[i]);
				}
			}

			for (int i = 0; i < heroBases.Size(); i++)
			{
				LogicHeroData hero = ((LogicBuildingData)heroBases[i].GetData()).GetHeroData();
				int heroLevel = heroBases[i].GetCount();

				UnlockMigratedHero(hero);

				if (m_homeOwnerAvatar.GetUnitUpgradeLevel(hero) < heroLevel)
				{
					m_homeOwnerAvatar.SetUnitUpgradeLevel(hero, heroLevel);
					m_homeOwnerAvatar.GetChangeListener().CommodityCountChanged(1, hero, heroLevel);
				}

				UnplacedBuildingConsumed(heroBases[i].GetData(), heroLevel);
			}

			return heroBases.Size() != 0;
		}


		private void LoadingFinishedForArmyLoadouts()
		{
			if (!m_migratedArmyLoadouts)
			{
				MigrateHeroesToArmyLoadout();
				MigrateUnitsToArmyLoadout();
			}

			// Empty armies go to the end.
			for (int i = 0, j = 0; i < m_savedArmyLoadouts.Size(); i++)
			{
				LogicArmyLoadout loadout = m_savedArmyLoadouts[j];

				if (loadout.IsEmpty())
				{
					m_savedArmyLoadouts.Remove(j);
					m_savedArmyLoadouts.Add(loadout);
				}
				else
				{
					j += 1;
				}
			}

			if (GetPlayerAvatar().IsMissionCompleted(LogicDataTables.GetMissionByName("step3 first attack", null)))
			{
				ApplyActiveArmyLoadout(true);
				RefreshFriendlyArmyClanCastleUnits();
				ApplyFriendlyArmyLoadoutToUnits();
				GetPlayerAvatar().SortAvatarActiveArmyToLoadoutOrder();
			}
		}

		private void LoadArmyLoadouts()
		{
			m_migratedArmyLoadouts = LogicJSONHelper.GetBool(m_levelJSON, "migrated_army_loadouts");

			LogicJSONObject activeLoadoutObject = m_levelJSON.GetJSONObject("active_army_loadout");
			LogicJSONObject friendlyLoadoutObject = m_levelJSON.GetJSONObject("friendly_army_loadout");

			if (activeLoadoutObject != null)
			{
				m_activeArmyLoadout.Load(activeLoadoutObject);
				m_activeArmyLoadout.SetType(LogicArmyLoadout.TYPE_ACTIVE);
			}

			if (friendlyLoadoutObject != null)
			{
				m_friendlyArmyLoadout.Load(friendlyLoadoutObject);
				m_friendlyArmyLoadout.SetType(LogicArmyLoadout.TYPE_FRIENDLY);
			}

			LogicJSONArray savedLoadoutArray = m_levelJSON.GetJSONArray("saved_army_loadouts");

			for (int i = 0; savedLoadoutArray != null && i < LogicMath.Min(savedLoadoutArray.Size(), m_savedArmyLoadouts.Size()); i++)
			{
				LogicArmyLoadout loadout = m_savedArmyLoadouts[i];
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
			LogicArrayList<LogicGameObject> buildings = m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicGameObject> traps = m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.TRAP);

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];
				LogicCombatComponent combatComponent = building.GetCombatComponent();

				if (combatComponent != null && combatComponent.UseAmmo() && combatComponent.GetAmmoCount() < combatComponent.GetMaxAmmo() && !building.IsUpgrading())
				{
					combatComponent.LoadAmmo();
				}
			}

			for (int i = 0; i < traps.Size(); i++)
			{
				LogicTrap trap = (LogicTrap)traps[i];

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
			LogicArrayList<LogicGameObject> buildings = m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicGameObject> traps = m_gameObjectManagers[0].GetGameObjects(LogicGameObjectType.TRAP);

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
				((LogicTrap)traps[i]).DisarmTrap();
			}
		}

		public int GetTimeUntilReengagementReforcementsArrive()
		{
			// v17.360.13 LogicLevel::getTimeUntilReengagementReforcementsArrive (0x100BBBD9C)
			return m_value1224 != null ? m_value1224.GetRemainingSeconds(m_time) : 1;
		}

		/// <summary>A borrowed army that lost troops gets more of them after some seconds.</summary>
		public void CheckForReengagementReinforcements()
		{
			// v17.360.13 LogicLevel::checkForReengagementReinforcements (0x100BBBDB8)
			if (m_value1216 && m_value1224 == null &&
				GetPlayerAvatar().GetUnitsTotalCapacity() < GetComponentManager().GetTotalMaxHousing(0))
			{
				m_value1224 = new LogicTimer();
				m_value1224.StartTimer(LogicDataTables.GetGlobals().GetReengagementReinforcementCountdown(), m_time, false, -1);
			}
		}

		/// <summary>A decoration that stands on something else goes to the storage, in the active layout only.</summary>
		private void MigrateOverlappingDecos()
		{
			// v17.360.13 LogicLevel::migrateOverlappingDecos (0x100BACC64), which runs a LogicStoreDecoCommand (0x100928D08) for each decoration
			LogicArrayList<LogicGameObject> decos = GetGameObjectManager().GetGameObjects(LogicGameObjectType.DECO);

			for (int i = 0; i < decos.Size(); i++)
			{
				LogicGameObject deco = decos[i];
				int x = deco.GetTileX();
				int y = deco.GetTileY();

				if ((x != -1 || y != -1) && !IsValidPlaceForDecoration(x, y, deco.GetStage(), deco.GetWidthInTiles(), deco.GetHeightInTiles(), deco))
				{
					Debugger.Warning("Overlapping deco, moving to storage id " + deco.GetGlobalID());

					deco.SetPositionLayoutXY(-1, -1, 0, GetActiveLayout(m_currentVillageType), false);
					deco.SetPositionXY(-1 << 9, -1 << 9, 0);
				}
			}
		}

		/// <summary>Homes used to count stored decorations. Each one becomes an object without a place.</summary>
		private void MigrateLegacyStoredDecos()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DECO);

			foreach (KeyValuePair<int, int> storedDeco in m_storedDecos)
			{
				if (storedDeco.Key < 0 || storedDeco.Key >= table.GetItemCount())
				{
					continue;
				}

				LogicDecoData data = (LogicDecoData)table.GetItemAt(storedDeco.Key);

				for (int i = 0; i < storedDeco.Value; i++)
				{
					LogicGameObject deco = LogicGameObjectFactory.CreateGameObject(data, this, m_currentVillageType);
					deco.SetInitialPosition(-1 << 9, -1 << 9);
					m_gameObjectManagers[data.GetVillageType()].AddGameObject(deco, -1);
				}
			}

			m_storedDecos.Clear();
		}

		/// <summary>Super troops, troops and spells that the home can only use while an event runs.</summary>
		private void UpdateAvailableTempTroops()
		{
			// v17.360.13 LogicLevel::updateAvailableTempTroops (0x100BAE444)
			LogicArrayList<LogicData> tempTroops = new LogicArrayList<LogicData>();
			LogicDataTable licenceTable = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);

			for (int i = 0; i < licenceTable.GetItemCount(); i++)
			{
				LogicSuperLicenceData licence = (LogicSuperLicenceData)licenceTable.GetItemAt(i);

				if (m_superLicencesManager.IsCurrentlyActivatedFromEvent(licence))
				{
					tempTroops.Add(licence.GetReplacement());
				}
			}

			AddAvailableTempTroops(tempTroops, LogicDataTables.GetTable(LogicDataType.CHARACTER));
			AddAvailableTempTroops(tempTroops, LogicDataTables.GetTable(LogicDataType.SPELL));

			for (int i = 0; i < m_tempTroopsCurrentlyAvailable.Size(); i++)
			{
				if (tempTroops.IndexOf(m_tempTroopsCurrentlyAvailable[i]) == -1 && m_value1272.IndexOf(m_tempTroopsCurrentlyAvailable[i]) == -1)
				{
					m_value1272.Add(m_tempTroopsCurrentlyAvailable[i]);
				}
			}

			m_tempTroopsCurrentlyAvailable.Clear();
			m_tempTroopsCurrentlyAvailable.AddAll(tempTroops);
		}

		private void AddAvailableTempTroops(LogicArrayList<LogicData> tempTroops, LogicDataTable table)
		{
			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)table.GetItemAt(i);

				if (data.IsEnableByCalendar() && GetCalendar().IsProductionEnabled(data))
				{
					tempTroops.Add(data);
				}
			}
		}

		public void AddVillageObjects()
		{
			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				m_gameObjectManagers[i].AddVillageObjects();
			}
		}

		public void FastForwardTime(int totalSecs)
		{
			totalSecs = LogicMath.Min(totalSecs, LogicLevel.MAX_FAST_FORWARD_SECONDS);

			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				m_gameMode.GetCalendar().GetFastForwardHelper().ResetFastForwardSeconds();
				m_gameObjectManagers[i].FastForwardTime(totalSecs);
			}

			m_cooldownManager.FastForwardTime(totalSecs);
			m_villagerApprenticeManager.FastForwardTime(totalSecs);
			m_consumableManager.FastForwardTime(totalSecs);

			for (int i = 0; i < m_layoutCooldown.Size(); i++)
			{
				if (m_layoutCooldown[i] > 0)
				{
					m_layoutCooldown[i] = LogicMath.Max(0, m_layoutCooldown[i] - 15 * totalSecs);
				}
			}
		}

		public void SubTick()
		{
			int clockTowerBoostTime = 0;

			if (m_gameObjectManagers[1].GetClockTower() != null)
			{
				LogicBuilding clockTower = m_gameObjectManagers[1].GetClockTower();

				if (!clockTower.IsBoostPaused())
				{
					if (!clockTower.IsConstructing())
					{
						clockTowerBoostTime = clockTower.GetRemainingBoostTime();
					}
				}
			}

			m_remainingClockTowerBoostTime = clockTowerBoostTime;
			m_remainingBuilderBoostTime = GetRemainingBuilderBoostSeconds();

			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				m_gameObjectManagers[i].SubTick();
			}

			for (int i = 0; i < m_tileMaps.Length; i++)
			{
				m_tileMaps[i].UpdateRoomIndices();
			}
		}

		public void Tick()
		{
			int state = GetState();

			if (state == 2 && !m_battleStarted && m_battleLog.GetBattleStarted())
			{
				BattleStarted();
			}

			if (state <= 1)
			{
				for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
				{
					m_gameObjectManagers[i].Tick();
				}
			}
			else
			{
				m_gameObjectManagers[m_currentVillageType].Tick();
			}

			m_missionManager.Tick();
			m_offerManager.Tick();
			m_traderManager.Tick();
			m_battlePassManager.Tick();
			m_progressTrackEventManager.Tick();
			m_seasonalDefenseManager.Tick();
			m_streakEventManager.Tick();
			m_upgradeTaskManager.Tick();
			m_superLicencesManager.Tick();
			m_forge.Tick();
			m_villagerApprenticeManager.Tick();
			m_consumableManager.Tick();
			m_intermediateStorageManager.Tick();
			UpdateResourceFest();

			if (m_npcAttack != null)
			{
				m_npcAttack.Tick();
			}

			m_cooldownManager.Tick();
			CheckShield(true);

			for (int i = 0; i < m_layoutCooldown.Size(); i++)
			{
				int cooldown = m_layoutCooldown[i];

				if (cooldown > 0)
				{
					m_layoutCooldown[i] = cooldown - 1;
				}
			}

			if (m_value1216 && m_value1224 != null && m_value1224.GetRemainingSeconds(m_time) == 0)
			{
				m_value1224.Destruct();
				m_value1224 = null;
				m_reengagementManager.AddReinforcements(LogicDataTables.GetGlobals().GetReengagementReinforcementMaxHousingFilled());
				CheckForReengagementReinforcements();
			}

			if (state == 2 && m_currentVillageType == 0 && m_value1296 == null && (m_matchType != 2 || m_npcData.GetNpcType() == 0) && !m_value472 && m_battleLog.HasDeployedUnitsOrSpells())
			{
				m_value472 = true;
				m_visitorAvatar.SetVariableByName("ConsumablesAttackCount", m_visitorAvatar.GetVariableByName("ConsumablesAttackCount") + 1);
			}
		}

		/// <summary>Looks if a Resource Fest started or ended. Part of LogicLevel::tick (0x100BA00BC).</summary>
		private void UpdateResourceFest()
		{
			if (!IsInHomeState())
			{
				return;
			}

			LogicCalendarEventResourceFest calendarEvent =
				(LogicCalendarEventResourceFest)GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventResourceFest.EVENT_TYPE);
			bool active = calendarEvent != null && calendarEvent.IsActiveForPlayer(m_gameMode.GetCurrentTime(), GetTownHallLevel(0));

			if (active == m_resourceFestActive)
			{
				return;
			}

			if (calendarEvent != null)
			{
				m_resourceFestBuildingTypes.Clear();

				for (int i = 0; i < calendarEvent.GetResourceGeneratorBuildingTypes().Size(); i++)
				{
					m_resourceFestBuildingTypes.Add(calendarEvent.GetResourceGeneratorBuildingTypes()[i].GetBuilding().GetGlobalID());
				}
			}

			m_resourceFestActive = active;
			RefreshProductionBuildingsForResourceFest();
		}

		/// <summary>v17.360.13 LogicLevel::refreshProductionBuildingsForResourceFest (0x100BA05F4).</summary>
		private void RefreshProductionBuildingsForResourceFest()
		{
			for (int i = 0; i < LogicLevel.VILLAGE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> buildings = m_gameObjectManagers[i].GetGameObjects(LogicGameObjectType.BUILDING);

				for (int j = 0; j < buildings.Size(); j++)
				{
					LogicBuilding building = (LogicBuilding)buildings[j];
					LogicResourceProductionComponent resourceProductionComponent = building.GetResourceProductionComponent();

					if (m_resourceFestBuildingTypes.IndexOf(building.GetData().GetGlobalID()) != -1 && resourceProductionComponent != null && !building.IsConstructing())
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
			m_enableHeroesWhileUpgrading = GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventEnableHeroes.EVENT_TYPE) != null;
		}

		/// <summary>The same for every hero. v17.360.13 LogicLevel::canHeroBeUsedWhileUpgrading (0x100BBCC8C).</summary>
		public bool CanHeroBeUsedWhileUpgrading(LogicHeroData data)
		{
			return m_enableHeroesWhileUpgrading;
		}

		/// <summary>v17.360.13 LogicLevel::refreshHeroStates (0x100BBCC94).</summary>
		public void RefreshHeroStates()
		{
			LogicHeroTavernComponent heroTavernComponent = m_gameObjectManagers[0].GetHeroTavern()?.GetHeroTavernComponent();

			if (heroTavernComponent != null)
			{
				LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

				for (int i = 0; i < heroTable.GetItemCount(); i++)
				{
					LogicHeroData hero = (LogicHeroData)heroTable.GetItemAt(i);

					if (m_homeOwnerAvatar.GetHeroState(hero) != 0 && hero.GetVillageType() == 0)
					{
						m_homeOwnerAvatar.RefreshHeroState(hero, heroTavernComponent.GetTimerForHero(hero), true);
					}
				}
			}

			LogicArrayList<LogicComponent> heroBases = m_gameObjectManagers[1].GetComponentManager().GetComponents(LogicComponentType.HERO_BASE);

			for (int i = 0; i < heroBases.Size(); i++)
			{
				LogicHeroBaseComponent heroBase = (LogicHeroBaseComponent)heroBases[i];
				m_homeOwnerAvatar.RefreshHeroState(heroBase.GetHeroData(), heroBase.GetUpgradeTimer(), !((LogicBuilding)heroBase.GetParent()).IsLocked());
			}
		}

		/// <summary>Moves the objects of a home saved with an older map. v17.360.13 LogicLevel::levelExpansionVersionUpgrade (0x100BA9C58).</summary>
		private bool LevelExpansionVersionUpgrade(int prevVersion, LogicAvatar homeOwnerAvatar)
		{
			if (prevVersion == 0)
			{
				LogicGameObjectManager gameObjectManager = m_gameObjectManagers[0];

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

							if (l != 0 && k == m_activeLayout)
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

							if (l != 0 && m_activeLayout == k)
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
					RemoveVisualUnitLevels(homeOwnerAvatar);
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
				LogicCharacterData characterData = (LogicCharacterData)characterTable.GetItemAt(i);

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
					LogicUnitUpgradeComponent unitUpgradeComponent = m_gameObjectManagers[1].GetLaboratory()?.GetUnitUpgradeComponent();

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
			if (!m_homeOwnerAvatar.IsClientAvatar() || m_gameMode.GetState() == 5)
			{
				return;
			}

			switch (m_matchType)
			{
				case 3:
				case 5:
				case 7:
				case 10:
				case 13:
					return;
			}

			LogicGlobals globals = LogicDataTables.GetGlobals();
			int shieldHours = m_battleLog.GetArmyDeploymentPercentage() >= globals.GetShieldTriggerPercentageHousingSpace()
				? globals.GetShieldHours(m_battleLog.GetDestructionPercentage())
				: 0;

			if (shieldHours < 1)
			{
				return;
			}

			if (!battleRunning)
			{
				LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_homeOwnerAvatar;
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

				m_home.GetChangeListener().ShieldActivated(3600 * LogicMath.Max(shieldHours - leagueData.GetShieldReductionInHours(), 1), 60 * leagueData.GetVillageGuardInMins());
			}

			if (!m_value456)
			{
				m_gameListener.ShieldActivated(shieldHours);
				m_value456 = true;
			}
		}

		public bool GetValue456()
		{
			return m_value456;
		}

		/// <summary>
		///     Counts the destruction and ends the battle when nothing is left to fight with. v17.360.13 LogicLevel::updateBattleStatus (0x100BA26C4).
		/// </summary>
		public void UpdateBattleStatus()
		{
			int state = GetState();
			Debugger.DoAssert(state == 2 || state == 3 || state == 5, "updateBattleStatus in non combat state.");
			int aliveBuildingCount = GetBuildingCount(false, true);

			if ((state == 2 || state == 5) && m_matchType != 14 && aliveBuildingCount < m_aliveBuildingCount)
			{
				int stars = m_battleLog.GetStars();
				m_battleLog.SetDestructionPercentage(100 - 100 * aliveBuildingCount / m_destructibleBuildingCount);

				if (stars < m_battleLog.GetStars())
				{
					m_battleLog.StarEarned();
				}
			}

			m_aliveBuildingCount = aliveBuildingCount;

			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[m_currentVillageType];
			LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_homeOwnerAvatar);
			bool armyUsed = m_matchType != 6 && !HasAliveAttackers();

			if (m_currentVillageType == 1)
			{
				armyUsed = armyUsed && (trainerAvatar ?? m_visitorAvatar).GetBuilderBaseUnitCount(m_stage) == 0;
			}
			else if (trainerAvatar != null)
			{
				LogicArrayList<LogicUnitSlot> fixedArmyUnits = trainerAvatar.GetFixedArmyUnits();

				for (int i = 0; i < fixedArmyUnits.Size() && armyUsed; i++)
				{
					LogicUnitSlot slot = fixedArmyUnits[i];

					if (slot.GetCount() >= 1)
					{
						switch (((LogicCombatItemData)slot.GetData()).GetProductionQueueType())
						{
							case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
								armyUsed = !((LogicCharacterData)slot.GetData()).IsConsideredAttackingUnit(slot.GetLevel(), true);
								break;

							case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
								armyUsed = !((LogicSpellData)slot.GetData()).IsConsideredAttackingSpell(slot.GetLevel(), true);
								break;

							default:
								armyUsed = false;
								break;
						}
					}
				}

				// Clan troops that have not been called yet do not keep the battle going.
				LogicAlliancePortal clanPortal = m_gameObjectManagers[0].GetAlliancePortal();
				armyUsed = armyUsed && (clanPortal == null || clanPortal.GetBunkerComponent().GetUsedCapacity() == 0);
			}
			else
			{
				LogicAlliancePortal clanPortal = LogicDataTables.GetGlobals().FixClanPortalBattleNotEnding() ? m_gameObjectManagers[0].GetAlliancePortal() : null;
				int clanUnits = clanPortal?.GetBunkerComponent().GetUsedCapacity() ?? m_visitorAvatar.GetAllianceCastleUsedCapacity();

				armyUsed = armyUsed && m_visitorAvatar.GetDamagingUnitsTotal() == 0 && m_visitorAvatar.GetDamagingSpellsTotal() == 0 && clanUnits == 0 &&
						   (m_battleLog.GetValue456() != null || m_battleLog.IsAllianceUsed() || m_visitorAvatar.GetAllianceCastleUsedCapacity() != 0 ||
							m_visitorAvatar.GetCombatItemTotal(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) == 0 &&
							m_visitorAvatar.GetAllianceCastleUsedSiegeMachineCapacity() == 0);

				LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

				for (int i = 0; i < heroTable.GetItemCount() && armyUsed && m_value1296 == null; i++)
				{
					LogicHeroData heroData = (LogicHeroData)heroTable.GetItemAt(i);

					armyUsed = heroData.GetVillageType() != m_currentVillageType || !m_visitorAvatar.IsHeroAvailableForAttack(heroData) || IsAttackerHeroPlaced(heroData);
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
				LogicSpell spell = (LogicSpell)spells[i];
				armyUsed = spell.GetHitsCompleted() || !spell.IsConsideredAttackingSpell();
			}

			if ((m_matchType == 5 || m_matchType == 8) && state != 5)
			{
				UpdateGameEvents();
			}

			// Reinforcements for a borrowed army still come.
			armyUsed = armyUsed && !m_value1216;

			LogicArrayList<LogicGameObject> projectiles = gameObjectManager.GetGameObjects(LogicGameObjectType.PROJECTILE);

			for (int i = 0; i < projectiles.Size() && armyUsed; i++)
			{
				armyUsed = ((LogicProjectile)projectiles[i]).GetMyTeam() != 0;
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
				EndBattle(false);
			}
		}

		public void UpdateGameEvents()
		{
			LogicAvatarChangeListener avatarChangeListener = GetPlayerAvatar().GetChangeListener();

			if (avatarChangeListener != null)
			{
				if (!m_feedbackTownHallDestroyed)
				{
					if (m_battleLog.GetTownHallDestroyed())
					{
						m_feedbackTownHallDestroyed = true;
						avatarChangeListener.BattleFeedback(3, m_battleLog.GetStars());
					}
				}

				if (!m_feedbackDestruction25)
				{
					if (m_battleLog.GetDestructionPercentage() >= 25)
					{
						m_feedbackDestruction25 = true;
						avatarChangeListener.BattleFeedback(0, m_battleLog.GetStars());
					}
				}

				if (!m_feedbackDestruction50)
				{
					if (m_battleLog.GetDestructionPercentage() >= 50)
					{
						m_feedbackDestruction50 = true;
						avatarChangeListener.BattleFeedback(1, m_battleLog.GetStars());
					}
				}

				if (!m_feedbackDestruction75)
				{
					if (m_battleLog.GetDestructionPercentage() >= 75)
					{
						m_feedbackDestruction75 = true;
						avatarChangeListener.BattleFeedback(2, m_battleLog.GetStars());
					}
				}
			}
		}

		public void GiveReengagementLoot(int secs)
		{
			if (GetState() == 1)
			{
				LogicGlobals globals = LogicDataTables.GetGlobals();
				int minSeconds = globals.GetLootCartReengagementMinSeconds();
				int maxSeconds = globals.GetLootCartReengagementMaxSeconds();

				if (minSeconds < secs)
				{
					int percentage = 100 * (LogicMath.Min(secs, maxSeconds) - minSeconds) / (maxSeconds - minSeconds);

					if (percentage > 0 && m_homeOwnerAvatar != null && m_homeOwnerAvatar.GetTownHallLevel() > 0)
					{
						m_gameObjectManagers[0].GetLootCart()?.AddReenagementLoot(percentage);
					}
				}
			}
		}

		/// <summary>The loot cart was an obstacle in the village before it became an object beside it.</summary>
		private void MigrateLegacyLootCart()
		{
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[0];
			LogicArrayList<LogicGameObject> obstacles = gameObjectManager.GetGameObjects(LogicGameObjectType.OBSTACLE);

			for (int i = 0; i < obstacles.Size(); i++)
			{
				LogicObstacle obstacle = (LogicObstacle)obstacles[i];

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
				if (m_gameObjectManagers[i] != null)
				{
					m_gameObjectManagers[i].Destruct();
					m_gameObjectManagers[i] = null;
				}

				if (m_workerManagers[i] != null)
				{
					m_workerManagers[i].Destruct();
					m_workerManagers[i] = null;
				}
			}

			if (m_placedHero != null)
			{
				m_placedHero.Destruct();
				m_placedHero = null;
				m_placedHeroData = null;
			}

			if (m_value1224 != null)
			{
				m_value1224.Destruct();
				m_value1224 = null;
			}

			for (int i = 0; i < m_tileMaps.Length; i++)
			{
				if (m_tileMaps[i] != null)
				{
					m_tileMaps[i].Destruct();
					m_tileMaps[i] = null;
				}
			}

			if (m_playArea != null)
			{
				m_playArea.Destruct();
				m_playArea = null;
			}

			if (m_offerManager != null)
			{
				m_offerManager.Destruct();
				m_offerManager = null;
			}

			if (m_miniLevelManager != null)
			{
				m_miniLevelManager.Destruct();
				m_miniLevelManager = null;
			}

			if (m_achievementManager != null)
			{
				m_achievementManager.Destruct();
				m_achievementManager = null;
			}

			if (m_cooldownManager != null)
			{
				m_cooldownManager.Destruct();
				m_cooldownManager = null;
			}

			if (m_missionManager != null)
			{
				m_missionManager.Destruct();
				m_missionManager = null;
			}

			if (m_battleLog != null)
			{
				m_battleLog.Destruct();
				m_battleLog = null;
			}

			if (m_gameListener != null)
			{
				m_gameListener.Destruct();
				m_gameListener = null;
			}

			if (m_newShopBuildings != null)
			{
				m_newShopBuildings.Destruct();
				m_newShopBuildings = null;
			}

			if (m_newShopTraps != null)
			{
				m_newShopTraps.Destruct();
				m_newShopTraps = null;
			}

			if (m_newShopDecos != null)
			{
				m_newShopDecos.Destruct();
				m_newShopDecos = null;
			}

			m_layoutState.Destruct();
			m_layoutStateVillage2.Destruct();
			m_layoutCooldown.Destruct();
			m_armyNames.Destruct();
			m_armyPresets.Destruct();

			if (m_unplacedBuildings != null)
			{
				for (int i = m_unplacedBuildings.Size() - 1; i >= 0; i--)
				{
					m_unplacedBuildings[i].Destruct();
					m_unplacedBuildings.Remove(i);
				}

				m_unplacedBuildings = null;
			}

			if (m_homeOwnerAvatar != null)
			{
				m_homeOwnerAvatar.SetLevel(null);
				m_homeOwnerAvatar = null;
			}

			m_levelJSON = null;
			m_gameMode = null;
			m_home = null;
			m_visitorAvatar = null;
			m_revengeId = null;
		}

		public bool GetShopPersonalisation()
		{
			return m_shopPersonalisation;
		}

		public void SetShopPersonalisation(bool value)
		{
			m_shopPersonalisation = value;
		}

		public bool GetParentalConsent()
		{
			return m_parentalConsent;
		}

		public void SetParentalConsent(bool value)
		{
			m_parentalConsent = value;
		}

		public int GetLastAdvisedPrivacy()
		{
			return m_lastAdvisedPrivacy;
		}

		public void SetLastAdvisedPrivacy(int value)
		{
			m_lastAdvisedPrivacy = value;
		}

		/// <summary>The district of the Clan Capital that this level shows, or null.</summary>
		public LogicCapitalDistrictData GetValue1296()
		{
			return m_value1296;
		}

		public AllianceCapitalInfo GetCapitalInfo()
		{
			return m_capitalInfo;
		}

		/// <summary>Takes over the Clan Capital that the context brings. v17.360.13 LogicLevel::applyContext (0x100BBC068).</summary>
		public void ApplyContext(CapitalLoadingContext context)
		{
			m_value1296 = context.GetValue0();
			m_capitalInfo = context.RemoveCapitalInfo();

			AllianceCapitalHouseInfo capitalHouseInfo = context.RemoveCapitalHouseInfo();

			if (capitalHouseInfo != null)
			{
				m_capitalHouseInfo = capitalHouseInfo;
			}

			context.Destruct();

			SetCapitalSize();
		}

		/// <summary>The house of a member, null when the district shows none. v17.360.13 LogicLevel::getCapitalHouseByAvatar (0x100BBC6AC).</summary>
		public LogicBuilding GetCapitalHouseByAvatar(LogicLong avatarId)
		{
			LogicArrayList<LogicGameObject> buildings = GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicAllianceMemberHomeComponent homeComponent = buildings[i].GetAllianceMemberHomeComponent();

				if (homeComponent != null && homeComponent.IsOccupied() && LogicLong.Equals(homeComponent.GetAvatarId(), avatarId))
				{
					return (LogicBuilding)buildings[i];
				}
			}

			return null;
		}

		/// <summary>A member without a house gets the first free one. v17.360.13 LogicLevel::getOrAssignCapitalHouseByAvatar (0x100BBC748).</summary>
		public LogicBuilding GetOrAssignCapitalHouseByAvatar(LogicLong avatarId)
		{
			LogicBuilding house = GetCapitalHouseByAvatar(avatarId);

			if (house != null)
			{
				return house;
			}

			LogicArrayList<LogicGameObject> buildings = GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicAllianceMemberHomeComponent homeComponent = buildings[i].GetAllianceMemberHomeComponent();

				if (homeComponent != null && !homeComponent.IsOccupied())
				{
					homeComponent.Occupy(avatarId);
					return (LogicBuilding)buildings[i];
				}
			}

			return null;
		}

		/// <summary>The houses of players who have left the clan become free. v17.360.13 LogicLevel::cleanUnoccupiedHouseGameObjects (0x100BBC85C).</summary>
		public void CleanUnoccupiedHouseGameObjects()
		{
			if (m_capitalHouseInfo == null)
			{
				return;
			}

			LogicArrayList<AllianceDistrictCapitalHouseData> houses = m_capitalHouseInfo.GetValue0();
			LogicArrayList<LogicGameObject> buildings = GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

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
			if (m_capitalHouseInfo == null)
			{
				return;
			}

			CleanUnoccupiedHouseGameObjects();

			LogicArrayList<AllianceDistrictCapitalHouseData> houses = m_capitalHouseInfo.GetValue0();

			for (int i = 0; i < houses.Size(); i++)
			{
				LogicBuilding house = GetOrAssignCapitalHouseByAvatar(houses[i].GetValue32());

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
			return GetCapitalHouseByAvatar(avatarId)?.GetBuildingCustomizeComponent()?.GetParts();
		}

		/// <summary>
		///     Counts the levels of the finished buildings and traps, the walls as one building, and what the buildings are worth in a raid.
		///     v17.360.13 LogicLevel::calculateCompletedCapitalUpgradeCountAndLoot (0x100BB04EC).
		/// </summary>
		public void CalculateCompletedCapitalUpgradeCountAndLoot()
		{
			LogicArrayList<LogicGameObject> buildings = GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicGameObject> traps = GetGameObjectManager().GetGameObjects(LogicGameObjectType.TRAP);
			bool wallCounted = false;

			m_numCapitalUpgrades = 0;
			m_totalCapitalLoot = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];
				LogicBuildingClassData buildingClass = building.GetBuildingData().GetBuildingClass();

				m_totalCapitalLoot += building.GetBuildingData().GetLoot(building.GetUpgradeLevel());

				if (buildingClass.IsNonFunctional() || buildingClass.IsWall() && wallCounted)
				{
					continue;
				}

				wallCounted |= buildingClass.IsWall();
				m_numCapitalUpgrades += building.GetUpgradeLevel() + 1;
			}

			for (int i = 0; i < traps.Size(); i++)
			{
				m_numCapitalUpgrades += ((LogicTrap)traps[i]).GetUpgradeLevel() + 1;
			}
		}

		/// <summary>
		///     The clan has paid for an upgrade in the district that the player visits. v17.360.13 LogicLevel::applyCapitalUpgrade (0x100BBC174).
		/// </summary>
		/// <param name="name">The member who has paid.</param>
		/// <param name="value">What the member has paid.</param>
		public void ApplyCapitalUpgrade(AllianceCapitalUpgradeEntry entry, string name, int value)
		{
			if (GetState() != 4 || m_gameMode.GetVisitType() != 9 && m_gameMode.GetVisitType() != 7)
			{
				return;
			}

			LogicGameObject gameObject = GetGameObjectManager().GetGameObjectByID(entry.GetValue16());
			LogicBuilding wall = gameObject.IsWall() ? (LogicBuilding)gameObject : null;
			LogicGameObject upgradedObject = gameObject.ApplyCapitalUpgradeEntry(entry);

			if (wall != null && !wall.IsUpgrading())
			{
				// All walls of a district have the same level.
				LogicArrayList<LogicGameObject> buildings = GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

				for (int i = 0; i < buildings.Size(); i++)
				{
					LogicBuilding building = (LogicBuilding)buildings[i];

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
				CalculateCompletedCapitalUpgradeCountAndLoot();
			}

			AllianceDistrictEntry district = m_capitalInfo.GetDistrict(m_value1296).Clone();

			district.SetValue24(m_numCapitalUpgrades);
			district.SetValue28(m_totalCapitalLoot);
			m_capitalInfo.UpdateDistrict(district);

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
				AllianceDistrictEntry current = m_capitalInfo.GetDistrict(district.GetValue8());

				if (current == null || (district.GetValue8() == m_value1296
						? (district.GetValue40()?.Size() ?? 0) != (current.GetValue40()?.Size() ?? 0)
						: district.GetValue24() > current.GetValue24()))
				{
					m_capitalInfo.UpdateDistrict(district.Clone());
				}
			}
		}

		/// <summary>
		///     A member of the clan has changed the own house in the Clan Capital. v17.360.13 LogicLevel::refreshCapitalPlayerHouse (0x100BBC930).
		/// </summary>
		public bool RefreshCapitalPlayerHouse(AllianceDistrictCapitalHouseData houseData, int value)
		{
			if (houseData.GetValue32() == null || m_capitalHouseInfo == null || !m_capitalHouseInfo.UpdateCapitalHouseInfo(houseData))
			{
				return false;
			}

			LogicBuilding house = GetOrAssignCapitalHouseByAvatar(houseData.GetValue32());

			if (house != null)
			{
				house.GetBuildingCustomizeComponent().SetParts(houseData.GetValue8());
				house.GetAllianceMemberHomeComponent().Occupy(houseData.GetValue32());
				house.GetAllianceMemberHomeComponent().SetName(houseData.GetValue24());
				house.GetListener()?.RefreshState();
			}

			m_gameListener.CapitalPlayerHouseChanged(houseData.GetValue32(), value);
			return true;
		}

		/// <summary>
		///     A member has left the clan. v17.360.13 LogicLevel::unoccupyCapitalPlayerHouse (0x100BBCA04): false when no house of the
		///     Clan Capital belongs to the member.
		/// </summary>
		public bool UnoccupyCapitalPlayerHouse(LogicLong avatarId)
		{
			if (m_capitalHouseInfo == null || !m_capitalHouseInfo.RemoveCapitalHouseData(avatarId))
			{
				return false;
			}

			LogicBuilding house = GetCapitalHouseByAvatar(avatarId);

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
			return m_nextTownHallBoostLevel;
		}

		public void SetNextTownHallBoostLevel(int value)
		{
			m_nextTownHallBoostLevel = value;
		}

		public int GetLastNameChange()
		{
			return m_lastNameChange;
		}

		public void SetLastNameChange(int value)
		{
			m_lastNameChange = value;
		}

		public void IncreaseSubTick()
		{
			m_time.IncreaseTick();
		}

		public int GetPlayAreaMinX(int villageType)
		{
			return m_npcVillage || m_value1296 != null ? m_playArea.GetStartX() : 3;
		}

		public int GetPlayAreaMinY(int villageType)
		{
			return m_npcVillage || m_value1296 != null ? m_playArea.GetStartY() : 3;
		}

		public int GetPlayAreaWidth(int villageType)
		{
			if (m_npcVillage || m_value1296 != null)
			{
				return m_playArea.GetEndX() - m_playArea.GetStartX() + 1;
			}

			return villageType == 1 ? 34 : 44;
		}

		public int GetPlayAreaHeight(int villageType)
		{
			if (m_npcVillage || m_value1296 != null)
			{
				return m_playArea.GetEndY() - m_playArea.GetStartY() + 1;
			}

			return villageType == 1 ? 34 : 44;
		}

		public void AreaPushThroughAir(int gameObjectId, int x, int y, int radius, int time, int maxHousingSpace, int team, int targetType, int pushX, int pushY, int distance,
									   int totalHousingSpace)
		{
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);

			int offsetX = (int)((2 * distance * pushX) & 0xFFFFFE00) / 100;
			int offsetY = (int)((2 * distance * pushY) & 0xFFFFFE00) / 100;
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < components.Size(); i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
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

				int housingSpace = ((LogicCharacter)parent).GetCharacterData().GetHousingSpace();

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
					(uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared &&
					time >= 1 && !m_value923)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);
			LogicVector2 targetDirection = new LogicVector2();

			int maxHits = maxUnitsHit >= 1 ? maxUnitsHit : 0x7FFFFFFF;
			int hits = 0;
			int preferredDamage = preferredTargetDamageMod * damage / 100;
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0, size = components.Size(); i < size && i < components.Size(); i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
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
				else if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding)parent).GetBuildingData().IsWall()))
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
					(uint)(distanceX * distanceX + distanceY * distanceY) >= radiusSquared)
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

				if (movementComponent != null && pushBackForce >= 1 && !m_value923)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);
			LogicVector2 targetDirection = new LogicVector2();

			int maxHits = maxUnitsHit >= 1 ? maxUnitsHit : 0x7FFFFFFF;
			int hits = 0;
			uint radiusSquared = (uint)(radius * radius);
			uint minRadiusSquared = (uint)(minRadius * minRadius);
			uint innerRadiusSquared = (uint)(innerRadius * innerRadius);
			uint outerRadiusSquared = (uint)(outerRadius * outerRadius);

			for (int i = 0, size = components.Size(); i < size && i < components.Size(); i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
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

				if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding)parent).GetBuildingData().IsWall()))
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
				uint distanceSquared = (uint)(distanceX * distanceX + distanceY * distanceY);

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
						targetDamage = (int)(permil * permil / 1000UL) * (damage - minDamage) / 1000 + minDamage;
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

				if (movementComponent != null && pushBackForce >= 1 && !m_value923)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);

			int preferredDamage = preferredTargetDamageMod * damage / 100;
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0, size = components.Size(); i < size && i < components.Size(); i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
				LogicGameObject parent = hitpointComponent.GetParent();

				if (!parent.IsValidTarget272() || parent.IsHidden() || !affectsSiegeMachines && parent.IsSiegeMachine() || hitpointComponent.GetHitpoints() == 0)
				{
					continue;
				}

				LogicCombatComponent combatComponent = parent.GetCombatComponent();

				if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) &&
					parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter)parent).GetCharacterData().IsUnderground())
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

				if ((uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.HITPOINT);
			LogicSpellData spellData = spell.GetSpellData();
			LogicGameObject spellTarget = spell.GetValue448();

			int x = spell.GetMidX() + offsetX;
			int y = spell.GetMidY() + offsetY;
			int radius = spellData.GetRadius(spell.GetUpgradeLevel());
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < components.Size(); i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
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
						(uint)(distanceX * distanceX + distanceY * distanceY) >= radiusSquared)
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
							((LogicCharacter)parent).SetNoClipping(time / 64);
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
					 ((LogicCharacter)boostedObject).GetAttackerItemData().GetPreferredTargetData() != null)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.MOVEMENT);
			uint radiusSquared = (uint)(radius * radius);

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
					(uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
				{
					BoostCharacter(parent, speedBoost, speedBoost2, damageBoostPercentage, attackSpeedBoost, boostTime, boostLinkedToPoison, speedBoostType,
										damageBoostType);
				}
			}
		}

		public void AreaBoostBuildings(int x, int y, int radius, int damageBoostPercentage, int attackSpeedBoost, int boostTime, int team, int boostType)
		{
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.COMBAT);
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < components.Size(); i++)
			{
				LogicCombatComponent combatComponent = (LogicCombatComponent)components[i];
				LogicGameObject parent = combatComponent.GetParent();

				if (parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

					if (hitpointComponent != null)
					{
						int distanceX = x - parent.GetMidX();
						int distanceY = y - parent.GetMidY();

						if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && hitpointComponent.GetHitpoints() >= 1 &&
							combatComponent.GetValue685() && (uint)(distanceX * distanceX + distanceY * distanceY) <= radiusSquared)
						{
							combatComponent.Boost(damageBoostPercentage, attackSpeedBoost, boostTime / 4, boostType);
						}
					}
				}
			}
		}

		public void AreaDoShrink(int x, int y, int radius, int speedBoostRatio, int hitpointsRatio, int time, int team, bool affectsSiegeMachines)
		{
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[m_currentVillageType];
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType)i);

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
							(uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
						{
							gameObject.ReduceSpeed(time, speedBoostRatio);
						}
					}
				}
			}
		}

		public void AreaFreeze(LogicSpell spell, int offsetX, int offsetY, int time, int outerTimeReduction, int team, int freezePercent, bool nearestPoint)
		{
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[m_currentVillageType];
			LogicSpellData spellData = spell.GetSpellData();
			LogicGameObject spellTarget = spell.GetValue448();

			int x = spell.GetMidX() + offsetX;
			int y = spell.GetMidY() + offsetY;
			int radius = spellData.GetRadius(spell.GetUpgradeLevel());
			int radiusSquared = radius * radius;

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				if (i == (int)LogicGameObjectType.PROJECTILE || i == (int)LogicGameObjectType.COMPOUND_BUILDING)
				{
					continue;
				}

				LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType)i);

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
						gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter)gameObject).GetCharacterData().IsUnderground())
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
						if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || (uint)distanceSquared >= (uint)radiusSquared)
						{
							continue;
						}
					}
					else if (gameObject != spellTarget)
					{
						continue;
					}

					int freezeTime = radius != 0 ? time - distanceSquared * outerTimeReduction / radiusSquared : time;

					if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE && ((LogicObstacle)gameObject).GetObstacleData().IsWater() && !nearestPoint)
					{
						bool frozen = gameObject.IsFrozen();

						gameObject.Freeze(54000, 0, 100);
						gameObject.RefreshPassable();
						GetTileMap(m_currentStage).GetPathFinder().InvalidateCache();

						if (!frozen && m_value1296 != null)
						{
							GetTileMap(m_currentStage).GetDeployArea().OnGameObjectMadePassable(gameObject);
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
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[m_currentVillageType];
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType)i);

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
							(uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
						{
							combatComponent.SetUntargettable(time / 4);
						}
					}
				}
			}
		}

		public void AreaInvisibility(LogicSpell spell, int offsetX, int offsetY, int time)
		{
			LogicGameObjectManager gameObjectManager = m_gameObjectManagers[m_currentVillageType];
			LogicSpellData spellData = spell.GetSpellData();
			LogicGameObject spellTarget = spell.GetValue448();

			int x = spell.GetMidX() + offsetX;
			int y = spell.GetMidY() + offsetY;
			int radius = spellData.GetRadius(spell.GetUpgradeLevel());
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < LogicGameObject.GAMEOBJECT_TYPE_COUNT; i++)
			{
				LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects((LogicGameObjectType)i);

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
							(uint)(distanceX * distanceX + distanceY * distanceY) >= radiusSquared)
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

			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.COMBAT);
			uint radiusSquared = (uint)(radius * radius);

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

				if ((uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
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
			LogicArrayList<LogicComponent> components = GetComponentManagerById(m_currentVillageType).GetComponents(LogicComponentType.COMBAT);
			uint radiusSquared = (uint)(radius * radius);

			for (int i = 0; i < components.Size(); i++)
			{
				LogicGameObject parent = components[i].GetParent();
				LogicHitpointComponent hitpointComponent = parent.GetHitpointComponent();

				if (parent.IsHidden() || hitpointComponent == null || hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == team)
				{
					continue;
				}

				bool immune = (parent.GetData().GetImmunityType() & immunityMask) != 0;

				if (immune && (parent.GetGameObjectType() != LogicGameObjectType.BUILDING || ((LogicBuilding)parent).GetBuildingData().IsWall()))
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
					(uint)(distanceX * distanceX + distanceY * distanceY) < radiusSquared)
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
			if (m_matchType != 0)
			{
				LogicArrayList<LogicGameObject> obstacles = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.OBSTACLE);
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
					m_tileMaps[0].SetDeployArea(deployArea);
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
			LogicArrayList<LogicGameObject> spells = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.SPELL);

			for (int i = 0; i < spells.Size(); i++)
			{
				LogicSpell spell = (LogicSpell)spells[i];

				if (spell.IsDeployed() && !spell.GetHitsCompleted() && spell.GetTeam() == team)
				{
					spell.CharacterDeathEvent(data);
				}
			}

			if (data.GetHousingSpace() > 0)
			{
				LogicArrayList<LogicGameObject> characters = m_gameObjectManagers[m_currentVillageType].GetGameObjects(LogicGameObjectType.CHARACTER);

				for (int i = 0; i < characters.Size(); i++)
				{
					LogicCharacter otherCharacter = (LogicCharacter)characters[i];

					if (otherCharacter != character && otherCharacter.GetHitpointComponent().GetTeam() == team)
					{
						otherCharacter.OtherCharacterDied(character);
					}
				}
			}
		}

		public void ClearAreaIndices(int type)
		{
			m_areaIndices[type] = null;
		}

		public void UpdateAreaIndices(int type)
		{
			int width = m_levelWidth >> 9;
			int height = m_levelHeight >> 9;
			int[] indices = new int[width * height];
			LogicTileMap tileMap = m_tileMaps[m_currentStage];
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

			m_areaIndices[type] = indices;
		}

		public int GetAreaIndex(int type, int x, int y)
		{
			if (m_areaIndices[type] == null)
			{
				UpdateAreaIndices(type);
			}

			int width = m_levelWidth >> 9;

			if (x < 0 || y < 0 || width <= x || m_levelHeight >> 9 <= y)
			{
				return 1;
			}

			return m_areaIndices[type][x + width * y];
		}
	}
}