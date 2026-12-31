namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventReengagement : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 29;

        private int m_minAbsenceDays;
        private int m_maxAbsenceDays;
        private int m_minUpgradeScaling;
        private int m_maxUpgradeScaling;
        private int m_starBonusBoostHours;
        private int m_cooldownDays;
        private int m_seasonEndDays;
        private int m_bpMinBonusDaysLeft;
        private int m_bpMaxBonusDaysLeft;
        private int m_bpMinBonusPercentage;
        private int m_bpMaxBonusPercentage;
        private int m_lootBattlesToUnlockRanked;
        private bool m_enableIntro;
        private bool m_enableBattle;
        private bool m_enableApology;
        private bool m_enableLootcart;
        private bool m_enableBuilder;
        private bool m_enableLaboratory;

        private readonly LogicArrayList<LogicArrayList<LogicData>> m_days = new LogicArrayList<LogicArrayList<LogicData>>();
        private readonly LogicArrayList<LogicReengagementRewardTier> m_rewards = new LogicArrayList<LogicReengagementRewardTier>();
        private readonly LogicArrayList<LogicReengagementReducedDifficulty> m_thReducedDifficultyAmount = new LogicArrayList<LogicReengagementReducedDifficulty>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_minAbsenceDays = jsonObject.GetJSONNumber("minAbsenceDays")?.GetIntValue() ?? 0;
            this.m_maxAbsenceDays = jsonObject.GetJSONNumber("maxAbsenceDays")?.GetIntValue() ?? 0;
            this.m_minUpgradeScaling = jsonObject.GetJSONNumber("minUpgradeScaling")?.GetIntValue() ?? 0;
            this.m_maxUpgradeScaling = jsonObject.GetJSONNumber("maxUpgradeScaling")?.GetIntValue() ?? 0;
            this.m_starBonusBoostHours = jsonObject.GetJSONNumber("starBonusBoostHours")?.GetIntValue() ?? 0;
            this.m_cooldownDays = jsonObject.GetJSONNumber("cooldownDays")?.GetIntValue() ?? 0;
            this.m_seasonEndDays = jsonObject.GetJSONNumber("seasonEndDays")?.GetIntValue() ?? 0;
            this.m_bpMinBonusDaysLeft = jsonObject.GetJSONNumber("bpMinBonusDaysLeft")?.GetIntValue() ?? 0;
            this.m_bpMaxBonusDaysLeft = jsonObject.GetJSONNumber("bpMaxBonusDaysLeft")?.GetIntValue() ?? 0;
            this.m_bpMinBonusPercentage = jsonObject.GetJSONNumber("bpMinBonusPercentage")?.GetIntValue() ?? 0;
            this.m_bpMaxBonusPercentage = jsonObject.GetJSONNumber("bpMaxBonusPercentage")?.GetIntValue() ?? 0;
            this.m_lootBattlesToUnlockRanked = jsonObject.GetJSONNumber("lootBattlesToUnlockRanked")?.GetIntValue() ?? 0;
            this.m_enableIntro = LogicJSONHelper.GetBool(jsonObject, "enableIntro", true);
            this.m_enableBattle = LogicJSONHelper.GetBool(jsonObject, "enableBattle", true);
            this.m_enableApology = LogicJSONHelper.GetBool(jsonObject, "enableApology", true);
            this.m_enableLootcart = LogicJSONHelper.GetBool(jsonObject, "enableLootcart", true);
            this.m_enableBuilder = LogicJSONHelper.GetBool(jsonObject, "enableBuilder", true);
            this.m_enableLaboratory = LogicJSONHelper.GetBool(jsonObject, "enableLaboratory", true);

            this.m_rewards.Clear();
            this.m_thReducedDifficultyAmount.Clear();
            this.m_days.Clear();

            LogicJSONArray rewardTierArray = jsonObject.GetJSONArray("rewards");

            for (int i = 0; rewardTierArray != null && i < rewardTierArray.Size(); i++)
            {
                LogicReengagementRewardTier rewardTier = new LogicReengagementRewardTier();
                rewardTier.Load(rewardTierArray.GetJSONObject(i));
                this.m_rewards.Add(rewardTier);
            }

            LogicJSONArray reducedDifficultyArray = jsonObject.GetJSONArray("thReducedDifficultyAmount");

            for (int i = 0; reducedDifficultyArray != null && i < reducedDifficultyArray.Size(); i++)
            {
                LogicReengagementReducedDifficulty reducedDifficulty = new LogicReengagementReducedDifficulty();
                reducedDifficulty.Load(reducedDifficultyArray.GetJSONObject(i));
                this.m_thReducedDifficultyAmount.Add(reducedDifficulty);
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

                this.m_days.Add(tasks);
            }

            this.CheckFields();
        }

        private void CheckFields()
        {
            int previousPoints = -1;

            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                LogicReengagementRewardTier rewardTier = this.m_rewards[i];

                this.DoFieldAssert(rewardTier.GetPoints() > previousPoints, "rewards", "Points must be higher than previous in tier " + (i + 1));
                this.DoFieldAssert(rewardTier.GetRewardCount() > 0, "rewards", "Rewards needs to be set in tier " + (i + 1));

                int previousMinTownHall = -1;

                for (int j = 0; j < rewardTier.GetRewardCount(); j++)
                {
                    LogicReengagementRewardType reward = rewardTier.GetReward(j);
                    string position = (i + 1) + " | " + (j + 1);

                    this.DoFieldAssert(reward.GetMinTownHall() > previousMinTownHall, "rewards", "minTH must be higher than previous " + position);
                    this.DoFieldAssert(reward.GetReward() != null, "rewards", "Reward needs to be set in tier " + position);
                    this.DoFieldAssert(reward.GetRewardAmount() > 0, "rewards", "Reward amount needs to be set in tier " + position);

                    previousMinTownHall = reward.GetMinTownHall();
                }

                previousPoints = rewardTier.GetPoints();
            }

            this.DoFieldAssert(this.m_rewards.Size() == 0 == (this.m_days.Size() == 0), "rewards",
                               this.m_days.Size() != 0 ? "Rewards list can't be empty" : "Rewards list must be empty");
            this.DoFieldAssert(this.m_minAbsenceDays > 31, "minAbsenceDays",
                               "Min absence days must be more than 31 days to make sure re-engagement doesn't interrupt Season Challenges");
            this.DoFieldAssert(this.m_maxAbsenceDays > this.m_minAbsenceDays, "maxAbsenceDays", "Max absence days must be higher than min absence days");
            this.DoFieldAssert(this.m_minUpgradeScaling >= 0 && this.m_minUpgradeScaling <= 100, "minUpgradeScaling", "Min upgrade scaling must be in range [0..100]");
            this.DoFieldAssert(this.m_maxUpgradeScaling >= 0 && this.m_maxUpgradeScaling <= 100, "maxUpgradeScaling", "Max upgrade scaling must be in range [0..100]");
            this.DoFieldAssert(this.m_minUpgradeScaling <= this.m_maxUpgradeScaling, "maxUpgradeScaling", "Max upgrade scaling must be higher than or equal to min scaling");
            this.DoFieldAssert(this.m_bpMinBonusPercentage >= 0 && this.m_bpMinBonusPercentage <= 100, "bpMinBonusPercentage",
                               "Min bonus percentage must be in range [0..100]");
            this.DoFieldAssert(this.m_bpMaxBonusPercentage >= 0 && this.m_bpMaxBonusPercentage <= 100, "bpMaxBonusPercentage",
                               "Max bonus percentage must be in range [0..100]");
            this.DoFieldAssert(this.m_bpMinBonusPercentage <= this.m_bpMaxBonusPercentage, "bpMaxBonusPercentage",
                               "Max bonus percentage must be higher than or equal to min bonus percentage");
            this.DoFieldAssert(this.m_bpMinBonusDaysLeft >= 0, "bpMinBonusDaysLeft", "Min bonus days left must be in higher than or equal to 0");
            this.DoFieldAssert(this.m_bpMinBonusDaysLeft >= this.m_bpMaxBonusDaysLeft, "bpMaxBonusDaysLeft",
                               "Max bonus days left must be less than or equal to min bonus days left");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("minAbsenceDays", new LogicJSONNumber(this.m_minAbsenceDays));
            jsonObject.Put("maxAbsenceDays", new LogicJSONNumber(this.m_maxAbsenceDays));
            jsonObject.Put("minUpgradeScaling", new LogicJSONNumber(this.m_minUpgradeScaling));
            jsonObject.Put("maxUpgradeScaling", new LogicJSONNumber(this.m_maxUpgradeScaling));
            jsonObject.Put("starBonusBoostHours", new LogicJSONNumber(this.m_starBonusBoostHours));
            jsonObject.Put("cooldownDays", new LogicJSONNumber(this.m_cooldownDays));
            jsonObject.Put("seasonEndDays", new LogicJSONNumber(this.m_seasonEndDays));
            jsonObject.Put("bpMinBonusDaysLeft", new LogicJSONNumber(this.m_bpMinBonusDaysLeft));
            jsonObject.Put("bpMaxBonusDaysLeft", new LogicJSONNumber(this.m_bpMaxBonusDaysLeft));
            jsonObject.Put("bpMinBonusPercentage", new LogicJSONNumber(this.m_bpMinBonusPercentage));
            jsonObject.Put("bpMaxBonusPercentage", new LogicJSONNumber(this.m_bpMaxBonusPercentage));
            jsonObject.Put("lootBattlesToUnlockRanked", new LogicJSONNumber(this.m_lootBattlesToUnlockRanked));

            if (this.m_rewards.Size() > 0)
            {
                LogicJSONArray rewardTierArray = new LogicJSONArray(this.m_rewards.Size());

                for (int i = 0; i < this.m_rewards.Size(); i++)
                {
                    rewardTierArray.Add(this.m_rewards[i].Save());
                }

                jsonObject.Put("rewards", rewardTierArray);
            }

            if (this.m_thReducedDifficultyAmount.Size() > 0)
            {
                LogicJSONArray reducedDifficultyArray = new LogicJSONArray(this.m_thReducedDifficultyAmount.Size());

                for (int i = 0; i < this.m_thReducedDifficultyAmount.Size(); i++)
                {
                    reducedDifficultyArray.Add(this.m_thReducedDifficultyAmount[i].Save());
                }

                jsonObject.Put("thReducedDifficultyAmount", reducedDifficultyArray);
            }

            LogicJSONArray dayArray = new LogicJSONArray(this.m_days.Size());

            for (int i = 0; i < this.m_days.Size(); i++)
            {
                LogicJSONObject dayObject = new LogicJSONObject();
                LogicJSONArray taskArray = new LogicJSONArray(this.m_days[i].Size());

                for (int j = 0; j < this.m_days[i].Size(); j++)
                {
                    LogicJSONHelper.AddDataToArray(taskArray, this.m_days[i][j]);
                }

                dayObject.Put("tasks", taskArray);
                dayArray.Add(dayObject);
            }

            jsonObject.Put("days", dayArray);
            jsonObject.Put("enableIntro", new LogicJSONBoolean(this.m_enableIntro));
            jsonObject.Put("enableBattle", new LogicJSONBoolean(this.m_enableBattle));
            jsonObject.Put("enableApology", new LogicJSONBoolean(this.m_enableApology));
            jsonObject.Put("enableLootcart", new LogicJSONBoolean(this.m_enableLootcart));
            jsonObject.Put("enableBuilder", new LogicJSONBoolean(this.m_enableBuilder));
            jsonObject.Put("enableLaboratory", new LogicJSONBoolean(this.m_enableLaboratory));

            return jsonObject;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventReengagement.EVENT_TYPE;
        }

        public int GetMinAbsenceDays()
        {
            return this.m_minAbsenceDays;
        }

        public int GetMaxAbsenceDays()
        {
            return this.m_maxAbsenceDays;
        }

        public int GetMinUpgradeScaling()
        {
            return this.m_minUpgradeScaling;
        }

        public int GetMaxUpgradeScaling()
        {
            return this.m_maxUpgradeScaling;
        }

        public int GetStarBonusBoostHours()
        {
            return this.m_starBonusBoostHours;
        }

        public int GetCooldownDays()
        {
            return this.m_cooldownDays;
        }

        public int GetLootBattlesToUnlockRanked()
        {
            return this.m_lootBattlesToUnlockRanked;
        }

        public bool IsIntroEnabled()
        {
            return this.m_enableIntro;
        }

        public bool IsBattleEnabled()
        {
            return this.m_enableBattle;
        }

        public bool IsApologyEnabled()
        {
            return this.m_enableApology;
        }

        public bool IsLootCartEnabled()
        {
            return this.m_enableLootcart;
        }

        public bool IsBuilderEnabled()
        {
            return this.m_enableBuilder;
        }

        public bool IsLaboratoryEnabled()
        {
            return this.m_enableLaboratory;
        }

        public int GetSeasonEndDays()
        {
            return this.m_seasonEndDays;
        }

        public int GetBpMinBonusDaysLeft()
        {
            return this.m_bpMinBonusDaysLeft;
        }

        public int GetBpMaxBonusDaysLeft()
        {
            return this.m_bpMaxBonusDaysLeft;
        }

        public int GetBpMinBonusPercentage()
        {
            return this.m_bpMinBonusPercentage;
        }

        public int GetBpMaxBonusPercentage()
        {
            return this.m_bpMaxBonusPercentage;
        }

        public LogicArrayList<LogicArrayList<LogicData>> GetDays()
        {
            return this.m_days;
        }

        public LogicArrayList<LogicReengagementRewardTier> GetRewards()
        {
            return this.m_rewards;
        }

        public LogicArrayList<LogicReengagementReducedDifficulty> GetThReducedDifficultyAmount()
        {
            return this.m_thReducedDifficultyAmount;
        }
    }
}
