namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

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
            this.m_season = null;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_season = new LogicBattlePassSeason();
            this.m_season.Id = this.GetId();
            this.m_season.StartTime = this.GetStartTime();
            this.m_season.EndTime = this.GetEndTime();
            this.m_season.Event = this;

            this.LoadSeason(jsonObject);
        }

        protected virtual void LoadSeason(LogicJSONObject jsonObject)
        {
            this.LoadTasks(jsonObject.GetJSONArray("weeks"));
            this.LoadRewardTiers(jsonObject.GetJSONArray("rewardTiers"));

            int minimumTownHall = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
            int maximumTownHall = LogicJSONHelper.GetInt(jsonObject, "maxTH", 0);

            if (minimumTownHall != 0)
            {
                this.m_season.MinimumTownHall = minimumTownHall;
            }

            if (maximumTownHall != 0)
            {
                this.m_season.MaximumTownHall = maximumTownHall;
            }

            this.m_season.SeasonFlag200 = LogicJSONHelper.GetBool(jsonObject, "resourceScalingEnabled");

            LogicJSONArray taskScoreArray = jsonObject.GetJSONArray("overrideTasksScore");

            for (int i = 0; taskScoreArray != null && i < taskScoreArray.Size(); i++)
            {
                LogicJSONObject taskScoreObject = taskScoreArray.GetJSONObject(i);
                this.m_season.AddOverridenTaskScore((LogicTaskData) LogicJSONHelper.GetLogicData(taskScoreObject, "task", null),
                                                    LogicJSONHelper.GetInt(taskScoreObject, "newScore"));
            }

            this.m_keyRewardImage = this.ParseFile(jsonObject, "keyRewardImage", "png", "ktx");
            this.m_purchasePromotionImage = this.ParseFile(jsonObject, "purchasePromotionImage", "png", "ktx");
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

                this.DoFieldAssert(taskSet.Size() != 0, "weeks", "Task list can't be empty in week " + (i + 1));
                this.m_season.AddTaskSet(taskSet);
                taskCount += taskSet.Size();
            }

            int maxTaskCount = LogicVariableData.GetAllSeasonalPassTaskData().Size();
            this.DoFieldAssert(taskCount <= maxTaskCount, "weeks",
                               string.Format("Number of weekly tasks {0} exceeds the max supported number of tasks {1}", taskCount, maxTaskCount));
        }

        protected void LoadRewardTiers(LogicJSONArray rewardTierArray)
        {
            for (int i = 0; rewardTierArray != null && i < rewardTierArray.Size(); i++)
            {
                LogicJSONObject rewardTierObject = rewardTierArray.GetJSONObject(i);
                int points = LogicJSONHelper.GetInt(rewardTierObject, "points", 0);

                this.DoFieldAssert(points >= 0, "rewardTiers", "Points must be more than 0 in tier " + (i + 1));
                this.DoFieldAssert(i == 0 || points > this.m_season.TierScores[i - 1], "rewardTiers", "Points must be higher than previous in tier " + (i + 1));

                LogicDataSlot freeReward = this.LoadReward(rewardTierObject, "freeReward", i);
                LogicDataSlot premiumReward = this.LoadReward(rewardTierObject, "premiumReward", i);

                this.DoFieldAssert(freeReward != null || premiumReward != null, "rewardTiers", "Either a free or premium reward must be specified in tier " + (i + 1));
                this.m_season.AddRewardTier(points, freeReward, premiumReward);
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

            this.DoFieldAssert(reward.GetCount() > 0, "rewardTiers", string.Format("{0} amount needs to be set in tier {1}", key, tier + 1));
            this.CheckReward(reward);

            return reward;
        }

        private void CheckReward(LogicDataSlot reward)
        {
            LogicData data = reward.GetData();
            int maxCount = int.MaxValue;

            if (data.GetDataType() == LogicDataType.VARIABLE)
            {
                LogicVariableData variableData = (LogicVariableData) data;
                maxCount = variableData.GetMaxValue();

                switch (variableData.GetId())
                {
                    case 39:
                        this.DoFieldAssert(reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingSeasonBankSize(), "rewardTiers",
                                           "Season Bank reward can't be smaller than starting season bank size");
                        break;
                    case 122:
                        this.DoFieldAssert(reward.GetCount() >= LogicDataTables.GetGlobals().GetBattlePassStartingBuilderSeasonBankSize(), "rewardTiers",
                                           "Builder Season Bank reward can't be smaller than starting season bank size");
                        break;
                    case 40:
                        this.DoFieldAssert(reward.GetCount() == 99, "rewardTiers", "Cannot give anything except 1 gem donation");
                        break;
                }

                this.CheckPerkIncreases(this.m_season.FreeTierRewards, reward);
                this.CheckPerkIncreases(this.m_season.PremiumTierRewards, reward);
            }
            else if (data.GetDataType() == LogicDataType.BOOSTER)
            {
                maxCount = ((LogicBoosterData) data).GetMaxItems();
            }

            this.DoFieldAssert(reward.GetCount() <= maxCount, "rewardTiers", string.Format("Cannot give more than {0} for reward {1}", maxCount, data.GetName()));
        }

        private void CheckPerkIncreases(LogicArrayList<LogicDataSlot> previousRewards, LogicDataSlot reward)
        {
            for (int i = 0; i < previousRewards.Size(); i++)
            {
                LogicDataSlot previousReward = previousRewards[i];

                this.DoFieldAssert(previousReward == null || previousReward.GetData() != reward.GetData() || reward.GetCount() > previousReward.GetCount(), "rewardTiers",
                                   string.Format("Giving perk of {0} {1} when more or the same amount has been previously given", reward.GetData().GetName(), reward.GetCount()));
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            this.SaveSeason(jsonObject);
            return jsonObject;
        }

        protected virtual void SaveSeason(LogicJSONObject jsonObject)
        {
            this.SaveTasks(jsonObject, "weeks");
            this.SaveRewardTiers(jsonObject);

            LogicCalendarEvent.SaveFile(jsonObject, "keyRewardImage", this.m_keyRewardImage);
            LogicCalendarEvent.SaveFile(jsonObject, "purchasePromotionImage", this.m_purchasePromotionImage);
            this.SaveLimits(jsonObject);

            LogicJSONArray taskScoreArray = new LogicJSONArray(this.m_season.OverriddenScoreTasks.Size());

            jsonObject.Put("overrideTasksScore", taskScoreArray);

            for (int i = 0; i < this.m_season.OverriddenScoreTasks.Size(); i++)
            {
                LogicJSONObject taskScoreObject = new LogicJSONObject();

                LogicJSONHelper.SetLogicData(taskScoreObject, "task", this.m_season.OverriddenScoreTasks[i]);
                taskScoreObject.Put("newScore", new LogicJSONNumber(this.m_season.OverriddenTaskScores[i]));
                taskScoreArray.Add(taskScoreObject);
            }
        }

        protected void SaveTasks(LogicJSONObject jsonObject, string key)
        {
            LogicJSONArray taskSetArray = new LogicJSONArray(this.m_season.TaskSets.Size());

            jsonObject.Put(key, taskSetArray);

            for (int i = 0; i < this.m_season.TaskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = this.m_season.GetTaskSet(i);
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
            LogicJSONArray rewardTierArray = new LogicJSONArray(this.m_season.TierScores.Size());

            jsonObject.Put("rewardTiers", rewardTierArray);

            for (int i = 0; i < this.m_season.TierScores.Size(); i++)
            {
                LogicJSONObject rewardTierObject = new LogicJSONObject();

                rewardTierObject.Put("points", new LogicJSONNumber(this.m_season.TierScores[i]));
                LogicCalendarEventBattlePassSeason.SaveReward(rewardTierObject, "freeReward", this.m_season.FreeTierRewards[i]);
                LogicCalendarEventBattlePassSeason.SaveReward(rewardTierObject, "premiumReward", this.m_season.PremiumTierRewards[i]);
                rewardTierArray.Add(rewardTierObject);
            }
        }

        protected void SaveLimits(LogicJSONObject jsonObject)
        {
            jsonObject.Put("minTH", new LogicJSONNumber(this.m_season.MinimumTownHall));
            jsonObject.Put("maxTH", new LogicJSONNumber(this.m_season.MaximumTownHall));
            jsonObject.Put("resourceScalingEnabled", new LogicJSONBoolean(this.m_season.SeasonFlag200));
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
            this.m_season.StartTime = this.GetStartTime();
            this.m_season.EndTime = this.GetEndTime();
        }

        public override bool HasEventEntry()
        {
            return this.GetSCFile() != null;
        }

        public LogicBattlePassSeason GetSeason()
        {
            return this.m_season;
        }
    }
}
