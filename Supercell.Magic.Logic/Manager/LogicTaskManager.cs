using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicTaskManager: moves the tasks of the clan games, the events and the season forward.</summary>
	public class LogicTaskManager : LogicActionsListener
	{
		private readonly LogicLevel m_level;
		private readonly LogicArrayList<LogicTaskInfo> m_tasks = new LogicArrayList<LogicTaskInfo>();

		public LogicTaskManager(LogicLevel level)
		{
			m_level = level;
		}

		private void UpdateTaskList()
		{
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

			m_tasks.Clear();

			if (playerAvatar.GetAllianceGamesTask() != null)
			{
				m_tasks.Add(new LogicTaskInfo(playerAvatar.GetAllianceGamesTask(), playerAvatar.GetAllianceGamesTaskProgress(),
												   LogicTaskInfo.TYPE_ALLIANCE_GAMES, 0, -1));
			}

			LogicArrayList<LogicCalendarEvent> events = m_level.GetCalendar().GetActiveCalendarEvents();

			for (int i = 0; i < events.Size(); i++)
			{
				if (events[i] is LogicCalendarEventTask calendarEvent)
				{
					LogicTask task = calendarEvent.GetTask();
					LogicTaskProgress taskProgress = new LogicTaskProgress();

					taskProgress.InitWithTask(task);
					taskProgress.SetExpirationTime(calendarEvent.GetEndTime());
					taskProgress.SetProgress(playerAvatar.GetTaskEventProgress(calendarEvent));

					m_tasks.Add(new LogicTaskInfo(task, taskProgress, LogicTaskInfo.TYPE_CALENDAR_EVENT, task.InstanceId, -1));
				}
			}

			m_tasks.AddAll(m_level.GetBattlePassManager().GetTasks());

			LogicArrayList<LogicUpgradeTaskInfo> upgradeTasks = m_level.GetUpgradeTaskManager().GetTaskInfos();

			for (int i = 0; i < upgradeTasks.Size(); i++)
			{
				m_tasks.AddAll(upgradeTasks[i].GetTasks());
			}
		}

		public void UpdateTaskProgress(LogicTaskInfo taskInfo, int count)
		{
			LogicTask task = taskInfo.GetTask();
			LogicTaskProgress taskProgress = taskInfo.GetTaskProgress();

			if (taskProgress == null || m_level.GetGameMode().GetCurrentTime() > taskProgress.GetExpirationTime() ||
				taskProgress.IsTaskComplete(task) ||
				taskInfo.GetTaskInfoType() == LogicTaskInfo.TYPE_BATTLE_PASS && m_level.GetBattlePassManager().HasIncompletePrerequisite(task))
			{
				return;
			}

			int previousProgress = taskProgress.GetProgress();

			taskProgress.ReportProgress(task, count);

			if (taskProgress.GetProgress() != previousProgress)
			{
				switch (taskInfo.GetTaskInfoType())
				{
					case LogicTaskInfo.TYPE_ALLIANCE_GAMES:
						m_level.GetPlayerAvatar().GetChangeListener().AllianceGamesTaskChanged(task, taskProgress.GetProgress(), -1);
						break;
					case LogicTaskInfo.TYPE_CALENDAR_EVENT:
						m_level.GetPlayerAvatar().SetTaskEventProgress(m_level.GetCalendar().GetCalendarEventById(taskInfo.GetId()), taskProgress.GetProgress());
						break;
					case LogicTaskInfo.TYPE_BATTLE_PASS:
						m_level.GetBattlePassManager().OnProgressChanged(taskInfo);
						break;
				}
			}
		}

		private void UpdateTasks(LogicTaskObjectiveType type, int count)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				if (m_tasks[i].GetTask().GetTaskData().GetObjectiveType() == type)
				{
					UpdateTaskProgress(m_tasks[i], count);
				}
			}
		}

		private void UpdateTasks(LogicTaskObjectiveType type, LogicTaskObjectiveType type2, int count)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTaskObjectiveType taskType = m_tasks[i].GetTask().GetTaskData().GetObjectiveType();

				if (taskType == type || taskType == type2)
				{
					UpdateTaskProgress(m_tasks[i], count);
				}
			}
		}

		public override void AllianceUnitDonated(LogicCharacterData data)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				switch (m_tasks[i].GetTask().GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.DONATE_TROOP_CAPACITY:
						UpdateTaskProgress(m_tasks[i], data.GetDonateXP());
						break;
					case LogicTaskObjectiveType.DONATE_SIEGE_CAPACITY:
						if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
						{
							UpdateTaskProgress(m_tasks[i], data.GetHousingSpace());
						}

						break;
				}
			}
		}

		public override void AllianceSpellDonated(LogicSpellData data)
		{
			UpdateTasks(LogicTaskObjectiveType.DONATE_SPELL_CAPACITY, data.GetHousingSpace());
		}

		public override void AllianceDonationsRequested()
		{
			UpdateTasks(LogicTaskObjectiveType.REQUEST_DONATIONS, 1);
		}

		public override void ObstacleCleared()
		{
			UpdateTasks(LogicTaskObjectiveType.CLEAR_OBSTACLES, 1);
		}

		public override void ReceivedStarBonus()
		{
			UpdateTasks(LogicTaskObjectiveType.GET_STAR_BONUS, 1);
		}

		public override void ReceivedBuilderStarBonus()
		{
			UpdateTasks(LogicTaskObjectiveType.GET_BUILDER_STAR_BONUS, 1);
		}

		public override void CompletedEventGoal()
		{
			UpdateTasks(LogicTaskObjectiveType.COMPLETE_EVENT_GOAL, 1);
		}

		public override void EarnedAllianceGamesPoints(int taskScore, int scoreGain)
		{
			UpdateTasks(LogicTaskObjectiveType.GET_CLAN_GAMES_POINTS, scoreGain);
		}

		public override void CollectedResource(LogicResourceData data, int count)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();

				if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.COLLECT_RESOURCES && task.GetResourceParam() == data)
				{
					UpdateTaskProgress(m_tasks[i], count);
				}
			}
		}

		/// <summary>v17.360.13 LogicTaskManager::pvpHomeStarEarned (0x100E36954)</summary>
		public override void PvpHomeStarEarned(int seconds)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();

				if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.GET_HOME_STARS_UNDER_TIME_LIMIT && task.Quantity2 >= seconds)
				{
					UpdateTaskProgress(m_tasks[i], 1);
				}
			}
		}

		/// <summary>v17.360.13 LogicTaskManager::pvpBuilderStarEarned (0x100E369D4)</summary>
		public override void PvpBuilderStarEarned(int seconds)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();

				if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.GET_BUILDER_STARS_UNDER_TIME_LIMIT && task.Quantity2 >= seconds)
				{
					UpdateTaskProgress(m_tasks[i], 1);
				}
			}
		}

		/// <summary>v17.360.13 LogicTaskManager::buildingDestroyedInPvP (0x100E36AE8)</summary>
		public override void BuildingDestroyedInPvP(LogicBuildingData data, int upgLevel)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();
				bool counts;

				switch (task.GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.DESTROY_BUILDING:
						counts = task.GetBuildingParam() == data;
						break;
					case LogicTaskObjectiveType.DESTROY_HOME_BUILDINGS:
						counts = data.GetVillageType() == 0 && !data.IsWall();
						break;
					case LogicTaskObjectiveType.DESTROY_HOME_WALLS:
						counts = data.GetVillageType() == 0 && data.IsWall();
						break;
					case LogicTaskObjectiveType.DESTROY_BUILDER_BUILDINGS:
						counts = data.GetVillageType() == 1 && !data.IsWall();
						break;
					case LogicTaskObjectiveType.DESTROY_BUILDER_WALLS:
						counts = data.GetVillageType() == 1 && data.IsWall();
						break;
					default:
						counts = false;
						break;
				}

				if (counts)
				{
					UpdateTaskProgress(m_tasks[i], 1);
				}
			}
		}

		/// <summary>v17.360.13 LogicTaskManager::defendingHeroKilledInPVP (0x100E36BF4)</summary>
		public override void DefendingHeroKilledInPVP(LogicHeroData data, int upgLevel)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();
				LogicTaskObjectiveType type = task.GetTaskData().GetObjectiveType();

				if ((type == LogicTaskObjectiveType.GET_HERO_KILLS || type == LogicTaskObjectiveType.GET_HERO_LEVEL_KILLS) &&
					(task.GetHeroParam() == null || task.GetHeroParam() == data))
				{
					UpdateTaskProgress(m_tasks[i], type == LogicTaskObjectiveType.GET_HERO_KILLS ? 1 : upgLevel + 1);
				}
			}
		}

		public override void FriendlyHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
		{
			UpdateTasks(LogicTaskObjectiveType.GET_FRIENDLY_HOME_BATTLE_STARS, stars);
		}

		public override void FriendlyBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
		{
			UpdateTasks(LogicTaskObjectiveType.GET_FRIENDLY_BUILDER_BATTLE_STARS, stars);
		}

		public override void CapitalRaidAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();

				switch (task.GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.DO_RAID_ATTACKS:
						UpdateTaskProgress(m_tasks[i], 1);
						break;
					case LogicTaskObjectiveType.LOOT_RESOURCES:
						UpdateTaskProgress(m_tasks[i], LogicTaskManager.GetLootProgress(task, loot));
						break;
				}
			}
		}

		public override void WarAttackWon(int stars)
		{
			UpdateTasks(LogicTaskObjectiveType.WIN_WAR_STARS, stars);
			UpdateTasks(LogicTaskObjectiveType.WIN_WAR_ATTACKS, 1);
		}

		public override void PvpHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();
				int count;

				switch (task.GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.WIN_HOME_BATTLES:
						count = stars > 0 ? 1 : 0;
						break;
					case LogicTaskObjectiveType.WIN_HOME_BATTLES_3_STARS:
						count = stars == 3 ? 1 : 0;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS:
						count = stars;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_DESTRUCTION:
						count = destructionPercentage;
						break;
					case LogicTaskObjectiveType.LOOT_RESOURCES:
						count = LogicTaskManager.GetLootProgress(task, loot);
						break;
					case LogicTaskObjectiveType.WIN_STARS_USING_TROOP:
						count = LogicTaskManager.IsUsed(task, units, task.GetCharacterParam()) ? stars : 0;
						break;
					case LogicTaskObjectiveType.WIN_STARS_USING_SPELL:
						count = LogicTaskManager.IsUsed(task, units, task.GetSpellParam()) ? stars : 0;
						break;
					case LogicTaskObjectiveType.WIN_BATTLES_USING_TROOP:
						count = stars > 0 && LogicTaskManager.IsUsed(task, units, task.GetCharacterParam()) ? 1 : 0;
						break;
					case LogicTaskObjectiveType.WIN_BATTLES_USING_SPELL:
						count = stars > 0 && LogicTaskManager.IsUsed(task, units, task.GetSpellParam()) ? 1 : 0;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_NO_SPELLS:
						count = LogicTaskManager.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) == 0 ? stars : 0;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_NO_HEROES:
						count = LogicTaskManager.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_HERO) == 0 ? stars : 0;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
						count = m_level.GetTownHallLevel(0) > m_level.GetPlayerAvatar().GetTownHallLevel() ? stars : 0;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_TOWN_HALL:
						count = m_level.GetTownHallLevel(0) + 1 == task.Quantity2 ? stars : 0;
						break;
					case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_LEAGUE:
						LogicLeagueData league = task.GetLeagueParam();
						count = league != null && league.GetInstanceID() <= m_level.GetHomeOwnerLeagueType() ? stars : 0;
						break;
					case LogicTaskObjectiveType.DEPLOY_TROOP_HOUSING_SPACE:
						count = LogicTaskManager.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
						break;
					case LogicTaskObjectiveType.DEPLOY_SPELL_HOUSING_SPACE:
						count = LogicTaskManager.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
						break;
					case LogicTaskObjectiveType.DEPLOY_SIEGE_HOUSING_SPACE:
						count = LogicTaskManager.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
						break;
					case LogicTaskObjectiveType.DEPLOY_SUPER_TROOP_HOUSING_SPACE:
						count = LogicTaskManager.GetSuperTroopHousingSpace(units);
						break;
					case LogicTaskObjectiveType.WIN_BATTLES_USING_EQUIPMENT:
						count = stars > 0 && IsEquipmentUsed(units, task.GetEquipmentParam()) ? 1 : 0;
						break;
					default:
						continue;
				}

				UpdateTaskProgress(m_tasks[i], count);
			}
		}

		public override void PvpBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();
				int count;

				switch (task.GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.GET_BUILDER_BATTLE_STARS:
						count = stars;
						break;
					case LogicTaskObjectiveType.GET_BUILDER_BATTLE_DESTRUCTION:
						count = destructionPercentage;
						break;
					case LogicTaskObjectiveType.WIN_STARS_USING_TROOP:
						count = LogicTaskManager.IsUsed(task, units, task.GetCharacterParam()) ? stars : 0;
						break;
					case LogicTaskObjectiveType.WIN_BATTLES_USING_TROOP:
						count = stars > 0 && LogicTaskManager.IsUsed(task, units, task.GetCharacterParam()) ? 1 : 0;
						break;
					default:
						continue;
				}

				UpdateTaskProgress(m_tasks[i], count);
			}
		}

		public override void NpcStarsWon(int stars, LogicNpcData data, LogicArrayList<LogicDataSlot> loot)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();

				switch (task.GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.LOOT_RESOURCES:
						UpdateTaskProgress(m_tasks[i], LogicTaskManager.GetLootProgress(task, loot));
						break;
					case LogicTaskObjectiveType.GET_TOTAL_SINGLE_PLAYER_STARS:
						UpdateTaskProgress(m_tasks[i], CheckTaskProgress(m_tasks[i]));
						break;
					case LogicTaskObjectiveType.GET_NPC_CHALLENGE_STARS:
						if (task.GetNpcParam() == data)
						{
							UpdateTaskProgress(m_tasks[i], stars);
						}

						break;
				}
			}
		}

		/// <summary>A task that asks for the best battle counts a battle with enough loot, any other task adds the loot up.</summary>
		private static int GetLootProgress(LogicTask task, LogicArrayList<LogicDataSlot> loot)
		{
			int count = LogicDataSlot.GetCount(loot, task.GetResourceParam());
			return task.GetTaskData().GetProgressType() == 2 ? count >= task.Quantity2 ? 1 : 0 : count;
		}

		private static bool IsUsed(LogicTask task, LogicArrayList<LogicDataSlot> units, LogicCombatItemData data)
		{
			return LogicDataSlot.GetCount(units, data) >= task.Quantity2;
		}

		private static int GetHousingSpace(LogicArrayList<LogicDataSlot> units, int productionQueueType)
		{
			int housingSpace = 0;

			for (int i = 0; i < units.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();

				if (data.GetProductionQueueType() == productionQueueType)
				{
					housingSpace += data.GetHousingSpace() * units[i].GetCount();
				}
			}

			return housingSpace;
		}

		private static int GetSuperTroopHousingSpace(LogicArrayList<LogicDataSlot> units)
		{
			int housingSpace = 0;

			for (int i = 0; i < units.Size(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();

				if (data.IsEnabledBySuperLicence())
				{
					housingSpace += data.GetHousingSpace() * units[i].GetCount();
				}
			}

			return housingSpace;
		}

		private bool IsEquipmentUsed(LogicArrayList<LogicDataSlot> units, LogicData equipment)
		{
			LogicAvatar visitorAvatar = m_level.GetVisitorAvatar();

			if (equipment == null || visitorAvatar.GetCharacterItemEquippedSlot((LogicCharacterItemData)equipment) == -1)
			{
				return false;
			}

			LogicData character = LogicDataPair.GetSecond(visitorAvatar.GetCharacterItemEquippedCharacter(), equipment);
			return character != null && LogicDataSlot.GetDataIndex(units, character) != -1;
		}

		public override void StartedUpgrade(LogicData data)
		{
			bool isBuilderBase = LogicTaskManager.IsVillageType(data, 1);

			if (data.GetDataType() == LogicDataType.BUILDING && ((LogicBuildingData)data).IsWall())
			{
				UpdateTasks(isBuilderBase ? LogicTaskObjectiveType.WALL_UPGRADE_BUILDER : LogicTaskObjectiveType.WALL_UPGRADE_HOME,
								 LogicTaskObjectiveType.WALL_UPGRADE_ANY, 1);
			}
			else
			{
				UpdateTasks(isBuilderBase ? LogicTaskObjectiveType.START_UPGRADE_BUILDER : LogicTaskObjectiveType.START_UPGRADE_HOME,
								 LogicTaskObjectiveType.START_UPGRADE_ANY, 1);
			}
		}

		public override void StartedLabUpgrade(LogicData data)
		{
			UpdateTasks(LogicTaskManager.IsVillageType(data, 1) ? LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER : LogicTaskObjectiveType.START_LAB_UPGRADE_HOME,
							 LogicTaskObjectiveType.START_LAB_UPGRADE_ANY, 1);
		}

		public override void FinishedUpgrade(LogicData data, int upgLevel)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTaskInfo taskInfo = m_tasks[i];
				LogicTask task = taskInfo.GetTask();

				int goal;
				int level;

				switch (task.GetTaskData().GetObjectiveType())
				{
					case LogicTaskObjectiveType.UPGRADE_BUILDING:
						if (data.GetDataType() != LogicDataType.BUILDING || !LogicTaskManager.IsAllowed(taskInfo, data, task.GetBuildingParam()))
						{
							continue;
						}

						goal = task.Quantity2;
						level = upgLevel;
						break;
					case LogicTaskObjectiveType.UPGRADE_UNIT:
						if (data.GetDataType() != LogicDataType.CHARACTER || !LogicTaskManager.IsAllowed(taskInfo, data, task.GetCharacterParam()))
						{
							continue;
						}

						goal = task.Quantity2;
						level = ((LogicCombatItemData)data).GetVisualUpgradeLevel(upgLevel);
						break;
					case LogicTaskObjectiveType.UPGRADE_HERO:
						if (data.GetDataType() != LogicDataType.HERO || task.GetHeroParam() != data)
						{
							continue;
						}

						goal = task.Quantity2;
						level = ((LogicCombatItemData)data).GetVisualUpgradeLevel(upgLevel);
						break;
					case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
						if (data.GetDataType() != LogicDataType.HERO || ((LogicHeroData)data).GetVillageType() != 1)
						{
							continue;
						}

						goal = task.Quantity;
						level = LogicTaskManager.GetTotalHeroLevels(m_level.GetPlayerAvatar(), 1) - 1;
						break;
					case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
						if (data.GetDataType() != LogicDataType.CHARACTER || ((LogicCharacterData)data).GetVillageType() != 1)
						{
							continue;
						}

						goal = task.Quantity;
						level = ((LogicCombatItemData)data).GetVisualUpgradeLevel(upgLevel);
						break;
					default:
						continue;
				}

				if (goal < 1 || level == goal - 1)
				{
					UpdateTaskProgress(taskInfo, taskInfo.GetTaskProgress() != null && taskInfo.GetTaskProgress().ProgressType == 2 ? goal : 1);
				}
			}
		}

		/// <summary>A task without a building or unit accepts all of them, an upgrade task only those of its village.</summary>
		private static bool IsAllowed(LogicTaskInfo taskInfo, LogicData data, LogicData param)
		{
			return (taskInfo.GetVillageType() == -1 || taskInfo.GetVillageType() == ((LogicGameObjectData)data).GetVillageType()) && (param == null || param == data);
		}

		public override void FinishedGearUp(LogicData data)
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTask task = m_tasks[i].GetTask();

				if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.GEAR_UP && (task.GetBuildingParam() == null || task.GetBuildingParam() == data))
				{
					UpdateTaskProgress(m_tasks[i], 1);
				}
			}
		}

		public override void RefreshStatus()
		{
			UpdateTaskList();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTaskInfo taskInfo = m_tasks[i];

				if (!taskInfo.GetTask().GetTaskData().IsTrackingIncremental())
				{
					int progress = CheckTaskProgress(taskInfo);

					if (progress != taskInfo.GetTaskProgress().GetProgress())
					{
						UpdateTaskProgress(taskInfo, progress);
					}
				}
			}
		}

		/// <summary>Reads the progress of a task from the state of the home.</summary>
		public int CheckTaskProgress(LogicTaskInfo taskInfo)
		{
			LogicTask task = taskInfo.GetTask();
			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
			LogicTaskObjectiveType type = task.GetTaskData().GetObjectiveType();

			switch (type)
			{
				case LogicTaskObjectiveType.CLAIM_TOTAL_ACHIEVEMENTS:
					return playerAvatar.GetAchievementRewardClaimedCount();
				case LogicTaskObjectiveType.GET_TOTAL_SINGLE_PLAYER_STARS:
					return playerAvatar.GetTotalNpcStars();
				case LogicTaskObjectiveType.GET_TOTAL_PRACTICE_STARS:
					return playerAvatar.GetTotalPracticeStars();
				case LogicTaskObjectiveType.HAVE_CLAN:
					return playerAvatar.IsInAlliance() ? 1 : 0;
				case LogicTaskObjectiveType.SECURE_ACCOUNT:
					return playerAvatar.IsAccountBound() ? 1 : 0;
			}

			if (m_level.GetState() != 1)
			{
				return 0;
			}

			switch (type)
			{
				case LogicTaskObjectiveType.UPGRADE_BUILDING:
					return GetBuildingCount(task.GetBuildingParam(), task.Quantity2 - 1, task.Quantity);
				case LogicTaskObjectiveType.UPGRADE_UNIT:
					return LogicTaskManager.IsUnitUpgraded(playerAvatar, task.GetCharacterParam(), task.Quantity2 - 1) ? 1 : 0;
				case LogicTaskObjectiveType.UPGRADE_HERO:
					return LogicTaskManager.IsUnitUpgraded(playerAvatar, task.GetHeroParam(), task.Quantity2 - 1) ? 1 : 0;
				case LogicTaskObjectiveType.GEAR_UP:
					return m_level.GetGameObjectManagerAt(0).GetGearUpBuildingCount(task.GetBuildingParam());
				case LogicTaskObjectiveType.REPAIR_BUILDING:
					return GetUnlockedBuildingCount(task.GetBuildingParam(), task.Quantity);
				case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
					return LogicTaskManager.GetTotalHeroLevels(playerAvatar, 1);
				case LogicTaskObjectiveType.HIGHEST_BUILDER_DEFENCE_LEVEL:
					return LogicTaskManager.GetHighestLevelDefence(m_level, 1);
				case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
					return LogicTaskManager.GetHighestLevelTroop(playerAvatar, 1);
				default:
					return 0;
			}
		}

		private int GetBuildingCount(LogicBuildingData data, int upgLevel, int maxCount)
		{
			LogicArrayList<LogicGameObject> buildings = m_level.GetGameObjectManagerAt(data.GetVillageType()).GetGameObjects(LogicGameObjectType.BUILDING);
			int count = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (buildings[i].GetData() == data && ((LogicBuilding)buildings[i]).GetUpgradeLevel() >= upgLevel && ++count >= maxCount)
				{
					break;
				}
			}

			return count;
		}

		private int GetUnlockedBuildingCount(LogicBuildingData data, int maxCount)
		{
			LogicArrayList<LogicGameObject> buildings = m_level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);
			int count = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				if ((data == null || buildings[i].GetData() == data) && !((LogicBuilding)buildings[i]).IsLocked() && ++count >= maxCount)
				{
					break;
				}
			}

			return count;
		}

		private static bool IsUnitUpgraded(LogicClientAvatar avatar, LogicCombatItemData data, int upgLevel)
		{
			return data != null && data.GetVisualUpgradeLevel(avatar.GetUnitUpgradeLevel(data)) >= upgLevel;
		}

		private static int GetTotalHeroLevels(LogicClientAvatar avatar, int villageType)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);
			int count = 0;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicHeroData data = (LogicHeroData)table.GetItemAt(i);

				if (data.GetVillageType() == villageType && avatar.GetHeroState(data) != 0)
				{
					count += data.GetVisualUpgradeLevel(avatar.GetUnitUpgradeLevel(data)) + 1;
				}
			}

			return count;
		}

		private static int GetHighestLevelDefence(LogicLevel level, int villageType)
		{
			LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManagerAt(villageType).GetGameObjects(LogicGameObjectType.BUILDING);
			int highestLevel = 0;

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];

				if (building.GetBuildingData().IsDefenseShopClass() && !building.IsWall())
				{
					highestLevel = LogicMath.Max(highestLevel, building.GetUpgradeLevel() + 1);
				}
			}

			return highestLevel;
		}

		private static int GetHighestLevelTroop(LogicClientAvatar avatar, int villageType)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);
			int highestLevel = 0;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicCharacterData data = (LogicCharacterData)table.GetItemAt(i);

				if (data.GetVillageType() == villageType && data.IsProductionEnabled() && !data.IsEnableByCalendar() && !data.IsSecondaryTroop())
				{
					highestLevel = LogicMath.Max(highestLevel, data.GetVisualUpgradeLevel(avatar.GetUnitUpgradeLevel(data)) + 1);
				}
			}

			return highestLevel;
		}

		private static bool IsVillageType(LogicData data, int villageType)
		{
			switch (data.GetDataType())
			{
				case LogicDataType.BUILDING:
				case LogicDataType.CHARACTER:
				case LogicDataType.TRAP:
				case LogicDataType.SPELL:
				case LogicDataType.HERO:
				case LogicDataType.CAPITAL_BUILDING:
				case LogicDataType.CAPITAL_TRAP:
				case LogicDataType.PET:
					return ((LogicGameObjectData)data).GetVillageType() == villageType;
				case LogicDataType.WEAPON:
				case LogicDataType.MINI_LEVEL:
				case LogicDataType.SEASONAL_DEFENSE_MODULE:
					return villageType == 0;
				default:
					Debugger.Error("Unknown data type in LogicTaskManager::isVillageType");
					return false;
			}
		}
	}
}