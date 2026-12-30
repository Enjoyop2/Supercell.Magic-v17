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

namespace Supercell.Magic.Logic.Manager
{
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

		private bool b_premium;
		private int i_score;
		private int i_lastSeenScore;
		private int i_seasonEnd;
		private int m_seasonType = -1;
		private int i_dailyGeneration;
		private bool b_seenSeasonStart;
		private int i_seasonStartTownHallLevel;
		private int i_seasonStartBuilderHallLevel;

		private bool b_value50;
		private int i_value108;
		private int i_value160;
		private int i_value164;
		private int i_value168;

		private readonly LogicArrayList<LogicTaskInfo> m_tasks = new LogicArrayList<LogicTaskInfo>();
		private readonly LogicArrayList<int> m_freeRewards = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_premiumRewards = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicDataSlot> m_seasonEndRewards = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_seasonEndRewardsPremium = new LogicArrayList<LogicDataSlot>();
		private readonly Dictionary<int, int> m_lpeTypeMap = new Dictionary<int, int>();

		public LogicBattlePassManager(LogicLevel level)
		{
			m_level = level;
		}

		// v17.360.13 LogicBattlePassManager::DEBUG_disable (0x100789710).
		public void DebugDisable()
		{
			m_calendar = null;
		}

		public LogicBattlePassSeason GetSeason()
		{
			return m_season;
		}

		public int GetActiveSeasonId()
		{
			return m_season != null ? m_season.Id : -1;
		}

		public bool ShouldShowPremiumSeasonPurchase()
		{
			if (m_season == null || !m_season.SeasonFlag136)
				return false;

			int hours = LogicDataTables.GetClientGlobalByName("BP_PREMIUM_PASS_SALE_HIDDEN_HOURS_EARLIER", null).GetNumberValue();
			return m_season.Type == LogicBattlePassSeason.TYPE_STARTER_PASS || m_season.EndTime - GetCurrentTime() > 3600 * hours;
		}

		public bool HasPremiumSeasonAccess()
		{
			return b_premium;
		}

		public int GetScore()
		{
			return i_score;
		}

		public int GetLastSeenScore()
		{
			return i_lastSeenScore;
		}

		public void SetLastSeenScore(int value)
		{
			i_lastSeenScore = value;
		}

		public bool HasSeenSeasonStart()
		{
			return b_seenSeasonStart;
		}

		public void SetSeenSeasonStart(bool value)
		{
			b_seenSeasonStart = value;
		}

		/// <summary>The type of the season that the server saw last.</summary>
		public void SetActiveSeasonType(int type)
		{
			if (type <= LogicBattlePassSeason.TYPE_REENGAGEMENT)
			{
				m_seasonType = type;
			}
		}

		public LogicArrayList<LogicTaskInfo> GetTasks()
		{
			return m_tasks;
		}

		private int GetCurrentTime()
		{
			return m_level.GetGameMode().GetCurrentTime();
		}

		public bool CanStartSeason(LogicBattlePassSeason season)
		{
			return m_calendar != null && m_level.GetState() == 1 && m_avatar != null &&
				   m_avatar.GetVariableById(LogicBattlePassManager.SEASON_VARIABLE) == 0 &&
				   season.IsActiveForPlayer(GetCurrentTime(), m_avatar.GetTownHallLevel());
		}

