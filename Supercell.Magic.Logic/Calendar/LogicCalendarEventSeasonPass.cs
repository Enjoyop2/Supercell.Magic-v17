namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicCalendarEventSeasonPass : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 56;
        private LogicJSONArray m_rewardTrack;
        private LogicLevel m_level;
        private int m_st;
        private int m_stampProgress;
        private int m_cardProgress;
        private int m_premiumCardProgress;
        private int m_refreshMinutes;
        private int m_cardsPerRefresh;
        private int m_initialCards;
        private int m_repeatBuyerBonus;
        private bool m_retroactive;
        private LogicCalendarFile m_bannerImageFile;

        public override bool HasEventEntry() => this.GetSCFile() != null;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public LogicJSONArray GetRewardTrack() => this.m_rewardTrack;
        public int GetSt() => this.m_st;
        public int GetStampProgress() => this.m_stampProgress;
        public int GetCardProgress(bool premium) => premium ? this.m_premiumCardProgress : this.m_cardProgress;
        public LogicCalendarFile GetBannerImageFile() => this.m_bannerImageFile;
        public int GetRepeatBuyerBonus() => this.m_repeatBuyerBonus;
        public bool GetGrantRetroactivePremiumBonus() => this.m_retroactive;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_rewardTrack = jsonObject.GetJSONArray("rewardTrack");
            this.m_st = jsonObject.GetJSONNumber("st")?.GetIntValue() ?? 0;
            this.m_stampProgress = jsonObject.GetJSONNumber("stampProg")?.GetIntValue() ?? 10;
            this.m_cardProgress = jsonObject.GetJSONNumber("stampCardProg")?.GetIntValue() ?? 25;
            this.m_premiumCardProgress = jsonObject.GetJSONNumber("stampCardProgPrem")?.GetIntValue() ?? 50;
            this.m_refreshMinutes = jsonObject.GetJSONNumber("stampCardRefreshTime")?.GetIntValue() ?? 1440;
            this.m_cardsPerRefresh = jsonObject.GetJSONNumber("stampCardPerRefresh")?.GetIntValue() ?? 1;
            this.m_initialCards = jsonObject.GetJSONNumber("stampCardsOnSeasonStart")?.GetIntValue() ?? 1;
            this.m_repeatBuyerBonus = jsonObject.GetJSONNumber("repeatBuyerBonusCards")?.GetIntValue() ?? 0;
            this.m_retroactive = LogicJSONHelper.GetBool(jsonObject, "grantRetroactivePremiumBonus", true);

            this.DoFieldAssert(this.m_cardsPerRefresh > 0, "stampCardPerRefresh", "Stamp card per refresh needs to be at least 1");
            this.DoFieldAssert(this.m_refreshMinutes > 0, "stampCardRefreshTime", "Stamp card per refresh time needs to be at least 1 minute");
            this.m_bannerImageFile = this.ParseFile(jsonObject, "bannerImageFile", "png", "ktx", "sctx");
            this.DoFieldAssert(this.m_bannerImageFile != null, "bannerImageFile", "Banner image file is required");
        }

        public int GetAvailableCards(int timestamp)
        {
            if (this.m_refreshMinutes == 0)
                return this.m_initialCards;

            return this.m_initialCards + (timestamp - this.GetStartTime()) / (60 * this.m_refreshMinutes) * this.m_cardsPerRefresh;
        }

        public override void EventStarted(LogicAvatar owner, LogicLevel level)
        {
            base.EventStarted(owner, level);
            this.m_level = level;
        }

        public override void EventRefreshed(LogicAvatar owner, LogicLevel level)
        {
            this.m_level = level;
        }

        internal override bool IsCurrentPass(LogicLevel level) => level.GetSeasonPassManager()?.GetEventId() == this.GetId();

        public override bool CanClaimTrack(LogicLevel level, int trackId)
        {
            return this.IsCurrentPass(level) && (trackId == 0 || trackId == 1 && level.GetSeasonPassManager().HasPass());
        }

        internal override int PurchaseTier(int eventId, int trackId)
        {
            return this.m_level.GetEventRewardTrackManager().PurchaseTier(this.m_level, eventId, trackId);
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            if (this.m_rewardTrack != null)
                json.Put("rewardTrack", this.m_rewardTrack);
            json.Put("st", new LogicJSONNumber(this.m_st));
            json.Put("stampProg", new LogicJSONNumber(this.m_stampProgress));
            json.Put("stampCardProg", new LogicJSONNumber(this.m_cardProgress));
            json.Put("stampCardProgPrem", new LogicJSONNumber(this.m_premiumCardProgress));
            json.Put("stampCardRefreshTime", new LogicJSONNumber(this.m_refreshMinutes));
            json.Put("stampCardPerRefresh", new LogicJSONNumber(this.m_cardsPerRefresh));
            json.Put("stampCardsOnSeasonStart", new LogicJSONNumber(this.m_initialCards));
            json.Put("repeatBuyerBonusCards", new LogicJSONNumber(this.m_repeatBuyerBonus));
            json.Put("grantRetroactivePremiumBonus", new LogicJSONBoolean(this.m_retroactive));
            LogicCalendarEvent.SaveFile(json, "bannerImageFile", this.m_bannerImageFile);
            return json;
        }
    }
}
