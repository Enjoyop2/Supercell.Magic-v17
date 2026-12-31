namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicBattlePassManager
    {
        private const int DAY = 86400;
        private const int WEEK = 7 * LogicBattlePassManager.DAY;

        private const int DAILY_TASK_COUNT = 3;
        private const int DAILY_TASK_VARIABLE = 41;
        private const int SEASON_VARIABLE = 33;
        public const int SEASON_BANK_VARIABLE = 39;
        public const int BUILDER_SEASON_BANK_VARIABLE = 122;

        private const int END_DELAY = 2000;
        private const int STORAGE_SOURCE = 11;
        private const int REWARD_BOX_SOURCE = 5;
        private const int FREE_DIAMOND_REASON = 23;

        private readonly LogicLevel m_level;

        private LogicClientAvatar m_avatar;
        private LogicCalendar m_calendar;
        private LogicBattlePassSeason m_season;

        private bool m_premium;
        private int m_score;
        private int m_lastSeenScore;
        private int m_seasonEnd;
        private int m_seasonType = -1;
        private int m_dailyGeneration;
        private bool m_seenSeasonStart;
        private int m_seasonStartTownHallLevel;
        private int m_seasonStartBuilderHallLevel;
        private int m_seasonMaxTownHallLevel;

        private bool m_finishedTasksChecked;
        private int m_maxActiveTaskSet;
        private int m_dailyTaskIndex;
        private int m_seasonalTaskIndex;
        private int m_seasonEndDelay;

        private readonly LogicArrayList<LogicTaskInfo> m_tasks = new LogicArrayList<LogicTaskInfo>();
        private readonly LogicArrayList<int> m_freeRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_premiumRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicDataSlot> m_seasonEndRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_seasonEndRewardsPremium = new LogicArrayList<LogicDataSlot>();
        private readonly Dictionary<int, int> m_lpeTypeMap = new Dictionary<int, int>();

        public LogicBattlePassManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void DebugDisable()
        {
            this.m_calendar = null;
        }

        public LogicBattlePassSeason GetSeason()
        {
            return this.m_season;
        }

        public int GetActiveSeasonId()
        {
            return this.m_season != null ? this.m_season.GetId() : -1;
        }

        public bool ShouldShowPremiumSeasonPurchase()
        {
            if (this.m_season == null || !this.m_season.GetSeasonFlag136())
                return false;

            int hours = LogicDataTables.GetClientGlobalByName("BP_PREMIUM_PASS_SALE_HIDDEN_HOURS_EARLIER", null).GetNumberValue();
            return this.m_season.GetSeasonType() == LogicBattlePassSeason.TYPE_STARTER_PASS || this.m_season.GetEndTime() - this.GetCurrentTime() > 3600 * hours;
        }

        public bool HasPremiumSeasonAccess()
        {
            return this.m_premium;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public int GetMaximumScore()
        {
            int tierCount = this.m_season?.GetTierScores().Size() ?? 0;
            return tierCount >= 1 ? this.m_season.GetTierScores()[tierCount - 1] : 0;
        }

        public int GetLastSeenScore()
        {
            return this.m_lastSeenScore;
        }

        public void SetLastSeenScore(int value)
        {
            this.m_lastSeenScore = value;
        }

        public bool HasSeenSeasonStart()
        {
            return this.m_seenSeasonStart;
        }

        public void SetSeenSeasonStart(bool value)
        {
            this.m_seenSeasonStart = value;
        }

        public void SetActiveSeasonType(int type)
        {
            if (type <= LogicBattlePassSeason.TYPE_REENGAGEMENT)
            {
                this.m_seasonType = type;
            }
        }

        public LogicArrayList<LogicTaskInfo> GetTasks()
        {
            return this.m_tasks;
        }

        private int GetCurrentTime()
        {
            return this.m_level.GetGameMode().GetCurrentTime();
        }

        public bool CanStartSeason(LogicBattlePassSeason season)
        {
            return this.m_calendar != null && this.m_level.GetState() == 1 && this.m_avatar != null &&
                   this.m_avatar.GetVariableById(LogicBattlePassManager.SEASON_VARIABLE) == 0 && !this.IsSeasonPassActive() &&
                   !(season.GetSeasonType() == LogicBattlePassSeason.TYPE_STARTER_PASS && this.IsStarterPassDisabled()) &&
                   season.IsActiveForPlayer(this.GetCurrentTime(), this.m_avatar.GetTownHallLevel());
        }

        private bool IsSeasonPassActive()
        {
            LogicSeasonPassManager seasonPassManager = this.m_level.GetSeasonPassManager();
            return seasonPassManager.IsSharedStateFixEnabled() ? seasonPassManager.IsStarted(this.GetCurrentTime()) : seasonPassManager.IsActive();
        }

        private bool IsStarterPassDisabled()
        {
            return this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("DisableStarterPass");
        }

        public void StartSeason(LogicBattlePassSeason season, int timestamp)
        {
            this.EndSeason();

            this.m_season = season;
            this.m_seasonEnd = season.GetEndTime();
            this.m_seasonType = season.GetSeasonType();
            this.m_seenSeasonStart = false;
            this.m_seasonStartTownHallLevel = this.m_avatar.GetTownHallLevel();
            this.m_seasonStartBuilderHallLevel = this.m_avatar.GetVillage2TownHallLevel();
            this.m_seasonMaxTownHallLevel = season.GetMaximumTownHall();

            this.m_avatar.SetVariableById(LogicBattlePassManager.SEASON_VARIABLE, season.GetId());
            this.m_avatar.SetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE, season.GetStartingSeasonBankSize());
            this.m_avatar.SetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE, season.GetStartingBuilderSeasonBankSize());
            this.m_avatar.SetVariableById(124, 1);
            this.m_avatar.SetVariableById(125, 1);

            this.RefreshBankCapacity();
            this.m_dailyGeneration = timestamp;
            this.InitialiseTasks(timestamp);
            this.m_level.GetOfferManager().RefreshStatus();
            this.m_level.GetReengagementManager().CheckBattlePassStartBonus();
        }

        public void EndSeason()
        {
            if (this.m_season != null && this.m_season.GetSeasonType() != LogicBattlePassSeason.TYPE_BATTLE_PASS)
            {
                if (this.m_score < this.GetMaximumScore())
                {
                    this.m_score = this.GetMaximumScore();
                    this.TrackRewardsNeedingAutoClaimAtSeasonEnd();
                }

                if (this.m_season.GetSeasonType() == LogicBattlePassSeason.TYPE_REENGAGEMENT)
                {
                    this.m_level.GetReengagementManager().FinishPart(LogicReengagementManager.PART_CHALLENGES);
                }
            }

            if (this.m_premium)
            {
                this.SetLastPremiumEndedForActiveSeason(this.m_seasonEnd);
            }

            this.m_season = null;
            this.m_seasonEnd = 0;
            this.m_seasonType = -1;
            this.m_seasonMaxTownHallLevel = 0;
            this.m_premium = false;
            this.m_score = 0;
            this.m_lastSeenScore = 0;
            this.m_dailyGeneration = -1;
            this.m_freeRewards.Clear();
            this.m_premiumRewards.Clear();

            bool hasRewards = false;

            for (int i = 0; i < this.m_seasonEndRewards.Size(); i++)
            {
                hasRewards |= this.AddAutoClaimReward(this.m_seasonEndRewards[i], false);
            }

            for (int i = 0; i < this.m_seasonEndRewardsPremium.Size(); i++)
            {
                hasRewards |= this.AddAutoClaimReward(this.m_seasonEndRewardsPremium[i], true);
            }

            this.m_seasonEndRewards.Clear();
            this.m_seasonEndRewardsPremium.Clear();

            if (!this.IsSeasonPassActive())
            {
                LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllPassPerkData();

                for (int i = 0; i < perks.Size(); i++)
                {
                    this.m_avatar.SetVariable(perks[i], 0);
                }
            }

            this.ResetDailyTaskProgress();

            LogicArrayList<LogicVariableData> taskVariables = LogicVariableData.GetAllSeasonalPassTaskData();

            for (int i = 0; i < taskVariables.Size(); i++)
            {
                this.ResetTaskProgress(taskVariables[i].GetId());
            }

            this.m_tasks.Clear();
            this.m_dailyTaskIndex = 0;
            this.m_seasonalTaskIndex = 0;
            this.m_avatar.SetVariableById(LogicBattlePassManager.SEASON_VARIABLE, 0);

            LogicSeasonPassManager seasonPassManager = this.m_level.GetSeasonPassManager();
            bool banksOwnedBySeasonPass = seasonPassManager.IsSharedStateFixEnabled() && seasonPassManager.IsStarted(this.GetCurrentTime());

            if (!banksOwnedBySeasonPass &&
                (hasRewards || this.m_avatar.GetResourceCount(LogicDataTables.GetBankedGoldData()) != 0 ||
                 this.m_avatar.GetResourceCount(LogicDataTables.GetBankedElixirData()) != 0 || this.m_avatar.GetResourceCount(LogicDataTables.GetBankedDarkElixirData()) != 0 ||
                 this.m_avatar.GetResourceCount(LogicDataTables.GetBankedGold2Data()) != 0 || this.m_avatar.GetResourceCount(LogicDataTables.GetBankedElixir2Data()) != 0))
            {
                this.m_avatar.RedeemBankedCurrencies();
            }

            this.m_level.GetOfferManager().RefreshStatus();
        }

        public void RefreshBankCapacity()
        {
            int bankSize = this.m_avatar.GetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE);
            int builderBankSize = this.m_avatar.GetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE);

            this.RefreshBankCapacity(LogicDataTables.GetBankedGoldData(), bankSize);
            this.RefreshBankCapacity(LogicDataTables.GetBankedElixirData(), bankSize);
            this.RefreshBankCapacity(LogicDataTables.GetBankedDarkElixirData(), bankSize);
            this.RefreshBankCapacity(LogicDataTables.GetBankedGold2Data(), builderBankSize);
            this.RefreshBankCapacity(LogicDataTables.GetBankedElixir2Data(), builderBankSize);
        }

        private void RefreshBankCapacity(LogicResourceData data, int perkAmount)
        {
            int capacity = LogicBattlePassManager.GetBankedResourceCapacityAtPerkAmount(data, perkAmount);

            if (this.m_avatar.GetResourceCap(data) != capacity)
            {
                this.m_avatar.SetResourceCap(data, capacity);
            }
        }

        public static int GetBankedResourceCapacityAtPerkAmount(LogicResourceData data, int perkAmount)
        {
            return data == LogicDataTables.GetBankedDarkElixirData()
                ? perkAmount
                : perkAmount * LogicDataTables.GetGlobals().GetDarkElixirToElixirValueMultiplier();
        }

        private void InitialiseTasks(int timestamp)
        {
            this.m_tasks.Clear();
            this.m_dailyTaskIndex = 0;
            this.m_seasonalTaskIndex = 0;

            if (this.m_season.OffersDailyTasks())
            {
                LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PASS_TASK);

                for (int i = 0; i < LogicBattlePassManager.DAILY_TASK_COUNT; i++)
                {
                    this.AddTask((LogicTaskData) table.GetItemAt(i), true);
                }
            }

            this.m_maxActiveTaskSet = this.GetMaxActiveTaskSet(timestamp);
            this.AddSeasonalTasks(0, this.m_maxActiveTaskSet);
            this.m_level.GetActionsTracker().RefreshStatus();
        }

        public int GetMaxActiveTaskSet(int timestamp)
        {
            int index;

            switch (this.m_season.GetSeasonType())
            {
                case LogicBattlePassSeason.TYPE_BATTLE_PASS:
                    index = (timestamp - this.m_season.GetStartTime()) / LogicBattlePassManager.WEEK;
                    break;
                case LogicBattlePassSeason.TYPE_STARTER_PASS:
                    index = this.m_avatar.GetTownHallLevel() - this.m_season.GetMinimumTownHall();
                    break;
                case LogicBattlePassSeason.TYPE_REENGAGEMENT:
                    index = (timestamp - this.m_season.GetStartTime()) / LogicBattlePassManager.DAY;
                    break;
                default:
                    Debugger.Error("Unknown season type");
                    return 0;
            }

            return LogicMath.Min(index, this.m_season.GetTaskSets().Size() - 1);
        }

        private void AddSeasonalTasks(int from, int to)
        {
            for (int i = LogicMath.Max(from, 0); i <= to; i++)
            {
                LogicArrayList<LogicData> taskSet = this.m_season.GetTaskSet(i);

                for (int j = 0; j < taskSet.Size(); j++)
                {
                    this.AddTask((LogicTaskData) taskSet[j], false);
                }
            }
        }

        private void AddTask(LogicTaskData data, bool daily)
        {
            data = this.ReplaceTaskFromGroupIfNeeded(data);

            int variableId = daily
                ? LogicBattlePassManager.DAILY_TASK_VARIABLE + this.m_dailyTaskIndex++
                : LogicVariableData.GetAllSeasonalPassTaskData()[this.m_seasonalTaskIndex++].GetId();
            LogicTask task = LogicTaskGenerator.CreateTaskFromData(data);
            LogicTaskProgress taskProgress = new LogicTaskProgress();
            int scoreIndex = this.m_season.GetOverriddenScoreTasks().IndexOf(data);

            if (scoreIndex != -1)
            {
                task.SetPoints(this.m_season.GetOverriddenTaskScores()[scoreIndex]);
            }

            taskProgress.InitWithTask(task);
            taskProgress.SetProgress(LogicMath.Min(this.m_avatar.GetVariableById(variableId), task.GetQuantity()));
            taskProgress.SetExpirationTime(this.m_season.GetEndTime());

            LogicTaskInfo taskInfo = new LogicTaskInfo(task, taskProgress, LogicTaskInfo.TYPE_BATTLE_PASS, variableId, -1);

            this.m_tasks.Add(taskInfo);
            this.EnsureTaskCompletable(taskInfo);
        }

        private LogicTaskData ReplaceTaskFromGroupIfNeeded(LogicTaskData data)
        {
            return data.GetGroupId() == 0 || this.IsTaskForPlayer(data) ? data : this.ChooseTaskReplacement(data) ?? data;
        }

        private bool IsTaskForPlayer(LogicTaskData data)
        {
            int townHallLevel = this.m_season.GetTownHall() > 0 ? this.m_season.GetTownHall() : this.m_avatar.GetTownHallLevel();
            int builderHallLevel = this.m_season.GetBuilderHall() > 0 ? this.m_season.GetBuilderHall() : this.m_avatar.GetVillage2TownHallLevel();

            return (data.GetMinTownHallLevel() == -1 || data.GetMinTownHallLevel() <= townHallLevel) &&
                   (data.GetMaxTownHallLevel() == -1 || data.GetMaxTownHallLevel() >= townHallLevel) &&
                   (data.GetMinBuilderHallLevel() == -1 || data.GetMinBuilderHallLevel() <= builderHallLevel) &&
                   (data.GetMaxBuilderHallLevel() == -1 || data.GetMaxBuilderHallLevel() >= builderHallLevel);
        }

        private LogicTaskData ChooseTaskReplacement(LogicTaskData data)
        {
            LogicArrayList<LogicTaskData> candidates = this.PopulateReplacementTaskCandidates(data, true, true);

            if (candidates.Size() == 0)
            {
                candidates = this.PopulateReplacementTaskCandidates(data, false, true);
            }

            if (candidates.Size() == 0)
            {
                candidates = this.PopulateReplacementTaskCandidates(data, false, false);
            }

            if (candidates.Size() == 0)
            {
                return null;
            }

            LogicRandom random = new LogicRandom();
            random.SetIteratedRandomSeed(this.m_season.GetStartTime() + this.m_avatar.GetId().GetLowerInt());
            return candidates[random.Rand(candidates.Size())];
        }

        private LogicArrayList<LogicTaskData> PopulateReplacementTaskCandidates(LogicTaskData data, bool skipUsedTargets, bool skipUsedTasks)
        {
            LogicArrayList<LogicTaskData> candidates = new LogicArrayList<LogicTaskData>();
            LogicArrayList<LogicTaskData> groupTasks = data.GetGroupTasks();

            for (int i = 0; groupTasks != null && i < groupTasks.Size(); i++)
            {
                LogicTaskData task = groupTasks[i];

                if (!task.IsDisabled() && this.IsTaskForPlayer(task) &&
                    !(skipUsedTargets && task.GetData1() != 0 && this.IsTaskUsed(task, true)) && !(skipUsedTasks && this.IsTaskUsed(task, false)))
                {
                    candidates.Add(task);
                }
            }

            return candidates;
        }

        private bool IsTaskUsed(LogicTaskData data, bool sameTarget)
        {
            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTaskData task = this.m_tasks[i].GetTask().GetTaskData();

                if (sameTarget ? task.GetData1() == data.GetData1() : task == data)
                {
                    return true;
                }
            }

            for (int i = this.m_maxActiveTaskSet; i < this.m_season.GetTaskSets().Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = this.m_season.GetTaskSet(i);

                for (int j = 0; j < taskSet.Size(); j++)
                {
                    LogicTaskData task = (LogicTaskData) taskSet[j];

                    if (sameTarget ? task.GetData1() == data.GetData1() : task == data)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private int GetTaskVariable(LogicTaskInfo taskInfo)
        {
            return this.m_avatar.GetVariableById(taskInfo.GetId());
        }

        private void ResetDailyTaskProgress()
        {
            for (int i = 0; i < LogicBattlePassManager.DAILY_TASK_COUNT; i++)
            {
                this.ResetTaskProgress(LogicBattlePassManager.DAILY_TASK_VARIABLE + i);
            }
        }

        private void ResetTaskProgress(int variableId)
        {
            this.m_avatar.SetVariableById(variableId, 0);
            this.GetTaskWithId(variableId)?.GetTaskProgress().SetProgress(0);
        }

        public LogicTaskInfo GetTaskWithId(int id)
        {
            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                if (this.m_tasks[i].GetId() == id)
                {
                    return this.m_tasks[i];
                }
            }

            return null;
        }

        public bool HasIncompletePrerequisite(LogicTask task)
        {
            LogicTaskData prequisite = this.m_season.GetPrequisite(task.GetTaskData());

            for (int i = 0; prequisite != null && i < this.m_tasks.Size(); i++)
            {
                if (this.m_tasks[i].GetTask().GetTaskData() == prequisite && !this.m_tasks[i].GetTaskProgress().IsTaskComplete(this.m_tasks[i].GetTask()))
                {
                    return true;
                }
            }

            return false;
        }

        public void OnProgressChanged(LogicTaskInfo taskInfo)
        {
            this.m_avatar.SetVariableById(taskInfo.GetId(), taskInfo.GetTaskProgress().GetProgress());
            this.m_finishedTasksChecked = false;
        }

        public bool IsTaskCompletionUnseen(LogicTaskInfo taskInfo)
        {
            return this.GetTaskVariable(taskInfo) == taskInfo.GetTask().GetQuantity() + 1;
        }

        public bool IsTaskCompletionSeen(LogicTaskInfo taskInfo)
        {
            return this.GetTaskVariable(taskInfo) >= taskInfo.GetTask().GetQuantity() + 2;
        }

        public void MarkTaskCompletionSeen(LogicTaskInfo taskInfo)
        {
            this.m_avatar.SetVariableById(taskInfo.GetId(), taskInfo.GetTask().GetQuantity() + 2);
        }

        private void CreditFinishedTask(LogicTaskInfo taskInfo)
        {
            LogicTask task = taskInfo.GetTask();

            this.AddScore(task.GetPoints());
            this.m_avatar.SetVariableById(taskInfo.GetId(), task.GetQuantity() + 1);
            this.m_level.GetActionsTracker().EarnedSeasonChallengePoints(task.GetPoints());
            this.m_level.GetActionsTracker().RefreshStatus();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                if (this.m_season.GetPrequisite(this.m_tasks[i].GetTask().GetTaskData()) == task.GetTaskData())
                {
                    this.EnsureTaskCompletable(this.m_tasks[i]);
                }
            }
        }

        private void EnsureTaskCompletable(LogicTaskInfo taskInfo)
        {
            LogicTask task = taskInfo.GetTask();

            if (!LogicDataTables.GetGlobals().BattlePassAutoProgressImpossibleTasks() || this.m_level.GetState() != 1 ||
                taskInfo.GetTaskProgress().IsTaskComplete(task) || !task.GetTaskData().IsPotentiallyIncompletable() || this.HasIncompletePrerequisite(task))
            {
                return;
            }

            int maxProgress = taskInfo.GetTaskProgress().GetProgress() + this.GetMaximumTaskProgressRemaining(taskInfo);

            if (task.GetTaskData().GetQuantity() > maxProgress)
            {
                this.m_level.GetTaskManager().UpdateTaskProgress(taskInfo, task.GetTaskData().GetQuantity() - maxProgress);
            }
        }

        private int GetMaximumTaskProgressRemaining(LogicTaskInfo taskInfo)
        {
            UsedHallLevel usedHallLevel = this.m_season.GetSeasonType() != LogicBattlePassSeason.TYPE_STARTER_PASS ? UsedHallLevel.MAX : UsedHallLevel.HOME;
            LogicTaskData data = taskInfo.GetTask().GetTaskData();

            switch (data.GetObjectiveType())
            {
                case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
                    return this.m_level.GetTownHallLevel(0) + 1 != LogicDataTables.GetTownHallLevelCount() ? data.GetQuantity() : 0;
                case LogicTaskObjectiveType.START_UPGRADE_HOME:
                    return LogicGamePlayUtil.GetRemainingBuilderUpgrades(this.m_level, 0, usedHallLevel);
                case LogicTaskObjectiveType.START_UPGRADE_BUILDER:
                    return LogicGamePlayUtil.GetRemainingBuilderUpgrades(this.m_level, 1, usedHallLevel);
                case LogicTaskObjectiveType.START_UPGRADE_ANY:
                    return LogicGamePlayUtil.GetRemainingBuilderUpgrades(this.m_level, 0, usedHallLevel) +
                           LogicGamePlayUtil.GetRemainingBuilderUpgrades(this.m_level, 1, usedHallLevel);
                case LogicTaskObjectiveType.WALL_UPGRADE_HOME:
                    return LogicGamePlayUtil.GetRemainingWallUpgrades(this.m_level, 0, usedHallLevel);
                case LogicTaskObjectiveType.WALL_UPGRADE_BUILDER:
                    return LogicGamePlayUtil.GetRemainingWallUpgrades(this.m_level, 1, usedHallLevel);
                case LogicTaskObjectiveType.WALL_UPGRADE_ANY:
                    return LogicGamePlayUtil.GetRemainingWallUpgrades(this.m_level, 0, usedHallLevel) +
                           LogicGamePlayUtil.GetRemainingWallUpgrades(this.m_level, 1, usedHallLevel);
                case LogicTaskObjectiveType.START_LAB_UPGRADE_HOME:
                    return LogicGamePlayUtil.GetRemainingLabUpgrades(this.m_level, 0, usedHallLevel);
                case LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER:
                    return LogicGamePlayUtil.GetRemainingLabUpgrades(this.m_level, 1, usedHallLevel);
                case LogicTaskObjectiveType.START_LAB_UPGRADE_ANY:
                    return LogicGamePlayUtil.GetRemainingLabUpgrades(this.m_level, 0, usedHallLevel) +
                           LogicGamePlayUtil.GetRemainingLabUpgrades(this.m_level, 1, usedHallLevel);
                default:
                    return 0;
            }
        }

        public void AddScore(int count)
        {
            this.m_score += count;
            this.TrackRewardsNeedingAutoClaimAtSeasonEnd();
        }

        public int GetNextTierScore()
        {
            LogicArrayList<int> tierScores = this.m_season.GetTierScores();

            for (int i = 0; i < tierScores.Size(); i++)
            {
                if (this.m_score < tierScores[i])
                {
                    return tierScores[i];
                }
            }

            return -1;
        }

        public void GivePremiumSeasonAccess()
        {
            this.m_premium = true;
            this.TrackRewardsNeedingAutoClaimAtSeasonEnd();

            if (this.EligibleForPremiumRepurchaseReward())
            {
                this.AddScore(LogicDataTables.GetGlobals().GetBattlePassRepurchaseRewardExtraPoints());
            }
        }

        public bool EligibleForPremiumRepurchaseReward()
        {
            if (this.m_season == null)
            {
                return false;
            }

            this.m_lpeTypeMap.TryGetValue(this.m_season.GetSeasonType(), out int lastPremiumEnd);

            return this.m_season.GetStartTime() - lastPremiumEnd < LogicBattlePassManager.DAY * LogicDataTables.GetGlobals().GetBattlePassRepurchaseRewardMaxDaysAfterLast();
        }

        internal void SetLastPremiumEndedForActiveSeason(int timestamp)
        {
            this.m_lpeTypeMap[this.m_season != null ? this.m_season.GetSeasonType() : this.m_seasonType] = timestamp;
        }

        private LogicArrayList<LogicDataSlot> GetTierRewards(bool premium)
        {
            return premium ? this.m_season.GetPremiumTierRewards() : this.m_season.GetFreeTierRewards();
        }

        private LogicArrayList<int> GetClaimedRewards(bool premium)
        {
            return premium ? this.m_premiumRewards : this.m_freeRewards;
        }

        public LogicDataSlot GetReward(int tier, bool premium)
        {
            return this.GetTierRewards(premium)[tier];
        }

        public bool HasClaimedReward(int tier, bool premium)
        {
            return this.GetClaimedRewards(premium).IndexOf(tier) != -1;
        }

        public bool HasUnlockedReward(int tier, bool premium)
        {
            return (!premium || this.m_premium) && this.m_season.GetTierScores()[tier] <= this.m_score;
        }

        public bool CanClaimReward(int tier, bool premium, bool alternative)
        {
            return !this.HasClaimedReward(tier, premium) && this.HasUnlockedReward(tier, premium) && this.GetReward(tier, premium) != null &&
                   this.IsRewardClaimable(this.GetReward(tier, premium), alternative);
        }

        private bool IsRewardClaimable(LogicDataSlot reward, bool alternative)
        {
            LogicData data = reward.GetData();

            if (alternative)
            {
                return this.HasGemAlternative(data);
            }

            int count = this.GetScaledCount(reward);

            switch (data.GetDataType())
            {
                case LogicDataType.VARIABLE:
                case LogicDataType.SKIN:
                case LogicDataType.VILLAGE_BACKGROUND:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CONSUMABLE:
                case LogicDataType.RANDOM_REWARD_POOL:
                    return true;
                case LogicDataType.BOOSTER:
                    return this.m_avatar.GetBoosterCount((LogicBoosterData) data) + count <= ((LogicBoosterData) data).GetMaxItems();
                case LogicDataType.RESOURCE:
                    LogicResourceData resourceData = (LogicResourceData) data;

                    if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
                    {
                        return true;
                    }

                    return this.CanStoreResource(resourceData) && count <= this.m_avatar.GetUnusedResourceCap(resourceData);
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    return this.m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()) < decoData.GetMaxCount();
                default:
                    return false;
            }
        }

        private bool HasGemAlternative(LogicData data)
        {
            return (this.m_season == null || this.m_season.GetSeasonType() != LogicBattlePassSeason.TYPE_STARTER_PASS) &&
                   LogicEventRewardTrackUtil.HasGemAlternative(data);
        }

        private bool CanStoreResource(LogicResourceData data)
        {
            return data.GetVillageType() != 1 || this.m_avatar.GetVillage2TownHallLevel() >= 1;
        }

        private int GetScaledCount(LogicDataSlot reward)
        {
            int percentage = this.m_season != null && this.m_season.GetResourceScalingEnabled()
                ? LogicEventRewardTrackUtil.GetRewardScaleFactor(reward.GetData(), this.m_seasonStartTownHallLevel, this.m_seasonStartBuilderHallLevel)
                : 100;

            return LogicEventRewardTrackUtil.ScaleRewardCount(reward.GetCount(), percentage);
        }

        public bool ClaimReward(int tier, bool premium, bool alternative)
        {
            if (!this.CanClaimReward(tier, premium, alternative))
            {
                return false;
            }

            LogicDataSlot reward = this.GetReward(tier, premium);

            if (!alternative || this.IsRewardClaimable(reward, false))
            {
                this.DeliverReward(reward, 0, premium);
            }
            else
            {
                int count = this.GetScaledCount(reward);
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar);

                if (fittingCount >= 1)
                {
                    this.DeliverReward(reward, fittingCount, premium);
                }

                this.AddDiamonds(LogicEventRewardTrackUtil.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count), premium);
            }

            this.GetClaimedRewards(premium).Add(tier);
            this.TrackRewardsNeedingAutoClaimAtSeasonEnd();

            if (this.m_season.GetSeasonType() == LogicBattlePassSeason.TYPE_REENGAGEMENT && this.m_season.GetTierScores().Size() == this.m_freeRewards.Size())
            {
                this.m_seasonEndDelay = LogicBattlePassManager.END_DELAY;
            }

            return true;
        }

        private void AddDiamonds(int count, bool premium)
        {
            if (premium)
            {
                this.m_avatar.AddPaidDiamonds(count);
            }
            else
            {
                this.m_avatar.AddFreeDiamonds(count, LogicBattlePassManager.FREE_DIAMOND_REASON);
            }
        }

        private void DeliverReward(LogicDataSlot reward, int count, bool premium)
        {
            LogicData data = reward.GetData();

            if (count <= 0)
            {
                count = this.GetScaledCount(reward);
            }

            switch (data.GetDataType())
            {
                case LogicDataType.RESOURCE:
                case LogicDataType.BOOSTER:
                    if (data == LogicDataTables.GetDiamondsData())
                    {
                        this.AddDiamonds(count, premium);
                    }
                    else if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        this.m_avatar.AddCapitalResource(count);
                    }
                    else
                    {
                        this.m_avatar.CommodityCountChangeHelper(0, data, count);
                    }

                    break;
                case LogicDataType.VARIABLE:
                    LogicVariableData variableData = (LogicVariableData) data;

                    this.m_avatar.SetVariable(variableData, count);

                    if (variableData.GetId() == LogicBattlePassManager.SEASON_BANK_VARIABLE || variableData.GetId() == LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE)
                    {
                        this.RefreshBankCapacity();
                    }

                    this.AutoClaimRedundantRewards(reward);
                    break;
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    int decoCount = LogicMath.Min(decoData.GetMaxCount() - this.m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), count);

                    for (int i = 0; i < decoCount; i++)
                    {
                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
                    }

                    break;
                case LogicDataType.SKIN:
                    this.m_level.AddSkin((LogicSkinData) data);
                    break;
                case LogicDataType.VILLAGE_BACKGROUND:
                    this.m_level.AddVillageBackground((LogicVillageBackgroundData) data);
                    break;
                case LogicDataType.BUILDING_PART:
                    this.m_avatar.SetBuildingPartOwned((LogicBuildingPartData) data, true);
                    this.m_avatar.GetChangeListener().CommodityCountChanged(0, data, 1);
                    break;
                case LogicDataType.CONSUMABLE:
                    this.m_level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(), this.GetCurrentTime() + LogicBattlePassManager.DAY,
                                                                                         LogicBattlePassManager.STORAGE_SOURCE);
                    break;
                case LogicDataType.RANDOM_REWARD_POOL:
                    LogicCalendarEvent calendarEvent = this.m_season?.GetEvent();

                    this.m_level.GetRewardBoxManager().GiveBox(data.GetName(), count, calendarEvent != null ? calendarEvent.GetId() : 0,
                                                               calendarEvent != null ? calendarEvent.GetVariantId() : 0, 0, LogicBattlePassManager.REWARD_BOX_SOURCE);
                    break;
                default:
                    Debugger.Warning("LogicBattlePassManager::deliverReward unhandled reward type " + (int) data.GetDataType());
                    break;
            }
        }

        private bool AddAutoClaimReward(LogicDataSlot reward, bool premium)
        {
            int count = this.GetScaledCount(reward);

            if (this.HasGemAlternative(reward.GetData()))
            {
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar);

                if (count > fittingCount)
                {
                    this.DeliverReward(
                        new LogicDataSlot(LogicDataTables.GetDiamondsData(), LogicEventRewardTrackUtil.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count)), 0, premium);

                    if (fittingCount >= 1)
                    {
                        this.DeliverReward(reward, fittingCount, premium);
                    }

                    return true;
                }
            }

            if (count >= 1)
            {
                this.DeliverReward(reward, count, premium);
            }

            return count >= 1;
        }

        // Unclaimed rewards outlive the calendar entry.
        private void TrackRewardsNeedingAutoClaimAtSeasonEnd()
        {
            this.m_seasonEndRewards.Clear();
            this.m_seasonEndRewardsPremium.Clear();

            for (int i = 0; i < this.m_season.GetTierScores().Size() && this.m_season.GetTierScores()[i] <= this.m_score; i++)
            {
                this.TrackReward(i, false, this.m_seasonEndRewards);

                if (this.m_premium)
                {
                    this.TrackReward(i, true, this.m_seasonEndRewardsPremium);
                }
            }
        }

        private void TrackReward(int tier, bool premium, LogicArrayList<LogicDataSlot> rewards)
        {
            LogicDataSlot reward = this.GetReward(tier, premium);

            if (reward != null && reward.GetData().GetDataType() != LogicDataType.VARIABLE && !this.HasClaimedReward(tier, premium))
            {
                rewards.Add(reward.Clone());
            }
        }

        private void AutoClaimRedundantRewards(LogicDataSlot reward)
        {
            for (int i = 0; i < this.m_season.GetTierScores().Size() && this.m_season.GetTierScores()[i] <= this.m_score; i++)
            {
                this.AutoClaimRedundantReward(i, false, reward);

                if (this.m_premium)
                {
                    this.AutoClaimRedundantReward(i, true, reward);
                }
            }
        }

        private void AutoClaimRedundantReward(int tier, bool premium, LogicDataSlot reward)
        {
            LogicDataSlot tierReward = this.GetReward(tier, premium);

            if (tierReward != null && tierReward.GetData() == reward.GetData() && tierReward.GetCount() < reward.GetCount() && !this.HasClaimedReward(tier, premium))
            {
                this.GetClaimedRewards(premium).Add(tier);
            }
        }

        public void Tick()
        {
            if (this.m_level.GetState() != 1 || this.m_season == null)
            {
                return;
            }

            int timestamp = this.GetCurrentTime();

            if (!(this.m_season.GetSeasonType() == LogicBattlePassSeason.TYPE_BATTLE_PASS
                    ? this.m_season.IsActive(timestamp)
                    : this.m_season.IsActiveForPlayer(timestamp, this.m_avatar.GetTownHallLevel())))
            {
                this.EndSeason();
                return;
            }

            if (!this.m_finishedTasksChecked)
            {
                for (int i = 0; i < this.m_tasks.Size(); i++)
                {
                    if (this.GetTaskVariable(this.m_tasks[i]) == this.m_tasks[i].GetTask().GetQuantity())
                    {
                        this.CreditFinishedTask(this.m_tasks[i]);
                    }
                }

                this.m_finishedTasksChecked = true;
            }

            if (this.m_dailyGeneration < timestamp)
            {
                this.ResetDailyTaskProgress();
                this.m_dailyGeneration = this.m_dailyGeneration % LogicBattlePassManager.DAY + timestamp / LogicBattlePassManager.DAY * LogicBattlePassManager.DAY;

                if (this.m_dailyGeneration < timestamp)
                {
                    this.m_dailyGeneration += LogicBattlePassManager.DAY;
                }
            }

            int maxActiveTaskSet = this.GetMaxActiveTaskSet(timestamp);

            if (this.m_maxActiveTaskSet < maxActiveTaskSet)
            {
                this.AddSeasonalTasks(this.m_maxActiveTaskSet + 1, maxActiveTaskSet);
                this.m_maxActiveTaskSet = maxActiveTaskSet;
                this.m_level.GetActionsTracker().RefreshStatus();
            }

            if (this.m_seasonEndDelay >= 1)
            {
                this.m_seasonEndDelay -= 64;

                if (this.m_seasonEndDelay <= 0)
                {
                    this.EndSeason();
                    this.m_seasonEndDelay = 0;
                }
            }
        }

        public void LoadingFinished(LogicClientAvatar avatar, LogicCalendar calendar, int state, int timestamp)
        {
            this.m_avatar = avatar;
            this.m_calendar = calendar;

            int seasonId = avatar.GetVariableById(LogicBattlePassManager.SEASON_VARIABLE);

            if (seasonId == 0)
            {
                return;
            }

            this.m_season = this.FindSeasonById(seasonId);

            if (state == 1 && this.HasSeasonBeenRemoved(seasonId))
            {
                this.InitSeasonStartLevels();
                this.EndSeason();
                return;
            }

            if (this.m_season != null && this.m_season.IsActive(timestamp))
            {
                if (state == 1)
                {
                    if (this.m_season.GetSeasonType() == LogicBattlePassSeason.TYPE_REENGAGEMENT && this.m_season.GetTierScores().Size() == this.m_freeRewards.Size())
                    {
                        this.EndSeason();
                        return;
                    }

                    this.m_seasonEnd = this.m_season.GetEndTime();
                    this.m_seasonType = this.m_season.GetSeasonType();
                    this.m_seasonMaxTownHallLevel = this.m_season.GetMaximumTownHall();
                    this.CheckCosmeticRewardsCorrectlyEarned(false);
                    this.CheckCosmeticRewardsCorrectlyEarned(true);
                    this.TrackRewardsNeedingAutoClaimAtSeasonEnd();
                }

                this.InitialiseTasks(timestamp);
                this.RefreshBankCapacity();
            }
            else if (state == 1 && (this.m_seasonEnd < timestamp || this.HasOutgrownSeason()))
            {
                this.EndSeason();
            }

            if (state == 1 && this.m_season != null)
            {
                this.InitSeasonStartLevels();
            }
        }

        private void InitSeasonStartLevels()
        {
            if (this.m_seasonStartTownHallLevel == 0)
            {
                this.m_seasonStartTownHallLevel = this.m_avatar.GetTownHallLevel();
            }

            if (this.m_seasonStartBuilderHallLevel == 0)
            {
                this.m_seasonStartBuilderHallLevel = this.m_avatar.GetVillage2TownHallLevel();
            }
        }

        private bool HasSeasonBeenRemoved(int seasonId)
        {
            if (this.m_season == null && GlobalID.GetClassID(seasonId) == (int) LogicDataType.STARTER_PASS + 1 &&
                GlobalID.GetInstanceID(seasonId) >= LogicDataTables.GetTable(LogicDataType.STARTER_PASS).GetItemCount())
            {
                return true;
            }

            int seasonType = this.m_season != null ? this.m_season.GetSeasonType() : this.m_seasonType;
            return seasonType == LogicBattlePassSeason.TYPE_STARTER_PASS && this.IsStarterPassDisabled();
        }

        private bool HasOutgrownSeason()
        {
            return (this.m_seasonType == LogicBattlePassSeason.TYPE_STARTER_PASS || this.m_seasonType == LogicBattlePassSeason.TYPE_REENGAGEMENT) &&
                   this.m_seasonMaxTownHallLevel >= 1 && this.m_seasonMaxTownHallLevel < this.m_avatar.GetTownHallLevel();
        }

        public LogicBattlePassSeason FindSeasonById(int id)
        {
            LogicBattlePassSeason reengagementSeason = this.m_avatar.GetReengagementChallengesSeason();

            if (reengagementSeason != null && reengagementSeason.GetId() == id)
            {
                return reengagementSeason;
            }

            return LogicDataTables.GetDataById(id) is LogicBattlePassSeasonData seasonData
                ? seasonData.GetSeason()
                : (this.m_level.GetCalendar().GetCalendarEventById(id) as LogicCalendarEventBattlePassSeason)?.GetSeason();
        }

        public static LogicBattlePassSeason FindStartableSeason(LogicLevel level)
        {
            LogicArrayList<LogicCalendarEvent> events = level.GetCalendar().GetActiveCalendarEvents();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.STARTER_PASS);
            int timestamp = level.GetGameMode().GetCurrentTime();
            int townHallLevel = level.GetPlayerAvatar().GetTownHallLevel();

            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicCalendarEventBattlePassSeason calendarEvent && calendarEvent.GetSeason().IsActiveForPlayer(timestamp, townHallLevel))
                {
                    return calendarEvent.GetSeason();
                }
            }

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBattlePassSeason season = ((LogicBattlePassSeasonData) table.GetItemAt(i)).GetSeason();

                if (season.IsActiveForPlayer(timestamp, townHallLevel))
                {
                    return season;
                }
            }

            return null;
        }

        private void CheckCosmeticRewardsCorrectlyEarned(bool premium)
        {
            LogicArrayList<int> claimedRewards = this.GetClaimedRewards(premium);

            for (int i = 0; i < claimedRewards.Size(); i++)
            {
                LogicDataSlot reward = claimedRewards[i] < this.m_season.GetTierScores().Size() ? this.GetReward(claimedRewards[i], premium) : null;

                if (reward != null && !this.HasCosmeticReward(reward.GetData()))
                {
                    this.DeliverReward(reward, 0, premium);
                }
            }
        }

        private bool HasCosmeticReward(LogicData data)
        {
            switch (data.GetDataType())
            {
                case LogicDataType.DECO:
                    return this.m_level.GetPurchasedDecoCountPerData((LogicDecoData) data, ((LogicDecoData) data).GetVillageType()) > 0;
                case LogicDataType.SKIN:
                    return this.m_level.HasSkin((LogicSkinData) data);
                case LogicDataType.VILLAGE_BACKGROUND:
                    return this.m_level.HasVillageBackground((LogicVillageBackgroundData) data, false);
                case LogicDataType.BUILDING_PART:
                    return this.m_avatar.IsBuildingPartOwned((LogicBuildingPartData) data);
                default:
                    return true;
            }
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_premium = jsonObject.Get("premium") != null;
            this.m_score = LogicJSONHelper.GetInt(jsonObject, "score", 0);
            this.m_lastSeenScore = LogicJSONHelper.GetInt(jsonObject, "lastSeenScore", 0);
            this.m_seasonEnd = LogicJSONHelper.GetInt(jsonObject, "seasonEnd", 0);
            this.m_seasonType = LogicJSONHelper.GetInt(jsonObject, "seasonType", -1);
            this.m_dailyGeneration = LogicJSONHelper.GetInt(jsonObject, "daily_gen", 0);
            this.m_seenSeasonStart = LogicJSONHelper.GetBool(jsonObject, "seen_season_start");
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("free_rewards"), this.m_freeRewards);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("premium_rewards"), this.m_premiumRewards);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("season_end_rewards"), this.m_seasonEndRewards);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("season_end_rewards_premium"), this.m_seasonEndRewardsPremium);
            this.m_seasonStartTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "seasonStartTH", 0);
            this.m_seasonStartBuilderHallLevel = LogicJSONHelper.GetInt(jsonObject, "seasonStartBH", 0);
            this.m_seasonMaxTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "maxTH", 0);
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("lpeTypeMap"), this.m_lpeTypeMap);

            if (!this.m_lpeTypeMap.ContainsKey(LogicBattlePassSeason.TYPE_BATTLE_PASS))
            {
                this.m_lpeTypeMap[LogicBattlePassSeason.TYPE_BATTLE_PASS] = LogicJSONHelper.GetInt(jsonObject, "lastPremiumEnded", 0);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_premium)
            {
                jsonObject.Put("premium", new LogicJSONBoolean(true));
            }

            if (this.m_score != 0)
            {
                jsonObject.Put("score", new LogicJSONNumber(this.m_score));
            }

            if (this.m_lastSeenScore != 0)
            {
                jsonObject.Put("lastSeenScore", new LogicJSONNumber(this.m_lastSeenScore));
            }

            if (this.m_seasonEnd != 0)
            {
                jsonObject.Put("seasonEnd", new LogicJSONNumber(this.m_seasonEnd));
            }

            if (this.m_seasonType != -1)
            {
                jsonObject.Put("seasonType", new LogicJSONNumber(this.m_seasonType));
            }

            if (this.m_dailyGeneration != 0)
            {
                jsonObject.Put("daily_gen", new LogicJSONNumber(this.m_dailyGeneration));
            }

            if (this.m_seenSeasonStart)
            {
                jsonObject.Put("seen_season_start", new LogicJSONBoolean(true));
            }

            if (this.m_seasonMaxTownHallLevel >= 1)
            {
                jsonObject.Put("maxTH", new LogicJSONNumber(this.m_seasonMaxTownHallLevel));
            }

            jsonObject.Put("free_rewards", LogicJSONHelper.CreateJSONArray(this.m_freeRewards));
            jsonObject.Put("premium_rewards", LogicJSONHelper.CreateJSONArray(this.m_premiumRewards));

            if (this.m_seasonEndRewards.Size() > 0)
            {
                jsonObject.Put("season_end_rewards", LogicDataSlot.WriteToJSON(this.m_seasonEndRewards, false));
            }

            if (this.m_seasonEndRewardsPremium.Size() > 0)
            {
                jsonObject.Put("season_end_rewards_premium", LogicDataSlot.WriteToJSON(this.m_seasonEndRewardsPremium, false));
            }

            jsonObject.Put("seasonStartTH", new LogicJSONNumber(this.m_seasonStartTownHallLevel));
            jsonObject.Put("seasonStartBH", new LogicJSONNumber(this.m_seasonStartBuilderHallLevel));

            if (this.m_lpeTypeMap.Count > 0)
            {
                jsonObject.Put("lpeTypeMap", LogicJSONHelper.CreateJSONFromMap(this.m_lpeTypeMap));
            }

            return jsonObject;
        }
    }
}
