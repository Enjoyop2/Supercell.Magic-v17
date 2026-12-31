namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicEventRewardTrack
    {
        private long m_progress;
        private readonly Dictionary<int, int> m_chosen = new();
        private int m_gemCostToUnlockTier;
        private bool m_linkTierUnlockWithOtherTracks;
        private bool m_autoClaimAtEnd;
        private bool m_skipManagerEndOfLife;
        private int m_commoditySource;

        public virtual int GetRewardCount(int tierIndex)
        {
            if ((uint) tierIndex >= this.m_tiers.Size() || this.m_tiers[tierIndex]?.GetReward() == null)
                return 0;
            return this.m_tiers[tierIndex].GetRewards().Size();
        }

        public virtual LogicDataSlot GetRewardIfClaimable(int tierIndex, int rewardIndex, long progress)
        {
            if (this.GetRewardIfClaimable(tierIndex, progress) == null ||
                (uint) rewardIndex >= this.GetRewardCount(tierIndex))
                return null;
            var tier = this.m_tiers[tierIndex];
            return tier.GetRewards()[rewardIndex];
        }

        internal LogicDataSlot GetClaimedReward(int tierIndex)
        {
            var tier = this.m_tiers[tierIndex];
            return tier.GetRewards().Size() < 2 ? tier.GetReward() : tier.GetRewards()[this.m_chosen.GetValueOrDefault(tierIndex)];
        }

        public virtual void SetClaimedReward(int tierIndex, int rewardIndex)
        {
            if ((uint) tierIndex >= this.m_tiers.Size())
                return;
            this.SetRewardClaimed(tierIndex, true);
            this.m_claimed.Add(tierIndex);
            this.m_chosen.TryAdd(tierIndex, rewardIndex);
        }

        public virtual long GetProgress() => this.m_progress;
        public void SetProgress(long value) => this.m_progress = value;
        private int m_endTime = -1;
        private bool m_isPremium;
        private int m_eventId;
        private int m_eventVariantId;
        private int m_diamondSource = -1;
        private int m_rewardBoxSource = -1;
        private int m_boosterSource = -1;

        private readonly LogicArrayList<LogicEventRewardTrackTier> m_tiers = new LogicArrayList<LogicEventRewardTrackTier>();
        private readonly LogicArrayList<int> m_claimed = new LogicArrayList<int>();

        public LogicEventRewardTrack()
        {
            // LogicEventRewardTrack.
        }

        internal LogicEventRewardTrack(Calendar.LogicCalendarEventSeasonPass entry, bool premium)
        {
            this.m_eventId = entry.GetId();
            this.m_endTime = entry.GetEndTime();
            this.m_isPremium = premium;
            this.m_autoClaimAtEnd = true;
            this.m_skipManagerEndOfLife = true;
            this.m_diamondSource = premium ? 25 : 23;
            this.m_rewardBoxSource = 5;
            this.m_boosterSource = premium ? 17 : 16;
            this.m_linkTierUnlockWithOtherTracks = true;
            this.m_gemCostToUnlockTier = Data.LogicDataTables.GetGlobalByName("SEAON_PASS_FULL_TIER_GEM_COST", null).GetNumberValue();
        }

        public LogicEventRewardTrack(LogicEventRewardTrackConfig config, int endTime, int eventId, int eventVariantId, int diamondSource, int rewardBoxSource,
                                     int boosterSource, int townHallLevel, int village2TownHallLevel)
        {
            this.ConfigureRewards(config, townHallLevel, village2TownHallLevel);

            this.m_endTime = endTime;
            this.m_autoClaimAtEnd = config.IsAutoClaimAtEnd();
            this.m_eventId = eventId;
            this.m_eventVariantId = eventVariantId;
            this.m_diamondSource = diamondSource;
            this.m_rewardBoxSource = rewardBoxSource;
            this.m_boosterSource = boosterSource;
        }

        public void ConfigureRewards(LogicEventRewardTrackConfig config, int townHallLevel, int village2TownHallLevel)
        {
            this.m_tiers.Clear();

            for (int i = 0; i < config.GetTiers().Size(); i++)
            {
                LogicEventRewardTrackTier tier = config.GetTiers()[i];
                LogicDataSlot reward = tier.GetReward();

                this.m_tiers.Add(new LogicEventRewardTrackTier(tier.GetProgress(), reward?.GetData(), reward != null
                                                                   ? LogicEventRewardTrackUtil.ScaleReward(reward.GetData(), reward.GetCount(), townHallLevel, village2TownHallLevel, false)
                                                                   : 0));
            }
        }

        public int GetMaximumProgress()
        {
            return this.m_tiers.Size() > 0 ? (int) this.m_tiers[this.m_tiers.Size() - 1].GetProgress() : 0;
        }

        public void AddProgress(int amount)
        {
            this.m_progress = System.Math.Clamp(this.m_progress + amount, 0L, this.GetMaximumProgress());
        }

        public int GetEndTime()
        {
            return this.m_endTime;
        }

        public void SetEndTime(int value)
        {
            this.m_endTime = value;
        }

        public bool IsPremium()
        {
            return this.m_isPremium;
        }

        public int GetEventId()
        {
            return this.m_eventId;
        }

        public int GetEventVariantId()
        {
            return this.m_eventVariantId;
        }

        public int GetDiamondSource()
        {
            return this.m_diamondSource;
        }

        public int GetRewardBoxSource()
        {
            return this.m_rewardBoxSource;
        }

        public int GetBoosterSource()
        {
            return this.m_boosterSource;
        }

        public LogicArrayList<LogicEventRewardTrackTier> GetTiers()
        {
            return this.m_tiers;
        }

        public bool IsTierUnlocked(int tierIndex, long progress)
        {
            return tierIndex >= 0 && tierIndex < this.m_tiers.Size() && this.m_tiers[tierIndex] != null && this.m_tiers[tierIndex].GetProgress() <= progress;
        }

        public LogicArrayList<int> GetClaimed()
        {
            return this.m_claimed;
        }

        public void SetRewardClaimed(int tierIndex, bool claimed)
        {
            if (claimed)
            {
                this.m_claimed.Add(tierIndex);
                return;
            }

            for (int i = this.m_claimed.Size() - 1; i >= 0; i--)
            {
                if (this.m_claimed[i] == tierIndex)
                {
                    this.m_claimed.Remove(i);
                }
            }

            this.m_chosen.Remove(tierIndex);
        }

        public LogicDataSlot GetRewardIfClaimable(int tierIndex, long progress)
        {
            return this.IsTierUnlocked(tierIndex, progress) && this.m_claimed.IndexOf(tierIndex) == -1 ? this.m_tiers[tierIndex].GetReward() : null;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_progress = jsonObject.GetJSONNumber("progress")?.GetLongValue() ?? 0;
            this.m_isPremium = LogicJSONHelper.GetBool(jsonObject, "isPremium");
            this.m_eventId = jsonObject.GetJSONNumber("eventId")?.GetIntValue() ?? 0;
            this.m_eventVariantId = jsonObject.GetJSONNumber("eventVariantId")?.GetIntValue() ?? 0;
            this.m_endTime = jsonObject.GetJSONNumber("endTime")?.GetIntValue() ?? -1;
            this.m_diamondSource = jsonObject.GetJSONNumber("diamondSource")?.GetIntValue() ?? -1;
            this.m_rewardBoxSource = jsonObject.GetJSONNumber("rewardBoxSource")?.GetIntValue() ?? -1;
            this.m_boosterSource = jsonObject.GetJSONNumber("boosterSource")?.GetIntValue() ?? -1;

            LogicEventRewardTrackTier.Load(jsonObject.GetJSONArray("tiers"), this.m_tiers);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedIndices"), this.m_claimed, 0);
            this.m_gemCostToUnlockTier = jsonObject.GetJSONNumber("m_gemCostToUnlockTier")?.GetIntValue() ?? 0;
            this.m_linkTierUnlockWithOtherTracks = LogicJSONHelper.GetBool(jsonObject, "m_linkTierUnlockWithOtherTracks");
            this.m_autoClaimAtEnd = LogicJSONHelper.GetBool(jsonObject, "autoClaimAtEnd");
            this.m_skipManagerEndOfLife = LogicJSONHelper.GetBool(jsonObject, "skipManagerEndOfLife");
            this.m_commoditySource = jsonObject.GetJSONNumber("commoditySource")?.GetIntValue() ?? 0;
            this.m_chosen.Clear();
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("chosen"), this.m_chosen);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            LogicJSONHelper.SetLong(jsonObject, "progress", this.m_progress);
            jsonObject.Put("endTime", new LogicJSONNumber(this.m_endTime));
            jsonObject.Put("isPremium", new LogicJSONBoolean(this.m_isPremium));
            jsonObject.Put("eventId", new LogicJSONNumber(this.m_eventId));
            jsonObject.Put("eventVariantId", new LogicJSONNumber(this.m_eventVariantId));
            jsonObject.Put("diamondSource", new LogicJSONNumber(this.m_diamondSource));
            jsonObject.Put("rewardBoxSource", new LogicJSONNumber(this.m_rewardBoxSource));
            jsonObject.Put("boosterSource", new LogicJSONNumber(this.m_boosterSource));

            if (this.m_tiers.Size() > 0)
            {
                jsonObject.Put("tiers", LogicEventRewardTrackTier.Save(this.m_tiers));
            }

            jsonObject.Put("commoditySource", new LogicJSONNumber(this.m_commoditySource));
            jsonObject.Put("autoClaimAtEnd", new LogicJSONBoolean(this.m_autoClaimAtEnd));
            jsonObject.Put("skipManagerEndOfLife", new LogicJSONBoolean(this.m_skipManagerEndOfLife));
            if (this.m_claimed.Size() > 0)
                jsonObject.Put("m_claimedIndices", LogicJSONHelper.CreateJSONArray(this.m_claimed));
            jsonObject.Put("m_gemCostToUnlockTier", new LogicJSONNumber(this.m_gemCostToUnlockTier));
            jsonObject.Put("m_linkTierUnlockWithOtherTracks", new LogicJSONBoolean(this.m_linkTierUnlockWithOtherTracks));
            if (this.m_chosen.Count > 0)
                jsonObject.Put("chosen", LogicJSONHelper.CreateJSONFromMap(this.m_chosen));
            return jsonObject;
        }

        internal bool IsTierUnlockLinked() => this.m_linkTierUnlockWithOtherTracks;

        internal long GetProgressToNextTier(out int cost)
        {
            cost = 0;
            long previous = 0;
            for (int i = 0; i < this.m_tiers.Size(); i++)
            {
                if (this.m_tiers[i] == null)
                    continue;
                long threshold = this.m_tiers[i].GetProgress();
                if (threshold > this.m_progress)
                {
                    long remaining = threshold - this.m_progress;
                    if (this.m_gemCostToUnlockTier > 0 && threshold > previous)
                    {
                        long price = remaining * this.m_gemCostToUnlockTier / (threshold - previous);
                        cost = price <= 10 ? 10 : (int) System.Math.Min(price, this.m_gemCostToUnlockTier);
                    }
                    return remaining;
                }
                previous = threshold;
            }
            return -1;
        }

        internal LogicEventRewardTrack(Calendar.LogicCalendarEventCrafting entry, bool premium, int score, Level.LogicLevel level)
        {
            this.m_eventId = entry.GetId();
            this.m_eventVariantId = entry.GetVariantId();
            this.m_endTime = entry.GetEndTime();
            this.m_progress = score;
            this.m_isPremium = premium;
            this.m_autoClaimAtEnd = !premium;
            this.m_diamondSource = 9;
            this.m_rewardBoxSource = 3;
            this.m_boosterSource = 1;
            var rows = entry.GetRewardTrack();
            for (int i = 0; i < rows.Size(); i++)
            {
                var row = rows.GetJSONObject(i);
                var reward = row?.GetJSONObject(premium ? "premiumReward" : "freeReward");
                if (reward == null)
                    continue;
                var data = LogicJSONHelper.GetLogicData(reward, "data", null);
                int count = LogicJSONHelper.GetInt(reward, "count", 1);
                if (data == null || count < 1)
                    continue;
                count = LogicEventRewardTrackUtil.ScaleReward(data, count, level.GetTownHallLevel(0), level.GetTownHallLevel(1), false);
                this.m_tiers.Add(new LogicEventRewardTrackTier(LogicJSONHelper.GetLong(row, "progress", 0), new LogicDataSlot(data, count)));
            }
        }

        internal void SetCommoditySource(int value) => this.m_commoditySource = value;
        internal bool SkipsManagerEndOfLife() => this.m_skipManagerEndOfLife;
        internal bool AutoClaimAtEnd() => this.m_autoClaimAtEnd;
        internal void SetAutoClaimAtEnd(bool value) => this.m_autoClaimAtEnd = value;
    }
}
