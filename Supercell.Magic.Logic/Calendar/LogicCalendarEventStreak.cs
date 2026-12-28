namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventStreak: the tiers of the event that rewards attacks on days in a row.</summary>
    public class LogicCalendarEventStreak : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 36;

        private const int GEM_DONATION_VARIABLE = 40;

        private readonly LogicArrayList<LogicDataSlot> m_freeRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_streakTierParameters = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_streakTierLeagueBonusMultiplier = new LogicArrayList<int>();

        private int m_minTownHallLevel;
        private int m_streakType;
        private int m_streakCycleDurationMinutes;
        private int m_rushGemCostPercent;
        private int m_continueStreakGemCostPerCycle;

        public override void Destruct()
        {
            base.Destruct();
            this.m_freeRewards.Clear();
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_tierScores"), this.m_tierScores, 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTierParameters"), this.m_streakTierParameters, 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_streakTierLeagueBonusMultiplier"), this.m_streakTierLeagueBonusMultiplier, 0);
            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 0);
            this.m_streakType = LogicJSONHelper.GetInt(jsonObject, "m_streakType", 0);
            this.m_streakCycleDurationMinutes = LogicJSONHelper.GetInt(jsonObject, "streakCycleDurationMinutes", 0);
            this.m_rushGemCostPercent = LogicJSONHelper.GetInt(jsonObject, "rushGemCostPercent", 0);
            this.m_continueStreakGemCostPerCycle = LogicJSONHelper.GetInt(jsonObject, "continueStreakGemCostPerCycle", 0);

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

                    this.DoFieldAssert(reward.GetCount() > 0, "rewardTiers", "Free reward amount needs to be set in tier " + (i + 1));
                    this.DoFieldAssert(i == tierArray.Size() - 1, "rewardTiers", "Only last tier can have free reward, but tier " + (i + 1) + " has free reward set");
                    this.CheckReward(reward);
                }

                this.m_freeRewards.Add(reward);
                this.m_streakTierParameters.Add(LogicJSONHelper.GetInt(tierObject, "streakTierParameter", 0));
                this.m_streakTierLeagueBonusMultiplier.Add(LogicJSONHelper.GetInt(tierObject, "leagueBonusMultiplier", 0));
            }
        }

        private void CheckReward(LogicDataSlot reward)
        {
            if (reward.GetData() is LogicVariableData variableData)
            {
                this.DoAssert(reward.GetCount() <= variableData.GetMaxValue(),
                              string.Format("Cannot give more than {0} for reward {1}", variableData.GetMaxValue(), variableData.GetName()));
                this.DoAssert(variableData.GetId() != LogicCalendarEventStreak.GEM_DONATION_VARIABLE || reward.GetCount() == 99,
                              "Cannot give anything except 1 gem donation");

                for (int i = 0; i < this.m_freeRewards.Size(); i++)
                {
                    this.DoAssert(this.m_freeRewards[i] == null || this.m_freeRewards[i].GetData() != variableData || this.m_freeRewards[i].GetCount() < reward.GetCount(),
                                  string.Format("Giving perk of {0} {1} when more or the same amount has been previously given", variableData.GetName(), reward.GetCount()));
                }
            }
            else if (reward.GetData() is LogicBoosterData boosterData)
            {
                this.DoAssert(reward.GetCount() <= boosterData.GetMaxItems(),
                              string.Format("Cannot give more than {0} for reward {1}", boosterData.GetMaxItems(), boosterData.GetName()));
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_tierScores.Size() >= 1)
            {
                jsonObject.Put("m_tierScores", LogicJSONHelper.CreateJSONArray(this.m_tierScores));
            }

            if (this.m_streakTierParameters.Size() >= 1)
            {
                jsonObject.Put("m_streakTierParameters", LogicJSONHelper.CreateJSONArray(this.m_streakTierParameters));
            }

            if (this.m_streakTierLeagueBonusMultiplier.Size() >= 1)
            {
                jsonObject.Put("m_streakTierLeagueBonusMultiplier", LogicJSONHelper.CreateJSONArray(this.m_streakTierLeagueBonusMultiplier));
            }

            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel));
            jsonObject.Put("m_streakType", new LogicJSONNumber(this.m_streakType));
            jsonObject.Put("streakCycleDurationMinutes", new LogicJSONNumber(this.m_streakCycleDurationMinutes));
            jsonObject.Put("rushGemCostPercent", new LogicJSONNumber(this.m_rushGemCostPercent));
            jsonObject.Put("continueStreakGemCostPerCycle", new LogicJSONNumber(this.m_continueStreakGemCostPerCycle));

            LogicJSONArray tierArray = new LogicJSONArray(this.m_freeRewards.Size());

            for (int i = 0; i < this.m_freeRewards.Size(); i++)
            {
                LogicJSONObject tierObject = new LogicJSONObject();

                if (this.m_freeRewards[i] != null)
                {
                    LogicJSONHelper.SetLogicData(tierObject, "freeReward", this.m_freeRewards[i].GetData());
                    tierObject.Put("freeRewardAmount", new LogicJSONNumber(this.m_freeRewards[i].GetCount()));
                }

                tierObject.Put("streakTierParameter", new LogicJSONNumber(this.m_streakTierParameters[i]));
                tierObject.Put("leagueBonusMultiplier", new LogicJSONNumber(this.m_streakTierLeagueBonusMultiplier[i]));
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
            return this.m_freeRewards;
        }

        public LogicArrayList<int> GetStreakTierParameters()
        {
            return this.m_streakTierParameters;
        }

        public int GetStreakTierLeagueBonusMultiplier(int tier)
        {
            return this.m_streakTierLeagueBonusMultiplier[tier];
        }

        public int GetMinTownHallLevel()
        {
            return this.m_minTownHallLevel;
        }

        public int GetStreakCycleDurationMinutes()
        {
            return this.m_streakCycleDurationMinutes;
        }

        public int GetRushGemCostPercent()
        {
            return this.m_rushGemCostPercent;
        }

        public int GetContinueStreakGemCostPerCycle()
        {
            return this.m_continueStreakGemCostPerCycle;
        }
    }
}
