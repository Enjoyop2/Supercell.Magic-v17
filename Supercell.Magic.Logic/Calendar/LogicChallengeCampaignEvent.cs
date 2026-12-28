namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicChallengeCampaignEvent: a campaign of maps that open day by day, with rewards for their stars.</summary>
    public class LogicChallengeCampaignEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 38;

        private bool m_availableInVillage;
        private bool m_availableInBuilderBase;
        private int m_minTownHallLevel;

        private LogicCalendarInlineFile m_tutorialCsv;

        private readonly LogicArrayList<LogicCampaignChallengeData> m_levels = new LogicArrayList<LogicCampaignChallengeData>();
        private readonly LogicArrayList<int> m_levelUnlockTimes = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_rewardStars = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_rewardTypes = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<int> m_rewardQuantities = new LogicArrayList<int>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_availableInVillage = LogicJSONHelper.GetBool(jsonObject, "availableInVillage");
            this.m_availableInBuilderBase = LogicJSONHelper.GetBool(jsonObject, "availableInBuilderBase");

            LogicJSONArray levelArray = jsonObject.GetJSONArray("levels");

            for (int i = 0; levelArray != null && i < levelArray.Size(); i++)
            {
                LogicJSONObject levelObject = levelArray.GetJSONObject(i);

                this.m_levels.Add(new LogicCampaignChallengeData(levelObject, i, this.GetId()));
                this.m_levelUnlockTimes.Add(LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(levelObject, "availableFrom"), false));
            }

            LogicJSONArray rewardArray = jsonObject.GetJSONArray("rewards");

            for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
            {
                LogicJSONObject rewardObject = rewardArray.GetJSONObject(i);

                this.m_rewardStars.Add(LogicJSONHelper.GetInt(rewardObject, "stars"));
                this.m_rewardTypes.Add(LogicJSONHelper.GetLogicData(rewardObject, "type"));
                this.m_rewardQuantities.Add(LogicJSONHelper.GetInt(rewardObject, "quantity"));
            }

            LogicJSONObject tutorialObject = jsonObject.GetJSONObject("tutorialCsv");

            if (tutorialObject != null)
            {
                this.m_tutorialCsv = new LogicCalendarInlineFile(tutorialObject);
            }

            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("availableInVillage", new LogicJSONBoolean(this.m_availableInVillage));
            jsonObject.Put("availableInBuilderBase", new LogicJSONBoolean(this.m_availableInBuilderBase));

            LogicJSONArray levelArray = new LogicJSONArray(this.m_levels.Size());

            for (int i = 0; i < this.m_levels.Size(); i++)
            {
                LogicJSONObject levelObject = this.m_levels[i].Save();

                levelObject.Put("availableFrom", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_levelUnlockTimes[i])));
                levelArray.Add(levelObject);
            }

            jsonObject.Put("levels", levelArray);

            LogicJSONArray rewardArray = new LogicJSONArray(this.m_rewardTypes.Size());

            for (int i = 0; i < this.m_rewardTypes.Size(); i++)
            {
                LogicJSONObject rewardObject = new LogicJSONObject();

                rewardObject.Put("stars", new LogicJSONNumber(this.m_rewardStars[i]));
                LogicJSONHelper.SetLogicData(rewardObject, "type", this.m_rewardTypes[i]);
                rewardObject.Put("quantity", new LogicJSONNumber(this.m_rewardQuantities[i]));
                rewardArray.Add(rewardObject);
            }

            jsonObject.Put("rewards", rewardArray);

            if (this.m_tutorialCsv != null)
            {
                jsonObject.Put("tutorialCsv", this.m_tutorialCsv.Save());
            }

            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));
            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicChallengeCampaignEvent.EVENT_TYPE;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        /// <summary>A campaign that the player did not see before starts with its maps empty.</summary>
        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && level.GetLastEventIdStore().GetLastEventId(this.GetCalendarEventType()) != this.GetId())
            {
                for (int i = 0; i < this.m_levels.Size(); i++)
                {
                    ((LogicClientAvatar) homeOwnerAvatar).ResetNpcTaskData(this.m_levels[i].GetEventSlot());
                }

                level.ClearClaimedAnniversaryRewards();
                level.GetLastEventIdStore().SetLastEventId(this.GetCalendarEventType(), this.GetId());
                level.GetLastSeenManager().SetLastSeen(0, 0);
            }
        }

        public LogicArrayList<LogicCampaignChallengeData> GetLevels()
        {
            return this.m_levels;
        }

        public LogicArrayList<LogicData> GetRewardTypes()
        {
            return this.m_rewardTypes;
        }

        public LogicArrayList<int> GetRewardQuantities()
        {
            return this.m_rewardQuantities;
        }

        public bool IsShownForPlayer(int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel;
        }

        public bool HasPlayableLevel(int timestamp)
        {
            return this.m_levels.Size() > 0 && this.IsLevelTimeRequirementMet(this.m_levels[0], timestamp);
        }

        public bool IsLevelTimeRequirementMet(LogicCampaignChallengeData level, int timestamp)
        {
            return this.m_levelUnlockTimes[level.GetIndex()] <= timestamp;
        }

        /// <summary>Each map needs a star on the one before.</summary>
        public bool IsLevelPriorRequirementMet(LogicCampaignChallengeData level, LogicAvatar avatar)
        {
            int index = level.GetIndex();
            return index == 0 || avatar.GetNpcStars(this.m_levels[index - 1].GetEventSlot()) > 0;
        }

        public int GetLevelUnlockTime(LogicCampaignChallengeData level)
        {
            return this.m_levelUnlockTimes[level.GetIndex()];
        }

        /// <returns>-1 when no map is open.</returns>
        public int GetLastUnlockedLevelIndex(LogicAvatar avatar, int timestamp)
        {
            for (int i = this.m_levels.Size() - 1; i >= 0; i--)
            {
                if (this.IsLevelPriorRequirementMet(this.m_levels[i], avatar) && this.IsLevelTimeRequirementMet(this.m_levels[i], timestamp))
                {
                    return i;
                }
            }

            return -1;
        }

        public int GetTotalStars(LogicAvatar avatar)
        {
            int stars = 0;

            for (int i = 0; i < this.m_levels.Size(); i++)
            {
                stars += avatar.GetNpcStars(this.m_levels[i].GetEventSlot());
            }

            return stars;
        }

        public bool CanClaimReward(int rewardIndex, LogicClientAvatar avatar)
        {
            return this.GetTotalStars(avatar) >= this.m_rewardStars[rewardIndex];
        }

        public bool HasClaimedReward(int rewardIndex, LogicLevel level)
        {
            return level.GetClaimedAnniversaryRewards().IndexOf(rewardIndex) != -1;
        }
    }
}
