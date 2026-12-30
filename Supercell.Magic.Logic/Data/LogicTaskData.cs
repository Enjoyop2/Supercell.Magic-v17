using System;
using System.Collections.Generic;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicTaskData : LogicData
	{
		private static readonly string[] m_typeNames =
		{
			"DestroyBuilding", "WinHomeBattles", "WinBuilderBattles", "WinHomeBattles3Stars",
			"GetStarBonus", "GetHomeBattleStars", "GetBuilderBattleStars", "GetHomeBattleDestruction",
			"GetBuilderBattleDestruction", "LootResources", "DonateTroopCapacity", "ClearObstacles",
			"DonateSpellCapacity", "WinStarsUsingTroop", "GetBuilderStarBonus", "GetHomeBattleStarsNoSpells",
			"GetHomeBattleStarsNoHeroes", "GetHomeBattleStarsVersusHigherTownHall", "WinWarStars", "GetHeroKills",
			"GetHeroLevelKills", "GetHomeBattleStarsVersusLeague", "GetHomeBattleStarsVersusTownHall", "DestroyHomeBuildings",
			"DestroyHomeWalls", "DestroyBuilderBuildings", "DestroyBuilderWalls", "GetHomeStarsUnderTimeLimit",
			"GetBuilderStarsUnderTimeLimit", "DeployTroopHousingSpace", "DeploySpellHousingSpace", "DeploySiegeHousingSpace",
			"DonateSiegeCapacity", "CollectResources", "StartUpgradeHome", "StartUpgradeBuilder",
			"StartUpgradeAny", "WallUpgradeHome", "WallUpgradeBuilder", "WallUpgradeAny",
			"CompleteEventGoal", "GetClanGamesPoints", "GetNpcChallengeStars", "WinStarsUsingSpell",
			"UpgradeBuilding", "UpgradeUnit", "UpgradeHero", "GearUp",
			"WinBattlesUsingTroop", "WinBattlesUsingSpell", "WinWarAttacks", "DeploySuperTroopHousingSpace",
			"GetFriendlyHomeBattleStars", "GetFriendlyBuilderBattleStars", "RequestDonations", "StartLabUpgradeHome",
			"StartLabUpgradeBuilder", "StartLabUpgradeAny", "HaveClan", "SecureAccount",
			"ClaimTotalAchievements", "GetTotalSinglePlayerStars", "GetTotalPracticeStars", "RepairBuilding",
			"DoRaidAttacks", "TotalBuilderHeroLevels", "HighestBuilderDefenceLevel", "HighestBuilderTroopLevel",
			"WinBattlesUsingEquipment"
		};

		private static readonly LogicDataType[] m_allowedDataParamTypes =
		{
			LogicDataType.BUILDING, LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.LEAGUE,
			LogicDataType.HERO, LogicDataType.NPC, LogicDataType.RESOURCE, LogicDataType.CHARACTER_ITEM
		};

		private static readonly Dictionary<string, int> m_groupIds = new Dictionary<string, int>();
		private static readonly Dictionary<int, LogicArrayList<LogicTaskData>> m_groupTasks = new Dictionary<int, LogicArrayList<LogicTaskData>>();
		private static int m_nextGroupId = 1;

		protected LogicTaskObjectiveType m_type;
		protected int m_progressType;
		protected int m_quantity;
		protected int m_quantity2;
		protected int m_data1;
		protected int m_data2;

		private string m_set;
		private string m_group;
		private int m_score;
		private int m_durationSeconds;
		private int m_selectionWeight;
		private int m_reviveCost;
		private int m_groupId;
		private int m_minTownHallLevel;
		private int m_maxTownHallLevel;
		private int m_minBuilderHallLevel;
		private int m_maxBuilderHallLevel;
		private bool m_disabled;

		public LogicTaskData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicTaskData.
		}

		public override void CreateReferences()
		{
			// Every table of tasks starts with empty groups, so only the groups of the last table can be looked up.
			if (GetInstanceID() == 0)
			{
				LogicTaskData.m_groupIds.Clear();
				LogicTaskData.m_groupTasks.Clear();
				LogicTaskData.m_nextGroupId = 1;
			}

			base.CreateReferences();

			string type = GetValue("TaskType", 0);
			int typeIndex = Array.IndexOf(LogicTaskData.m_typeNames, type);

			if (typeIndex == -1)
			{
				Debugger.Warning("Invalid LogicTaskData Type:" + type);
				typeIndex = 0;
			}

			m_type = (LogicTaskObjectiveType)typeIndex;

			string progressType = GetValue("ProgressType", 0);

			switch (progressType)
			{
				case "Accumulative":
					m_progressType = 0;
					break;
				case "Consecutive":
					m_progressType = 1;
					break;
				case "Best":
					m_progressType = 2;
					break;
				default:
					Debugger.Warning("Invalid LogicTaskData ProgressType:" + progressType);
					m_progressType = 0;
					break;
			}

			m_set = GetValue("Set", 0);
			m_score = GetIntegerValue("Score", 0);
			m_quantity = GetIntegerValue("Quantity", 0);
			m_quantity2 = GetIntegerValue("Quantity2", 0);
			m_durationSeconds = 60 * GetIntegerValue("DurationMinutes", 0);
			m_selectionWeight = GetIntegerValue("SelectionWeight", 0);
			m_reviveCost = GetIntegerValue("ReviveCost", 0);
			m_disabled = GetBooleanValue("Disabled", 0);
			m_data1 = GetDataParamId("Data1");
			m_data2 = GetDataParamId("Data2");
			m_group = GetValue("Group", 0);

			if (m_group.Length != 0)
			{
				if (!LogicTaskData.m_groupIds.TryGetValue(m_group, out m_groupId))
				{
					m_groupId = LogicTaskData.m_nextGroupId++;
					LogicTaskData.m_groupIds.Add(m_group, m_groupId);
					LogicTaskData.m_groupTasks.Add(m_groupId, new LogicArrayList<LogicTaskData>());
				}

				LogicTaskData.m_groupTasks[m_groupId].Add(this);
			}

			m_minTownHallLevel = GetIntegerValue("MinTHLevel", 0) - 1;
			m_maxTownHallLevel = GetIntegerValue("MaxTHLevel", 0) - 1;
			m_minBuilderHallLevel = GetIntegerValue("MinBHLevel", 0) - 1;
			m_maxBuilderHallLevel = GetIntegerValue("MaxBHLevel", 0) - 1;
		}

		private int GetDataParamId(string column)
		{
			string name = GetValue(column, 0);

			if (name.Length == 0)
			{
				return 0;
			}

			for (int i = 0; i < LogicTaskData.m_allowedDataParamTypes.Length; i++)
			{
				LogicData data = LogicDataTables.GetTable(LogicTaskData.m_allowedDataParamTypes[i]).GetDataByName(name, null);

				if (data != null)
				{
					return data.GetGlobalID();
				}
			}

			Debugger.Warning("LogicTaskData invalid data name :" + name);
			return 0;
		}

		/// <summary>The tables that a task parameter may name, in the order of the search.</summary>
		public static LogicDataType[] GetAllAllowedDataParamTypes()
		{
			return LogicTaskData.m_allowedDataParamTypes;
		}

		public LogicTaskObjectiveType GetObjectiveType()
		{
			return m_type;
		}

		public int GetProgressType()
		{
			return m_progressType;
		}

		public string GetSet()
		{
			return m_set;
		}

		public int GetScore()
		{
			return m_score;
		}

		public int GetDurationSeconds()
		{
			return m_durationSeconds;
		}

		public int GetQuantity()
		{
			return m_quantity;
		}

		public int GetQuantity2()
		{
			return m_quantity2;
		}

		public int GetSelectionWeight()
		{
			return m_selectionWeight;
		}

		/// <returns>The global id of the first parameter, or 0.</returns>
		public int GetData1()
		{
			return m_data1;
		}

		/// <returns>The global id of the second parameter, or 0.</returns>
		public int GetData2()
		{
			return m_data2;
		}

		public int GetReviveCost()
		{
			return m_reviveCost;
		}

		public bool IsDisabled()
		{
			return m_disabled;
		}

		/// <returns>0 for a task without a group.</returns>
		public int GetGroupId()
		{
			return m_groupId;
		}

		public LogicArrayList<LogicTaskData> GetGroupTasks()
		{
			return LogicTaskData.m_groupTasks.TryGetValue(m_groupId, out LogicArrayList<LogicTaskData> tasks) ? tasks : null;
		}

		public int GetMinTownHallLevel()
		{
			return m_minTownHallLevel;
		}

		public int GetMaxTownHallLevel()
		{
			return m_maxTownHallLevel;
		}

		public int GetMinBuilderHallLevel()
		{
			return m_minBuilderHallLevel;
		}

		public int GetMaxBuilderHallLevel()
		{
			return m_maxBuilderHallLevel;
		}

		/// <summary>False for a goal that is read from the state of the home, like the level of a building.</summary>
		public bool IsTrackingIncremental()
		{
			switch (m_type)
			{
				case LogicTaskObjectiveType.UPGRADE_BUILDING:
				case LogicTaskObjectiveType.UPGRADE_UNIT:
				case LogicTaskObjectiveType.UPGRADE_HERO:
				case LogicTaskObjectiveType.GEAR_UP:
				case LogicTaskObjectiveType.HAVE_CLAN:
				case LogicTaskObjectiveType.SECURE_ACCOUNT:
				case LogicTaskObjectiveType.CLAIM_TOTAL_ACHIEVEMENTS:
				case LogicTaskObjectiveType.GET_TOTAL_SINGLE_PLAYER_STARS:
				case LogicTaskObjectiveType.GET_TOTAL_PRACTICE_STARS:
				case LogicTaskObjectiveType.REPAIR_BUILDING:
				case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
				case LogicTaskObjectiveType.HIGHEST_BUILDER_DEFENCE_LEVEL:
				case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
					return false;
				default:
					return true;
			}
		}

		/// <summary>True for a goal that a finished home can not reach any more, like the start of an upgrade.</summary>
		public bool IsPotentiallyIncompletable()
		{
			switch (m_type)
			{
				case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
				case LogicTaskObjectiveType.START_UPGRADE_HOME:
				case LogicTaskObjectiveType.START_UPGRADE_BUILDER:
				case LogicTaskObjectiveType.START_UPGRADE_ANY:
				case LogicTaskObjectiveType.WALL_UPGRADE_HOME:
				case LogicTaskObjectiveType.WALL_UPGRADE_BUILDER:
				case LogicTaskObjectiveType.WALL_UPGRADE_ANY:
				case LogicTaskObjectiveType.START_LAB_UPGRADE_HOME:
				case LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER:
				case LogicTaskObjectiveType.START_LAB_UPGRADE_ANY:
					return true;
				default:
					return false;
			}
		}
	}
}