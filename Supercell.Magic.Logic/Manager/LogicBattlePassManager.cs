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

    /// <summary>v17.360.13 LogicBattlePassManager: the season challenges and the rewards that the player claimed.</summary>
    public class LogicBattlePassManager
    {
        private const int DAY = 86400;
        private const int WEEK = 7 * LogicBattlePassManager.DAY;

        private const int DAILY_TASK_COUNT = 3;
        private const int DAILY_TASK_VARIABLE = 41;
        private const int SEASON_VARIABLE = 33;
        private const int SEASON_BANK_VARIABLE = 39;
        private const int BUILDER_SEASON_BANK_VARIABLE = 122;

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

        private bool m_value50;
        private int m_value108;
        private int m_value160;
        private int m_value164;
        private int m_value168;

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

        // v17.360.13 LogicBattlePassManager::DEBUG_disable (0x100789710).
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
            return this.m_season != null ? this.m_season.Id : -1;
        }

        public bool ShouldShowPremiumSeasonPurchase()
        {
            if (this.m_season == null || !this.m_season.SeasonFlag136)
                return false;

            int hours = LogicDataTables.GetClientGlobalByName("BP_PREMIUM_PASS_SALE_HIDDEN_HOURS_EARLIER", null).GetNumberValue();
            return this.m_season.Type == LogicBattlePassSeason.TYPE_STARTER_PASS || this.m_season.EndTime - this.GetCurrentTime() > 3600 * hours;
        }

        public bool HasPremiumSeasonAccess()
        {
            return this.m_premium;
        }

        public int GetScore()
        {
            return this.m_score;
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

        /// <summary>The type of the season that the server saw last.</summary>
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
                   this.m_avatar.GetVariableById(LogicBattlePassManager.SEASON_VARIABLE) == 0 &&
                   season.IsActiveForPlayer(this.GetCurrentTime(), this.m_avatar.GetTownHallLevel());
        }

        public void StartSeason(LogicBattlePassSeason season, int timestamp)
        {
            this.EndSeason();

            this.m_season = season;
            this.m_seasonEnd = season.EndTime;
            this.m_seasonType = season.Type;
            this.m_seenSeasonStart = false;
            this.m_seasonStartTownHallLevel = this.m_avatar.GetTownHallLevel();
            this.m_seasonStartBuilderHallLevel = this.m_avatar.GetVillage2TownHallLevel();

            this.m_avatar.SetVariableById(LogicBattlePassManager.SEASON_VARIABLE, season.Id);
            this.m_avatar.SetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE, season.SeasonValue140);
            this.m_avatar.SetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE, season.SeasonValue144);
            this.m_avatar.SetVariableById(124, 1);
            this.m_avatar.SetVariableById(125, 1);

            this.RefreshBankCapacity();
            this.m_dailyGeneration = timestamp;
            this.InitialiseTasks(timestamp);
            this.m_level.GetOfferManager().RefreshStatus();
            this.AddLateStartScore(timestamp);
        }

        /// <summary>A player who came back starts a season that is nearly over with a part of its score.</summary>
        private void AddLateStartScore(int timestamp)
        {
            LogicReengagementManager reengagementManager = this.m_level.GetReengagementManager();

            if (!reengagementManager.GetValue113() || this.m_season.Type != LogicBattlePassSeason.TYPE_BATTLE_PASS)
            {
                return;
            }

            int maxDays = reengagementManager.GetValue120();
            int minDays = reengagementManager.GetValue124();
            int minPercentage = reengagementManager.GetValue128();
            int maxPercentage = reengagementManager.GetValue132();
            int days = (this.m_seasonEnd - timestamp) / LogicBattlePassManager.DAY;

            if (maxDays >= days && maxPercentage >= minPercentage && maxPercentage >= 1)
            {
                int percentage = maxPercentage;

                if (days > minDays)
                {
                    percentage = maxDays > days ? (maxDays - days) * (maxPercentage - minPercentage) / (maxDays - minDays) + minPercentage : minPercentage;
                }

                int score = 10 * ((percentage * this.m_season.TierScores[this.m_season.TierScores.Size() - 1] / 100 - this.m_score) / 10);

                if (score >= 1)
                {
                    this.AddScore(score);
                    reengagementManager.SetValue114(true);
                }
            }

            reengagementManager.SetValue113(false);
        }

        public void EndSeason()
        {
            if (this.m_season != null && this.m_season.Type != LogicBattlePassSeason.TYPE_BATTLE_PASS)
            {
                int tierCount = this.m_season.TierScores.Size();

                // A pass without a fixed end gives all its rewards when it ends.
                if (tierCount >= 1 && this.m_score < this.m_season.TierScores[tierCount - 1])
                {
                    this.m_score = this.m_season.TierScores[tierCount - 1];
                    this.TrackRewardsNeedingAutoClaimAtSeasonEnd();
                }

                if (this.m_season.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT)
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

            LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllPassPerkData();

            for (int i = 0; i < perks.Size(); i++)
            {
                this.m_avatar.SetVariable(perks[i], 0);
            }

            this.ResetDailyTaskProgress();

            LogicArrayList<LogicVariableData> taskVariables = LogicVariableData.GetAllSeasonalPassTaskData();

            for (int i = 0; i < taskVariables.Size(); i++)
            {
                this.ResetTaskProgress(taskVariables[i].GetId());
            }

            this.m_tasks.Clear();
            this.m_value160 = 0;
            this.m_value164 = 0;
            this.m_avatar.SetVariableById(LogicBattlePassManager.SEASON_VARIABLE, 0);

            if (hasRewards || this.m_avatar.GetResourceCount(LogicDataTables.GetBankedGoldData()) != 0 ||
                this.m_avatar.GetResourceCount(LogicDataTables.GetBankedElixirData()) != 0 || this.m_avatar.GetResourceCount(LogicDataTables.GetBankedDarkElixirData()) != 0 ||
                this.m_avatar.GetResourceCount(LogicDataTables.GetBankedGold2Data()) != 0 || this.m_avatar.GetResourceCount(LogicDataTables.GetBankedElixir2Data()) != 0)
            {
                this.m_avatar.RedeemBankedCurrencies();
            }

            this.m_level.GetOfferManager().RefreshStatus();
        }

        /// <summary>The size of the season bank follows the perks of the pass.</summary>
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
            this.m_value160 = 0;
            this.m_value164 = 0;

            if (this.m_season.OffersDailyTasks())
            {
                LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PASS_TASK);

                for (int i = 0; i < LogicBattlePassManager.DAILY_TASK_COUNT; i++)
                {
                    this.AddTask((LogicTaskData) table.GetItemAt(i), true);
                }
            }

            this.m_value108 = this.GetMaxActiveTaskSet(timestamp);
            this.AddSeasonalTasks(0, this.m_value108);
            this.m_level.GetActionsTracker().RefreshStatus();
        }

        /// <summary>A battle pass opens its tasks week by week, a starter pass with the town hall, the pass of a returning player day by day.</summary>
        public int GetMaxActiveTaskSet(int timestamp)
        {
            int index;

            switch (this.m_season.Type)
            {
                case LogicBattlePassSeason.TYPE_BATTLE_PASS:
                    index = (timestamp - this.m_season.StartTime) / LogicBattlePassManager.WEEK;
                    break;
                case LogicBattlePassSeason.TYPE_STARTER_PASS:
                    index = this.m_avatar.GetTownHallLevel() - this.m_season.MinimumTownHall;
                    break;
                case LogicBattlePassSeason.TYPE_REENGAGEMENT:
                    index = (timestamp - this.m_season.StartTime) / LogicBattlePassManager.DAY;
                    break;
                default:
                    Debugger.Error("Unknown season type");
                    return 0;
            }

            return LogicMath.Min(index, this.m_season.TaskSets.Size() - 1);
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
                ? LogicBattlePassManager.DAILY_TASK_VARIABLE + this.m_value160++
                : LogicVariableData.GetAllSeasonalPassTaskData()[this.m_value164++].GetId();
            LogicTask task = LogicTaskGenerator.CreateTaskFromData(data);
            LogicTaskProgress taskProgress = new LogicTaskProgress();
            int scoreIndex = this.m_season.OverriddenScoreTasks.IndexOf(data);

            if (scoreIndex != -1)
            {
                task.Points = this.m_season.OverriddenTaskScores[scoreIndex];
            }

            taskProgress.InitWithTask(task);
            taskProgress.SetProgress(LogicMath.Min(this.m_avatar.GetVariableById(variableId), task.Quantity));
            taskProgress.SetExpirationTime(this.m_season.EndTime);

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
            int townHallLevel = this.m_season.TownHall > 0 ? this.m_season.TownHall : this.m_avatar.GetTownHallLevel();
            int builderHallLevel = this.m_season.BuilderHall > 0 ? this.m_season.BuilderHall : this.m_avatar.GetVillage2TownHallLevel();

            return (data.GetMinTownHallLevel() == -1 || data.GetMinTownHallLevel() <= townHallLevel) &&
                   (data.GetMaxTownHallLevel() == -1 || data.GetMaxTownHallLevel() >= townHallLevel) &&
                   (data.GetMinBuilderHallLevel() == -1 || data.GetMinBuilderHallLevel() <= builderHallLevel) &&
                   (data.GetMaxBuilderHallLevel() == -1 || data.GetMaxBuilderHallLevel() >= builderHallLevel);
        }

        /// <summary>Prefers a task of the group whose target is new, then one that is not used yet, and always chooses the same one for a player.</summary>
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
            random.SetIteratedRandomSeed(this.m_season.StartTime + this.m_avatar.GetId().GetLowerInt());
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

        /// <summary>Whether the season already has this task, or another one with the same target.</summary>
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

            for (int i = this.m_value108; i < this.m_season.TaskSets.Size(); i++)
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

        /// <param name="id">The id of the variable that stores the progress.</param>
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

        /// <summary>Whether the season first wants another task that is still open.</summary>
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

        /// <summary>Stores the new progress. The next tick looks whether the task is done.</summary>
        public void OnProgressChanged(LogicTaskInfo taskInfo)
        {
            this.m_avatar.SetVariableById(taskInfo.GetId(), taskInfo.GetTaskProgress().GetProgress());
            this.m_value50 = false;
        }

        public bool IsTaskCompletionUnseen(LogicTaskInfo taskInfo)
        {
            return this.GetTaskVariable(taskInfo) == taskInfo.GetTask().Quantity + 1;
        }

        public bool IsTaskCompletionSeen(LogicTaskInfo taskInfo)
        {
            return this.GetTaskVariable(taskInfo) >= taskInfo.GetTask().Quantity + 2;
        }

        public void MarkTaskCompletionSeen(LogicTaskInfo taskInfo)
        {
            this.m_avatar.SetVariableById(taskInfo.GetId(), taskInfo.GetTask().Quantity + 2);
        }

        private void CreditFinishedTask(LogicTaskInfo taskInfo)
        {
            LogicTask task = taskInfo.GetTask();

            this.AddScore(task.Points);
            this.m_avatar.SetVariableById(taskInfo.GetId(), task.Quantity + 1);
            this.m_level.GetActionsTracker().EarnedSeasonChallengePoints(task.Points);
            this.m_level.GetActionsTracker().RefreshStatus();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                if (this.m_season.GetPrequisite(this.m_tasks[i].GetTask().GetTaskData()) == task.GetTaskData())
                {
                    this.EnsureTaskCompletable(this.m_tasks[i]);
                }
            }
        }

        /// <summary>Gives the progress that a nearly finished home can not make any more.</summary>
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

        /// <summary>The upgrades that are left. Only a starter pass looks at the current town hall, the others at the last one of the game.</summary>
        private int GetMaximumTaskProgressRemaining(LogicTaskInfo taskInfo)
        {
            UsedHallLevel usedHallLevel = this.m_season.Type != LogicBattlePassSeason.TYPE_STARTER_PASS ? UsedHallLevel.MAX : UsedHallLevel.HOME;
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

        /// <returns>The score of the next tier, or -1 after the last one.</returns>
        public int GetNextTierScore()
        {
            LogicArrayList<int> tierScores = this.m_season.TierScores;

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

        /// <summary>Whether the player also paid for the season before this one.</summary>
        public bool EligibleForPremiumRepurchaseReward()
        {
            if (this.m_season == null)
            {
                return false;
            }

            this.m_lpeTypeMap.TryGetValue(this.m_season.Type, out int lastPremiumEnd);

            return this.m_season.StartTime - lastPremiumEnd < LogicBattlePassManager.DAY * LogicDataTables.GetGlobals().GetBattlePassRepurchaseRewardMaxDaysAfterLast();
        }

        internal void SetLastPremiumEndedForActiveSeason(int timestamp)
        {
            this.m_lpeTypeMap[this.m_season != null ? this.m_season.Type : this.m_seasonType] = timestamp;
        }

        private LogicArrayList<LogicDataSlot> GetTierRewards(bool premium)
        {
            return premium ? this.m_season.PremiumTierRewards : this.m_season.FreeTierRewards;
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
            return (!premium || this.m_premium) && this.m_season.TierScores[tier] <= this.m_score;
        }

        public bool CanClaimReward(int tier, bool premium, bool alternative)
        {
            return !this.HasClaimedReward(tier, premium) && this.HasUnlockedReward(tier, premium) && this.GetReward(tier, premium) != null &&
                   this.IsRewardClaimable(this.GetReward(tier, premium), alternative);
        }

        /// <param name="alternative">Takes gems for the part that does not fit. A starter pass does not offer it.</param>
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
            return (this.m_season == null || this.m_season.Type != LogicBattlePassSeason.TYPE_STARTER_PASS) &&
                   (data.GetDataType() == LogicDataType.BOOSTER || data.GetDataType() == LogicDataType.RESOURCE);
        }

        /// <summary>The Builder Base needs its second hall before it can store something.</summary>
        private bool CanStoreResource(LogicResourceData data)
        {
            return data.GetVillageType() != 1 || this.m_avatar.GetVillage2TownHallLevel() >= 1;
        }

        /// <summary>The part of a reward that the town hall of the start of the season gets, in percent.</summary>
        private int GetRewardScaleFactor(LogicData data)
        {
            if (this.m_season == null || !this.m_season.SeasonFlag200 || !(data is LogicResourceData resourceData) || resourceData.IsPremiumCurrency() ||
                resourceData.IsUncapped() || resourceData.IsCapitalResource())
            {
                return 100;
            }

            return resourceData.GetVillageType() == 1
                ? LogicDataTables.GetTownHallLevel(this.m_seasonStartBuilderHallLevel).GetResourceScalingPercentage2()
                : LogicDataTables.GetTownHallLevel(this.m_seasonStartTownHallLevel).GetResourceScalingPercentage();
        }

        private int GetScaledCount(LogicDataSlot reward)
        {
            return this.GetRewardScaleFactor(reward.GetData()) * reward.GetCount() / 100;
        }

        /// <summary>The part of a reward that the player has room for.</summary>
        private int GetFittingCount(LogicDataSlot reward)
        {
            if (reward.GetData() is LogicBoosterData boosterData)
            {
                return LogicMath.Max(LogicMath.Min(boosterData.GetMaxItems() - this.m_avatar.GetBoosterCount(boosterData), reward.GetCount()), 0);
            }

            if (reward.GetData() is LogicResourceData resourceData)
            {
                if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
                {
                    return reward.GetCount();
                }

                return this.CanStoreResource(resourceData) ? LogicMath.Max(this.m_avatar.GetUnusedResourceCap(resourceData), 0) : 0;
            }

            return 0;
        }

        /// <summary>The gems for a part of a reward: a fixed price per booster, or the part of the price of all the resources.</summary>
        private static int GetAlternativeDiamonds(LogicData data, int count, int totalCount)
        {
            switch (data.GetDataType())
            {
                case LogicDataType.BOOSTER:
                    return ((LogicBoosterData) data).GetDiamondValue() * count;
                case LogicDataType.RESOURCE:
                    // Native divides by 0 without an error, which gives 0.
                    int percentage = totalCount != 0 ? 100 * count / totalCount : 0;
                    return LogicMath.Max(LogicDataTables.GetGlobals().GetBattlePassResourceRewardAltGems() * percentage / 100, 1);
                default:
                    return 0;
            }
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
                int fittingCount = this.GetFittingCount(reward);

                if (fittingCount >= 1)
                {
                    this.DeliverReward(reward, fittingCount, premium);
                }

                this.AddDiamonds(LogicBattlePassManager.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count), premium);
            }

            this.GetClaimedRewards(premium).Add(tier);
            this.TrackRewardsNeedingAutoClaimAtSeasonEnd();

            if (this.m_season.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT && this.m_season.TierScores.Size() == this.m_freeRewards.Size())
            {
                this.m_value168 = LogicBattlePassManager.END_DELAY;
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

        /// <param name="count">0 for the whole reward.</param>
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
                    LogicCalendarEvent calendarEvent = this.m_season?.Event;

                    this.m_level.GetRewardBoxManager().GiveBox(data.GetName(), count, calendarEvent != null ? calendarEvent.GetId() : 0,
                                                               calendarEvent != null ? calendarEvent.GetVariantId() : 0, 0, LogicBattlePassManager.REWARD_BOX_SOURCE);
                    break;
                default:
                    Debugger.Warning("LogicBattlePassManager::deliverReward unhandled reward type " + (int) data.GetDataType());
                    break;
            }
        }

        /// <summary>Gives a reward at the end of the season, with gems for the part that does not fit.</summary>
        /// <returns>True when the player got something.</returns>
        private bool AddAutoClaimReward(LogicDataSlot reward, bool premium)
        {
            int count = this.GetScaledCount(reward);

            if (this.HasGemAlternative(reward.GetData()))
            {
                int fittingCount = this.GetFittingCount(reward);

                if (count > fittingCount)
                {
                    this.DeliverReward(
                        new LogicDataSlot(LogicDataTables.GetDiamondsData(), LogicBattlePassManager.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count)), 0, premium);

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

        /// <summary>Keeps the open rewards in the save, because the season is gone from the calendar when it ends.</summary>
        private void TrackRewardsNeedingAutoClaimAtSeasonEnd()
        {
            this.m_seasonEndRewards.Clear();
            this.m_seasonEndRewardsPremium.Clear();

            for (int i = 0; i < this.m_season.TierScores.Size() && this.m_season.TierScores[i] <= this.m_score; i++)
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

        /// <summary>A bigger perk makes the smaller ones of the season worthless.</summary>
        private void AutoClaimRedundantRewards(LogicDataSlot reward)
        {
            for (int i = 0; i < this.m_season.TierScores.Size() && this.m_season.TierScores[i] <= this.m_score; i++)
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

            if (!(this.m_season.Type == LogicBattlePassSeason.TYPE_BATTLE_PASS
                    ? this.m_season.IsActive(timestamp)
                    : this.m_season.IsActiveForPlayer(timestamp, this.m_avatar.GetTownHallLevel())))
            {
                this.EndSeason();
                return;
            }

            if (!this.m_value50)
            {
                for (int i = 0; i < this.m_tasks.Size(); i++)
                {
                    if (this.GetTaskVariable(this.m_tasks[i]) == this.m_tasks[i].GetTask().Quantity)
                    {
                        this.CreditFinishedTask(this.m_tasks[i]);
                    }
                }

                this.m_value50 = true;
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

            if (this.m_value108 < maxActiveTaskSet)
            {
                this.AddSeasonalTasks(this.m_value108 + 1, maxActiveTaskSet);
                this.m_value108 = maxActiveTaskSet;
                this.m_level.GetActionsTracker().RefreshStatus();
            }

            if (this.m_value168 >= 1)
            {
                this.m_value168 -= 64;

                if (this.m_value168 <= 0)
                {
                    this.EndSeason();
                    this.m_value168 = 0;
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

            if (this.m_season != null && this.m_season.IsActive(timestamp))
            {
                if (state == 1)
                {
                    if (this.m_season.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT && this.m_season.TierScores.Size() == this.m_freeRewards.Size())
                    {
                        this.EndSeason();
                        return;
                    }

                    this.m_seasonEnd = this.m_season.EndTime;
                    this.m_seasonType = this.m_season.Type;
                    this.CheckActivePerksMatchEvent();
                    this.CheckCosmeticRewardsCorrectlyEarned(false);
                    this.CheckCosmeticRewardsCorrectlyEarned(true);
                    this.TrackRewardsNeedingAutoClaimAtSeasonEnd();
                }

                this.InitialiseTasks(timestamp);
                this.RefreshBankCapacity();
            }
            else if (state == 1 && this.m_seasonEnd < timestamp)
            {
                this.EndSeason();
            }

            if (state == 1 && this.m_season != null)
            {
                if (this.m_seasonStartTownHallLevel == 0)
                {
                    this.m_seasonStartTownHallLevel = avatar.GetTownHallLevel();
                }

                if (this.m_seasonStartBuilderHallLevel == 0)
                {
                    this.m_seasonStartBuilderHallLevel = avatar.GetVillage2TownHallLevel();
                }
            }
        }

        public LogicBattlePassSeason FindSeasonById(int id)
        {
            LogicBattlePassSeason reengagementSeason = this.m_avatar.GetReengagementChallengesSeason();

            if (reengagementSeason != null && reengagementSeason.Id == id)
            {
                return reengagementSeason;
            }

            return LogicDataTables.GetDataById(id) is LogicBattlePassSeasonData seasonData
                ? seasonData.GetSeason()
                : (this.m_level.GetCalendar().GetCalendarEventById(id) as LogicCalendarEventBattlePassSeason)?.GetSeason();
        }

        /// <summary>The season that a player can start now: one of the calendar, or a pass that comes with the game.</summary>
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

        /// <summary>The perks are worth what the claimed rewards of the season say today.</summary>
        private void CheckActivePerksMatchEvent()
        {
            LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllPassPerkData();

            for (int i = 0; i < perks.Size(); i++)
            {
                int value;

                switch (perks[i].GetId())
                {
                    case LogicBattlePassManager.SEASON_BANK_VARIABLE:
                        value = this.m_season.SeasonValue140;
                        break;
                    case LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE:
                        value = this.m_season.SeasonValue144;
                        break;
                    case 124:
                    case 125:
                        value = perks[i].GetDefaultValue();
                        break;
                    default:
                        value = 0;
                        break;
                }

                value = LogicMath.Max(value, LogicMath.Max(this.GetClaimedPerkValue(perks[i], false), this.GetClaimedPerkValue(perks[i], true)));

                if (this.m_avatar.GetVariable(perks[i]) != value)
                {
                    this.m_avatar.SetVariable(perks[i], value);
                }
            }
        }

        private int GetClaimedPerkValue(LogicVariableData data, bool premium)
        {
            int value = 0;

            for (int i = 0; i < this.m_season.TierScores.Size(); i++)
            {
                LogicDataSlot reward = this.GetReward(i, premium);

                if (reward != null && reward.GetData() == data && this.HasClaimedReward(i, premium))
                {
                    value = LogicMath.Max(value, reward.GetCount());
                }
            }

            return value;
        }

        /// <summary>Gives a cosmetic reward again when the player claimed it and does not have it.</summary>
        private void CheckCosmeticRewardsCorrectlyEarned(bool premium)
        {
            LogicArrayList<int> claimedRewards = this.GetClaimedRewards(premium);

            for (int i = 0; i < claimedRewards.Size(); i++)
            {
                LogicDataSlot reward = claimedRewards[i] < this.m_season.TierScores.Size() ? this.GetReward(claimedRewards[i], premium) : null;

                if (reward != null && !this.HasCosmeticReward(reward.GetData()))
                {
                    this.DeliverReward(reward, 0, premium);
                }
            }
        }

        /// <returns>True also for a reward that is not cosmetic.</returns>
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
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("lpeTypeMap"), this.m_lpeTypeMap);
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
