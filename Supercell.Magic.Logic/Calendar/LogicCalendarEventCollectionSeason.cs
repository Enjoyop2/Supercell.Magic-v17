namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;

    public sealed class LogicCalendarEventCollectionSeason : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 69;
        private LogicCollectionItemSeasonData m_season;
        private LogicJSONObject m_rewardTrack;
        private LogicJSONArray m_rarityRewards;
        private int m_unlockOffset;
        private LogicJSONArray m_prices;

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public LogicCollectionItemSeasonData GetSeason() => this.m_season;
        public LogicJSONObject GetRewardTrack() => this.m_rewardTrack;
        public LogicJSONArray GetRarityRewards() => this.m_rarityRewards;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_rewardTrack = jsonObject.Get("rewardTrack") as LogicJSONObject;
            this.m_rarityRewards = jsonObject.GetJSONArray("rarityRewards");
            this.m_unlockOffset = jsonObject.GetJSONNumber("gemCompleteUnlockOffsetSeconds")?.GetIntValue() ?? 0;
            this.m_prices = jsonObject.GetJSONArray("gemCompletePrices");
            this.m_season = LogicJSONHelper.GetLogicData(jsonObject, "season", null) as LogicCollectionItemSeasonData;
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject json = base.Save();
            if (this.m_season != null)
                LogicJSONHelper.SetLogicData(json, "season", this.m_season);
            if (this.m_rewardTrack != null)
                json.Put("rewardTrack", this.m_rewardTrack);
            if (this.m_rarityRewards != null)
                json.Put("rarityRewards", this.m_rarityRewards);
            json.Put("gemCompleteUnlockOffsetSeconds", new LogicJSONNumber(this.m_unlockOffset));
            if (this.m_prices != null)
                json.Put("gemCompletePrices", this.m_prices);
            return json;
        }

        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar is LogicClientAvatar && this.m_season != null)
                level.GetCollectionItemManager().StartSeason(this.m_season, this.GetId());
        }

        internal int GetSeasonId() => this.m_season?.GetSeasonId() ?? 0;
        public int GetGemStartTime() => this.GetStartTime() + this.m_unlockOffset;

        public int GetGemCost(int rarity)
        {
            var row = FindRarity(this.m_prices, rarity);
            int cost = row != null ? LogicJSONHelper.GetInt(row, "cost", 0) : 0;
            return cost >= 1 ? cost : -1;
        }

        // Rarity follows table order.
        private static LogicJSONObject FindRarity(LogicJSONArray rows, int rarity)
        {
            for (int i = 0; i < (rows?.Size() ?? 0); i++)
            {
                var row = rows.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetLogicData(row, "rarity", null)?.GetInstanceID() == rarity)
                    return row;
            }
            return null;
        }

        private static LogicDataSlot ReadReward(LogicJSONObject row)
        {
            if (row == null || LogicJSONHelper.GetLogicData(row, "data", null) is not LogicData data)
                return null;
            return new LogicDataSlot(data, LogicJSONHelper.GetInt(row, "count", 1));
        }

        public int GetTierCount() => this.m_rewardTrack?.GetJSONArray("tiers")?.Size() ?? 0;
        private LogicJSONObject GetTier(int index) => (uint) index < this.GetTierCount() ? this.m_rewardTrack.GetJSONArray("tiers").GetJSONObject(index) : null;
        public long GetTierScore(int index) => LogicJSONHelper.GetLong(this.GetTier(index), "progress", 0);
        public LogicDataSlot GetTierReward(int index) => ReadReward(this.GetTier(index)?.GetJSONObject("reward"));
        public LogicDataSlot GetRarityReward(int rarity) => ReadReward(FindRarity(this.m_rarityRewards, rarity));

        public LogicDataSlot GetAlternativeReward(int index, bool tier)
        {
            var row = tier ? this.GetTier(index) : FindRarity(this.m_rarityRewards, index);
            return ReadReward(row?.GetJSONObject("fallback"));
        }

        public bool IsAlreadyOwned(LogicDataSlot reward, LogicLevel level) => LogicEventRewardTrackUtil.ShouldUseFallback(reward.GetData(), level);
        public bool CanSell(LogicDataSlot reward) => reward.GetData() is LogicResourceData or LogicBoosterData or LogicCharacterItemData;

        public int ValidateReward(LogicDataSlot reward, LogicLevel level, bool sell, bool allowAlternative)
        {
            return LogicEventRewardTrackUtil.ValidateReward(reward, level, sell, allowAlternative);
        }

        public void DeliverReward(LogicDataSlot reward, LogicLevel level, bool sell)
        {
            if (sell && !LogicEventRewardTrackUtil.CanClaimReward(reward, level))
                LogicEventRewardTrackUtil.SellOverflow(reward, level, false, 29);
            else
                LogicEventRewardTrackUtil.DeliverReward(reward, level, 29, 12, 25, this.GetId(), this.GetVariantId());
        }
    }
}
