using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventAllianceGames: the clan games with the rewards of each threshold.</summary>
	public class LogicCalendarEventAllianceGames : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 5;

		private const int GUARANTEED_WEIGHT = -1;

		private readonly LogicArrayList<int> m_thresholdScores = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_thresholdAllianceXP = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicArrayList<LogicWeightedDataSlot>> m_thresholdOptions = new LogicArrayList<LogicArrayList<LogicWeightedDataSlot>>();
		private readonly LogicArrayList<LogicDataSlot> m_overriddenTaskProbabilities = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_overriddenTaskScores = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicData> m_boostedTasks = new LogicArrayList<LogicData>();

		private LogicCalendarFile m_bannerImage;
		private string s_bannerTitleTid;

		private int i_pointsPerPlayer;
		private int i_maxVisibleTasks;
		private int i_personalRewardPoints;
		private int i_boostedTaskExtraScorePercentage;
		private int i_boostedTaskExtraProbabilityPercentage;
		private bool b_adjustBoostedTaskProbabilitiesAutomatically;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_pointsPerPlayer = LogicJSONHelper.GetInt(jsonObject, "pointsPerPlayer", 0);
			i_maxVisibleTasks = LogicJSONHelper.GetInt(jsonObject, "maxVisibleTasks", 12);
			i_personalRewardPoints = LogicJSONHelper.GetInt(jsonObject, "personalRewardPoints", 0);
			LoadThresholds(jsonObject.GetJSONArray("thresholds"));
			LogicCalendarEventAllianceGames.LoadTaskValues(jsonObject.GetJSONArray("overriddenTaskProbabilities"), "probability", m_overriddenTaskProbabilities);
			LogicCalendarEventAllianceGames.LoadTaskValues(jsonObject.GetJSONArray("overriddenTaskScores"), "score", m_overriddenTaskScores);
			i_boostedTaskExtraScorePercentage = LogicJSONHelper.GetInt(jsonObject, "boostedTaskExtraScorePercentage", 0);
			i_boostedTaskExtraProbabilityPercentage = LogicJSONHelper.GetInt(jsonObject, "boostedTaskExtraProbabilityPercentage", 0);
			b_adjustBoostedTaskProbabilitiesAutomatically = LogicJSONHelper.GetBool(jsonObject, "adjustBoostedTaskProbabilitiesAutomatically");

			LogicJSONArray boostedTaskArray = jsonObject.GetJSONArray("boostedTasks");

			for (int i = 0; boostedTaskArray != null && i < boostedTaskArray.Size(); i++)
			{
				m_boostedTasks.Add(LogicJSONHelper.GetDataFromArray(boostedTaskArray, i));
			}

			s_bannerTitleTid = LogicJSONHelper.GetString(jsonObject, "bannerTitleTid", string.Empty, false);
			m_bannerImage = ParseFile(jsonObject, "bannerImage", "png", "ktx");
			CheckFields();
		}

		private void LoadThresholds(LogicJSONArray thresholdArray)
		{
			for (int i = 0; thresholdArray != null && i < thresholdArray.Size(); i++)
			{
				LogicJSONObject thresholdObject = thresholdArray.GetJSONObject(i);

				if (thresholdObject == null)
				{
					continue;
				}

				LogicArrayList<LogicWeightedDataSlot> options = new LogicArrayList<LogicWeightedDataSlot>();
				LogicJSONArray rewardArray = thresholdObject.GetJSONArray("rewards");

				m_thresholdScores.Add(LogicJSONHelper.GetInt(thresholdObject, "points", 0));
				m_thresholdAllianceXP.Add(LogicJSONHelper.GetInt(thresholdObject, "clanXP", 0));
				m_thresholdOptions.Add(options);

				for (int j = 0; rewardArray != null && j < rewardArray.Size(); j++)
				{
					LogicJSONObject rewardObject = rewardArray.GetJSONObject(j);

					options.Add(new LogicWeightedDataSlot(LogicJSONHelper.GetLogicData(rewardObject, "type"), LogicJSONHelper.GetInt(rewardObject, "amount", 1),
														  LogicJSONHelper.GetBool(rewardObject, "guaranteed") ? LogicCalendarEventAllianceGames.GUARANTEED_WEIGHT : 1));
				}
			}
		}

		private static void LoadTaskValues(LogicJSONArray taskArray, string key, LogicArrayList<LogicDataSlot> taskValues)
		{
			for (int i = 0; taskArray != null && i < taskArray.Size(); i++)
			{
				LogicJSONObject taskObject = taskArray.GetJSONObject(i);

				if (taskObject != null)
				{
					taskValues.Add(new LogicDataSlot(LogicJSONHelper.GetLogicData(taskObject, "task"), LogicJSONHelper.GetInt(taskObject, key)));
				}
			}
		}

		private void CheckFields()
		{
			int lastThresholdScore = m_thresholdScores.Size() != 0 ? m_thresholdScores[m_thresholdScores.Size() - 1] : 0;

			DoFieldAssert(i_maxVisibleTasks > 0, "maxVisibleTasks", "maxVisibleTasks must be more than 0");
			DoFieldAssert(i_maxVisibleTasks < 33, "maxVisibleTasks", "Can't have this many tasks.");
			DoFieldAssert(i_pointsPerPlayer > 0, "pointsPerPlayer", "pointsPerPlayer must be more than 0");
			DoFieldAssert(25 * i_pointsPerPlayer > lastThresholdScore, "pointsPerPlayer",
							   "pointsPerPlayer is too low for average alliance to achieve the maximum rewards");
			DoFieldAssert(3 * i_pointsPerPlayer <= lastThresholdScore, "pointsPerPlayer",
							   "pointsPerPlayer is too high compared to the points to achieve all rewards");
			DoFieldAssert(m_thresholdScores.Size() > 0, "thresholds", "Thresholds can't be empty");
			DoFieldAssert(m_thresholdScores.Size() < 11, "thresholds", "Can't be more than 10 thresholds.");

			for (int i = 0; i < m_thresholdScores.Size(); i++)
			{
				CheckThreshold(i);
			}

			CheckTasks("overriddenTaskProbabilities", m_overriddenTaskProbabilities);
			CheckTasks("overriddenTaskScores", m_overriddenTaskScores);
			DoFieldAssert(i_boostedTaskExtraScorePercentage >= 0, "boostedTaskExtraScorePercentage", "boostedTaskExtraScorePercentage must be 0 or more.");
			DoFieldAssert(i_boostedTaskExtraProbabilityPercentage >= 0, "boostedTaskExtraProbabilityPercentage",
							   "boostedTaskExtraProbabilityPercentage must be 0 or more.");
			DoFieldAssert(i_boostedTaskExtraScorePercentage == 0 || m_boostedTasks.Size() != 0, "boostedTasks",
							   "boostedTasks can't be empty if boostedTaskExtraScorePercentage has been set");
			DoFieldAssert(i_boostedTaskExtraProbabilityPercentage == 0 || m_boostedTasks.Size() != 0, "boostedTasks",
							   "boostedTasks can't be empty if boostedTaskExtraProbabilityPercentage has been set");

			for (int i = 0; i < m_boostedTasks.Size(); i++)
			{
				DoFieldAssert(m_boostedTasks.IndexOf(m_boostedTasks[i]) == i, "boostedTasks",
								   string.Format("Task Type {0} at position {1} affects the same task type as at an earlier position which is not allowed",
												 m_boostedTasks[i]?.GetName(), i + 1));
			}
		}

		private void CheckThreshold(int threshold)
		{
			LogicArrayList<LogicWeightedDataSlot> options = m_thresholdOptions[threshold];
			int previousScore = threshold != 0 ? m_thresholdScores[threshold - 1] : 0;

			DoFieldAssert(m_thresholdScores[threshold] > previousScore, "thresholds",
							   string.Format("Threshold {0}'s points ({1}) must be more than {2}", threshold + 1, m_thresholdScores[threshold], previousScore));
			DoFieldAssert(m_thresholdAllianceXP[threshold] > 0, "thresholds", string.Format("Threshold {0}'s clanXP must be more than 0", threshold + 1));
			DoFieldAssert(options.Size() > 2, "thresholds", string.Format("Threshold {0} has less than 3 rewards.", threshold + 1));

			for (int i = 0; i < options.Size(); i++)
			{
				LogicData data = options[i].GetData();
				string name = string.Format("Threshold {0} Reward {1}", threshold + 1, i + 1);

				DoFieldAssert(options[i].GetCount() > 0, "thresholds", name + " amount must be 1 or more.");

				if (data is LogicBoosterData boosterData)
				{
					DoFieldAssert(options[i].GetCount() <= boosterData.GetMaxItems(), "thresholds",
									   string.Format("{0} is a booster but amount is more than max allowed in Clan Castle ({1})", name, boosterData.GetMaxItems()));
				}
				else if (data != LogicDataTables.GetDiamondsData())
				{
					DoFieldAssert(options[i].GetCount() < 101, "thresholds",
									   name + " is a resource with scalable amount. Can't give more than 100% of capacity");
				}

				for (int j = 0; j < i; j++)
				{
					DoFieldAssert(options[j].GetData() != data, "thresholds",
									   string.Format("{0} gives the same resource as Reward {1} which is not allowed", name, j + 1));
				}
			}
		}

		private void CheckTasks(string field, LogicArrayList<LogicDataSlot> taskValues)
		{
			for (int i = 0; i < taskValues.Size(); i++)
			{
				string name = string.Format("Task Type {0} at position {1}", taskValues[i].GetData()?.GetName(), i + 1);

				DoFieldAssert(taskValues[i].GetCount() >= 0, field, name + " can't have probability set less than 0");

				for (int j = 0; j < i; j++)
				{
					DoFieldAssert(taskValues[j].GetData() != taskValues[i].GetData(), field,
									   string.Format("{0} affects the same task type as at position {1} which is not allowed", name, j + 1));
				}
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			LogicJSONArray thresholdArray = new LogicJSONArray(m_thresholdScores.Size());
			LogicJSONArray boostedTaskArray = new LogicJSONArray(m_boostedTasks.Size());

			for (int i = 0; i < m_thresholdScores.Size(); i++)
			{
				LogicJSONObject thresholdObject = new LogicJSONObject();

				thresholdObject.Put("points", new LogicJSONNumber(m_thresholdScores[i]));
				thresholdObject.Put("clanXP", new LogicJSONNumber(m_thresholdAllianceXP[i]));
				thresholdObject.Put("rewards", LogicCalendarEventAllianceGames.SaveOptions(m_thresholdOptions[i]));
				thresholdArray.Add(thresholdObject);
			}

			for (int i = 0; i < m_boostedTasks.Size(); i++)
			{
				LogicJSONHelper.AddDataToArray(boostedTaskArray, m_boostedTasks[i]);
			}

			jsonObject.Put("pointsPerPlayer", new LogicJSONNumber(i_pointsPerPlayer));
			jsonObject.Put("maxVisibleTasks", new LogicJSONNumber(i_maxVisibleTasks));
			jsonObject.Put("personalRewardPoints", new LogicJSONNumber(i_personalRewardPoints));
			jsonObject.Put("thresholds", thresholdArray);
			jsonObject.Put("overriddenTaskProbabilities", LogicCalendarEventAllianceGames.SaveTaskValues(m_overriddenTaskProbabilities, "probability"));
			jsonObject.Put("overriddenTaskScores", LogicCalendarEventAllianceGames.SaveTaskValues(m_overriddenTaskScores, "score"));
			jsonObject.Put("boostedTasks", boostedTaskArray);
			jsonObject.Put("boostedTaskExtraScorePercentage", new LogicJSONNumber(i_boostedTaskExtraScorePercentage));
			jsonObject.Put("boostedTaskExtraProbabilityPercentage", new LogicJSONNumber(i_boostedTaskExtraProbabilityPercentage));
			jsonObject.Put("adjustBoostedTaskProbabilitiesAutomatically", new LogicJSONBoolean(b_adjustBoostedTaskProbabilitiesAutomatically));
			jsonObject.Put("bannerTitleTid", new LogicJSONString(s_bannerTitleTid));
			LogicCalendarEvent.SaveFile(jsonObject, "bannerImage", m_bannerImage);

			return jsonObject;
		}

		private static LogicJSONArray SaveOptions(LogicArrayList<LogicWeightedDataSlot> options)
		{
			LogicJSONArray rewardArray = new LogicJSONArray(options.Size());

			for (int i = 0; i < options.Size(); i++)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();

				LogicJSONHelper.SetLogicData(rewardObject, "type", options[i].GetData());
				rewardObject.Put("amount", new LogicJSONNumber(options[i].GetCount()));
				rewardObject.Put("spawnWeighting", new LogicJSONNumber(options[i].GetWeight()));

				if (options[i].GetWeight() == LogicCalendarEventAllianceGames.GUARANTEED_WEIGHT)
				{
					rewardObject.Put("guaranteed", new LogicJSONBoolean(true));
				}

				rewardArray.Add(rewardObject);
			}

			return rewardArray;
		}

		private static LogicJSONArray SaveTaskValues(LogicArrayList<LogicDataSlot> taskValues, string key)
		{
			LogicJSONArray taskArray = new LogicJSONArray(taskValues.Size());

			for (int i = 0; i < taskValues.Size(); i++)
			{
				LogicJSONObject taskObject = new LogicJSONObject();

				LogicJSONHelper.SetLogicData(taskObject, "task", taskValues[i].GetData());
				taskObject.Put(key, new LogicJSONNumber(taskValues[i].GetCount()));
				taskArray.Add(taskObject);
			}

			return taskArray;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventAllianceGames.EVENT_TYPE;
		}

		public static LogicCalendarEventAllianceGames GetFirstActiveAllianceGamesEvent(LogicCalendar calendar)
		{
			return (LogicCalendarEventAllianceGames)calendar.GetFirstActiveCalendarEventOfType(LogicCalendarEventAllianceGames.EVENT_TYPE);
		}

		public int GetPointsPerPlayer()
		{
			return i_pointsPerPlayer;
		}

		public int GetPersonalRewardPoints()
		{
			return i_personalRewardPoints;
		}

		public int GetNumRewardThresholds()
		{
			return m_thresholdScores.Size();
		}

		public int GetRewardThresholdScore(int index)
		{
			return m_thresholdScores[index];
		}

		public int GetRewardThresholdAllianceXP(int index)
		{
			return m_thresholdAllianceXP[index];
		}

		public LogicArrayList<LogicWeightedDataSlot> GetRewardThresholdOptions(int index)
		{
			return m_thresholdOptions[index];
		}

		/// <summary>The last minute is too short for a new task.</summary>
		public bool IsTaskReservationAllowed(int timestamp)
		{
			return GetEndTime() - LogicDataTables.GetGlobals().GetClanGamesTimeBeforeEndLastTask() > timestamp;
		}
	}
}