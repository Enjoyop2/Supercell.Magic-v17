using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventReengagement: what a player gets who was away for a long time.</summary>
	public class LogicCalendarEventReengagement : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 29;

		private int m_minAbsenceDays;
		private int m_maxAbsenceDays;
		private int m_minUpgradeScaling;
		private int m_maxUpgradeScaling;
		private int m_trainingBoostHours;
		private int m_starBonusBoostHours;
		private int m_trainingBoostMultiplier;
		private int m_cooldownDays;
		private int m_seasonEndDays;
		private int m_bpMinBonusDaysLeft;
		private int m_bpMaxBonusDaysLeft;
		private int m_bpMinBonusPercentage;
		private int m_bpMaxBonusPercentage;

		private readonly LogicArrayList<LogicArrayList<LogicData>> m_days = new LogicArrayList<LogicArrayList<LogicData>>();
		private readonly LogicArrayList<LogicReengagementRewardTier> m_rewards = new LogicArrayList<LogicReengagementRewardTier>();
		private readonly LogicArrayList<LogicReengagementReducedDifficulty> m_thReducedDifficultyAmount = new LogicArrayList<LogicReengagementReducedDifficulty>();

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_minAbsenceDays = LogicJSONHelper.GetInt(jsonObject, "minAbsenceDays", 0);
			m_maxAbsenceDays = LogicJSONHelper.GetInt(jsonObject, "maxAbsenceDays", 0);
			m_minUpgradeScaling = LogicJSONHelper.GetInt(jsonObject, "minUpgradeScaling", 0);
			m_maxUpgradeScaling = LogicJSONHelper.GetInt(jsonObject, "maxUpgradeScaling", 0);
			m_trainingBoostHours = LogicJSONHelper.GetInt(jsonObject, "trainingBoostHours", 0);
			m_starBonusBoostHours = LogicJSONHelper.GetInt(jsonObject, "starBonusBoostHours", 0);
			m_trainingBoostMultiplier = LogicJSONHelper.GetInt(jsonObject, "trainingBoostMultiplier", 0);
			m_cooldownDays = LogicJSONHelper.GetInt(jsonObject, "cooldownDays", 0);
			m_seasonEndDays = LogicJSONHelper.GetInt(jsonObject, "seasonEndDays", 0);
			m_bpMinBonusDaysLeft = LogicJSONHelper.GetInt(jsonObject, "bpMinBonusDaysLeft", 0);
			m_bpMaxBonusDaysLeft = LogicJSONHelper.GetInt(jsonObject, "bpMaxBonusDaysLeft", 0);
			m_bpMinBonusPercentage = LogicJSONHelper.GetInt(jsonObject, "bpMinBonusPercentage", 0);
			m_bpMaxBonusPercentage = LogicJSONHelper.GetInt(jsonObject, "bpMaxBonusPercentage", 0);

			m_rewards.Clear();
			m_thReducedDifficultyAmount.Clear();
			m_days.Clear();

			LogicJSONArray rewardTierArray = jsonObject.GetJSONArray("rewards");

			for (int i = 0; rewardTierArray != null && i < rewardTierArray.Size(); i++)
			{
				LogicReengagementRewardTier rewardTier = new LogicReengagementRewardTier();
				rewardTier.Load(rewardTierArray.GetJSONObject(i));
				m_rewards.Add(rewardTier);
			}

			LogicJSONArray reducedDifficultyArray = jsonObject.GetJSONArray("thReducedDifficultyAmount");

			for (int i = 0; reducedDifficultyArray != null && i < reducedDifficultyArray.Size(); i++)
			{
				LogicReengagementReducedDifficulty reducedDifficulty = new LogicReengagementReducedDifficulty();
				reducedDifficulty.Load(reducedDifficultyArray.GetJSONObject(i));
				m_thReducedDifficultyAmount.Add(reducedDifficulty);
			}

			LogicJSONArray dayArray = jsonObject.GetJSONArray("days");

			for (int i = 0; dayArray != null && i < dayArray.Size(); i++)
			{
				LogicJSONArray taskArray = dayArray.GetJSONObject(i).GetJSONArray("tasks");
				LogicArrayList<LogicData> tasks = new LogicArrayList<LogicData>(taskArray.Size());

				for (int j = 0; j < taskArray.Size(); j++)
				{
					LogicData data = LogicJSONHelper.GetDataFromArray(taskArray, j);

					if (data != null && data.GetDataType() == LogicDataType.REENGAGEMENT_PASS_TASK)
					{
						tasks.Add(data);
					}
				}

				m_days.Add(tasks);
			}

			CheckFields();
		}

		private void CheckFields()
		{
			int previousPoints = -1;

			for (int i = 0; i < m_rewards.Size(); i++)
			{
				LogicReengagementRewardTier rewardTier = m_rewards[i];

				DoFieldAssert(rewardTier.GetPoints() > previousPoints, "rewards", "Points must be higher than previous in tier " + (i + 1));
				DoFieldAssert(rewardTier.GetRewardCount() > 0, "rewards", "Rewards needs to be set in tier " + (i + 1));

				int previousMinTownHall = -1;

				for (int j = 0; j < rewardTier.GetRewardCount(); j++)
				{
					LogicReengagementRewardType reward = rewardTier.GetReward(j);
					string position = (i + 1) + " | " + (j + 1);

					DoFieldAssert(reward.GetMinTownHall() > previousMinTownHall, "rewards", "minTH must be higher than previous " + position);
					DoFieldAssert(reward.GetReward() != null, "rewards", "Reward needs to be set in tier " + position);
					DoFieldAssert(reward.GetRewardAmount() > 0, "rewards", "Reward amount needs to be set in tier " + position);

					previousMinTownHall = reward.GetMinTownHall();
				}

				previousPoints = rewardTier.GetPoints();
			}

			DoFieldAssert(m_rewards.Size() == 0 == (m_days.Size() == 0), "rewards",
							   m_days.Size() != 0 ? "Rewards list can't be empty" : "Rewards list must be empty");
			DoFieldAssert(m_minAbsenceDays > 31, "minAbsenceDays",
							   "Min absence days must be more than 31 days to make sure re-engagement doesn't interrupt Season Challenges");
			DoFieldAssert(m_maxAbsenceDays > m_minAbsenceDays, "maxAbsenceDays", "Max absence days must be higher than min absence days");
			DoFieldAssert(m_minUpgradeScaling >= 0 && m_minUpgradeScaling <= 100, "minUpgradeScaling", "Min upgrade scaling must be in range [0..100]");
			DoFieldAssert(m_maxUpgradeScaling >= 0 && m_maxUpgradeScaling <= 100, "maxUpgradeScaling", "Max upgrade scaling must be in range [0..100]");
			DoFieldAssert(m_minUpgradeScaling <= m_maxUpgradeScaling, "maxUpgradeScaling", "Max upgrade scaling must be higher than or equal to min scaling");
			DoFieldAssert(m_bpMinBonusPercentage >= 0 && m_bpMinBonusPercentage <= 100, "bpMinBonusPercentage",
							   "Min bonus percentage must be in range [0..100]");
			DoFieldAssert(m_bpMaxBonusPercentage >= 0 && m_bpMaxBonusPercentage <= 100, "bpMaxBonusPercentage",
							   "Max bonus percentage must be in range [0..100]");
			DoFieldAssert(m_bpMinBonusPercentage <= m_bpMaxBonusPercentage, "bpMaxBonusPercentage",
							   "Max bonus percentage must be higher than or equal to min bonus percentage");
			DoFieldAssert(m_bpMinBonusDaysLeft >= 0, "bpMinBonusDaysLeft", "Min bonus days left must be in higher than or equal to 0");
			DoFieldAssert(m_bpMinBonusDaysLeft >= m_bpMaxBonusDaysLeft, "bpMaxBonusDaysLeft",
							   "Max bonus days left must be less than or equal to min bonus days left");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("minAbsenceDays", new LogicJSONNumber(m_minAbsenceDays));
			jsonObject.Put("maxAbsenceDays", new LogicJSONNumber(m_maxAbsenceDays));
			jsonObject.Put("minUpgradeScaling", new LogicJSONNumber(m_minUpgradeScaling));
			jsonObject.Put("maxUpgradeScaling", new LogicJSONNumber(m_maxUpgradeScaling));
			jsonObject.Put("trainingBoostHours", new LogicJSONNumber(m_trainingBoostHours));
			jsonObject.Put("starBonusBoostHours", new LogicJSONNumber(m_starBonusBoostHours));
			jsonObject.Put("trainingBoostMultiplier", new LogicJSONNumber(m_trainingBoostMultiplier));
			jsonObject.Put("cooldownDays", new LogicJSONNumber(m_cooldownDays));
			jsonObject.Put("seasonEndDays", new LogicJSONNumber(m_seasonEndDays));
			jsonObject.Put("bpMinBonusDaysLeft", new LogicJSONNumber(m_bpMinBonusDaysLeft));
			jsonObject.Put("bpMaxBonusDaysLeft", new LogicJSONNumber(m_bpMaxBonusDaysLeft));
			jsonObject.Put("bpMinBonusPercentage", new LogicJSONNumber(m_bpMinBonusPercentage));
			jsonObject.Put("bpMaxBonusPercentage", new LogicJSONNumber(m_bpMaxBonusPercentage));

			if (m_rewards.Size() > 0)
			{
				LogicJSONArray rewardTierArray = new LogicJSONArray(m_rewards.Size());

				for (int i = 0; i < m_rewards.Size(); i++)
				{
					rewardTierArray.Add(m_rewards[i].Save());
				}

				jsonObject.Put("rewards", rewardTierArray);
			}

			if (m_thReducedDifficultyAmount.Size() > 0)
			{
				LogicJSONArray reducedDifficultyArray = new LogicJSONArray(m_thReducedDifficultyAmount.Size());

				for (int i = 0; i < m_thReducedDifficultyAmount.Size(); i++)
				{
					reducedDifficultyArray.Add(m_thReducedDifficultyAmount[i].Save());
				}

				jsonObject.Put("thReducedDifficultyAmount", reducedDifficultyArray);
			}

			LogicJSONArray dayArray = new LogicJSONArray(m_days.Size());

			for (int i = 0; i < m_days.Size(); i++)
			{
				LogicJSONObject dayObject = new LogicJSONObject();
				LogicJSONArray taskArray = new LogicJSONArray(m_days[i].Size());

				for (int j = 0; j < m_days[i].Size(); j++)
				{
					LogicJSONHelper.AddDataToArray(taskArray, m_days[i][j]);
				}

				dayObject.Put("tasks", taskArray);
				dayArray.Add(dayObject);
			}

			jsonObject.Put("days", dayArray);

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventReengagement.EVENT_TYPE;
		}

		public int GetMinAbsenceDays()
		{
			return m_minAbsenceDays;
		}

		public int GetMaxAbsenceDays()
		{
			return m_maxAbsenceDays;
		}

		public int GetMinUpgradeScaling()
		{
			return m_minUpgradeScaling;
		}

		public int GetMaxUpgradeScaling()
		{
			return m_maxUpgradeScaling;
		}

		public int GetTrainingBoostHours()
		{
			return m_trainingBoostHours;
		}

		public int GetStarBonusBoostHours()
		{
			return m_starBonusBoostHours;
		}

		public int GetTrainingBoostMultiplier()
		{
			return m_trainingBoostMultiplier;
		}

		public int GetCooldownDays()
		{
			return m_cooldownDays;
		}

		public int GetSeasonEndDays()
		{
			return m_seasonEndDays;
		}

		public int GetBpMinBonusDaysLeft()
		{
			return m_bpMinBonusDaysLeft;
		}

		public int GetBpMaxBonusDaysLeft()
		{
			return m_bpMaxBonusDaysLeft;
		}

		public int GetBpMinBonusPercentage()
		{
			return m_bpMinBonusPercentage;
		}

		public int GetBpMaxBonusPercentage()
		{
			return m_bpMaxBonusPercentage;
		}

		public LogicArrayList<LogicArrayList<LogicData>> GetDays()
		{
			return m_days;
		}

		public LogicArrayList<LogicReengagementRewardTier> GetRewards()
		{
			return m_rewards;
		}

		public LogicArrayList<LogicReengagementReducedDifficulty> GetThReducedDifficultyAmount()
		{
			return m_thReducedDifficultyAmount;
		}
	}
}