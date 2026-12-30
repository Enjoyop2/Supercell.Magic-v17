using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicMissionData : LogicData
	{
		private int i_missionType;
		private int i_missionCategory;
		private int i_buildBuildingCount;
		private int i_buildBuildingLevel;
		private int i_trainTroopCount;
		private int i_rewardResourceCount;
		private int i_customData;
		private int i_rewardXp;
		private int i_rewardCharacterCount;
		private int i_villageType;
		private int i_linkedReengagementStep;



		private LogicData m_linkedMissionData;
		private LogicNpcData m_defendNpcData;
		private LogicNpcData m_attackNpcData;
		private LogicCharacterData m_characterData;
		private LogicBuildingData m_buildBuildingData;
		private LogicVillageObjectData m_fixVillageObjectData;
		private LogicCharacterData m_rewardCharacterData;
		private LogicResourceData m_rewardResourceData;
		private readonly LogicArrayList<LogicMissionData> m_missionDependencies;

		public LogicMissionData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			i_missionType = -1;
			m_missionDependencies = new LogicArrayList<LogicMissionData>();
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			for (int i = 0; i < GetArraySize("Dependencies"); i++)
			{
				LogicMissionData dependency = LogicDataTables.GetMissionByName(GetValue("Dependencies", i), this);

				if (dependency != null)
				{
					m_missionDependencies.Add(dependency);
				}
			}

			string action = GetValue("Action", 0);

			i_missionCategory = LogicMissionData.ParseCategory(GetValue("MissionCategory", 0));
			m_fixVillageObjectData = LogicDataTables.GetVillageObjectByName(GetValue("FixVillageObject", 0), this);

			if (m_fixVillageObjectData != null)
			{
				i_buildBuildingLevel = GetIntegerValue("BuildBuildingLevel", 0) - 1;
				i_missionType = 11;
			}

			switch (action)
			{
				case "travel":
					i_missionType = 12;
					break;
				case "upgrade2":
					i_missionType = 15;
					m_characterData = LogicDataTables.GetCharacterByName(GetValue("Character", 0), this);
					break;
				case "duel":
					i_missionType = 16;
					m_attackNpcData = LogicDataTables.GetNpcByName(GetValue("AttackNPC", 0), this);
					break;
				case "duel_end":
					i_missionType = 17;
					m_attackNpcData = LogicDataTables.GetNpcByName(GetValue("AttackNPC", 0), this);
					break;
				case "duel_end2":
					i_missionType = 18;
					break;
				case "show_builder_menu":
					i_missionType = 19;
					break;
				case "open_info":
					i_missionType = 9;
					break;
				case "switch_sides":
					i_missionType = 6;
					break;
				case "change_name":
					i_missionType = 5;
					break;
				case "tap_game_object":
					i_missionType = 20;
					break;
				case "show_wl_menu":
					i_missionType = 22;
					break;
				case "show_wl_info":
					i_missionType = 23;
					break;
				case "give_reward":
					i_missionType = 24;
					break;
				case "enter_age":
					i_missionType = 25;
					break;
				case "check_parental_consent":
					i_missionType = 26;
					break;
				case "custom":
					i_missionType = 27;
					break;
			}

			m_buildBuildingData = LogicDataTables.GetBuildingByName(GetValue("BuildBuilding", 0), this);

			if (m_buildBuildingData != null)
			{
				i_buildBuildingCount = GetIntegerValue("BuildBuildingCount", 0);
				i_buildBuildingLevel = GetIntegerValue("BuildBuildingLevel", 0) - 1;

				switch (action)
				{
					case "info":
						i_missionType = 21;
						break;
					case "unlock":
						i_missionType = 13;
						break;
					default:
						i_missionType = i_buildBuildingLevel != 0 ? 4 : 0;
						break;
				}

				if (i_buildBuildingCount < 0)
				{
					Debugger.Error("missions.csv: BuildBuildingCount is invalid!");
				}
			}

			if (i_missionType == -1)
			{
				m_defendNpcData = LogicDataTables.GetNpcByName(GetValue("DefendNPC", 0), this);

				if (m_defendNpcData != null)
				{
					i_missionType = 1;
				}
				else
				{
					m_attackNpcData = LogicDataTables.GetNpcByName(GetValue("AttackNPC", 0), this);
					i_trainTroopCount = GetIntegerValue("TrainTroops", 0);

					if (m_attackNpcData != null)
					{
						i_missionType = 2;
					}
					else if (i_trainTroopCount > 0)
					{
						i_missionType = 3;
					}
				}
			}

			if (GetIntegerValue("Villagers", 0) > 0)
			{
				i_missionType = 14;
			}

			if (i_missionType == -1)
			{
				Debugger.Warning(string.Format("missions.csv: invalid mission ({0})", GetName()));
			}

			m_rewardResourceData = LogicDataTables.GetResourceByName(GetValue("RewardResource", 0), this);
			i_rewardResourceCount = GetIntegerValue("RewardResourceCount", 0);

			if (m_rewardResourceData != null)
			{
				if (i_rewardResourceCount != 0)
				{
					if (i_rewardResourceCount < 0)
					{
						Debugger.Error("missions.csv: RewardResourceCount is negative!");

						m_rewardResourceData = null;
						i_rewardResourceCount = 0;
					}
				}
				else
				{
					m_rewardResourceData = null;
				}
			}
			else if (i_rewardResourceCount != 0)
			{
				Debugger.Warning("missions.csv: RewardResourceCount defined but RewardResource is not!");
				i_rewardResourceCount = 0;
			}

			i_customData = GetIntegerValue("CustomData", 0);
			i_rewardXp = GetIntegerValue("RewardXP", 0);

			if (i_rewardXp < 0)
			{
				Debugger.Warning("missions.csv: RewardXP is negative!");
				i_rewardXp = 0;
			}

			m_rewardCharacterData = LogicDataTables.GetCharacterByName(GetValue("RewardTroop", 0), this);
			i_rewardCharacterCount = GetIntegerValue("RewardTroopCount", 0);

			if (m_rewardCharacterData != null)
			{
				if (i_rewardCharacterCount != 0)
				{
					if (i_rewardCharacterCount < 0)
					{
						Debugger.Error("missions.csv: RewardTroopCount is negative!");

						m_rewardCharacterData = null;
						i_rewardCharacterCount = 0;
					}
				}
				else
				{
					m_rewardCharacterData = null;
				}
			}
			else if (i_rewardCharacterCount != 0)
			{
				Debugger.Warning("missions.csv: RewardTroopCount defined but RewardTroop is not!");
				i_rewardCharacterCount = 0;
			}

			i_villageType = GetIntegerValue("VillageType", 0);
			i_linkedReengagementStep = GetIntegerValue("LinkedReengagementStep", 0);

			string linkedMission = GetValue("LinkedMission", 0);

			if (linkedMission.Length > 0)
			{
				// v17.360.13 LogicMissionData::createReferences: a mission of the Clan Capital is linked to one of the home, and the other way around.
				m_linkedMissionData = IsCapitalObject() ? LogicDataTables.GetMissionByName(linkedMission, null) : LogicDataTables.GetCapitalMissionByName(linkedMission, null);
			}
		}

		private static int ParseCategory(string category)
		{
			switch (category)
			{
				case "START":
					return 0;
				case "WAR":
					return 1;
				case "SHIP":
					return 2;
				case "INFO":
					return 3;
				case "WAR_LEAGUE":
					return 4;
				case "REENGAGEMENT":
					return 5;
				case "CAPITAL":
					return 6;
				case "CLASHOWEEN":
					return 7;
				case "MEDAL_EVENT":
					return 8;
				case "MERGE_BUILDINGS":
					return 9;
				case "CHALLENGE_CAMPAIGN":
					return 10;
				case "VILLAGER_APPRENTICES":
					return 11;
				default:
					Debugger.Warning(string.Format("Unknown tutorial category '{0}'", category));
					return 3;
			}
		}

		public static bool IsAnyCompleted(LogicClientAvatar avatar, int missionType)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.MISSION);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicMissionData data = (LogicMissionData)table.GetItemAt(i);

				if (data.i_missionType == missionType && avatar.IsMissionCompleted(data))
				{
					return true;
				}
			}

			return false;
		}

		public bool IsOpenForAvatar(LogicClientAvatar avatar)
		{
			if (IsDeprecated() || avatar.GetExpLevel() >= 10 && i_missionCategory == 0 || avatar.IsMissionCompleted(this))
			{
				return false;
			}

			for (int i = 0; i < m_missionDependencies.Size(); i++)
			{
				if (!avatar.IsMissionCompleted(m_missionDependencies[i]))
				{
					return false;
				}
			}

			return true;
		}

		/// <summary>Start, ship, reengagement and challenge campaign missions; the others wait until the player is home.</summary>
		public bool IsAllowedInBattle()
		{
			return i_missionCategory == 0 || i_missionCategory == 2 || i_missionCategory == 5 || i_missionCategory == 10;
		}

		public bool DependsOn(LogicMissionData data)
		{
			return m_missionDependencies.IndexOf(data) != -1;
		}

		/// <summary>The capital mission that is done together with this one.</summary>
		public LogicData GetLinkedMissionData()
		{
			return m_linkedMissionData;
		}

		public int GetLinkedReengagementStep()
		{
			return i_linkedReengagementStep;
		}

		public int GetMissionType()
		{
			return i_missionType;
		}

		public int GetCustomData()
		{
			return i_customData;
		}

		public LogicCharacterData GetCharacterData()
		{
			return m_characterData;
		}

		public LogicCharacterData GetRewardCharacterData()
		{
			return m_rewardCharacterData;
		}

		public LogicVillageObjectData GetFixVillageObjectData()
		{
			return m_fixVillageObjectData;
		}

		public LogicBuildingData GetBuildBuildingData()
		{
			return m_buildBuildingData;
		}

		public LogicResourceData GetRewardResourceData()
		{
			return m_rewardResourceData;
		}

		public LogicNpcData GetAttackNpcData()
		{
			return m_attackNpcData;
		}

		public LogicNpcData GetDefendNpcData()
		{
			return m_defendNpcData;
		}

		public int GetRewardResourceCount()
		{
			return i_rewardResourceCount;
		}

		public int GetRewardCharacterCount()
		{
			return i_rewardCharacterCount;
		}

		public int GetRewardXp()
		{
			return i_rewardXp;
		}

		public int GetBuildBuildingLevel()
		{
			return i_buildBuildingLevel;
		}

		public int GetBuildBuildingCount()
		{
			return i_buildBuildingCount;
		}

		public int GetTrainTroopCount()
		{
			return i_trainTroopCount;
		}

		public int GetMissionCategory()
		{
			return i_missionCategory;
		}

		public int GetVillageType()
		{
			return i_villageType;
		}
	}
}