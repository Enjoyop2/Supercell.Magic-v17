using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicMissionData : LogicData
	{
		private int m_missionType;
		private int m_missionCategory;
		private int m_buildBuildingCount;
		private int m_buildBuildingLevel;
		private int m_trainTroopCount;
		private int m_rewardResourceCount;
		private int m_customData;
		private int m_rewardXp;
		private int m_rewardCharacterCount;
		private int m_villageType;
		private int m_linkedReengagementStep;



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
			m_missionType = -1;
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

			m_missionCategory = LogicMissionData.ParseCategory(GetValue("MissionCategory", 0));
			m_fixVillageObjectData = LogicDataTables.GetVillageObjectByName(GetValue("FixVillageObject", 0), this);

			if (m_fixVillageObjectData != null)
			{
				m_buildBuildingLevel = GetIntegerValue("BuildBuildingLevel", 0) - 1;
				m_missionType = 11;
			}

			switch (action)
			{
				case "travel":
					m_missionType = 12;
					break;
				case "upgrade2":
					m_missionType = 15;
					m_characterData = LogicDataTables.GetCharacterByName(GetValue("Character", 0), this);
					break;
				case "duel":
					m_missionType = 16;
					m_attackNpcData = LogicDataTables.GetNpcByName(GetValue("AttackNPC", 0), this);
					break;
				case "duel_end":
					m_missionType = 17;
					m_attackNpcData = LogicDataTables.GetNpcByName(GetValue("AttackNPC", 0), this);
					break;
				case "duel_end2":
					m_missionType = 18;
					break;
				case "show_builder_menu":
					m_missionType = 19;
					break;
				case "open_info":
					m_missionType = 9;
					break;
				case "switch_sides":
					m_missionType = 6;
					break;
				case "change_name":
					m_missionType = 5;
					break;
				case "tap_game_object":
					m_missionType = 20;
					break;
				case "show_wl_menu":
					m_missionType = 22;
					break;
				case "show_wl_info":
					m_missionType = 23;
					break;
				case "give_reward":
					m_missionType = 24;
					break;
				case "enter_age":
					m_missionType = 25;
					break;
				case "check_parental_consent":
					m_missionType = 26;
					break;
				case "custom":
					m_missionType = 27;
					break;
			}

			m_buildBuildingData = LogicDataTables.GetBuildingByName(GetValue("BuildBuilding", 0), this);

			if (m_buildBuildingData != null)
			{
				m_buildBuildingCount = GetIntegerValue("BuildBuildingCount", 0);
				m_buildBuildingLevel = GetIntegerValue("BuildBuildingLevel", 0) - 1;

				switch (action)
				{
					case "info":
						m_missionType = 21;
						break;
					case "unlock":
						m_missionType = 13;
						break;
					default:
						m_missionType = m_buildBuildingLevel != 0 ? 4 : 0;
						break;
				}

				if (m_buildBuildingCount < 0)
				{
					Debugger.Error("missions.csv: BuildBuildingCount is invalid!");
				}
			}

			if (m_missionType == -1)
			{
				m_defendNpcData = LogicDataTables.GetNpcByName(GetValue("DefendNPC", 0), this);

				if (m_defendNpcData != null)
				{
					m_missionType = 1;
				}
				else
				{
					m_attackNpcData = LogicDataTables.GetNpcByName(GetValue("AttackNPC", 0), this);
					m_trainTroopCount = GetIntegerValue("TrainTroops", 0);

					if (m_attackNpcData != null)
					{
						m_missionType = 2;
					}
					else if (m_trainTroopCount > 0)
					{
						m_missionType = 3;
					}
				}
			}

			if (GetIntegerValue("Villagers", 0) > 0)
			{
				m_missionType = 14;
			}

			if (m_missionType == -1)
			{
				Debugger.Warning(string.Format("missions.csv: invalid mission ({0})", GetName()));
			}

			m_rewardResourceData = LogicDataTables.GetResourceByName(GetValue("RewardResource", 0), this);
			m_rewardResourceCount = GetIntegerValue("RewardResourceCount", 0);

			if (m_rewardResourceData != null)
			{
				if (m_rewardResourceCount != 0)
				{
					if (m_rewardResourceCount < 0)
					{
						Debugger.Error("missions.csv: RewardResourceCount is negative!");

						m_rewardResourceData = null;
						m_rewardResourceCount = 0;
					}
				}
				else
				{
					m_rewardResourceData = null;
				}
			}
			else if (m_rewardResourceCount != 0)
			{
				Debugger.Warning("missions.csv: RewardResourceCount defined but RewardResource is not!");
				m_rewardResourceCount = 0;
			}

			m_customData = GetIntegerValue("CustomData", 0);
			m_rewardXp = GetIntegerValue("RewardXP", 0);

			if (m_rewardXp < 0)
			{
				Debugger.Warning("missions.csv: RewardXP is negative!");
				m_rewardXp = 0;
			}

			m_rewardCharacterData = LogicDataTables.GetCharacterByName(GetValue("RewardTroop", 0), this);
			m_rewardCharacterCount = GetIntegerValue("RewardTroopCount", 0);

			if (m_rewardCharacterData != null)
			{
				if (m_rewardCharacterCount != 0)
				{
					if (m_rewardCharacterCount < 0)
					{
						Debugger.Error("missions.csv: RewardTroopCount is negative!");

						m_rewardCharacterData = null;
						m_rewardCharacterCount = 0;
					}
				}
				else
				{
					m_rewardCharacterData = null;
				}
			}
			else if (m_rewardCharacterCount != 0)
			{
				Debugger.Warning("missions.csv: RewardTroopCount defined but RewardTroop is not!");
				m_rewardCharacterCount = 0;
			}

			m_villageType = GetIntegerValue("VillageType", 0);
			m_linkedReengagementStep = GetIntegerValue("LinkedReengagementStep", 0);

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

				if (data.m_missionType == missionType && avatar.IsMissionCompleted(data))
				{
					return true;
				}
			}

			return false;
		}

		public bool IsOpenForAvatar(LogicClientAvatar avatar)
		{
			if (IsDeprecated() || avatar.GetExpLevel() >= 10 && m_missionCategory == 0 || avatar.IsMissionCompleted(this))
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
			return m_missionCategory == 0 || m_missionCategory == 2 || m_missionCategory == 5 || m_missionCategory == 10;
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
			return m_linkedReengagementStep;
		}

		public int GetMissionType()
		{
			return m_missionType;
		}

		public int GetCustomData()
		{
			return m_customData;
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
			return m_rewardResourceCount;
		}

		public int GetRewardCharacterCount()
		{
			return m_rewardCharacterCount;
		}

		public int GetRewardXp()
		{
			return m_rewardXp;
		}

		public int GetBuildBuildingLevel()
		{
			return m_buildBuildingLevel;
		}

		public int GetBuildBuildingCount()
		{
			return m_buildBuildingCount;
		}

		public int GetTrainTroopCount()
		{
			return m_trainTroopCount;
		}

		public int GetMissionCategory()
		{
			return m_missionCategory;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}
	}
}