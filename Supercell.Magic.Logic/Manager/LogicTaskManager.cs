namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicTaskManager : LogicActionsListener
    {
        private const int SEASON_PASS_TASK_WIN_BATTLE = 168;
        private const int SEASON_PASS_TASK_DESTROY_TOWN_HALL = 169;
        private const int SEASON_PASS_TASK_STAR_BONUS = 170;

        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicTaskInfo> m_tasks = new LogicArrayList<LogicTaskInfo>();

        public LogicTaskManager(LogicLevel level)
        {
            this.m_level = level;
        }

        private void UpdateTaskList()
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            this.m_tasks.Clear();

            if (playerAvatar.GetAllianceGamesTask() != null)
            {
                this.m_tasks.Add(new LogicTaskInfo(playerAvatar.GetAllianceGamesTask(), playerAvatar.GetAllianceGamesTaskProgress(),
                                                   LogicTaskInfo.TYPE_ALLIANCE_GAMES, 0, -1));
            }

            LogicArrayList<LogicCalendarEvent> events = this.m_level.GetCalendar().GetActiveCalendarEvents();

            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicCalendarEventTask calendarEvent)
                {
                    LogicTask task = calendarEvent.GetTask();
                    LogicTaskProgress taskProgress = new LogicTaskProgress();

                    taskProgress.InitWithTask(task);
                    taskProgress.SetExpirationTime(calendarEvent.GetEndTime());
                    taskProgress.SetProgress(playerAvatar.GetTaskEventProgress(calendarEvent));

                    this.m_tasks.Add(new LogicTaskInfo(task, taskProgress, LogicTaskInfo.TYPE_CALENDAR_EVENT, task.GetInstanceId(), -1));
                }
            }

            this.m_tasks.AddAll(this.m_level.GetBattlePassManager().GetTasks());
            this.m_level.GetHeroProgressionManager().AddTasks(this.m_tasks);

            LogicArrayList<LogicUpgradeTaskInfo> upgradeTasks = this.m_level.GetUpgradeTaskManager().GetTaskInfos();

            for (int i = 0; i < upgradeTasks.Size(); i++)
            {
                this.m_tasks.AddAll(upgradeTasks[i].GetTasks());
            }
        }

        public void UpdateTaskProgress(LogicTaskInfo taskInfo, int count)
        {
            LogicTask task = taskInfo.GetTask();
            LogicTaskProgress taskProgress = taskInfo.GetTaskProgress();

            if (taskProgress == null || this.m_level.GetGameMode().GetCurrentTime() > taskProgress.GetExpirationTime() ||
                taskProgress.IsTaskComplete(task) ||
                taskInfo.GetTaskInfoType() == LogicTaskInfo.TYPE_BATTLE_PASS && this.m_level.GetBattlePassManager().HasIncompletePrerequisite(task))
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
                        this.m_level.GetPlayerAvatar().GetChangeListener().AllianceGamesTaskChanged(task, taskProgress.GetProgress(), -1);
                        break;
                    case LogicTaskInfo.TYPE_CALENDAR_EVENT:
                        this.m_level.GetPlayerAvatar().SetTaskEventProgress(this.m_level.GetCalendar().GetCalendarEventById(taskInfo.GetId()), taskProgress.GetProgress());
                        break;
                    case LogicTaskInfo.TYPE_BATTLE_PASS:
                        this.m_level.GetBattlePassManager().OnProgressChanged(taskInfo);
                        break;
                    case LogicTaskInfo.TYPE_HERO_PROGRESSION:
                        this.m_level.GetHeroProgressionManager().OnProgressChanged(taskInfo);
                        break;
                }
            }
        }

        private void UpdateTasks(LogicTaskObjectiveType type, int count)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                if (this.m_tasks[i].GetTask().GetTaskData().GetObjectiveType() == type)
                {
                    this.UpdateTaskProgress(this.m_tasks[i], count);
                }
            }
        }

        private void UpdateTasks(LogicTaskObjectiveType type, LogicTaskObjectiveType type2, int count)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTaskObjectiveType taskType = this.m_tasks[i].GetTask().GetTaskData().GetObjectiveType();

                if (taskType == type || taskType == type2)
                {
                    this.UpdateTaskProgress(this.m_tasks[i], count);
                }
            }
        }

        // The home turns these into season pass stamps when it is loaded.
        private void IncreaseAttackerVariable(int id)
        {
            LogicAvatar visitorAvatar = this.m_level.GetVisitorAvatar();
            visitorAvatar?.SetVariableById(id, visitorAvatar.GetVariableById(id) + 1);
        }

        public override void AllianceUnitDonated(LogicCharacterData data, LogicLong streamId)
        {
            this.UpdateTaskList();

            if (streamId != null)
            {
                this.m_level.GetSeasonPassManager().AddDonationStamp(streamId);
            }

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                switch (this.m_tasks[i].GetTask().GetTaskData().GetObjectiveType())
                {
                    case LogicTaskObjectiveType.DONATE_TROOP_CAPACITY:
                        this.UpdateTaskProgress(this.m_tasks[i], data.GetDonateXP());
                        break;
                    case LogicTaskObjectiveType.DONATE_SIEGE_CAPACITY:
                        if (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                        {
                            this.UpdateTaskProgress(this.m_tasks[i], data.GetHousingSpace());
                        }

                        break;
                }
            }
        }

        public override void AllianceSpellDonated(LogicSpellData data)
        {
            this.UpdateTasks(LogicTaskObjectiveType.DONATE_SPELL_CAPACITY, data.GetHousingSpace());
        }

        public override void AllianceDonationsRequested()
        {
            this.m_level.GetSeasonPassManager().AddStamp((int) LogicTaskObjectiveType.REQUEST_DONATIONS);
            this.UpdateTasks(LogicTaskObjectiveType.REQUEST_DONATIONS, 1);
        }

        public override void ObstacleCleared()
        {
            this.UpdateTasks(LogicTaskObjectiveType.CLEAR_OBSTACLES, 1);
        }

        public override void ReceivedStarBonus()
        {
            this.IncreaseAttackerVariable(LogicTaskManager.SEASON_PASS_TASK_STAR_BONUS);
            this.UpdateTasks(LogicTaskObjectiveType.GET_STAR_BONUS, 1);
        }

        public override void ReceivedBuilderStarBonus()
        {
            this.m_level.GetSeasonPassManager().AddStamp((int) LogicTaskObjectiveType.GET_STAR_BONUS);
            this.UpdateTasks(LogicTaskObjectiveType.GET_BUILDER_STAR_BONUS, 1);
        }

        public override void CompletedEventGoal()
        {
            this.UpdateTasks(LogicTaskObjectiveType.COMPLETE_EVENT_GOAL, 1);
        }

        public override void EarnedAllianceGamesPoints(int taskScore, int scoreGain)
        {
            this.UpdateTasks(LogicTaskObjectiveType.GET_CLAN_GAMES_POINTS, scoreGain);
        }

        public override void CollectedResource(LogicResourceData data, int count)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.COLLECT_RESOURCES && task.GetResourceParam() == data)
                {
                    this.UpdateTaskProgress(this.m_tasks[i], count);
                }
            }
        }

        public override void PvpHomeStarEarned(int seconds)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.GET_HOME_STARS_UNDER_TIME_LIMIT && task.GetQuantity2() >= seconds)
                {
                    this.UpdateTaskProgress(this.m_tasks[i], 1);
                }
            }
        }

        public override void PvpBuilderStarEarned(int seconds)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.GET_BUILDER_STARS_UNDER_TIME_LIMIT && task.GetQuantity2() >= seconds)
                {
                    this.UpdateTaskProgress(this.m_tasks[i], 1);
                }
            }
        }

        public override void BuildingDestroyedInPvP(LogicBuildingData data, int upgLevel)
        {
            this.UpdateTaskList();

            if (data.IsTownHall() || data.IsTownHallVillage2() || data.IsOutpost())
            {
                this.IncreaseAttackerVariable(LogicTaskManager.SEASON_PASS_TASK_DESTROY_TOWN_HALL);
            }

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();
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
                    this.UpdateTaskProgress(this.m_tasks[i], 1);
                }
            }
        }

        public override void DefendingHeroKilledInPVP(LogicHeroData data, int upgLevel)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();
                LogicTaskObjectiveType type = task.GetTaskData().GetObjectiveType();

                if ((type == LogicTaskObjectiveType.GET_HERO_KILLS || type == LogicTaskObjectiveType.GET_HERO_LEVEL_KILLS) &&
                    (task.GetHeroParam() == null || task.GetHeroParam() == data))
                {
                    this.UpdateTaskProgress(this.m_tasks[i], type == LogicTaskObjectiveType.GET_HERO_KILLS ? 1 : upgLevel + 1);
                }
            }
        }

        public override void FriendlyHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
            if (stars >= 1)
            {
                this.IncreaseAttackerVariable(LogicTaskManager.SEASON_PASS_TASK_WIN_BATTLE);
            }

            this.UpdateTasks(LogicTaskObjectiveType.GET_FRIENDLY_HOME_BATTLE_STARS, stars);
        }

        public override void FriendlyBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
            this.UpdateTasks(LogicTaskObjectiveType.GET_FRIENDLY_BUILDER_BATTLE_STARS, stars);
        }

        public override void CapitalRaidAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                switch (task.GetTaskData().GetObjectiveType())
                {
                    case LogicTaskObjectiveType.DO_RAID_ATTACKS:
                        this.UpdateTaskProgress(this.m_tasks[i], 1);
                        break;
                    case LogicTaskObjectiveType.LOOT_RESOURCES:
                        this.UpdateTaskProgress(this.m_tasks[i], LogicTaskManager.GetLootProgress(task, loot));
                        break;
                    case LogicTaskObjectiveType.DEPLOY_ANYTHING_IN_BATTLE:
                        if (units.Size() > 0)
                        {
                            this.UpdateTaskProgress(this.m_tasks[i], 1);
                        }

                        break;
                }
            }
        }

        public override void PvpBuilderAttackWon()
        {
            this.UpdateTasks(LogicTaskObjectiveType.WIN_BUILDER_BATTLES, 1);
        }

        public override void WarAttackWon(int stars, LogicArrayList<LogicDataSlot> units)
        {
            this.UpdateTaskList();
            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                var task = this.m_tasks[i].GetTask();
                int count;
                switch (task.GetTaskData().GetObjectiveType())
                {
                    case LogicTaskObjectiveType.WIN_WAR_STARS:
                        count = stars;
                        break;
                    case LogicTaskObjectiveType.WIN_WAR_ATTACKS:
                        count = 1;
                        break;
                    case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_HERO:
                        count = this.IsHeroUsed(units, task.GetHeroParam()) ? LogicMath.Max(stars, 0) : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_EQUIPMENT:
                        count = this.IsEquipmentUsed(units, task.GetEquipmentParam()) ? LogicMath.Max(stars, 0) : 0;
                        break;
                    default:
                        continue;
                }
                this.UpdateTaskProgress(this.m_tasks[i], count);
            }
        }

        public override void DeployAnythingInBattle(LogicArrayList<LogicDataSlot> units)
        {
            if (units.Size() > 0)
                this.UpdateTasks(LogicTaskObjectiveType.DEPLOY_ANYTHING_IN_BATTLE, 1);
        }

        public override void PvpHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
            this.UpdateTaskList();

            if (stars >= 1)
            {
                this.IncreaseAttackerVariable(LogicTaskManager.SEASON_PASS_TASK_WIN_BATTLE);
            }

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();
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
                        count = this.IsUsed(task, units, task.GetCharacterParam()) ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.WIN_STARS_USING_SPELL:
                        count = this.IsUsed(task, units, task.GetSpellParam()) ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.WIN_BATTLES_USING_TROOP:
                        count = stars > 0 && this.IsUsed(task, units, task.GetCharacterParam()) ? 1 : 0;
                        break;
                    case LogicTaskObjectiveType.WIN_BATTLES_USING_SPELL:
                        count = stars > 0 && this.IsUsed(task, units, task.GetSpellParam()) ? 1 : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_NO_SPELLS:
                        count = this.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) == 0 ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_NO_HEROES:
                        count = this.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_HERO) == 0 ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
                        count = this.m_level.GetTownHallLevel(0) > this.m_level.GetPlayerAvatar().GetTownHallLevel() ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_TOWN_HALL:
                        count = this.m_level.GetTownHallLevel(0) + 1 == task.GetQuantity2() ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_LEAGUE:
                        LogicLeagueData league = task.GetLeagueParam();
                        count = league != null && league.GetInstanceID() <= this.m_level.GetHomeOwnerLeagueType() ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.DEPLOY_TROOP_HOUSING_SPACE:
                        count = this.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
                        break;
                    case LogicTaskObjectiveType.DEPLOY_SPELL_HOUSING_SPACE:
                        count = this.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
                        break;
                    case LogicTaskObjectiveType.DEPLOY_SIEGE_HOUSING_SPACE:
                        count = this.GetHousingSpace(units, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
                        break;
                    case LogicTaskObjectiveType.DEPLOY_SUPER_TROOP_HOUSING_SPACE:
                        count = this.GetSuperTroopHousingSpace(units);
                        break;
                    case LogicTaskObjectiveType.WIN_BATTLES_USING_EQUIPMENT:
                        count = stars > 0 && this.IsEquipmentUsed(units, task.GetEquipmentParam()) ? 1 : 0;
                        break;
                    case LogicTaskObjectiveType.WIN_BATTLES_USING_HERO:
                        count = stars > 0 && this.IsHeroUsed(units, task.GetHeroParam()) ? 1 : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_HERO:
                        count = this.IsHeroUsed(units, task.GetHeroParam()) ? LogicMath.Max(stars, 0) : 0;
                        break;
                    case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_EQUIPMENT:
                        count = this.IsEquipmentUsed(units, task.GetEquipmentParam()) ? LogicMath.Max(stars, 0) : 0;
                        break;
                    case LogicTaskObjectiveType.DEPLOY_ANYTHING_IN_BATTLE:
                        if (units.Size() <= 0)
                        {
                            continue;
                        }

                        count = 1;
                        break;
                    default:
                        continue;
                }

                this.UpdateTaskProgress(this.m_tasks[i], count);
            }
        }

        public override void PvpBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
            this.UpdateTaskList();

            if (stars >= 1)
            {
                this.IncreaseAttackerVariable(LogicTaskManager.SEASON_PASS_TASK_WIN_BATTLE);
            }

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();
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
                        count = this.IsUsed(task, units, task.GetCharacterParam()) ? stars : 0;
                        break;
                    case LogicTaskObjectiveType.WIN_BATTLES_USING_TROOP:
                        count = stars > 0 && this.IsUsed(task, units, task.GetCharacterParam()) ? 1 : 0;
                        break;
                    case LogicTaskObjectiveType.WIN_BATTLES_USING_HERO:
                        count = stars > 0 && this.IsHeroUsed(units, task.GetHeroParam()) ? 1 : 0;
                        break;
                    case LogicTaskObjectiveType.DEPLOY_ANYTHING_IN_BATTLE:
                        if (units.Size() <= 0)
                        {
                            continue;
                        }

                        count = 1;
                        break;
                    default:
                        continue;
                }

                this.UpdateTaskProgress(this.m_tasks[i], count);
            }
        }

        public override void NpcStarsWon(int stars, LogicNpcData data, LogicArrayList<LogicDataSlot> loot)
        {
            this.UpdateTaskList();

            if (stars >= 1)
            {
                this.IncreaseAttackerVariable(LogicTaskManager.SEASON_PASS_TASK_WIN_BATTLE);
            }

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                switch (task.GetTaskData().GetObjectiveType())
                {
                    case LogicTaskObjectiveType.LOOT_RESOURCES:
                        this.UpdateTaskProgress(this.m_tasks[i], LogicTaskManager.GetLootProgress(task, loot));
                        break;
                    case LogicTaskObjectiveType.GET_TOTAL_SINGLE_PLAYER_STARS:
                        this.UpdateTaskProgress(this.m_tasks[i], this.CheckTaskProgress(this.m_tasks[i]));
                        break;
                    case LogicTaskObjectiveType.GET_NPC_CHALLENGE_STARS:
                        if (LogicTaskManager.IsNpcOfTask(task, data))
                        {
                            this.UpdateTaskProgress(this.m_tasks[i], stars);
                        }

                        break;
                    case LogicTaskObjectiveType.DEPLOY_ANYTHING_IN_BATTLE:
                        if (data.IsSinglePlayer() && data.GetNpcType() == LogicNpcData.TYPE_CLASSIC && data.GetEventId() == 0 &&
                            this.m_level.GetBattleLog() != null && this.m_level.GetBattleLog().HasDeployedUnitsOrSpells())
                        {
                            this.UpdateTaskProgress(this.m_tasks[i], 1);
                        }

                        break;
                }
            }
        }

        private static bool IsNpcOfTask(LogicTask task, LogicNpcData data)
        {
            return data.GetEventId() != 0
                ? task.GetTaskData().GetGlobalID() <= 0 && task.GetInstanceId() == data.GetEventId()
                : task.GetNpcParam() == data;
        }

        private bool IsHeroUsed(LogicArrayList<LogicDataSlot> units, LogicHeroData hero)
        {
            return hero != null && this.GetUsedCount(units, hero) > 0;
        }

        private static int GetLootProgress(LogicTask task, LogicArrayList<LogicDataSlot> loot)
        {
            int count = LogicDataSlot.GetCount(loot, task.GetResourceParam());
            return task.GetTaskData().GetProgressType() == 2 ? count >= task.GetQuantity2() ? 1 : 0 : count;
        }

        private bool IsUsed(LogicTask task, LogicArrayList<LogicDataSlot> units, LogicCombatItemData data)
        {
            return this.GetUsedCount(units, data) >= task.GetQuantity2();
        }

        private int GetUsedCount(LogicArrayList<LogicDataSlot> units, LogicCombatItemData data)
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();

            return LogicDataSlot.GetCount(units, data) + (battleLog != null ? battleLog.GetDeployedSquadMemberCount(data) : 0);
        }

        private int GetHousingSpace(LogicCombatItemData data)
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();

            return LogicGamePlayUtil.GetHousingSpace(data, battleLog != null ? battleLog.GetCombatItemLevel(data) : 0);
        }

        private int GetHousingSpace(LogicArrayList<LogicDataSlot> units, int productionQueueType)
        {
            int housingSpace = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();

                if (data.GetProductionQueueType() == productionQueueType)
                {
                    housingSpace += this.GetHousingSpace(data) * units[i].GetCount();
                }
            }

            return housingSpace;
        }

        private int GetSuperTroopHousingSpace(LogicArrayList<LogicDataSlot> units)
        {
            int housingSpace = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();

                if (data.IsEnabledBySuperLicence())
                {
                    housingSpace += this.GetHousingSpace(data) * units[i].GetCount();
                }
            }

            return housingSpace;
        }

        private bool IsEquipmentUsed(LogicArrayList<LogicDataSlot> units, LogicData equipment)
        {
            LogicAvatar visitorAvatar = this.m_level.GetVisitorAvatar();

            if (equipment == null || visitorAvatar.GetCharacterItemEquippedSlot((LogicCharacterItemData) equipment) == -1)
            {
                return false;
            }

            LogicData character = LogicDataPair.GetSecond(visitorAvatar.GetCharacterItemEquippedCharacter(), equipment);
            return character != null && LogicDataSlot.GetCount(units, character) > 0;
        }

        // Retries count towards tasks but give no extra stamp.
        public override void StartedUpgrade(LogicData data, bool grantStamp)
        {
            if (data.GetDataType() == LogicDataType.HERO)
                this.m_level.GetSeasonPassManager().AddStamp(70);
            else if (grantStamp && !(data is LogicBuildingData building && building.IsWall()))
                this.m_level.GetSeasonPassManager().AddStamp(36);

            this.StartedUpgrade(data);
        }

        public override void StartedUpgrade(LogicData data)
        {
            bool isBuilderBase = LogicTaskManager.IsVillageType(data, 1);

            if (data.GetDataType() == LogicDataType.BUILDING && ((LogicBuildingData) data).IsWall())
            {
                this.UpdateTasks(isBuilderBase ? LogicTaskObjectiveType.WALL_UPGRADE_BUILDER : LogicTaskObjectiveType.WALL_UPGRADE_HOME,
                                 LogicTaskObjectiveType.WALL_UPGRADE_ANY, 1);
            }
            else
            {
                this.UpdateTasks(isBuilderBase ? LogicTaskObjectiveType.START_UPGRADE_BUILDER : LogicTaskObjectiveType.START_UPGRADE_HOME,
                                 LogicTaskObjectiveType.START_UPGRADE_ANY, 1);
            }
        }

        public override void StartedLabUpgrade(LogicData data)
        {
            this.m_level.GetSeasonPassManager().AddStamp((int) (data.GetDataType() == LogicDataType.PET
                ? LogicTaskObjectiveType.START_HERO_OR_PET_UPGRADE : LogicTaskObjectiveType.START_LAB_UPGRADE_ANY));
            this.UpdateTasks(LogicTaskManager.IsVillageType(data, 1) ? LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER : LogicTaskObjectiveType.START_LAB_UPGRADE_HOME,
                             LogicTaskObjectiveType.START_LAB_UPGRADE_ANY, 1);
        }

        public override void FinishedUpgrade(LogicData data, int upgLevel)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTaskInfo taskInfo = this.m_tasks[i];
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

                        goal = task.GetQuantity2();
                        level = upgLevel;
                        break;
                    case LogicTaskObjectiveType.UPGRADE_UNIT:
                        if (data.GetDataType() != LogicDataType.CHARACTER || !LogicTaskManager.IsAllowed(taskInfo, data, task.GetCharacterParam()))
                        {
                            continue;
                        }

                        goal = task.GetQuantity2();
                        level = ((LogicCombatItemData) data).GetVisualUpgradeLevel(upgLevel);
                        break;
                    case LogicTaskObjectiveType.UPGRADE_HERO:
                        if (data.GetDataType() != LogicDataType.HERO || task.GetHeroParam() != data)
                        {
                            continue;
                        }

                        goal = task.GetQuantity2();
                        level = ((LogicCombatItemData) data).GetVisualUpgradeLevel(upgLevel);
                        break;
                    case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
                        if (data.GetDataType() != LogicDataType.HERO || ((LogicHeroData) data).GetVillageType() != 1)
                        {
                            continue;
                        }

                        goal = task.GetQuantity();
                        level = LogicTaskManager.GetTotalHeroLevels(this.m_level.GetPlayerAvatar(), 1) - 1;
                        break;
                    case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
                        if (data.GetDataType() != LogicDataType.CHARACTER || ((LogicCharacterData) data).GetVillageType() != 1)
                        {
                            continue;
                        }

                        goal = task.GetQuantity();
                        level = ((LogicCombatItemData) data).GetVisualUpgradeLevel(upgLevel);
                        break;
                    default:
                        continue;
                }

                if (goal < 1 || level == goal - 1)
                {
                    this.UpdateTaskProgress(taskInfo, taskInfo.GetTaskProgress() != null && taskInfo.GetTaskProgress().GetProgressType() == 2 ? goal : 1);
                }
            }
        }

        private static bool IsAllowed(LogicTaskInfo taskInfo, LogicData data, LogicData param)
        {
            return (taskInfo.GetVillageType() == -1 || taskInfo.GetVillageType() == ((LogicGameObjectData) data).GetVillageType()) && (param == null || param == data);
        }

        public override void FinishedGearUp(LogicData data)
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                if (task.GetTaskData().GetObjectiveType() == LogicTaskObjectiveType.GEAR_UP && (task.GetBuildingParam() == null || task.GetBuildingParam() == data))
                {
                    this.UpdateTaskProgress(this.m_tasks[i], 1);
                }
            }
        }

        public override void RefreshStatus()
        {
            this.UpdateTaskList();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTaskInfo taskInfo = this.m_tasks[i];

                if (!taskInfo.GetTask().GetTaskData().IsTrackingIncremental())
                {
                    int progress = this.CheckTaskProgress(taskInfo);

                    if (progress != taskInfo.GetTaskProgress().GetProgress())
                    {
                        this.UpdateTaskProgress(taskInfo, progress);
                    }
                }
            }
        }

        public int CheckTaskProgress(LogicTaskInfo taskInfo)
        {
            LogicTask task = taskInfo.GetTask();
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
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

            if (this.m_level.GetState() != 1)
            {
                return 0;
            }

            switch (type)
            {
                case LogicTaskObjectiveType.UPGRADE_BUILDING:
                    return this.GetBuildingCount(task.GetBuildingParam(), task.GetQuantity2() - 1, task.GetQuantity());
                case LogicTaskObjectiveType.UPGRADE_UNIT:
                    return LogicTaskManager.IsUnitUpgraded(playerAvatar, task.GetCharacterParam(), task.GetQuantity2() - 1) ? 1 : 0;
                case LogicTaskObjectiveType.UPGRADE_HERO:
                    return LogicTaskManager.IsUnitUpgraded(playerAvatar, task.GetHeroParam(), task.GetQuantity2() - 1) ? 1 : 0;
                case LogicTaskObjectiveType.GEAR_UP:
                    return this.m_level.GetGameObjectManagerAt(0).GetGearUpBuildingCount(task.GetBuildingParam());
                case LogicTaskObjectiveType.REPAIR_BUILDING:
                    return this.GetUnlockedBuildingCount(task.GetBuildingParam(), task.GetQuantity());
                case LogicTaskObjectiveType.TOTAL_BUILDER_HERO_LEVELS:
                    return LogicTaskManager.GetTotalHeroLevels(playerAvatar, 1);
                case LogicTaskObjectiveType.HIGHEST_BUILDER_DEFENCE_LEVEL:
                    return LogicTaskManager.GetHighestLevelDefence(this.m_level, 1);
                case LogicTaskObjectiveType.HIGHEST_BUILDER_TROOP_LEVEL:
                    return LogicTaskManager.GetHighestLevelTroop(playerAvatar, 1);
                default:
                    return 0;
            }
        }

        private int GetBuildingCount(LogicBuildingData data, int upgLevel, int maxCount)
        {
            LogicArrayList<LogicGameObject> buildings = this.m_level.GetGameObjectManagerAt(data.GetVillageType()).GetGameObjects(LogicGameObjectType.BUILDING);
            int count = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].GetData() == data && ((LogicBuilding) buildings[i]).GetUpgradeLevel() >= upgLevel && ++count >= maxCount)
                {
                    break;
                }
            }

            return count;
        }

        private int GetUnlockedBuildingCount(LogicBuildingData data, int maxCount)
        {
            LogicArrayList<LogicGameObject> buildings = this.m_level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);
            int count = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                if ((data == null || buildings[i].GetData() == data) && !((LogicBuilding) buildings[i]).IsLocked() && ++count >= maxCount)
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
                LogicHeroData data = (LogicHeroData) table.GetItemAt(i);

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
                LogicBuilding building = (LogicBuilding) buildings[i];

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
                LogicCharacterData data = (LogicCharacterData) table.GetItemAt(i);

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
                    return ((LogicGameObjectData) data).GetVillageType() == villageType;
                case LogicDataType.WEAPON:
                case LogicDataType.MINI_LEVEL:
                case LogicDataType.SEASONAL_DEFENSE_MODULE:
                case LogicDataType.GUARDIAN:
                    return villageType == 0;
                default:
                    Debugger.Error("Unknown data type in LogicTaskManager::isVillageType");
                    return false;
            }
        }
    }
}
