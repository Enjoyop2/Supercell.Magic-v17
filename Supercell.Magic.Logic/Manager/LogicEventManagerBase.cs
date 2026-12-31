namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public abstract class LogicEventManagerBase
    {
        private const int DAY = 86400;
        private const int STORAGE_SOURCE = 12;

        protected readonly LogicLevel m_level;

        protected LogicClientAvatar m_avatar;
        protected LogicCalendarEvent m_event;

        protected bool m_premiumPurchased;
        protected bool m_hasSeenEventStart;

        private readonly LogicArrayList<int> m_claimedFreeRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_claimedPremiumRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicDataSlot> m_eventEndRewardsFree = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_eventEndRewardsPremium = new LogicArrayList<LogicDataSlot>();

        protected LogicEventManagerBase(LogicLevel level)
        {
            this.m_level = level;
        }

        protected abstract int GetEventType();
        protected abstract int GetEventVariableId();
        protected abstract LogicArrayList<LogicDataSlot> GetFreeRewards();
        protected abstract LogicArrayList<LogicDataSlot> GetPremiumRewards();
        protected abstract void UpdateEvent();

        public virtual bool HasUnlockedReward(int index, bool premium)
        {
            return false;
        }

        protected virtual int GetDiamondSource()
        {
            return -1;
        }

        protected int GetCurrentTime()
        {
            return this.m_level.GetGameMode().GetCurrentTime();
        }

        public void DebugGivePass()
        {
            this.m_premiumPurchased = true;
        }

        public LogicCalendarEvent GetEvent()
        {
            return this.m_event;
        }

        public bool HasSeenEventStart()
        {
            return this.m_hasSeenEventStart;
        }

        public void SetSeenEventStart(bool value)
        {
            this.m_hasSeenEventStart = value;
        }

        public bool IsEventActive()
        {
            return this.m_event != null && this.m_event.IsActive(this.GetCurrentTime());
        }

        public bool IsParticipatingInEvent()
        {
            return this.m_event != null && this.m_avatar.GetVariableById(this.GetEventVariableId()) >= 0;
        }

        protected virtual bool IsActiveForPlayer(LogicCalendarEvent calendarEvent)
        {
            return calendarEvent.IsActive(this.GetCurrentTime());
        }

        public virtual void LoadingFinished()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            this.m_avatar = homeOwnerAvatar.IsClientAvatar() ? (LogicClientAvatar) homeOwnerAvatar : null;

            if (this.m_level.GetState() != 1)
            {
                return;
            }

            LogicCalendarEvent calendarEvent = this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(this.GetEventType());

            if (calendarEvent == null || !calendarEvent.IsActive(this.GetCurrentTime()) || !this.IsActiveForPlayer(calendarEvent))
            {
                this.EndEvent();
                return;
            }

            int eventId = this.m_avatar.GetVariableById(this.GetEventVariableId());

            if (eventId == calendarEvent.GetId())
            {
                this.m_event = calendarEvent;
            }
            else
            {
                if (eventId >= 0)
                {
                    this.EndEvent();
                }

                this.StartEvent(calendarEvent);
            }

            this.UpdateEvent();
        }

        public virtual void Tick()
        {
            if (this.IsParticipatingInEvent() && !this.IsEventActive())
            {
                this.EndEvent();
            }

            LogicCalendarEvent calendarEvent = this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(this.GetEventType());

            if (!this.IsParticipatingInEvent() && calendarEvent != null && this.IsActiveForPlayer(calendarEvent) && this.m_level.GetState() == 1 &&
                this.m_avatar != null && this.m_avatar.GetVariableById(this.GetEventVariableId()) != calendarEvent.GetId() && calendarEvent.IsActive(this.GetCurrentTime()))
            {
                this.StartEvent(calendarEvent);
            }
        }

        protected virtual void StartEvent(LogicCalendarEvent calendarEvent)
        {
            this.m_event = calendarEvent;
            this.m_avatar.SetVariableById(this.GetEventVariableId(), calendarEvent.GetId());
            this.m_premiumPurchased = false;
            this.m_hasSeenEventStart = false;
            this.m_claimedFreeRewards.Clear();
            this.m_claimedPremiumRewards.Clear();
        }

        protected virtual void EndEvent()
        {
            for (int i = 0; i < this.m_eventEndRewardsFree.Size(); i++)
            {
                this.AutoClaimReward(this.m_eventEndRewardsFree[i]);
            }

            this.m_eventEndRewardsFree.Clear();

            for (int i = 0; i < this.m_eventEndRewardsPremium.Size(); i++)
            {
                this.AutoClaimReward(this.m_eventEndRewardsPremium[i]);
            }

            this.m_eventEndRewardsPremium.Clear();
            this.m_event = null;
            this.m_avatar.SetVariableById(this.GetEventVariableId(), -1);
        }

        private LogicArrayList<LogicDataSlot> GetRewards(bool premium)
        {
            return premium ? this.GetPremiumRewards() : this.GetFreeRewards();
        }

        private LogicArrayList<int> GetClaimedRewards(bool premium)
        {
            return premium ? this.m_claimedPremiumRewards : this.m_claimedFreeRewards;
        }

        public LogicDataSlot GetReward(int index, bool premium)
        {
            return this.GetRewards(premium)[index];
        }

        public virtual bool HasClaimedReward(int index, bool premium)
        {
            return this.GetClaimedRewards(premium).IndexOf(index) != -1;
        }

        public virtual bool CanClaimReward(int index, bool premium, bool alternative)
        {
            if (!this.HasUnlockedReward(index, premium) || this.HasClaimedReward(index, premium))
            {
                return false;
            }

            LogicDataSlot reward = this.GetReward(index, premium);

            if (reward?.GetData() == null)
            {
                return false;
            }

            LogicData data = reward.GetData();

            if (alternative)
            {
                return LogicEventRewardTrackUtil.HasGemAlternative(data);
            }

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.VARIABLE:
                case LogicDataType.SKIN:
                case LogicDataType.SUPER_LICENCE:
                case LogicDataType.VILLAGE_BACKGROUND:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CHARACTER_ITEM:
                case LogicDataType.CONSUMABLE:
                    return true;
                case LogicDataType.BOOSTER:
                    return this.m_avatar.GetBoosterCount((LogicBoosterData) data) + reward.GetCount() <= ((LogicBoosterData) data).GetMaxItems();
                case LogicDataType.RESOURCE:
                    LogicResourceData resourceData = (LogicResourceData) data;
                    return resourceData.IsPremiumCurrency() || resourceData.IsUncapped() ||
                           this.CanStoreResource(resourceData) && reward.GetCount() <= this.m_avatar.GetUnusedResourceCap(resourceData);
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    return this.m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()) < decoData.GetMaxCount();
                default:
                    return false;
            }
        }

        private bool CanStoreResource(LogicResourceData data)
        {
            return data.GetVillageType() != 1 || this.m_avatar.GetVillage2TownHallLevel() >= 1;
        }

        public virtual bool ClaimReward(int index, bool premium, bool alternative)
        {
            if (!this.CanClaimReward(index, premium, alternative))
            {
                return false;
            }

            LogicDataSlot reward = this.GetReward(index, premium);

            if (alternative && !this.CanClaimReward(index, premium, false))
            {
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar);

                if (fittingCount >= 1)
                {
                    this.DeliverReward(new LogicDataSlot(reward.GetData(), fittingCount), premium);
                }

                this.m_avatar.AddFreeDiamonds(LogicEventRewardTrackUtil.GetAlternativeDiamonds(reward.GetData(), reward.GetCount() - fittingCount, reward.GetCount()), this.GetDiamondSource());
            }
            else
            {
                this.DeliverReward(reward, premium);
            }

            this.GetClaimedRewards(premium).Add(index);
            this.TrackRewardsNeedingAutoClaimAtEventEnd(premium);

            return true;
        }

        private void AutoClaimReward(LogicDataSlot reward)
        {
            int count = reward.GetCount();

            if (reward.GetData() != null && LogicEventRewardTrackUtil.HasGemAlternative(reward.GetData()))
            {
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar);

                if (count > fittingCount)
                {
                    this.DeliverReward(new LogicDataSlot(LogicDataTables.GetDiamondsData(), LogicEventRewardTrackUtil.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count)), false);
                    count = fittingCount;
                }
            }

            if (count >= 1)
            {
                this.DeliverReward(new LogicDataSlot(reward.GetData(), count), false);
            }
        }

        private void DeliverReward(LogicDataSlot reward, bool premium)
        {
            LogicData data = reward.GetData();

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.SUPER_LICENCE:
                    break;
                case LogicDataType.RESOURCE:
                case LogicDataType.BOOSTER:
                    if (data == LogicDataTables.GetDiamondsData())
                    {
                        this.m_avatar.AddFreeDiamonds(reward.GetCount(), this.GetDiamondSource());
                    }
                    else if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        this.m_avatar.AddCapitalResource(reward.GetCount());
                    }
                    else
                    {
                        this.m_avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
                    }

                    break;
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    int decoCount = LogicMath.Min(decoData.GetMaxCount() - this.m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), reward.GetCount());

                    for (int i = 0; i < decoCount; i++)
                    {
                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
                    }

                    break;
                case LogicDataType.VARIABLE:
                    this.m_avatar.SetVariable((LogicVariableData) data, reward.GetCount());
                    this.AutoClaimRedundantRewards(reward, premium);
                    break;
                case LogicDataType.SKIN:
                    this.m_level.AddSkin((LogicSkinData) data);
                    break;
                case LogicDataType.VILLAGE_BACKGROUND:
                    this.m_level.AddVillageBackground((LogicVillageBackgroundData) data);
                    break;
                case LogicDataType.BUILDING_PART:
                    this.m_avatar.SetBuildingPartOwned((LogicBuildingPartData) data, true);
                    this.m_avatar.GetChangeListener().CommodityCountChanged(0, data, 1);
                    break;
                case LogicDataType.CHARACTER_ITEM:
                    this.m_avatar.CommodityCountChangeHelper(0, data, reward.GetCount());
                    break;
                case LogicDataType.CONSUMABLE:
                    this.m_level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(), this.GetCurrentTime() + LogicEventManagerBase.DAY,
                                                                                         LogicEventManagerBase.STORAGE_SOURCE);
                    break;
                default:
                    Debugger.Warning("LogicEventManager::deliverReward unhandled reward type " + (int) data.GetDataType());
                    break;
            }
        }

        protected void TrackRewardsNeedingAutoClaimAtEventEnd(bool premium)
        {
            this.m_eventEndRewardsFree.Clear();
            this.m_eventEndRewardsPremium.Clear();

            for (int i = 0; i < this.GetFreeRewards().Size() && this.HasUnlockedReward(i, false); i++)
            {
                this.TrackReward(i, false, this.m_eventEndRewardsFree);

                if (premium && this.GetPremiumRewards() != null && this.GetPremiumRewards().Size() > 0)
                {
                    this.TrackReward(i, true, this.m_eventEndRewardsPremium);
                }
            }
        }

        private void TrackReward(int index, bool premium, LogicArrayList<LogicDataSlot> rewards)
        {
            LogicDataSlot reward = this.GetReward(index, premium);

            if (!this.HasClaimedReward(index, premium) && reward?.GetData() != null && reward.GetData().GetDataType() != LogicDataType.VARIABLE)
            {
                rewards.Add(reward.Clone());
            }
        }

        private void AutoClaimRedundantRewards(LogicDataSlot reward, bool premium)
        {
            for (int i = 0; i < this.GetFreeRewards().Size() && this.HasUnlockedReward(i, false); i++)
            {
                this.AutoClaimRedundantReward(i, false, reward);

                if (premium)
                {
                    this.AutoClaimRedundantReward(i, true, reward);
                }
            }
        }

        private void AutoClaimRedundantReward(int index, bool premium, LogicDataSlot reward)
        {
            LogicDataSlot otherReward = this.GetReward(index, premium);

            if (otherReward != null && otherReward.GetData() == reward.GetData() && otherReward.GetCount() < reward.GetCount() && !this.HasClaimedReward(index, premium))
            {
                this.GetClaimedRewards(premium).Add(index);
            }
        }

        public virtual void Load(LogicJSONObject jsonObject)
        {
            this.m_premiumPurchased = LogicJSONHelper.GetBool(jsonObject, "m_premiumPurchased");
            this.m_hasSeenEventStart = LogicJSONHelper.GetBool(jsonObject, "m_hasSeenEventStart");
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedFreeRewards"), this.m_claimedFreeRewards, 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_claimedPremiumRewards"), this.m_claimedPremiumRewards, 0);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards_free"), this.m_eventEndRewardsFree);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards_premium"), this.m_eventEndRewardsPremium);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_premiumPurchased", new LogicJSONBoolean(this.m_premiumPurchased));
            jsonObject.Put("m_hasSeenEventStart", new LogicJSONBoolean(this.m_hasSeenEventStart));

            if (this.m_claimedFreeRewards.Size() > 0)
            {
                jsonObject.Put("m_claimedFreeRewards", LogicJSONHelper.CreateJSONArray(this.m_claimedFreeRewards));
            }

            if (this.m_claimedPremiumRewards.Size() > 0)
            {
                jsonObject.Put("m_claimedPremiumRewards", LogicJSONHelper.CreateJSONArray(this.m_claimedPremiumRewards));
            }

            this.SaveCustom(jsonObject);

            return jsonObject;
        }

        protected virtual void SaveCustom(LogicJSONObject jsonObject)
        {
            if (this.m_eventEndRewardsFree.Size() > 0)
            {
                jsonObject.Put("event_end_rewards_free", LogicDataSlot.WriteToJSON(this.m_eventEndRewardsFree, false));
            }

            if (this.m_eventEndRewardsPremium.Size() > 0)
            {
                jsonObject.Put("event_end_rewards_premium", LogicDataSlot.WriteToJSON(this.m_eventEndRewardsPremium, false));
            }
        }
    }
}
