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

		private int i_minAbsenceDays;
		private int i_maxAbsenceDays;
		private int i_minUpgradeScaling;
		private int i_maxUpgradeScaling;
		private int i_trainingBoostHours;
		private int i_starBonusBoostHours;
		private int i_trainingBoostMultiplier;
		private int i_cooldownDays;
		private int i_seasonEndDays;
		private int i_bpMinBonusDaysLeft;
		private int i_bpMaxBonusDaysLeft;
		private int i_bpMinBonusPercentage;
		private int i_bpMaxBonusPercentage;

		private readonly LogicArrayList<LogicArrayList<LogicData>> m_days = new LogicArrayList<LogicArrayList<LogicData>>();
		private readonly LogicArrayList<LogicReengagementRewardTier> m_rewards = new LogicArrayList<LogicReengagementRewardTier>();
		private readonly LogicArrayList<LogicReengagementReducedDifficulty> m_thReducedDifficultyAmount = new LogicArrayList<LogicReengagementReducedDifficulty>();

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_minAbsenceDays = LogicJSONHelper.GetInt(jsonObject, "minAbsenceDays", 0);
			i_maxAbsenceDays = LogicJSONHelper.GetInt(jsonObject, "maxAbsenceDays", 0);
			i_minUpgradeScaling = LogicJSONHelper.GetInt(jsonObject, "minUpgradeScaling", 0);
			i_maxUpgradeScaling = LogicJSONHelper.GetInt(jsonObject, "maxUpgradeScaling", 0);
			i_trainingBoostHours = LogicJSONHelper.GetInt(jsonObject, "trainingBoostHours", 0);
			i_starBonusBoostHours = LogicJSONHelper.GetInt(jsonObject, "starBonusBoostHours", 0);
			i_trainingBoostMultiplier = LogicJSONHelper.GetInt(jsonObject, "trainingBoostMultiplier", 0);
			i_cooldownDays = LogicJSONHelper.GetInt(jsonObject, "cooldownDays", 0);
			i_seasonEndDays = LogicJSONHelper.GetInt(jsonObject, "seasonEndDays", 0);
			i_bpMinBonusDaysLeft = LogicJSONHelper.GetInt(jsonObject, "bpMinBonusDaysLeft", 0);
			i_bpMaxBonusDaysLeft = LogicJSONHelper.GetInt(jsonObject, "bpMaxBonusDaysLeft", 0);
			i_bpMinBonusPercentage = LogicJSONHelper.GetInt(jsonObject, "bpMinBonusPercentage", 0);
			i_bpMaxBonusPercentage = LogicJSONHelper.GetInt(jsonObject, "bpMaxBonusPercentage", 0);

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
			DoFieldAssert(i_minAbsenceDays > 31, "minAbsenceDays",
							   "Min absence days must be more than 31 days to make sure re-engagement doesn't interrupt Season Challenges");
			DoFieldAssert(i_maxAbsenceDays > i_minAbsenceDays, "maxAbsenceDays", "Max absence days must be higher than min absence days");
			DoFieldAssert(i_minUpgradeScaling >= 0 && i_minUpgradeScaling <= 100, "minUpgradeScaling", "Min upgrade scaling must be in range [0..100]");
			DoFieldAssert(i_maxUpgradeScaling >= 0 && i_maxUpgradeScaling <= 100, "maxUpgradeScaling", "Max upgrade scaling must be in range [0..100]");
			DoFieldAssert(i_minUpgradeScaling <= i_maxUpgradeScaling, "maxUpgradeScaling", "Max upgrade scaling must be higher than or equal to min scaling");
			DoFieldAssert(i_bpMinBonusPercentage >= 0 && i_bpMinBonusPercentage <= 100, "bpMinBonusPercentage",
							   "Min bonus percentage must be in range [0..100]");
			DoFieldAssert(i_bpMaxBonusPercentage >= 0 && i_bpMaxBonusPercentage <= 100, "bpMaxBonusPercentage",
							   "Max bonus percentage must be in range [0..100]");
			DoFieldAssert(i_bpMinBonusPercentage <= i_bpMaxBonusPercentage, "bpMaxBonusPercentage",
							   "Max bonus percentage must be higher than or equal to min bonus percentage");
			DoFieldAssert(i_bpMinBonusDaysLeft >= 0, "bpMinBonusDaysLeft", "Min bonus days left must be in higher than or equal to 0");
			DoFieldAssert(i_bpMinBonusDaysLeft >= i_bpMaxBonusDaysLeft, "bpMaxBonusDaysLeft",
							   "Max bonus days left must be less than or equal to min bonus days left");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("minAbsenceDays", new LogicJSONNumber(i_minAbsenceDays));
			jsonObject.Put("maxAbsenceDays", new LogicJSONNumber(i_maxAbsenceDays));
			jsonObject.Put("minUpgradeScaling", new LogicJSONNumber(i_minUpgradeScaling));
			jsonObject.Put("maxUpgradeScaling", new LogicJSONNumber(i_maxUpgradeScaling));
			jsonObject.Put("trainingBoostHours", new LogicJSONNumber(i_trainingBoostHours));
			jsonObject.Put("starBonusBoostHours", new LogicJSONNumber(i_starBonusBoostHours));
			jsonObject.Put("trainingBoostMultiplier", new LogicJSONNumber(i_trainingBoostMultiplier));
			jsonObject.Put("cooldownDays", new LogicJSONNumber(i_cooldownDays));
			jsonObject.Put("seasonEndDays", new LogicJSONNumber(i_seasonEndDays));
			jsonObject.Put("bpMinBonusDaysLeft", new LogicJSONNumber(i_bpMinBonusDaysLeft));
			jsonObject.Put("bpMaxBonusDaysLeft", new LogicJSONNumber(i_bpMaxBonusDaysLeft));
			jsonObject.Put("bpMinBonusPercentage", new LogicJSONNumber(i_bpMinBonusPercentage));
			jsonObject.Put("bpMaxBonusPercentage", new LogicJSONNumber(i_bpMaxBonusPercentage));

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
			return i_minAbsenceDays;
		}

		public int GetMaxAbsenceDays()
		{
			return i_maxAbsenceDays;
		}

		public int GetMinUpgradeScaling()
		{
			return i_minUpgradeScaling;
		}

		public int GetMaxUpgradeScaling()
		{
			return i_maxUpgradeScaling;
		}

		public int GetTrainingBoostHours()
		{
			return i_trainingBoostHours;
		}

		public int GetStarBonusBoostHours()
		{
			return i_starBonusBoostHours;
		}

		public int GetTrainingBoostMultiplier()
		{
			return i_trainingBoostMultiplier;
		}

		public int GetCooldownDays()
		{
			return i_cooldownDays;
		}

		public int GetSeasonEndDays()
		{
			return i_seasonEndDays;
		}

		public int GetBpMinBonusDaysLeft()
		{
			return i_bpMinBonusDaysLeft;
		}

		public int GetBpMaxBonusDaysLeft()
		{
			return i_bpMaxBonusDaysLeft;
		}

		public int GetBpMinBonusPercentage()
		{
			return i_bpMinBonusPercentage;
		}

		public int GetBpMaxBonusPercentage()
		{
			return i_bpMaxBonusPercentage;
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