		public void StartSeason(LogicBattlePassSeason season, int timestamp)
		{
			EndSeason();

			m_season = season;
			i_seasonEnd = season.EndTime;
			m_seasonType = season.Type;
			b_seenSeasonStart = false;
			i_seasonStartTownHallLevel = m_avatar.GetTownHallLevel();
			i_seasonStartBuilderHallLevel = m_avatar.GetVillage2TownHallLevel();

			m_avatar.SetVariableById(LogicBattlePassManager.SEASON_VARIABLE, season.Id);
			m_avatar.SetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE, season.SeasonValue140);
			m_avatar.SetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE, season.SeasonValue144);
			m_avatar.SetVariableById(124, 1);
			m_avatar.SetVariableById(125, 1);

			RefreshBankCapacity();
			i_dailyGeneration = timestamp;
			InitialiseTasks(timestamp);
			m_level.GetOfferManager().RefreshStatus();
			AddLateStartScore(timestamp);
		}

		/// <summary>A player who came back starts a season that is nearly over with a part of its score.</summary>
		private void AddLateStartScore(int timestamp)
		{
			LogicReengagementManager reengagementManager = m_level.GetReengagementManager();

			if (!reengagementManager.GetValue113() || m_season.Type != LogicBattlePassSeason.TYPE_BATTLE_PASS)
			{
				return;
			}

			int maxDays = reengagementManager.GetValue120();
			int minDays = reengagementManager.GetValue124();
			int minPercentage = reengagementManager.GetValue128();
			int maxPercentage = reengagementManager.GetValue132();
			int days = (i_seasonEnd - timestamp) / LogicBattlePassManager.DAY;

			if (maxDays >= days && maxPercentage >= minPercentage && maxPercentage >= 1)
			{
				int percentage = maxPercentage;

				if (days > minDays)
				{
					percentage = maxDays > days ? (maxDays - days) * (maxPercentage - minPercentage) / (maxDays - minDays) + minPercentage : minPercentage;
				}

				int score = 10 * ((percentage * m_season.TierScores[m_season.TierScores.Size() - 1] / 100 - i_score) / 10);

				if (score >= 1)
				{
					AddScore(score);
					reengagementManager.SetValue114(true);
				}
			}

			reengagementManager.SetValue113(false);
		}

		public void EndSeason()
		{
			if (m_season != null && m_season.Type != LogicBattlePassSeason.TYPE_BATTLE_PASS)
			{
				int tierCount = m_season.TierScores.Size();

				// A pass without a fixed end gives all its rewards when it ends.
				if (tierCount >= 1 && i_score < m_season.TierScores[tierCount - 1])
				{
					i_score = m_season.TierScores[tierCount - 1];
					TrackRewardsNeedingAutoClaimAtSeasonEnd();
				}

				if (m_season.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT)
				{
					m_level.GetReengagementManager().FinishPart(LogicReengagementManager.PART_CHALLENGES);
				}
			}

			if (b_premium)
			{
				SetLastPremiumEndedForActiveSeason(i_seasonEnd);
			}

			m_season = null;
			i_seasonEnd = 0;
			m_seasonType = -1;
			b_premium = false;
			i_score = 0;
			i_lastSeenScore = 0;
			i_dailyGeneration = -1;
			m_freeRewards.Clear();
			m_premiumRewards.Clear();

			bool hasRewards = false;

			for (int i = 0; i < m_seasonEndRewards.Size(); i++)
			{
				hasRewards |= AddAutoClaimReward(m_seasonEndRewards[i], false);
			}

			for (int i = 0; i < m_seasonEndRewardsPremium.Size(); i++)
			{
				hasRewards |= AddAutoClaimReward(m_seasonEndRewardsPremium[i], true);
			}

			m_seasonEndRewards.Clear();
			m_seasonEndRewardsPremium.Clear();

			LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllPassPerkData();

			for (int i = 0; i < perks.Size(); i++)
			{
				m_avatar.SetVariable(perks[i], 0);
			}

			ResetDailyTaskProgress();

			LogicArrayList<LogicVariableData> taskVariables = LogicVariableData.GetAllSeasonalPassTaskData();

			for (int i = 0; i < taskVariables.Size(); i++)
			{
				ResetTaskProgress(taskVariables[i].GetId());
			}

			m_tasks.Clear();
			i_value160 = 0;
			i_value164 = 0;
			m_avatar.SetVariableById(LogicBattlePassManager.SEASON_VARIABLE, 0);

			if (hasRewards || m_avatar.GetResourceCount(LogicDataTables.GetBankedGoldData()) != 0 ||
				m_avatar.GetResourceCount(LogicDataTables.GetBankedElixirData()) != 0 || m_avatar.GetResourceCount(LogicDataTables.GetBankedDarkElixirData()) != 0 ||
				m_avatar.GetResourceCount(LogicDataTables.GetBankedGold2Data()) != 0 || m_avatar.GetResourceCount(LogicDataTables.GetBankedElixir2Data()) != 0)
			{
				m_avatar.RedeemBankedCurrencies();
			}

			m_level.GetOfferManager().RefreshStatus();
		}

		/// <summary>The size of the season bank follows the perks of the pass.</summary>
		public void RefreshBankCapacity()
		{
			int bankSize = m_avatar.GetVariableById(LogicBattlePassManager.SEASON_BANK_VARIABLE);
			int builderBankSize = m_avatar.GetVariableById(LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE);

			RefreshBankCapacity(LogicDataTables.GetBankedGoldData(), bankSize);
			RefreshBankCapacity(LogicDataTables.GetBankedElixirData(), bankSize);
			RefreshBankCapacity(LogicDataTables.GetBankedDarkElixirData(), bankSize);
			RefreshBankCapacity(LogicDataTables.GetBankedGold2Data(), builderBankSize);
			RefreshBankCapacity(LogicDataTables.GetBankedElixir2Data(), builderBankSize);
		}

		private void RefreshBankCapacity(LogicResourceData data, int perkAmount)
		{
			int capacity = LogicBattlePassManager.GetBankedResourceCapacityAtPerkAmount(data, perkAmount);

			if (m_avatar.GetResourceCap(data) != capacity)
			{
				m_avatar.SetResourceCap(data, capacity);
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
			m_tasks.Clear();
			i_value160 = 0;
			i_value164 = 0;

			if (m_season.OffersDailyTasks())
			{
				LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PASS_TASK);

				for (int i = 0; i < LogicBattlePassManager.DAILY_TASK_COUNT; i++)
				{
					AddTask((LogicTaskData)table.GetItemAt(i), true);
				}
			}

			i_value108 = GetMaxActiveTaskSet(timestamp);
			AddSeasonalTasks(0, i_value108);
			m_level.GetActionsTracker().RefreshStatus();
		}

		/// <summary>A battle pass opens its tasks week by week, a starter pass with the town hall, the pass of a returning player day by day.</summary>
		public int GetMaxActiveTaskSet(int timestamp)
		{
			int index;

			switch (m_season.Type)
			{
				case LogicBattlePassSeason.TYPE_BATTLE_PASS:
					index = (timestamp - m_season.StartTime) / LogicBattlePassManager.WEEK;
					break;
				case LogicBattlePassSeason.TYPE_STARTER_PASS:
					index = m_avatar.GetTownHallLevel() - m_season.MinimumTownHall;
					break;
				case LogicBattlePassSeason.TYPE_REENGAGEMENT:
					index = (timestamp - m_season.StartTime) / LogicBattlePassManager.DAY;
					break;
				default:
					Debugger.Error("Unknown season type");
					return 0;
			}

			return LogicMath.Min(index, m_season.TaskSets.Size() - 1);
		}

		private void AddSeasonalTasks(int from, int to)
		{
			for (int i = LogicMath.Max(from, 0); i <= to; i++)
			{
				LogicArrayList<LogicData> taskSet = m_season.GetTaskSet(i);

				for (int j = 0; j < taskSet.Size(); j++)
				{
					AddTask((LogicTaskData)taskSet[j], false);
				}
			}
		}

		private void AddTask(LogicTaskData data, bool daily)
		{
			data = ReplaceTaskFromGroupIfNeeded(data);

			int variableId = daily
				? LogicBattlePassManager.DAILY_TASK_VARIABLE + i_value160++
				: LogicVariableData.GetAllSeasonalPassTaskData()[i_value164++].GetId();
			LogicTask task = LogicTaskGenerator.CreateTaskFromData(data);
			LogicTaskProgress taskProgress = new LogicTaskProgress();
			int scoreIndex = m_season.OverriddenScoreTasks.IndexOf(data);

			if (scoreIndex != -1)
			{
				task.Points = m_season.OverriddenTaskScores[scoreIndex];
			}

			taskProgress.InitWithTask(task);
			taskProgress.SetProgress(LogicMath.Min(m_avatar.GetVariableById(variableId), task.Quantity));
			taskProgress.SetExpirationTime(m_season.EndTime);

			LogicTaskInfo taskInfo = new LogicTaskInfo(task, taskProgress, LogicTaskInfo.TYPE_BATTLE_PASS, variableId, -1);

			m_tasks.Add(taskInfo);
			EnsureTaskCompletable(taskInfo);
		}

		private LogicTaskData ReplaceTaskFromGroupIfNeeded(LogicTaskData data)
		{
			return data.GetGroupId() == 0 || IsTaskForPlayer(data) ? data : ChooseTaskReplacement(data) ?? data;
		}

		private bool IsTaskForPlayer(LogicTaskData data)
		{
			int townHallLevel = m_season.TownHall > 0 ? m_season.TownHall : m_avatar.GetTownHallLevel();
			int builderHallLevel = m_season.BuilderHall > 0 ? m_season.BuilderHall : m_avatar.GetVillage2TownHallLevel();

			return (data.GetMinTownHallLevel() == -1 || data.GetMinTownHallLevel() <= townHallLevel) &&
				   (data.GetMaxTownHallLevel() == -1 || data.GetMaxTownHallLevel() >= townHallLevel) &&
				   (data.GetMinBuilderHallLevel() == -1 || data.GetMinBuilderHallLevel() <= builderHallLevel) &&
				   (data.GetMaxBuilderHallLevel() == -1 || data.GetMaxBuilderHallLevel() >= builderHallLevel);
		}

		/// <summary>Prefers a task of the group whose target is new, then one that is not used yet, and always chooses the same one for a player.</summary>
		private LogicTaskData ChooseTaskReplacement(LogicTaskData data)
		{
			LogicArrayList<LogicTaskData> candidates = PopulateReplacementTaskCandidates(data, true, true);

			if (candidates.Size() == 0)
			{
				candidates = PopulateReplacementTaskCandidates(data, false, true);
			}

			if (candidates.Size() == 0)
			{
				candidates = PopulateReplacementTaskCandidates(data, false, false);
			}

			if (candidates.Size() == 0)
			{
				return null;
			}

			LogicRandom random = new LogicRandom();
			random.SetIteratedRandomSeed(m_season.StartTime + m_avatar.GetId().GetLowerInt());
			return candidates[random.Rand(candidates.Size())];
		}

		private LogicArrayList<LogicTaskData> PopulateReplacementTaskCandidates(LogicTaskData data, bool skipUsedTargets, bool skipUsedTasks)
		{
			LogicArrayList<LogicTaskData> candidates = new LogicArrayList<LogicTaskData>();
			LogicArrayList<LogicTaskData> groupTasks = data.GetGroupTasks();

			for (int i = 0; groupTasks != null && i < groupTasks.Size(); i++)
			{
				LogicTaskData task = groupTasks[i];

				if (!task.IsDisabled() && IsTaskForPlayer(task) &&
					!(skipUsedTargets && task.GetData1() != 0 && IsTaskUsed(task, true)) && !(skipUsedTasks && IsTaskUsed(task, false)))
				{
					candidates.Add(task);
				}
			}

			return candidates;
		}

		/// <summary>Whether the season already has this task, or another one with the same target.</summary>
		private bool IsTaskUsed(LogicTaskData data, bool sameTarget)
		{
			for (int i = 0; i < m_tasks.Size(); i++)
			{
				LogicTaskData task = m_tasks[i].GetTask().GetTaskData();

				if (sameTarget ? task.GetData1() == data.GetData1() : task == data)
				{
					return true;
				}
			}

			for (int i = i_value108; i < m_season.TaskSets.Size(); i++)
			{
				LogicArrayList<LogicData> taskSet = m_season.GetTaskSet(i);

				for (int j = 0; j < taskSet.Size(); j++)
				{
					LogicTaskData task = (LogicTaskData)taskSet[j];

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
			return m_avatar.GetVariableById(taskInfo.GetId());
		}

		private void ResetDailyTaskProgress()
		{
			for (int i = 0; i < LogicBattlePassManager.DAILY_TASK_COUNT; i++)
			{
				ResetTaskProgress(LogicBattlePassManager.DAILY_TASK_VARIABLE + i);
			}
		}

		private void ResetTaskProgress(int variableId)
		{
			m_avatar.SetVariableById(variableId, 0);
			GetTaskWithId(variableId)?.GetTaskProgress().SetProgress(0);
		}

		/// <param name="id">The id of the variable that stores the progress.</param>
		public LogicTaskInfo GetTaskWithId(int id)
		{
			for (int i = 0; i < m_tasks.Size(); i++)
			{
				if (m_tasks[i].GetId() == id)
				{
					return m_tasks[i];
				}
			}

			return null;
		}

		/// <summary>Whether the season first wants another task that is still open.</summary>
		public bool HasIncompletePrerequisite(LogicTask task)
		{
			LogicTaskData prequisite = m_season.GetPrequisite(task.GetTaskData());

			for (int i = 0; prequisite != null && i < m_tasks.Size(); i++)
			{
				if (m_tasks[i].GetTask().GetTaskData() == prequisite && !m_tasks[i].GetTaskProgress().IsTaskComplete(m_tasks[i].GetTask()))
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>Stores the new progress. The next tick looks whether the task is done.</summary>
		public void OnProgressChanged(LogicTaskInfo taskInfo)
		{
			m_avatar.SetVariableById(taskInfo.GetId(), taskInfo.GetTaskProgress().GetProgress());
			b_value50 = false;
		}

		public bool IsTaskCompletionUnseen(LogicTaskInfo taskInfo)
		{
			return GetTaskVariable(taskInfo) == taskInfo.GetTask().Quantity + 1;
		}

		public bool IsTaskCompletionSeen(LogicTaskInfo taskInfo)
		{
			return GetTaskVariable(taskInfo) >= taskInfo.GetTask().Quantity + 2;
		}

		public void MarkTaskCompletionSeen(LogicTaskInfo taskInfo)
		{
			m_avatar.SetVariableById(taskInfo.GetId(), taskInfo.GetTask().Quantity + 2);
		}

		private void CreditFinishedTask(LogicTaskInfo taskInfo)
		{
			LogicTask task = taskInfo.GetTask();

			AddScore(task.Points);
			m_avatar.SetVariableById(taskInfo.GetId(), task.Quantity + 1);
			m_level.GetActionsTracker().EarnedSeasonChallengePoints(task.Points);
			m_level.GetActionsTracker().RefreshStatus();

			for (int i = 0; i < m_tasks.Size(); i++)
			{
				if (m_season.GetPrequisite(m_tasks[i].GetTask().GetTaskData()) == task.GetTaskData())
				{
					EnsureTaskCompletable(m_tasks[i]);
				}
			}
		}

		/// <summary>Gives the progress that a nearly finished home can not make any more.</summary>
		private void EnsureTaskCompletable(LogicTaskInfo taskInfo)
		{
			LogicTask task = taskInfo.GetTask();

			if (!LogicDataTables.GetGlobals().BattlePassAutoProgressImpossibleTasks() || m_level.GetState() != 1 ||
				taskInfo.GetTaskProgress().IsTaskComplete(task) || !task.GetTaskData().IsPotentiallyIncompletable() || HasIncompletePrerequisite(task))
			{
				return;
			}

			int maxProgress = taskInfo.GetTaskProgress().GetProgress() + GetMaximumTaskProgressRemaining(taskInfo);

			if (task.GetTaskData().GetQuantity() > maxProgress)
			{
				m_level.GetTaskManager().UpdateTaskProgress(taskInfo, task.GetTaskData().GetQuantity() - maxProgress);
			}
		}

		/// <summary>The upgrades that are left. Only a starter pass looks at the current town hall, the others at the last one of the game.</summary>
		private int GetMaximumTaskProgressRemaining(LogicTaskInfo taskInfo)
		{
			UsedHallLevel usedHallLevel = m_season.Type != LogicBattlePassSeason.TYPE_STARTER_PASS ? UsedHallLevel.MAX : UsedHallLevel.HOME;
			LogicTaskData data = taskInfo.GetTask().GetTaskData();

			switch (data.GetObjectiveType())
			{
				case LogicTaskObjectiveType.GET_HOME_BATTLE_STARS_VERSUS_HIGHER_TOWN_HALL:
					return m_level.GetTownHallLevel(0) + 1 != LogicDataTables.GetTownHallLevelCount() ? data.GetQuantity() : 0;
				case LogicTaskObjectiveType.START_UPGRADE_HOME:
					return LogicGamePlayUtil.GetRemainingBuilderUpgrades(m_level, 0, usedHallLevel);
				case LogicTaskObjectiveType.START_UPGRADE_BUILDER:
					return LogicGamePlayUtil.GetRemainingBuilderUpgrades(m_level, 1, usedHallLevel);
				case LogicTaskObjectiveType.START_UPGRADE_ANY:
					return LogicGamePlayUtil.GetRemainingBuilderUpgrades(m_level, 0, usedHallLevel) +
						   LogicGamePlayUtil.GetRemainingBuilderUpgrades(m_level, 1, usedHallLevel);
				case LogicTaskObjectiveType.WALL_UPGRADE_HOME:
					return LogicGamePlayUtil.GetRemainingWallUpgrades(m_level, 0, usedHallLevel);
				case LogicTaskObjectiveType.WALL_UPGRADE_BUILDER:
					return LogicGamePlayUtil.GetRemainingWallUpgrades(m_level, 1, usedHallLevel);
				case LogicTaskObjectiveType.WALL_UPGRADE_ANY:
					return LogicGamePlayUtil.GetRemainingWallUpgrades(m_level, 0, usedHallLevel) +
						   LogicGamePlayUtil.GetRemainingWallUpgrades(m_level, 1, usedHallLevel);
				case LogicTaskObjectiveType.START_LAB_UPGRADE_HOME:
					return LogicGamePlayUtil.GetRemainingLabUpgrades(m_level, 0, usedHallLevel);
				case LogicTaskObjectiveType.START_LAB_UPGRADE_BUILDER:
					return LogicGamePlayUtil.GetRemainingLabUpgrades(m_level, 1, usedHallLevel);
				case LogicTaskObjectiveType.START_LAB_UPGRADE_ANY:
					return LogicGamePlayUtil.GetRemainingLabUpgrades(m_level, 0, usedHallLevel) +
						   LogicGamePlayUtil.GetRemainingLabUpgrades(m_level, 1, usedHallLevel);
				default:
					return 0;
			}
		}

		public void AddScore(int count)
		{
			i_score += count;
			TrackRewardsNeedingAutoClaimAtSeasonEnd();
		}

		/// <returns>The score of the next tier, or -1 after the last one.</returns>
		public int GetNextTierScore()
		{
			LogicArrayList<int> tierScores = m_season.TierScores;

			for (int i = 0; i < tierScores.Size(); i++)
			{
				if (i_score < tierScores[i])
				{
					return tierScores[i];
				}
			}

			return -1;
		}

		public void GivePremiumSeasonAccess()
		{
			b_premium = true;
			TrackRewardsNeedingAutoClaimAtSeasonEnd();

			if (EligibleForPremiumRepurchaseReward())
			{
				AddScore(LogicDataTables.GetGlobals().GetBattlePassRepurchaseRewardExtraPoints());
			}
		}

		/// <summary>Whether the player also paid for the season before this one.</summary>
		public bool EligibleForPremiumRepurchaseReward()
		{
			if (m_season == null)
			{
				return false;
			}

			m_lpeTypeMap.TryGetValue(m_season.Type, out int lastPremiumEnd);

			return m_season.StartTime - lastPremiumEnd < LogicBattlePassManager.DAY * LogicDataTables.GetGlobals().GetBattlePassRepurchaseRewardMaxDaysAfterLast();
		}

		internal void SetLastPremiumEndedForActiveSeason(int timestamp)
		{
			m_lpeTypeMap[m_season != null ? m_season.Type : m_seasonType] = timestamp;
		}

		private LogicArrayList<LogicDataSlot> GetTierRewards(bool premium)
		{
			return premium ? m_season.PremiumTierRewards : m_season.FreeTierRewards;
		}

		private LogicArrayList<int> GetClaimedRewards(bool premium)
		{
			return premium ? m_premiumRewards : m_freeRewards;
		}

		public LogicDataSlot GetReward(int tier, bool premium)
		{
			return GetTierRewards(premium)[tier];
		}

		public bool HasClaimedReward(int tier, bool premium)
		{
			return GetClaimedRewards(premium).IndexOf(tier) != -1;
		}

		public bool HasUnlockedReward(int tier, bool premium)
		{
			return (!premium || b_premium) && m_season.TierScores[tier] <= i_score;
		}

		public bool CanClaimReward(int tier, bool premium, bool alternative)
		{
			return !HasClaimedReward(tier, premium) && HasUnlockedReward(tier, premium) && GetReward(tier, premium) != null &&
				   IsRewardClaimable(GetReward(tier, premium), alternative);
		}

		/// <param name="alternative">Takes gems for the part that does not fit. A starter pass does not offer it.</param>
		private bool IsRewardClaimable(LogicDataSlot reward, bool alternative)
		{
			LogicData data = reward.GetData();

			if (alternative)
			{
				return HasGemAlternative(data);
			}

			int count = GetScaledCount(reward);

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
					return m_avatar.GetBoosterCount((LogicBoosterData)data) + count <= ((LogicBoosterData)data).GetMaxItems();
				case LogicDataType.RESOURCE:
					LogicResourceData resourceData = (LogicResourceData)data;

					if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
					{
						return true;
					}

					return CanStoreResource(resourceData) && count <= m_avatar.GetUnusedResourceCap(resourceData);
				case LogicDataType.DECO:
					LogicDecoData decoData = (LogicDecoData)data;
					return m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()) < decoData.GetMaxCount();
				default:
					return false;
			}
		}

		private bool HasGemAlternative(LogicData data)
		{
			return (m_season == null || m_season.Type != LogicBattlePassSeason.TYPE_STARTER_PASS) &&
				   (data.GetDataType() == LogicDataType.BOOSTER || data.GetDataType() == LogicDataType.RESOURCE);
		}

		/// <summary>The Builder Base needs its second hall before it can store something.</summary>
		private bool CanStoreResource(LogicResourceData data)
		{
			return data.GetVillageType() != 1 || m_avatar.GetVillage2TownHallLevel() >= 1;
		}

		/// <summary>The part of a reward that the town hall of the start of the season gets, in percent.</summary>
		private int GetRewardScaleFactor(LogicData data)
		{
			if (m_season == null || !m_season.SeasonFlag200 || !(data is LogicResourceData resourceData) || resourceData.IsPremiumCurrency() ||
				resourceData.IsUncapped() || resourceData.IsCapitalResource())
			{
				return 100;
			}

			return resourceData.GetVillageType() == 1
				? LogicDataTables.GetTownHallLevel(i_seasonStartBuilderHallLevel).GetResourceScalingPercentage2()
				: LogicDataTables.GetTownHallLevel(i_seasonStartTownHallLevel).GetResourceScalingPercentage();
		}

		private int GetScaledCount(LogicDataSlot reward)
		{
			return GetRewardScaleFactor(reward.GetData()) * reward.GetCount() / 100;
		}

		/// <summary>The part of a reward that the player has room for.</summary>
		private int GetFittingCount(LogicDataSlot reward)
		{
			if (reward.GetData() is LogicBoosterData boosterData)
			{
				return LogicMath.Max(LogicMath.Min(boosterData.GetMaxItems() - m_avatar.GetBoosterCount(boosterData), reward.GetCount()), 0);
			}

			if (reward.GetData() is LogicResourceData resourceData)
			{
				if (resourceData.IsPremiumCurrency() || resourceData.IsUncapped())
				{
					return reward.GetCount();
				}

				return CanStoreResource(resourceData) ? LogicMath.Max(m_avatar.GetUnusedResourceCap(resourceData), 0) : 0;
			}

			return 0;
		}

		/// <summary>The gems for a part of a reward: a fixed price per booster, or the part of the price of all the resources.</summary>
		private static int GetAlternativeDiamonds(LogicData data, int count, int totalCount)
		{
			switch (data.GetDataType())
			{
				case LogicDataType.BOOSTER:
					return ((LogicBoosterData)data).GetDiamondValue() * count;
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
			if (!CanClaimReward(tier, premium, alternative))
			{
				return false;
			}

			LogicDataSlot reward = GetReward(tier, premium);

			if (!alternative || IsRewardClaimable(reward, false))
			{
				DeliverReward(reward, 0, premium);
			}
			else
			{
				int count = GetScaledCount(reward);
				int fittingCount = GetFittingCount(reward);

				if (fittingCount >= 1)
				{
					DeliverReward(reward, fittingCount, premium);
				}

				AddDiamonds(LogicBattlePassManager.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count), premium);
			}

			GetClaimedRewards(premium).Add(tier);
			TrackRewardsNeedingAutoClaimAtSeasonEnd();

			if (m_season.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT && m_season.TierScores.Size() == m_freeRewards.Size())
			{
				i_value168 = LogicBattlePassManager.END_DELAY;
			}

			return true;
		}

		private void AddDiamonds(int count, bool premium)
		{
			if (premium)
			{
				m_avatar.AddPaidDiamonds(count);
			}
			else
			{
				m_avatar.AddFreeDiamonds(count, LogicBattlePassManager.FREE_DIAMOND_REASON);
			}
		}

		/// <param name="count">0 for the whole reward.</param>
		private void DeliverReward(LogicDataSlot reward, int count, bool premium)
		{
			LogicData data = reward.GetData();

			if (count <= 0)
			{
				count = GetScaledCount(reward);
			}

			switch (data.GetDataType())
			{
				case LogicDataType.RESOURCE:
				case LogicDataType.BOOSTER:
					if (data == LogicDataTables.GetDiamondsData())
					{
						AddDiamonds(count, premium);
					}
					else if (data == LogicDataTables.GetCapitalResourceData())
					{
						m_avatar.AddCapitalResource(count);
					}
					else
					{
						m_avatar.CommodityCountChangeHelper(0, data, count);
					}

					break;
				case LogicDataType.VARIABLE:
					LogicVariableData variableData = (LogicVariableData)data;

					m_avatar.SetVariable(variableData, count);

					if (variableData.GetId() == LogicBattlePassManager.SEASON_BANK_VARIABLE || variableData.GetId() == LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE)
					{
						RefreshBankCapacity();
					}

					AutoClaimRedundantRewards(reward);
					break;
				case LogicDataType.DECO:
					LogicDecoData decoData = (LogicDecoData)data;
					int decoCount = LogicMath.Min(decoData.GetMaxCount() - m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), count);

					for (int i = 0; i < decoCount; i++)
					{
						m_level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
					}

					break;
				case LogicDataType.SKIN:
					m_level.AddSkin((LogicSkinData)data);
					break;
				case LogicDataType.VILLAGE_BACKGROUND:
					m_level.AddVillageBackground((LogicVillageBackgroundData)data);
					break;
				case LogicDataType.BUILDING_PART:
					m_avatar.SetBuildingPartOwned((LogicBuildingPartData)data, true);
					m_avatar.GetChangeListener().CommodityCountChanged(0, data, 1);
					break;
				case LogicDataType.CONSUMABLE:
					m_level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(), GetCurrentTime() + LogicBattlePassManager.DAY,
																						 LogicBattlePassManager.STORAGE_SOURCE);
					break;
				case LogicDataType.RANDOM_REWARD_POOL:
					LogicCalendarEvent calendarEvent = m_season?.Event;

					m_level.GetRewardBoxManager().GiveBox(data.GetName(), count, calendarEvent != null ? calendarEvent.GetId() : 0,
															   calendarEvent != null ? calendarEvent.GetVariantId() : 0, 0, LogicBattlePassManager.REWARD_BOX_SOURCE);
					break;
				default:
					Debugger.Warning("LogicBattlePassManager::deliverReward unhandled reward type " + (int)data.GetDataType());
					break;
			}
		}

		/// <summary>Gives a reward at the end of the season, with gems for the part that does not fit.</summary>
		/// <returns>True when the player got something.</returns>
		private bool AddAutoClaimReward(LogicDataSlot reward, bool premium)
		{
			int count = GetScaledCount(reward);

			if (HasGemAlternative(reward.GetData()))
			{
				int fittingCount = GetFittingCount(reward);

				if (count > fittingCount)
				{
					DeliverReward(
						new LogicDataSlot(LogicDataTables.GetDiamondsData(), LogicBattlePassManager.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count)), 0, premium);

					if (fittingCount >= 1)
					{
						DeliverReward(reward, fittingCount, premium);
					}

					return true;
				}
			}

			if (count >= 1)
			{
				DeliverReward(reward, count, premium);
			}

			return count >= 1;
		}

		/// <summary>Keeps the open rewards in the save, because the season is gone from the calendar when it ends.</summary>
		private void TrackRewardsNeedingAutoClaimAtSeasonEnd()
		{
			m_seasonEndRewards.Clear();
			m_seasonEndRewardsPremium.Clear();

			for (int i = 0; i < m_season.TierScores.Size() && m_season.TierScores[i] <= i_score; i++)
			{
				TrackReward(i, false, m_seasonEndRewards);

				if (b_premium)
				{
					TrackReward(i, true, m_seasonEndRewardsPremium);
				}
			}
		}

		private void TrackReward(int tier, bool premium, LogicArrayList<LogicDataSlot> rewards)
		{
			LogicDataSlot reward = GetReward(tier, premium);

			if (reward != null && reward.GetData().GetDataType() != LogicDataType.VARIABLE && !HasClaimedReward(tier, premium))
			{
				rewards.Add(reward.Clone());
			}
		}

		/// <summary>A bigger perk makes the smaller ones of the season worthless.</summary>
		private void AutoClaimRedundantRewards(LogicDataSlot reward)
		{
			for (int i = 0; i < m_season.TierScores.Size() && m_season.TierScores[i] <= i_score; i++)
			{
				AutoClaimRedundantReward(i, false, reward);

				if (b_premium)
				{
					AutoClaimRedundantReward(i, true, reward);
				}
			}
		}

		private void AutoClaimRedundantReward(int tier, bool premium, LogicDataSlot reward)
		{
			LogicDataSlot tierReward = GetReward(tier, premium);

			if (tierReward != null && tierReward.GetData() == reward.GetData() && tierReward.GetCount() < reward.GetCount() && !HasClaimedReward(tier, premium))
			{
				GetClaimedRewards(premium).Add(tier);
			}
		}

		public void Tick()
		{
			if (m_level.GetState() != 1 || m_season == null)
			{
				return;
			}

			int timestamp = GetCurrentTime();

			if (!(m_season.Type == LogicBattlePassSeason.TYPE_BATTLE_PASS
					? m_season.IsActive(timestamp)
					: m_season.IsActiveForPlayer(timestamp, m_avatar.GetTownHallLevel())))
			{
				EndSeason();
				return;
			}

			if (!b_value50)
			{
				for (int i = 0; i < m_tasks.Size(); i++)
				{
					if (GetTaskVariable(m_tasks[i]) == m_tasks[i].GetTask().Quantity)
					{
						CreditFinishedTask(m_tasks[i]);
					}
				}

				b_value50 = true;
			}

			if (i_dailyGeneration < timestamp)
			{
				ResetDailyTaskProgress();
				i_dailyGeneration = i_dailyGeneration % LogicBattlePassManager.DAY + timestamp / LogicBattlePassManager.DAY * LogicBattlePassManager.DAY;

				if (i_dailyGeneration < timestamp)
				{
					i_dailyGeneration += LogicBattlePassManager.DAY;
				}
			}

			int maxActiveTaskSet = GetMaxActiveTaskSet(timestamp);

			if (i_value108 < maxActiveTaskSet)
			{
				AddSeasonalTasks(i_value108 + 1, maxActiveTaskSet);
				i_value108 = maxActiveTaskSet;
				m_level.GetActionsTracker().RefreshStatus();
			}

			if (i_value168 >= 1)
			{
				i_value168 -= 64;

				if (i_value168 <= 0)
				{
					EndSeason();
					i_value168 = 0;
				}
			}
		}

		public void LoadingFinished(LogicClientAvatar avatar, LogicCalendar calendar, int state, int timestamp)
		{
			m_avatar = avatar;
			m_calendar = calendar;

			int seasonId = avatar.GetVariableById(LogicBattlePassManager.SEASON_VARIABLE);

			if (seasonId == 0)
			{
				return;
			}

			m_season = FindSeasonById(seasonId);

			if (m_season != null && m_season.IsActive(timestamp))
			{
				if (state == 1)
				{
					if (m_season.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT && m_season.TierScores.Size() == m_freeRewards.Size())
					{
						EndSeason();
						return;
					}

					i_seasonEnd = m_season.EndTime;
					m_seasonType = m_season.Type;
					CheckActivePerksMatchEvent();
					CheckCosmeticRewardsCorrectlyEarned(false);
					CheckCosmeticRewardsCorrectlyEarned(true);
					TrackRewardsNeedingAutoClaimAtSeasonEnd();
				}

				InitialiseTasks(timestamp);
				RefreshBankCapacity();
			}
			else if (state == 1 && i_seasonEnd < timestamp)
			{
				EndSeason();
			}

			if (state == 1 && m_season != null)
			{
				if (i_seasonStartTownHallLevel == 0)
				{
					i_seasonStartTownHallLevel = avatar.GetTownHallLevel();
				}

				if (i_seasonStartBuilderHallLevel == 0)
				{
					i_seasonStartBuilderHallLevel = avatar.GetVillage2TownHallLevel();
				}
			}
		}

		public LogicBattlePassSeason FindSeasonById(int id)
		{
			LogicBattlePassSeason reengagementSeason = m_avatar.GetReengagementChallengesSeason();

			if (reengagementSeason != null && reengagementSeason.Id == id)
			{
				return reengagementSeason;
			}

			return LogicDataTables.GetDataById(id) is LogicBattlePassSeasonData seasonData
				? seasonData.GetSeason()
				: (m_level.GetCalendar().GetCalendarEventById(id) as LogicCalendarEventBattlePassSeason)?.GetSeason();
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
				LogicBattlePassSeason season = ((LogicBattlePassSeasonData)table.GetItemAt(i)).GetSeason();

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
						value = m_season.SeasonValue140;
						break;
					case LogicBattlePassManager.BUILDER_SEASON_BANK_VARIABLE:
						value = m_season.SeasonValue144;
						break;
					case 124:
					case 125:
						value = perks[i].GetDefaultValue();
						break;
					default:
						value = 0;
						break;
				}

				value = LogicMath.Max(value, LogicMath.Max(GetClaimedPerkValue(perks[i], false), GetClaimedPerkValue(perks[i], true)));

				if (m_avatar.GetVariable(perks[i]) != value)
				{
					m_avatar.SetVariable(perks[i], value);
				}
			}
		}

		private int GetClaimedPerkValue(LogicVariableData data, bool premium)
		{
			int value = 0;

			for (int i = 0; i < m_season.TierScores.Size(); i++)
			{
				LogicDataSlot reward = GetReward(i, premium);

				if (reward != null && reward.GetData() == data && HasClaimedReward(i, premium))
				{
					value = LogicMath.Max(value, reward.GetCount());
				}
			}

			return value;
		}

		/// <summary>Gives a cosmetic reward again when the player claimed it and does not have it.</summary>
		private void CheckCosmeticRewardsCorrectlyEarned(bool premium)
		{
			LogicArrayList<int> claimedRewards = GetClaimedRewards(premium);

			for (int i = 0; i < claimedRewards.Size(); i++)
			{
				LogicDataSlot reward = claimedRewards[i] < m_season.TierScores.Size() ? GetReward(claimedRewards[i], premium) : null;

				if (reward != null && !HasCosmeticReward(reward.GetData()))
				{
					DeliverReward(reward, 0, premium);
				}
			}
		}

		/// <returns>True also for a reward that is not cosmetic.</returns>
		private bool HasCosmeticReward(LogicData data)
		{
			switch (data.GetDataType())
			{
				case LogicDataType.DECO:
					return m_level.GetPurchasedDecoCountPerData((LogicDecoData)data, ((LogicDecoData)data).GetVillageType()) > 0;
				case LogicDataType.SKIN:
					return m_level.HasSkin((LogicSkinData)data);
				case LogicDataType.VILLAGE_BACKGROUND:
					return m_level.HasVillageBackground((LogicVillageBackgroundData)data, false);
				case LogicDataType.BUILDING_PART:
					return m_avatar.IsBuildingPartOwned((LogicBuildingPartData)data);
				default:
					return true;
			}
		}

		public void Load(LogicJSONObject jsonObject)
		{
			b_premium = jsonObject.Get("premium") != null;
			i_score = LogicJSONHelper.GetInt(jsonObject, "score", 0);
			i_lastSeenScore = LogicJSONHelper.GetInt(jsonObject, "lastSeenScore", 0);
			i_seasonEnd = LogicJSONHelper.GetInt(jsonObject, "seasonEnd", 0);
			m_seasonType = LogicJSONHelper.GetInt(jsonObject, "seasonType", -1);
			i_dailyGeneration = LogicJSONHelper.GetInt(jsonObject, "daily_gen", 0);
			b_seenSeasonStart = LogicJSONHelper.GetBool(jsonObject, "seen_season_start");
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("free_rewards"), m_freeRewards);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("premium_rewards"), m_premiumRewards);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("season_end_rewards"), m_seasonEndRewards);
			LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("season_end_rewards_premium"), m_seasonEndRewardsPremium);
			i_seasonStartTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "seasonStartTH", 0);
			i_seasonStartBuilderHallLevel = LogicJSONHelper.GetInt(jsonObject, "seasonStartBH", 0);
			LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("lpeTypeMap"), m_lpeTypeMap);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (b_premium)
			{
				jsonObject.Put("premium", new LogicJSONBoolean(true));
			}

			if (i_score != 0)
			{
				jsonObject.Put("score", new LogicJSONNumber(i_score));
			}

			if (i_lastSeenScore != 0)
			{
				jsonObject.Put("lastSeenScore", new LogicJSONNumber(i_lastSeenScore));
			}

			if (i_seasonEnd != 0)
			{
				jsonObject.Put("seasonEnd", new LogicJSONNumber(i_seasonEnd));
			}

			if (m_seasonType != -1)
			{
				jsonObject.Put("seasonType", new LogicJSONNumber(m_seasonType));
			}

			if (i_dailyGeneration != 0)
			{
				jsonObject.Put("daily_gen", new LogicJSONNumber(i_dailyGeneration));
			}

			if (b_seenSeasonStart)
			{
				jsonObject.Put("seen_season_start", new LogicJSONBoolean(true));
			}

			jsonObject.Put("free_rewards", LogicJSONHelper.CreateJSONArray(m_freeRewards));
			jsonObject.Put("premium_rewards", LogicJSONHelper.CreateJSONArray(m_premiumRewards));

			if (m_seasonEndRewards.Size() > 0)
			{
				jsonObject.Put("season_end_rewards", LogicDataSlot.WriteToJSON(m_seasonEndRewards, false));
			}

			if (m_seasonEndRewardsPremium.Size() > 0)
			{
				jsonObject.Put("season_end_rewards_premium", LogicDataSlot.WriteToJSON(m_seasonEndRewardsPremium, false));
			}

			jsonObject.Put("seasonStartTH", new LogicJSONNumber(i_seasonStartTownHallLevel));
			jsonObject.Put("seasonStartBH", new LogicJSONNumber(i_seasonStartBuilderHallLevel));

			if (m_lpeTypeMap.Count > 0)
			{
				jsonObject.Put("lpeTypeMap", LogicJSONHelper.CreateJSONFromMap(m_lpeTypeMap));
			}

			return jsonObject;
		}
	}
}