using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventStreak: the tiers of the event that rewards attacks on days in a row.</summary>
	public class LogicCalendarEventStreak : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 36;

		private const int GEM_DONATION_VARIABLE = 40;

		private readonly LogicArrayList<LogicDataSlot> m_freeRewards = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_streakTierParameters = new LogicArrayList<int>();
		private readonly LogicArrayList<int> m_streakTierLeagueBonusMultiplier = new LogicArrayList<int>();

		private int i_minTownHallLevel;
		private int i_streakType;
		private int i_streakCycleDurationMinutes;
		private int i_rushGemCostPercent;
		private int i_continueStreakGemCostPerCycle;

		public override void Destruct()
		{
			base.Destruct();
			m_freeRewards.Clear();
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_tierScores"), m_tierScores, 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTierParameters"), m_streakTierParameters, 0);
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTierLeagueBonusMultiplier"), m_streakTierLeagueBonusMultiplier, 0);
			i_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 0);
			i_streakType = LogicJSONHelper.GetInt(jsonObject, "m_streakType", 0);
			i_streakCycleDurationMinutes = LogicJSONHelper.GetInt(jsonObject, "streakCycleDurationMinutes", 0);
			i_rushGemCostPercent = LogicJSONHelper.GetInt(jsonObject, "rushGemCostPercent", 0);
			i_continueStreakGemCostPerCycle = LogicJSONHelper.GetInt(jsonObject, "continueStreakGemCostPerCycle", 0);

			// Native adds the tiers to the lists above, so an event that was saved before has each parameter twice.
			LogicJSONArray tierArray = jsonObject.GetJSONArray("streakTiers");

			for (int i = 0; tierArray != null && i < tierArray.Size(); i++)
			{
				LogicJSONObject tierObject = tierArray.GetJSONObject(i);
				LogicData rewardData = LogicJSONHelper.GetLogicData(tierObject, "freeReward", null);
				LogicDataSlot reward = null;

				if (rewardData != null)
				{
					reward = new LogicDataSlot(rewardData, LogicJSONHelper.GetInt(tierObject, "freeRewardAmount", 0));

					DoFieldAssert(reward.GetCount() > 0, "rewardTiers", "Free reward amount needs to be set in tier " + (i + 1));
					DoFieldAssert(i == tierArray.Size() - 1, "rewardTiers", "Only last tier can have free reward, but tier " + (i + 1) + " has free reward set");
					CheckReward(reward);
				}

				m_freeRewards.Add(reward);
				m_streakTierParameters.Add(LogicJSONHelper.GetInt(tierObject, "streakTierParameter", 0));
				m_streakTierLeagueBonusMultiplier.Add(LogicJSONHelper.GetInt(tierObject, "leagueBonusMultiplier", 0));
			}
		}

		private void CheckReward(LogicDataSlot reward)
		{
			if (reward.GetData() is LogicVariableData variableData)
			{
				DoAssert(reward.GetCount() <= variableData.GetMaxValue(),
							  string.Format("Cannot give more than {0} for reward {1}", variableData.GetMaxValue(), variableData.GetName()));
				DoAssert(variableData.GetId() != LogicCalendarEventStreak.GEM_DONATION_VARIABLE || reward.GetCount() == 99,
							  "Cannot give anything except 1 gem donation");

				for (int i = 0; i < m_freeRewards.Size(); i++)
				{
					DoAssert(m_freeRewards[i] == null || m_freeRewards[i].GetData() != variableData || m_freeRewards[i].GetCount() < reward.GetCount(),
								  string.Format("Giving perk of {0} {1} when more or the same amount has been previously given", variableData.GetName(), reward.GetCount()));
				}
			}
			else if (reward.GetData() is LogicBoosterData boosterData)
			{
				DoAssert(reward.GetCount() <= boosterData.GetMaxItems(),
							  string.Format("Cannot give more than {0} for reward {1}", boosterData.GetMaxItems(), boosterData.GetName()));
			}
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			if (m_tierScores.Size() >= 1)
			{
				jsonObject.Put("m_tierScores", LogicJSONHelper.CreateJSONArray(m_tierScores));
			}

			if (m_streakTierParameters.Size() >= 1)
			{
				jsonObject.Put("m_streakTierParameters", LogicJSONHelper.CreateJSONArray(m_streakTierParameters));
			}

			if (m_streakTierLeagueBonusMultiplier.Size() >= 1)
			{
				jsonObject.Put("m_streakTierLeagueBonusMultiplier", LogicJSONHelper.CreateJSONArray(m_streakTierLeagueBonusMultiplier));
			}

			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(i_minTownHallLevel));
			jsonObject.Put("m_streakType", new LogicJSONNumber(i_streakType));
			jsonObject.Put("streakCycleDurationMinutes", new LogicJSONNumber(i_streakCycleDurationMinutes));
			jsonObject.Put("rushGemCostPercent", new LogicJSONNumber(i_rushGemCostPercent));
			jsonObject.Put("continueStreakGemCostPerCycle", new LogicJSONNumber(i_continueStreakGemCostPerCycle));

			LogicJSONArray tierArray = new LogicJSONArray(m_freeRewards.Size());

			for (int i = 0; i < m_freeRewards.Size(); i++)
			{
				LogicJSONObject tierObject = new LogicJSONObject();

				if (m_freeRewards[i] != null)
				{
					LogicJSONHelper.SetLogicData(tierObject, "freeReward", m_freeRewards[i].GetData());
					tierObject.Put("freeRewardAmount", new LogicJSONNumber(m_freeRewards[i].GetCount()));
				}

				tierObject.Put("streakTierParameter", new LogicJSONNumber(m_streakTierParameters[i]));
				tierObject.Put("leagueBonusMultiplier", new LogicJSONNumber(m_streakTierLeagueBonusMultiplier[i]));
				tierArray.Add(tierObject);
			}

			jsonObject.Put("streakTiers", tierArray);

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventStreak.EVENT_TYPE;
		}

		public LogicArrayList<LogicDataSlot> GetFreeRewards()
		{
			return m_freeRewards;
		}

		public LogicArrayList<int> GetStreakTierParameters()
		{
			return m_streakTierParameters;
		}

		public int GetStreakTierLeagueBonusMultiplier(int tier)
		{
			return m_streakTierLeagueBonusMultiplier[tier];
		}

		public int GetMinTownHallLevel()
		{
			return i_minTownHallLevel;
		}

		public int GetStreakCycleDurationMinutes()
		{
			return i_streakCycleDurationMinutes;
		}

		public int GetRushGemCostPercent()
		{
			return i_rushGemCostPercent;
		}

		public int GetContinueStreakGemCostPerCycle()
		{
			return i_continueStreakGemCostPerCycle;
		}
	}
}