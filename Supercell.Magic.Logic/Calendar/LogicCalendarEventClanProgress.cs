namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicCalendarEventClanProgress: a clan gathers a resource together and its members get the rewards of a track.</summary>
    public class LogicCalendarEventClanProgress : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 48;

        private const int DIAMOND_SOURCE = 28;
        private const int REWARD_BOX_SOURCE = 11;
        private const int BOOSTER_SOURCE = 22;

        private LogicData m_sourceResource;
        private int m_contributionStartTime;
        private int m_contributionEndTime;
        private int m_boostStartTime = -1;
        private int m_boostEndTime = -1;
        private int m_boostPercentage;
        private int m_minTownHallLevel;
        private bool m_hasClanLocking;

        private LogicEventRewardTrackConfig m_rewardTrack;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_boostPercentage = LogicJSONHelper.GetInt(jsonObject, "boostPercentage");
            this.m_hasClanLocking = LogicJSONHelper.GetBool(jsonObject, "hasClanLocking");

            LogicJSONObject rewardTrackObject = jsonObject.GetJSONObject("rewardTrack");

            if (rewardTrackObject != null)
            {
                this.m_rewardTrack = new LogicEventRewardTrackConfig();
                this.m_rewardTrack.Load(rewardTrackObject);
            }

            this.DoFieldAssert(this.m_boostPercentage >= 0, "boostPercentage", "Boost percentage can't be negative.");

            this.m_sourceResource = LogicJSONHelper.GetLogicData(jsonObject, "sourceResource", null);
            this.DoFieldAssert(this.m_sourceResource != null, "sourceResource", "Source resource must be set.");

            this.m_contributionStartTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "contributionStartTime"), true);
            this.DoFieldAssert(this.GetStartTime() <= this.m_contributionStartTime, "contributionStartTime", "Contribution start time must be after or same as event start time.");
            this.DoFieldAssert(this.m_contributionStartTime < this.GetEndTime(), "contributionStartTime", "Contribution start time must be before event end time.");

            this.m_contributionEndTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "contributionEndTime"), true);
            this.DoFieldAssert(this.m_contributionStartTime < this.m_contributionEndTime, "contributionEndTime", "Contribution end time must be after contribution start time.");
            this.DoFieldAssert(this.m_contributionEndTime <= this.GetEndTime(), "contributionEndTime", "Contribution end time must be before or same as event end time.");

            string boostStartTime = LogicJSONHelper.GetString(jsonObject, "boostStartTime", string.Empty, false);

            if (boostStartTime.Length != 0)
            {
                this.m_boostStartTime = LogicCalendarEvent.ConvertStringToTimestamp(boostStartTime, true);
                this.DoFieldAssert(this.GetStartTime() <= this.m_boostStartTime, "boostStartTime", "Boost start time must be after or same as event start time.");
                this.DoFieldAssert(this.m_boostStartTime < this.GetEndTime(), "boostStartTime", "Boost start time must be before event end time.");
            }

            string boostEndTime = LogicJSONHelper.GetString(jsonObject, "boostEndTime", string.Empty, false);

            if (boostEndTime.Length != 0)
            {
                this.m_boostEndTime = LogicCalendarEvent.ConvertStringToTimestamp(boostEndTime, true);
                this.DoFieldAssert(this.m_boostStartTime <= this.m_boostEndTime, "boostEndTime", "Boost end time must be after or same as boost start time.");
                this.DoFieldAssert(this.m_boostEndTime <= this.GetEndTime(), "boostEndTime", "Boost end time must be before or same as event end time.");
            }

            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
            this.DoFieldAssert(this.m_minTownHallLevel >= 0, "minTownHallLevel", "Minimum Town Hall level must be at least 1.");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("boostPercentage", new LogicJSONNumber(this.m_boostPercentage));
            jsonObject.Put("hasClanLocking", new LogicJSONBoolean(this.m_hasClanLocking));

            if (this.m_rewardTrack != null)
            {
                jsonObject.Put("rewardTrack", this.m_rewardTrack.Save());
            }

            jsonObject.Put("sourceResource", new LogicJSONNumber(this.m_sourceResource.GetGlobalID()));
            jsonObject.Put("contributionStartTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_contributionStartTime)));
            jsonObject.Put("contributionEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_contributionEndTime)));

            if (this.m_boostStartTime != -1)
            {
                jsonObject.Put("boostStartTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_boostStartTime)));
            }

            if (this.m_boostEndTime != -1)
            {
                jsonObject.Put("boostEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_boostEndTime)));
            }

            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));
            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventClanProgress.EVENT_TYPE;
        }

        /// <summary>An event that the player did not see before starts with an empty resource and a new track.</summary>
        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar == null || !homeOwnerAvatar.IsClientAvatar() || level.GetLastEventIdStore().GetLastEventId(this.GetCalendarEventType()) == this.GetId())
            {
                return;
            }

            level.GetLastEventIdStore().SetLastEventId(this.GetCalendarEventType(), this.GetId());

            LogicResourceData clanEventResourceData = LogicDataTables.GetClanEventResourceData();

            homeOwnerAvatar.SetResourceCount(clanEventResourceData, 0);
            homeOwnerAvatar.GetChangeListener().CommodityCountChanged(0, clanEventResourceData, 0);

            level.GetLastSeenManager().SetLastSeen(1, 0);
            level.GetLastSeenManager().SetLastSeen(2, 0);

            LogicEventRewardTrackManager eventRewardTrackManager = level.GetEventRewardTrackManager();

            eventRewardTrackManager.RemoveTrack(this.GetId(), 0);
            eventRewardTrackManager.AddTrack(this.GetId(), 0, new LogicEventRewardTrack(this.m_rewardTrack, this.GetEndTime(), LogicCalendarEventClanProgress.DIAMOND_SOURCE,
                                                                                        LogicCalendarEventClanProgress.REWARD_BOX_SOURCE,
                                                                                        LogicCalendarEventClanProgress.BOOSTER_SOURCE, homeOwnerAvatar.GetTownHallLevel(),
                                                                                        homeOwnerAvatar.GetVillage2TownHallLevel()));
        }

        /// <summary>The track follows the event. What the player claimed stays claimed.</summary>
        public override void EventRefreshed(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && level.GetLastEventIdStore().GetLastEventId(this.GetCalendarEventType()) == this.GetId())
            {
                LogicEventRewardTrack track = level.GetEventRewardTrackManager().GetTrack(this.GetId(), 0);

                if (track != null)
                {
                    track.SetEndTime(this.GetEndTime());
                    track.ConfigureRewards(this.m_rewardTrack, homeOwnerAvatar.GetTownHallLevel(), homeOwnerAvatar.GetVillage2TownHallLevel());
                }
            }
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel && this.GetStartTime() <= timestamp && this.GetEndTime() >= timestamp;
        }

        public bool IsShownForPlayer(int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel;
        }

        public override long GetMaximumProgress()
        {
            return this.m_rewardTrack.GetTiers()[this.m_rewardTrack.GetTiers().Size() - 1].GetProgress();
        }

        public LogicData GetSourceResource()
        {
            return this.m_sourceResource;
        }

        public int GetContributionStartTime()
        {
            return this.m_contributionStartTime;
        }

        public int GetContributionEndTime()
        {
            return this.m_contributionEndTime;
        }

        public int GetBoostStartTime()
        {
            return this.m_boostStartTime;
        }

        public int GetBoostEndTime()
        {
            return this.m_boostEndTime;
        }

        public int GetBoostPercentage()
        {
            return this.m_boostPercentage;
        }

        public LogicEventRewardTrackConfig GetRewardTrack()
        {
            return this.m_rewardTrack;
        }

        public bool HasClanLocking()
        {
            return this.m_hasClanLocking;
        }
    }
}
