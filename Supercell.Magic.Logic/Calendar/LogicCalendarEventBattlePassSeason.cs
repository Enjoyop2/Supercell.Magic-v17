using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventBattlePassSeason: a season with weekly tasks, a free and a paid row of rewards.</summary>
	public class LogicCalendarEventBattlePassSeason : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 13;

		private LogicBattlePassSeason m_season;
		private LogicCalendarFile m_keyRewardImage;
		private LogicCalendarFile m_purchasePromotionImage;

		public override void Destruct()
		{
			base.Destruct();
			m_season = null;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_season = new LogicBattlePassSeason();
			m_season.Id = GetId();
			m_season.StartTime = GetStartTime();
			m_season.EndTime = GetEndTime();
			m_season.Event = this;

			LoadSeason(jsonObject);
		}

		protected virtual void LoadSeason(LogicJSONObject jsonObject)
		{
			LoadTasks(jsonObject.GetJSONArray("weeks"));
			LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));

			int minimumTownHall = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
			int maximumTownHall = LogicJSONHelper.GetInt(jsonObject, "maxTH", 0);

			if (minimumTownHall != 0)
			{
				m_season.MinimumTownHall = minimumTownHall;
			}

			if (maximumTownHall != 0)
			{
				m_season.MaximumTownHall = maximumTownHall;
			}

			m_season.SeasonFlag200 = LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled");

			LogicJSONArray taskScoreArray = jsonObject.GetJSONArray("overrideTasksScore");

			for (int i = 0; taskScoreArray != null && i < taskScoreArray.Size(); i++)
			{
				LogicJSONObject taskScoreObject = taskScoreArray.GetJSONObject(i);
				m_season.AddOverridenTaskScore((LogicTaskData)LogicJSONHelper.GetLogicData(taskScoreObject, "task", null),
													LogicJSONHelper.GetInt(taskScoreObject, "newScore"));
			}

			m_keyRewardImage = ParseFile(jsonObject, "keyRewardImage", "png", "ktx");
			m_purchasePromotionImage = ParseFile(jsonObject, "purchasePromotionImage", "png", "ktx");
		}

		protected void LoadTasks(LogicJSONArray weekArray)
		{
			int taskCount = 0;

			for (int i = 0; weekArray != null && i < weekArray.Size(); i++)
			{
				LogicJSONArray taskArray = weekArray.GetJSONObject(i).GetJSONArray("tasks");
				LogicArrayList<LogicData> taskSet = new LogicArrayList<LogicData>(taskArray.Size());

				for (int j = 0; j < taskArray.Size(); j++)
				{
					taskSet.Add(LogicJSONHelper.GetDataFromArray(taskArray, j));
				}

				DoFieldAssert(taskSet.Size() != 0, "weeks", "Task list can't be empty in week " + (i + 1));
				m_season.AddTaskSet(taskSet);
				taskCount += taskSet.Size();
			}

			int maxTaskCount = LogicVariableData.GetAllSeasonalPassTaskData().Size();
			DoFieldAssert(taskCount <= maxTaskCount, "weeks",
							   string.Format("Number of weekly tasks {0} exceeds the max supported number of tasks {1}", taskCount, maxTaskCount));
		}

		protected void LoadRewardTiers(LogicJSONArray rewardTierArray)
		{
			for (int i = 0; rewardTierArray != null && i < rewardTierArray.Size(); i++)
			{
				LogicJSONObject rewardTierObject = rewardTierArray.GetJSONObject(i);
				int points = LogicJSONHelper.GetInt(rewardTierObject, "points", 0);

				DoFieldAssert(points >= 0, "rewardTiers", "Points must be more than 0 in tier " + (i + 1));
				DoFieldAssert(i == 0 || points > m_season.TierScores[i - 1], "rewardTiers", "Points must be higher than previous in tier " + (i + 1));

				LogicDataSlot freeReward = LoadReward(rewardTierObject, "freeReward", i);
				LogicDataSlot premiumReward = LoadReward(rewardTierObject, "premiumReward", i);

				DoFieldAssert(freeReward != null || premiumReward != null, "rewardTiers", "Either a free or premium reward must be specified in tier " + (i + 1));
				m_season.AddRewardTier(points, freeReward, premiumReward);
			}
		}

		private LogicDataSlot LoadReward(LogicJSONObject rewardTierObject, string key, int tier)
		{
			LogicData data = LogicJSONHelper.GetLogicData(rewardTierObject, key, null);

			if (data == null)
			{
				return null;
			}

			LogicDataSlot reward = new LogicDataSlot(data, LogicJSONHelper.GetInt(rewardTierObject, key + "Amount", 0));

			DoFieldAssert(reward.GetCount() > 0, "rewardTiers", string.Format("{0} amount needs to be set in tier {1}", key, tier + 1));
			CheckReward(reward);

			return reward;
		}

		private void CheckReward(LogicDataSlot reward)
		{
			LogicData data = reward.GetData();
			int maxCount = int.MaxValue;

			if (data.GetDataType() == LogicDataType.VARIABLE)
			{
				LogicVariableData variableData = (LogicVariableData)data;
				maxCount = variableData.GetMaxValue();

				switch (variableData.GetId())
				{
					case 39:
						DoFieldAssert(reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingSeasonBankSize(), "rewardTiers",
										   "Season Bank reward can't be smaller than starting season bank size");
						break;
					case 122:
						DoFieldAssert(reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingBuilderSeasonBankSize(), "rewardTiers",
										   "Builder Season Bank reward can't be smaller than starting season bank size");
						break;
					case 40:
						DoFieldAssert(reward.GetCount() == 99, "rewardTiers", "Cannot give anything except 1 gem donation");
						break;
				}

				CheckPerkIncreases(m_season.FreeTierRewards, reward);
				CheckPerkIncreases(m_season.PremiumTierRewards, reward);
			}
			else if (data.GetDataType() == LogicDataType.BOOSTER)
			{
				maxCount = ((LogicBoosterData)data).GetMaxItems();
			}

			DoFieldAssert(reward.GetCount() <= maxCount, "rewardTiers", string.Format("Cannot give more than {0} for reward {1}", maxCount, data.GetName()));
		}

		private void CheckPerkIncreases(LogicArrayList<LogicDataSlot> previousRewards, LogicDataSlot reward)
		{
			for (int i = 0; i < previousRewards.Size(); i++)
			{
				LogicDataSlot previousReward = previousRewards[i];

				DoFieldAssert(previousReward == null || previousReward.GetData() != reward.GetData() || reward.GetCount() > previousReward.GetCount(), "rewardTiers",
								   string.Format("Giving perk of {0} {1} when more or the same amount has been previously given", reward.GetData().GetName(), reward.GetCount()));
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			SaveSeason(jsonObject);
			return jsonObject;
		}

		protected virtual void SaveSeason(LogicJSONObject jsonObject)
		{
			SaveTasks(jsonObject, "weeks");
			SaveRewardTiers(jsonObject);

			LogicCalendarEvent.SaveFile(jsonObject, "keyRewardImage", m_keyRewardImage);
			LogicCalendarEvent.SaveFile(jsonObject, "purchasePromotionImage", m_purchasePromotionImage);
			SaveLimits(jsonObject);

			LogicJSONArray taskScoreArray = new LogicJSONArray(m_season.OverriddenScoreTasks.Size());

			jsonObject.Put("overrideTasksScore", taskScoreArray);

			for (int i = 0; i < m_season.OverriddenScoreTasks.Size(); i++)
			{
				LogicJSONObject taskScoreObject = new LogicJSONObject();

				LogicJSONHelper.SetLogicData(taskScoreObject, "task", m_season.OverriddenScoreTasks[i]);
				taskScoreObject.Put("newScore", new LogicJSONNumber(m_season.OverriddenTaskScores[i]));
				taskScoreArray.Add(taskScoreObject);
			}
		}

		protected void SaveTasks(LogicJSONObject jsonObject, string key)
		{
			LogicJSONArray taskSetArray = new LogicJSONArray(m_season.TaskSets.Size());

			jsonObject.Put(key, taskSetArray);

			for (int i = 0; i < m_season.TaskSets.Size(); i++)
			{
				LogicArrayList<LogicData> taskSet = m_season.GetTaskSet(i);
				LogicJSONArray taskArray = new LogicJSONArray(taskSet.Size());

				for (int j = 0; j < taskSet.Size(); j++)
				{
					LogicJSONHelper.AddDataToArray(taskArray, taskSet[j]);
				}

				LogicJSONObject taskSetObject = new LogicJSONObject();
				taskSetObject.Put("tasks", taskArray);
				taskSetArray.Add(taskSetObject);
			}
		}

		protected void SaveRewardTiers(LogicJSONObject jsonObject)
		{
			LogicJSONArray rewardTierArray = new LogicJSONArray(m_season.TierScores.Size());

			jsonObject.Put("rewardTiers", rewardTierArray);

			for (int i = 0; i < m_season.TierScores.Size(); i++)
			{
				LogicJSONObject rewardTierObject = new LogicJSONObject();

				rewardTierObject.Put("points", new LogicJSONNumber(m_season.TierScores[i]));
				LogicCalendarEventBattlePassSeason.SaveReward(rewardTierObject, "freeReward", m_season.FreeTierRewards[i]);
				LogicCalendarEventBattlePassSeason.SaveReward(rewardTierObject, "premiumReward", m_season.PremiumTierRewards[i]);
				rewardTierArray.Add(rewardTierObject);
			}
		}

		protected void SaveLimits(LogicJSONObject jsonObject)
		{
			jsonObject.Put("minTH", new LogicJSONNumber(m_season.MinimumTownHall));
			jsonObject.Put("maxTH", new LogicJSONNumber(m_season.MaximumTownHall));
			jsonObject.Put("resourceScalingEnabled", new LogicJSONBoolean(m_season.SeasonFlag200));
		}

		private static void SaveReward(LogicJSONObject rewardTierObject, string key, LogicDataSlot reward)
		{
			if (reward != null)
			{
				LogicJSONHelper.SetLogicData(rewardTierObject, key, reward.GetData());
				rewardTierObject.Put(key + "Amount", new LogicJSONNumber(reward.GetCount()));
			}
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventBattlePassSeason.EVENT_TYPE;
		}

		public override void TimesChanged()
		{
			m_season.StartTime = GetStartTime();
			m_season.EndTime = GetEndTime();
		}

		public override bool HasEventEntry()
		{
			return GetSCFile() != null;
		}

		public LogicBattlePassSeason GetSeason()
		{
			return m_season;
		}
	}
}