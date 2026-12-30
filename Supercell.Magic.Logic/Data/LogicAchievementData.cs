using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAchievementData : LogicData
	{
		public const int
			ACTION_TYPE_NPC_STARS = 0,
			ACTION_TYPE_UPGRADE = 1,
			ACTION_TYPE_VICTORY_POINTS = 2,
			ACTION_TYPE_UNIT_UNLOCK = 3,
			ACTION_TYPE_CLEAR_OBSTACLES = 4,
			ACTION_TYPE_DONATE_UNITS = 5,
			ACTION_TYPE_LOOT = 6,
			ACTION_TYPE_DESTROY = 7,
			ACTION_TYPE_WIN_PVP_ATTACK = 8,
			ACTION_TYPE_WIN_PVP_DEFENSE = 9,
			ACTION_TYPE_LEAGUE = 10,
			ACTION_TYPE_WAR_STARS = 11,
			ACTION_TYPE_WAR_LOOT = 12,
			ACTION_TYPE_DONATE_SPELLS = 13,
			ACTION_TYPE_ACCOUNT_BOUND = 14,
			ACTION_TYPE_VERSUS_BATTLE_TROPHIES = 15,
			ACTION_TYPE_GEAR_UP = 16,
			ACTION_TYPE_REPAIR_BUILDING = 17,
			ACTION_TYPE_CLAN_GAMES_POINTS = 18,
			ACTION_TYPE_SLAY = 19,
			ACTION_TYPE_LEAGUE_WAR_STARS = 20,
			ACTION_TYPE_SCID_BOUND = 21,
			ACTION_TYPE_SEASON_CHALLENGE_POINTS = 22,
			ACTION_TYPE_ACTIVATE_SUPER_LICENCE = 23,
			ACTION_TYPE_DONATE_SIEGES = 24,
			ACTION_TYPE_CAPITAL_DONATIONS = 25,
			ACTION_TYPE_SUPERCHARGE = 26,
			ACTION_TYPE_SEASONAL_DEFENSE = 27;

		private bool b_showValue;

		private int
			i_actionType,
			i_diamondReward,
			i_expReward,
			i_actionCount,
			i_level,
			i_actionDataLevel,
			i_levelCount,
			i_villageType;

		private string
			s_completedTID,
			s_androidId;

		private LogicBuildingData
			m_buildingData;

		private LogicResourceData
			m_resourceData;

		private LogicCharacterData
			m_characterData;

		private LogicArrayList<LogicAchievementData>
			m_achievementLevel;

		public LogicAchievementData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// 
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_villageType = GetIntegerValue("UIGroup", 0);
			i_diamondReward = GetIntegerValue("DiamondReward", 0);
			i_expReward = GetIntegerValue("ExpReward", 0);
			i_actionCount = GetIntegerValue("ActionCount", 0);
			i_level = GetIntegerValue("Level", 0);
			i_levelCount = GetIntegerValue("LevelCount", 0);

			s_completedTID = GetValue("CompletedTID", 0);
			b_showValue = GetBooleanValue("ShowValue", 0);
			s_androidId = GetValue("AndroidID", 0);

			if (i_actionCount == 0)
			{
				Debugger.Error("Achievement has invalid ActionCount 0");
			}

			string action = GetValue("Action", 0);

			switch (action)
			{
				case "npc_stars":
					i_actionType = ACTION_TYPE_NPC_STARS;
					break;

				case "upgrade":
					i_actionType = ACTION_TYPE_UPGRADE;
					m_buildingData = LogicDataTables.GetBuildingByName(GetValue("ActionData", 0), this);

					if (m_buildingData == null)
					{
						Debugger.Error("LogicAchievementData - Building data is NULL for upgrade achievement");
					}
					break;

				case "victory_points":
					i_actionType = ACTION_TYPE_VICTORY_POINTS;
					break;

				case "unit_unlock":
					i_actionType = ACTION_TYPE_UNIT_UNLOCK;
					m_characterData = LogicDataTables.GetCharacterByName(GetValue("ActionData", 0), this);

					if (m_characterData == null)
					{
						Debugger.Error("LogicCharacterData - Character data is NULL for unit_unlock achievement");
					}
					break;

				case "clear_obstacles":
					i_actionType = ACTION_TYPE_CLEAR_OBSTACLES;
					break;

				case "donate_units":
					i_actionType = ACTION_TYPE_DONATE_UNITS;
					break;

				case "loot":
					i_actionType = ACTION_TYPE_LOOT;
					m_resourceData = LogicDataTables.GetResourceByName(GetValue("ActionData", 0), this);

					if (m_resourceData == null)
					{
						Debugger.Error("LogicAchievementData - Resource data is NULL for loot achievement");
					}
					break;

				case "destroy":
					i_actionType = ACTION_TYPE_DESTROY;
					m_buildingData = LogicDataTables.GetBuildingByName(GetValue("ActionData", 0), this);

					if (m_buildingData == null)
					{
						Debugger.Error("LogicAchievementData - Building data is NULL for destroy achievement");
					}

					i_actionDataLevel = LogicMath.Max(GetIntegerValue("ActionDataLevel", 0) - 1, 0);
					break;

				case "win_pvp_attack":
					i_actionType = ACTION_TYPE_WIN_PVP_ATTACK;
					break;

				case "win_pvp_defense":
					i_actionType = ACTION_TYPE_WIN_PVP_DEFENSE;
					break;

				case "league":
					i_actionType = ACTION_TYPE_LEAGUE;
					break;

				case "war_stars":
					i_actionType = ACTION_TYPE_WAR_STARS;
					break;

				case "war_loot":
					i_actionType = ACTION_TYPE_WAR_LOOT;
					break;

				case "donate_spells":
					i_actionType = ACTION_TYPE_DONATE_SPELLS;
					break;

				case "account_bound":
					i_actionType = ACTION_TYPE_ACCOUNT_BOUND;
					break;

				case "vs_battle_trophies":
					i_actionType = ACTION_TYPE_VERSUS_BATTLE_TROPHIES;
					break;

				case "gear_up":
					i_actionType = ACTION_TYPE_GEAR_UP;
					break;

				case "repair_building":
					i_actionType = ACTION_TYPE_REPAIR_BUILDING;
					m_buildingData = LogicDataTables.GetBuildingByName(GetValue("ActionData", 0), this);

					if (m_buildingData == null)
					{
						Debugger.Error("LogicAchievementData - Building data is NULL for repair_building achievement");
					}
					break;

				case "clan_games_points":
					i_actionType = ACTION_TYPE_CLAN_GAMES_POINTS;
					break;

				case "slay":
					i_actionType = ACTION_TYPE_SLAY;
					m_characterData = LogicDataTables.GetCharacterByName(GetValue("ActionData", 0), this);

					if (m_characterData == null)
					{
						Debugger.Error("LogicAchievementData - Character data is NULL for slay achievement");
					}
					break;

				case "league_war_stars":
					i_actionType = ACTION_TYPE_LEAGUE_WAR_STARS;
					break;

				case "scid_bound":
					i_actionType = ACTION_TYPE_SCID_BOUND;
					break;

				case "season_challenge_points":
					i_actionType = ACTION_TYPE_SEASON_CHALLENGE_POINTS;
					break;

				case "activate_super_licence":
					i_actionType = ACTION_TYPE_ACTIVATE_SUPER_LICENCE;
					break;

				case "donate_sieges":
					i_actionType = ACTION_TYPE_DONATE_SIEGES;
					break;

				case "capital_donations":
					i_actionType = ACTION_TYPE_CAPITAL_DONATIONS;
					break;

				case "supercharge":
					i_actionType = ACTION_TYPE_SUPERCHARGE;
					break;

				case "seasonal_defense":
					i_actionType = ACTION_TYPE_SEASONAL_DEFENSE;
					break;

				default:
					i_actionType = -1;
					break;
			}

			m_achievementLevel = new LogicArrayList<LogicAchievementData>();

			string achievementName = GetName().Substring(0, GetName().Length - 1);
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicAchievementData achievementData = (LogicAchievementData)table.GetItemAt(i);

				if (achievementData.GetName().Contains(achievementName))
				{
					if (achievementData.GetName().Substring(0, achievementData.GetName().Length - 1).Equals(achievementName))
					{
						m_achievementLevel.Add(achievementData);
					}
				}
			}

			Debugger.DoAssert(m_achievementLevel.Size() == i_levelCount,

				string.Format("Expected same amount of achievements named {0}X to be same as LevelCount={1} for {2}.",
					achievementName, i_levelCount, GetName())
			);
		}

		public int GetVillageType() =>
			i_villageType;


		public int GetActionType() =>
			i_actionType;


		public int GetDiamondReward() =>
			i_diamondReward;


		public int GetExpReward() =>
			i_expReward;


		public int GetActionCount() =>
			i_actionCount;


		public int GetLevel() =>
			i_level;


		public int GetActionDataLevel() =>
			i_actionDataLevel;


		public string GetCompletedTID() =>
			s_completedTID;


		public string GetAndroidID() =>
			s_androidId;


		public LogicArrayList<LogicAchievementData> GetAchievementLevels() =>
			m_achievementLevel;


		public LogicBuildingData GetBuildingData() =>
			m_buildingData;


		public LogicResourceData GetResourceData() =>
			m_resourceData;


		public LogicCharacterData GetCharacterData() =>
			m_characterData;
	}
}