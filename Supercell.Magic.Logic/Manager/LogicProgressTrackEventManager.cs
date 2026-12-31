namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicProgressTrackEventManager
    {
        private const int DAY = 86400;

        private const int EVENT_VARIABLE = 126;
        private const int EVENT_FINISHED_VARIABLE = 130;
        private const int BOOSTED_TROOP_VARIABLE = 140;

        private const int STORAGE_SOURCE = 18;
        private const int STORAGE_SOURCE_PREMIUM = 19;
        private const int EXPENDABLE_SOURCE = 2;
        private const int REWARD_BOX_SOURCE = 6;
        private const int FREE_DIAMOND_REASON = 26;

        private readonly LogicLevel m_level;

        private LogicClientAvatar m_avatar;
        private LogicCalendar m_calendar;
        private LogicCalendarEventProgressTrack m_activeEvent;

        private int m_extraTokenRewardAmount;
        private int m_extraTokensClaimed;
        private int m_cachedActiveEventId;
        private int m_eventEndTimestamp;
        private int m_trackEndTimestamp;
        private bool m_eventTrackFinished;
        private bool m_debugUnlockAllCombatItems;
        private long m_resourceLastCollected;
        private int m_version;
        private int m_eventStartTHLevel;
        private int m_eventStartBHLevel;
        private bool m_premium;
        private int m_score;
        private int m_lastSeenScore;
        private bool m_seenEventStart;
        private int m_lastPremiumEnded;
        private bool m_trackEndNotification;
        private bool m_trackEndDecoNotification;
        private int m_trackEndNotificationTimestamp;
        private bool m_eventEndNotification;
        private int m_eventEndNotificationGold;
        private int m_eventEndNotificationTimestamp;

        private readonly LogicArrayList<int> m_extraTokenResourceCosts = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_freeRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_premiumRewards = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicDataSlot> m_eventEndRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_eventEndRewardsPremium = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_freeTierRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_premiumTierRewards = new LogicArrayList<LogicDataSlot>();

        public LogicProgressTrackEventManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public LogicCalendarEventProgressTrack GetActiveEvent()
        {
            return this.m_activeEvent;
        }

        public bool IsEventTrackActive()
        {
            return this.m_activeEvent != null && !this.m_eventTrackFinished;
        }

        public bool IsEventShopActive()
        {
            return this.m_activeEvent != null;
        }

        public LogicCombatItemData GetEventSuperTroop()
        {
            return this.IsEventTrackActive() && this.m_activeEvent.GetSuperLicenceRewards().Size() != 0
                ? this.m_activeEvent.GetSuperLicenceRewards()[0].GetReplacement()
                : null;
        }

        public bool ShouldShowPremiumEventPurchase()
        {
            if (this.m_activeEvent == null || this.m_premium || this.m_premiumTierRewards.Size() == 0)
                return false;

            int hours = LogicDataTables.GetGlobalByName("PROGRESS_TRACK_EVENT_EVENT_PASS_PURCHASE_CUTOFF_HOURS", null).GetNumberValue();
            return this.m_activeEvent.GetProgressTrackEndTime() - this.GetCurrentTime() > 3600 * hours;
        }

        public bool HasPremiumEventAccess()
        {
            return this.m_premium;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public int GetLastSeenScore()
        {
            return this.m_lastSeenScore;
        }

        public void SetLastSeenScore(int value)
        {
            this.m_lastSeenScore = value;
        }

        public bool HasSeenEventStart()
        {
            return this.m_seenEventStart;
        }

        public void SetSeenEventStart(bool value)
        {
            this.m_seenEventStart = value;
        }

        public void DebugUnlockAllTroops()
        {
            this.m_debugUnlockAllCombatItems = true;
        }

        public bool IsDebugUnlockAllCombatItems()
        {
            return this.m_debugUnlockAllCombatItems;
        }

        private int GetCurrentTime()
        {
            return this.m_level.GetGameMode().GetCurrentTime();
        }

        public static LogicCalendarEventProgressTrack FindEventById(LogicCalendar calendar, int id)
        {
            return calendar.GetCalendarEventById(id) as LogicCalendarEventProgressTrack;
        }

        public bool CanStartEvent(LogicCalendarEventProgressTrack calendarEvent)
        {
            return this.m_calendar != null && this.m_level.GetState() == 1 && this.m_avatar != null &&
                   this.m_avatar.GetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE) != calendarEvent.GetId() &&
                   calendarEvent.IsActiveForPlayer(this.GetCurrentTime(), this.m_level.GetTownHallLevel(0));
        }

        public void StartEvent(LogicCalendarEventProgressTrack calendarEvent, int timestamp)
        {
            if (this.m_avatar.GetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE) != 0)
            {
                this.EndEvent();
            }

            this.m_activeEvent = calendarEvent;
            this.m_seenEventStart = false;
            this.m_eventTrackFinished = false;
            this.m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE, calendarEvent.GetId());
            this.m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 0);
            this.m_eventStartTHLevel = this.m_avatar.GetTownHallLevel();
            this.m_eventStartBHLevel = this.m_avatar.GetVillage2TownHallLevel();
            this.SetMissionCompleted(LogicDataTables.GetMedalEventIntroMissionData(), false);
            this.SetMissionCompleted(LogicDataTables.GetMedalEventOutroMissionData(), false);
            this.m_version = 1;
            this.m_trackEndNotification = false;
            this.m_eventEndNotification = false;
            this.m_resourceLastCollected = 0;
            this.CacheEventData(calendarEvent);

            if (calendarEvent.GetProgressTrackEndTime() <= timestamp)
            {
                this.FinishEventTrack();
                this.SetMissionCompleted(LogicDataTables.GetMedalEventIntroMissionData(), true);
                this.SetMissionCompleted(LogicDataTables.GetMedalEventOutroMissionData(), true);
                this.m_trackEndNotification = false;
            }

            this.SetResourceCount(LogicDataTables.GetSourElixirData(), 0);
            this.SetResourceCount(LogicDataTables.GetEventTokenData(), 0);
            this.m_level.GetTraderManager().ClearSpecialItemPurchases();
            this.m_level.GetMissionManager().OnProgressTrackEventStarted();
        }

        private void SetMissionCompleted(LogicMissionData data, bool completed)
        {
            this.m_avatar.SetMissionCompleted(data, completed);
            this.m_avatar.GetChangeListener().CommodityCountChanged(0, data, completed ? 1 : 0);
        }

        private void SetResourceCount(LogicResourceData data, int count)
        {
            this.m_avatar.SetResourceCount(data, count);
            this.m_avatar.GetChangeListener().CommodityCountChanged(0, data, count);
        }

        private void FinishEventTrack()
        {
            this.m_eventTrackFinished = true;
            this.m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 1);
            this.m_avatar.SetVariableById(LogicProgressTrackEventManager.BOOSTED_TROOP_VARIABLE, 0);
            this.m_trackEndDecoNotification = this.RemoveEventBuilding();
            this.m_avatar.CleanUpCalendarUnits();
            this.m_trackEndNotification = true;
            this.m_trackEndNotificationTimestamp = this.m_eventEndTimestamp;
        }

        public void EndEvent()
        {
            if (!this.m_eventTrackFinished)
            {
                this.FinishEventTrack();
            }

            this.AutoClaimEventEndRewards(this.m_eventEndRewards);
            this.AutoClaimEventEndRewards(this.m_eventEndRewardsPremium);

            this.m_eventEndNotificationGold = this.ConvertEventTokens();
            this.RemoveEventTombstones();
            this.m_eventEndNotification = true;
            this.m_eventEndNotificationTimestamp = this.m_eventEndTimestamp;

            if (this.m_premium)
            {
                this.m_lastPremiumEnded = this.m_eventEndTimestamp;
            }

            LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllProgressTrackEventPerkData();

            for (int i = 0; i < perks.Size(); i++)
            {
                this.m_avatar.SetVariable(perks[i], 0);
            }

            this.ClearEventData();
        }

        private void AutoClaimEventEndRewards(LogicArrayList<LogicDataSlot> rewards)
        {
            for (int i = 0; i < rewards.Size(); i++)
            {
                LogicData data = rewards[i].GetData();

                if (data != null && LogicProgressTrackEventManager.IsAutoClaimed(data) && !LogicCollectionItemAvailability.HasUnavailableCollectionItem(data, this.m_level))
                {
                    this.AddAutoClaimReward(rewards[i], false);
                }
            }

            rewards.Clear();
        }

        private static bool IsAutoClaimed(LogicData data)
        {
            return data.GetDataType() != LogicDataType.VARIABLE && data.GetDataType() != LogicDataType.EXPENDABLE_COMBAT_ITEM;
        }

        // The calendar can drop an event before it ends.
        private void CacheEventData(LogicCalendarEventProgressTrack calendarEvent)
        {
            this.m_tierScores.Clear();
            this.m_tierScores.AddAll(calendarEvent.GetTierScores());
            LogicProgressTrackEventManager.CopyRewards(calendarEvent.GetFreeTierRewards(), this.m_freeTierRewards);
            LogicProgressTrackEventManager.CopyRewards(calendarEvent.GetPremiumTierRewards(), this.m_premiumTierRewards);
            this.m_extraTokenResourceCosts.Clear();
            this.m_extraTokenResourceCosts.AddAll(calendarEvent.GetExtraTokenResourceCosts());
            this.m_extraTokenRewardAmount = calendarEvent.GetExtraTokenRewardAmount();
            this.m_cachedActiveEventId = calendarEvent.GetId();
            this.m_eventEndTimestamp = calendarEvent.GetEndTime();
            this.m_trackEndTimestamp = calendarEvent.GetProgressTrackEndTime();
        }

        private static void CopyRewards(LogicArrayList<LogicDataSlot> source, LogicArrayList<LogicDataSlot> destination)
        {
            destination.Clear();

            for (int i = 0; i < source.Size(); i++)
            {
                destination.Add(source[i]?.Clone());
            }
        }

        private bool RemoveEventBuilding()
        {
            LogicBuildingData buildingData = LogicDataTables.GetClashoweenBuildingData();
            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);

            if (this.m_level.GetUnplacedBuildingCountPerData(buildingData) >= 1)
            {
                this.m_level.UnplacedBuildingConsumed(buildingData, 0);
            }

            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> eventBuildings = new LogicArrayList<LogicGameObject>();
            int x = 0;
            int y = 0;

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].GetData() == buildingData)
                {
                    eventBuildings.Add(buildings[i]);
                    x = buildings[i].GetX();
                    y = buildings[i].GetY();
                }
            }

            for (int i = 0; i < eventBuildings.Size(); i++)
            {
                gameObjectManager.RemoveGameObject(eventBuildings[i]);
            }

            if (eventBuildings.Size() == 0 || this.m_version != 0 || !this.HasCompletedEvent())
            {
                return false;
            }

            LogicDecoData decoData = LogicDataTables.GetClashoweenCompletionDeco();

            if (decoData == null || gameObjectManager.GetGameObjectCountByData(decoData) > 0)
            {
                return false;
            }

            LogicGameObject deco = LogicGameObjectFactory.CreateGameObject(decoData, this.m_level, 0);

            deco.SetInitialPosition(x, y);
            gameObjectManager.AddGameObject(deco, -1);

            return true;
        }

        public bool HasCompletedEvent()
        {
            return this.m_score >= this.GetEventCompletionScore();
        }

        private int GetEventCompletionScore()
        {
            return this.m_tierScores.Size() != 0 ? this.m_tierScores[this.m_tierScores.Size() - 1] : 0;
        }

        private void RemoveEventTombstones()
        {
            LogicData tombstoneData = LogicDataTables.GetObstacleByName("SourTombStone", null);
            LogicData eventTombstoneData = this.m_activeEvent?.GetTombstoneClass();
            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);
            LogicArrayList<LogicGameObject> obstacles = gameObjectManager.GetGameObjects(LogicGameObjectType.OBSTACLE);

            for (int i = obstacles.Size() - 1; i >= 0; i--)
            {
                LogicData data = obstacles[i].GetData();

                if (data == tombstoneData || data == eventTombstoneData)
                {
                    gameObjectManager.RemoveGameObject(obstacles[i]);
                }
            }
        }

        private int ConvertEventTokens()
        {
            int tokenCount = this.m_avatar.GetResourceCount(LogicDataTables.GetEventTokenData());
            int gold = LogicDataTables.GetGlobals().GetProgressTrackEventTokenGoldConversionMultiplier() * tokenCount;

            this.m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetEventTokenData(), -tokenCount);
            this.SetResourceCount(LogicDataTables.GetGoldData(), this.m_avatar.GetResourceCount(LogicDataTables.GetGoldData()) + gold);

            return gold;
        }

        private void ClearEventData()
        {
            this.m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE, 0);
            this.m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 0);
            this.m_activeEvent = null;
            this.m_trackEndTimestamp = 0;
            this.m_eventEndTimestamp = 0;
            this.m_premium = false;
            this.m_score = 0;
            this.m_lastSeenScore = 0;
            this.m_freeRewards.Clear();
            this.m_premiumRewards.Clear();
            this.m_extraTokensClaimed = 0;
            this.m_freeTierRewards.Clear();
            this.m_premiumTierRewards.Clear();
            this.m_tierScores.Clear();
            this.m_seenEventStart = false;
            this.m_eventTrackFinished = false;
        }

        public void GivePremiumEventAccess(bool mini)
        {
            if (this.m_activeEvent == null)
            {
                Debugger.Error("Premium access without an active event");
                return;
            }

            if (this.m_activeEvent.UseMiniPass() && !mini)
            {
                return;
            }

            this.m_premium = true;
            this.m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetSourElixirData(), this.m_activeEvent.GetExtraSoftCurrencyOnEventPassPurchase());
            this.TrackRewardsNeedingAutoClaimAtEventEnd();
        }

        private void TrackRewardsNeedingAutoClaimAtEventEnd()
        {
            this.m_eventEndRewards.Clear();
            this.m_eventEndRewardsPremium.Clear();

            for (int i = 0; i < this.m_tierScores.Size() && this.m_tierScores[i] <= this.m_score; i++)
            {
                this.TrackReward(i, false, this.m_eventEndRewards);

                if (this.m_premium)
                {
                    this.TrackReward(i, true, this.m_eventEndRewardsPremium);
                }
            }
        }

        private void TrackReward(int tier, bool premium, LogicArrayList<LogicDataSlot> rewards)
        {
            LogicDataSlot reward = this.GetReward(tier, premium);

            if (!this.HasClaimedReward(tier, premium) && reward?.GetData() != null && LogicProgressTrackEventManager.IsAutoClaimed(reward.GetData()))
            {
                rewards.Add(reward.Clone());
            }
        }

        public int GetNextTierScore()
        {
            for (int i = 0; i < this.m_tierScores.Size(); i++)
            {
                if (this.m_score < this.m_tierScores[i])
                {
                    return this.m_tierScores[i];
                }
            }

            return -1;
        }

        private LogicDataSlot GetReward(int tier, bool premium)
        {
            return premium ? this.m_premiumTierRewards[tier] : this.m_freeTierRewards[tier];
        }

        private LogicArrayList<int> GetClaimedRewards(bool premium)
        {
            return premium ? this.m_premiumRewards : this.m_freeRewards;
        }

        public bool HasClaimedReward(int tier, bool premium)
        {
            return this.GetClaimedRewards(premium).IndexOf(tier) != -1;
        }

        public bool HasUnlockedReward(int tier, bool premium)
        {
            if (tier >= this.m_tierScores.Size())
            {
                Debugger.Error("Event track has no tier " + tier);
                return false;
            }

            return (!premium || this.m_premium) && this.m_tierScores[tier] <= this.m_score;
        }

        public bool CanClaimReward(int tier, bool premium, bool alternative)
        {
            return !this.HasClaimedReward(tier, premium) && this.HasUnlockedReward(tier, premium) && this.GetReward(tier, premium) != null &&
                   this.IsRewardClaimable(this.GetReward(tier, premium), alternative);
        }

        private bool IsRewardClaimable(LogicDataSlot reward, bool alternative)
        {
            LogicData data = reward.GetData();

            if (alternative)
            {
                return LogicEventRewardTrackUtil.HasGemAlternative(data);
            }

            int count = this.GetScaledCount(reward);

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.SUPER_LICENCE:
                    return !this.m_eventTrackFinished;
                case LogicDataType.VARIABLE:
                case LogicDataType.SKIN:
                case LogicDataType.VILLAGE_BACKGROUND:
                case LogicDataType.BUILDING_PART:
                case LogicDataType.CONSUMABLE:
                    return true;
                case LogicDataType.CHARACTER_ITEM:
                    return !this.m_avatar.IsCharacterItemClaimed((LogicCharacterItemData) data) && ((LogicCharacterItemData) data).IsClaimable();
                case LogicDataType.RANDOM_REWARD_BOX:
                case LogicDataType.RANDOM_REWARD_POOL:
                    return !LogicCollectionItemAvailability.HasUnavailableCollectionItem(data, this.m_level);
                case LogicDataType.EXPENDABLE_COMBAT_ITEM:
                    return !this.m_eventTrackFinished && this.m_level.GetState() == 1 && this.m_level.GetCapitalDistrict() == null &&
                           this.m_level.GetExpendableCombatItemManager().CanAdd((LogicExpendableCombatItemData) data, count, this.m_trackEndTimestamp,
                                                                                LogicExpendableCombatItemManager.GetDefaultMask());
                case LogicDataType.BOOSTER:
                    return this.m_avatar.GetBoosterCount((LogicBoosterData) data) + count <= ((LogicBoosterData) data).GetMaxItems();
                case LogicDataType.RESOURCE:
                    LogicResourceData resourceData = (LogicResourceData) data;

                    return resourceData.IsPremiumCurrency() || resourceData.IsUncapped() ||
                           this.CanStoreResource(resourceData) && count <= this.m_avatar.GetUnusedResourceCap(resourceData);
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

        private int GetScaledCount(LogicDataSlot reward)
        {
            int percentage = this.m_activeEvent != null && this.m_activeEvent.IsResourceScalingEnabled()
                ? LogicEventRewardTrackUtil.GetRewardScaleFactor(reward.GetData(), this.m_eventStartTHLevel, this.m_eventStartBHLevel)
                : 100;

            return LogicEventRewardTrackUtil.ScaleRewardCount(reward.GetCount(), percentage);
        }

        public bool ClaimReward(int tier, bool premium, bool alternative)
        {
            if (!this.CanClaimReward(tier, premium, alternative))
            {
                return false;
            }

            LogicDataSlot reward = this.GetReward(tier, premium);

            if (!alternative || this.IsRewardClaimable(reward, false))
            {
                this.DeliverReward(reward, 0, premium);
            }
            else
            {
                int count = this.GetScaledCount(reward);
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar);

                if (fittingCount >= 1)
                {
                    this.DeliverReward(reward, fittingCount, premium);
                }

                this.AddDiamonds(LogicEventRewardTrackUtil.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count), premium);
            }

            this.GetClaimedRewards(premium).Add(tier);

            if (reward.GetData() is LogicSuperLicenceData)
            {
                this.m_level.UpdateAvailableTempTroops();
            }

            this.TrackRewardsNeedingAutoClaimAtEventEnd();

            return true;
        }

        private void AddDiamonds(int count, bool premium)
        {
            if (premium)
            {
                this.m_avatar.AddPaidDiamonds(count);
            }
            else
            {
                this.m_avatar.AddFreeDiamonds(count, LogicProgressTrackEventManager.FREE_DIAMOND_REASON);
            }
        }

        private void DeliverReward(LogicDataSlot reward, int count, bool premium)
        {
            LogicData data = reward.GetData();

            if (count <= 0)
            {
                count = this.GetScaledCount(reward);
            }

            switch (data.GetDataType())
            {
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                    break;
                case LogicDataType.RESOURCE:
                case LogicDataType.BOOSTER:
                    if (data == LogicDataTables.GetDiamondsData())
                    {
                        this.AddDiamonds(count, premium);
                    }
                    else if (data == LogicDataTables.GetCapitalResourceData())
                    {
                        this.m_avatar.AddCapitalResource(count);
                    }
                    else
                    {
                        this.m_avatar.CommodityCountChangeHelper(0, data, count);
                    }

                    break;
                case LogicDataType.VARIABLE:
                    this.m_avatar.SetVariable((LogicVariableData) data, count);
                    this.AutoClaimRedundantRewards(reward);
                    break;
                case LogicDataType.DECO:
                    LogicDecoData decoData = (LogicDecoData) data;
                    int decoCount = LogicMath.Min(decoData.GetMaxCount() - this.m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()), count);

                    for (int i = 0; i < decoCount; i++)
                    {
                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
                    }

                    break;
                case LogicDataType.SKIN:
                    this.m_level.AddSkin((LogicSkinData) data);
                    break;
                case LogicDataType.SUPER_LICENCE:
                    LogicSuperLicenceData licence = (LogicSuperLicenceData) data;
                    LogicSuperLicencesManager superLicencesManager = this.m_level.GetSuperLicencesManager();

                    this.m_avatar.SetVariableById(LogicProgressTrackEventManager.BOOSTED_TROOP_VARIABLE, licence.GetReplacement().GetGlobalID());

                    if (superLicencesManager.HasActiveLicence(licence))
                    {
                        superLicencesManager.RemoveLicence(licence);
                    }

                    LogicEventRewardTrackUtil.FillLoadoutUnits(this.m_level, licence.GetReplacement());
                    break;
                case LogicDataType.VILLAGE_BACKGROUND:
                    this.m_level.AddVillageBackground((LogicVillageBackgroundData) data);
                    break;
                case LogicDataType.BUILDING_PART:
                    this.m_avatar.SetBuildingPartOwned((LogicBuildingPartData) data, true);
                    this.m_avatar.GetChangeListener().CommodityCountChanged(0, data, 1);
                    break;
                case LogicDataType.CONSUMABLE:
                    this.m_level.GetIntermediateStorageManager().AddToIntermediateStorage(data, reward.GetCount(), this.GetCurrentTime() + LogicProgressTrackEventManager.DAY,
                                                                                         premium
                                                                                             ? LogicProgressTrackEventManager.STORAGE_SOURCE_PREMIUM
                                                                                             : LogicProgressTrackEventManager.STORAGE_SOURCE);
                    break;
                case LogicDataType.CHARACTER_ITEM:
                    this.m_avatar.CommodityCountChangeHelper(0, data, 1);
                    this.m_avatar.GetChangeListener()?.CharacterItemReceived((LogicCharacterItemData) data);
                    this.m_level.GetGameListener()?.OnCharacterItemClaimed((LogicCharacterItemData) data);
                    break;
                case LogicDataType.EXPENDABLE_COMBAT_ITEM:
                    this.m_level.GetExpendableCombatItemManager().Add((LogicExpendableCombatItemData) data, count, this.m_trackEndTimestamp,
                                                                      LogicExpendableCombatItemManager.GetDefaultMask(),
                                                                      LogicProgressTrackEventManager.EXPENDABLE_SOURCE, this.m_cachedActiveEventId);
                    break;
                case LogicDataType.RANDOM_REWARD_BOX:
                    this.m_level.GetRewardBoxManager().GiveSpecificBox(data.GetName(), count, this.m_activeEvent != null ? this.m_activeEvent.GetId() : -1,
                                                                       this.m_activeEvent != null ? this.m_activeEvent.GetVariantId() : 0, 0,
                                                                       LogicProgressTrackEventManager.REWARD_BOX_SOURCE);
                    break;
                case LogicDataType.RANDOM_REWARD_POOL:
                    this.m_level.GetRewardBoxManager().GiveBox(data.GetName(), count, this.m_activeEvent != null ? this.m_activeEvent.GetId() : -1,
                                                               this.m_activeEvent != null ? this.m_activeEvent.GetVariantId() : 0, 0,
                                                               LogicProgressTrackEventManager.REWARD_BOX_SOURCE);
                    break;
                default:
                    Debugger.Warning("LogicProgressTrackEventManager::deliverReward unhandled reward type " + (int) data.GetDataType());
                    break;
            }
        }

        private void AutoClaimRedundantRewards(LogicDataSlot reward)
        {
            for (int i = 0; i < this.m_tierScores.Size() && this.m_tierScores[i] <= this.m_score; i++)
            {
                this.AutoClaimRedundantReward(i, false, reward);

                if (this.m_premium)
                {
                    this.AutoClaimRedundantReward(i, true, reward);
                }
            }
        }

        private void AutoClaimRedundantReward(int tier, bool premium, LogicDataSlot reward)
        {
            LogicDataSlot tierReward = this.GetReward(tier, premium);

            if (tierReward != null && tierReward.GetData() == reward.GetData() && tierReward.GetCount() < reward.GetCount() && !this.HasClaimedReward(tier, premium))
            {
                this.GetClaimedRewards(premium).Add(tier);
            }
        }

        private void AddAutoClaimReward(LogicDataSlot reward, bool premium)
        {
            int count = this.GetScaledCount(reward);

            if (LogicEventRewardTrackUtil.HasGemAlternative(reward.GetData()))
            {
                int fittingCount = LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar);

                if (count > fittingCount)
                {
                    this.DeliverReward(new LogicDataSlot(LogicDataTables.GetDiamondsData(),
                                                         LogicEventRewardTrackUtil.GetAlternativeDiamonds(reward.GetData(), count - fittingCount, count)), 0, premium);
                    count = fittingCount;
                }
            }

            if (count >= 1)
            {
                this.DeliverReward(reward, count, premium);
            }
        }

        public bool HasClaimedAllExtraTokens()
        {
            return this.m_extraTokensClaimed >= this.m_extraTokenResourceCosts.Size();
        }

        public bool CanClaimExtraTokens()
        {
            int resourceCount = this.m_avatar.GetResourceCount(LogicDataTables.GetSourElixirData());
            return resourceCount - this.GetEventCompletionScore() >= (this.HasClaimedAllExtraTokens() ? 0 : this.m_extraTokenResourceCosts[this.m_extraTokensClaimed]);
        }

        public bool ClaimExtraTokens()
        {
            if (!this.CanClaimExtraTokens())
            {
                return false;
            }

            this.m_extraTokensClaimed += 1;
            this.m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetEventTokenData(), this.m_extraTokenRewardAmount);

            return true;
        }

        public void Tick()
        {
            if (this.m_avatar == null || this.m_level.GetState() != 1)
            {
                return;
            }

            if (this.m_trackEndNotification)
            {
                this.m_trackEndNotification = false;
                this.m_trackEndNotificationTimestamp = 0;
            }

            if (this.m_eventEndNotification)
            {
                this.m_eventEndNotification = false;
                this.m_eventEndNotificationGold = 0;
                this.m_eventEndNotificationTimestamp = 0;
            }

            if (this.m_activeEvent == null)
            {
                return;
            }

            int score = this.m_avatar.GetResourceCount(LogicDataTables.GetSourElixirData());

            if (this.m_score != score)
            {
                this.m_score = score;
                this.TrackRewardsNeedingAutoClaimAtEventEnd();
            }

            int currentTime = this.GetCurrentTime();

            if (!this.m_activeEvent.IsActiveForPlayer(currentTime, this.m_level.GetTownHallLevel(0)))
            {
                this.EndEvent();
            }
            else if (!this.m_eventTrackFinished && currentTime >= this.m_activeEvent.GetProgressTrackEndTime())
            {
                this.FinishEventTrack();
            }
        }

        public void LoadingFinished(LogicCalendar calendar, int timestamp)
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            this.m_avatar = homeOwnerAvatar.IsClientAvatar() ? (LogicClientAvatar) homeOwnerAvatar : null;
            this.m_calendar = calendar;

            bool homeState = this.m_level.GetState() == 1;
            int eventId = this.m_avatar != null ? this.m_avatar.GetVariableById(LogicProgressTrackEventManager.EVENT_VARIABLE) : 0;

            if (eventId == 0)
            {
                this.RemoveEventTombstones();

                if (this.m_avatar != null && homeState)
                {
                    this.m_avatar.SetVariableById(LogicProgressTrackEventManager.BOOSTED_TROOP_VARIABLE, 0);
                }

                return;
            }

            if (homeState || this.m_version == 0)
            {
                if (this.m_eventTrackFinished)
                {
                    this.m_avatar.SetVariableById(LogicProgressTrackEventManager.EVENT_FINISHED_VARIABLE, 1);
                }

                this.m_activeEvent = LogicProgressTrackEventManager.FindEventById(calendar, eventId);

                if (this.m_activeEvent != null && this.m_activeEvent.IsActive(timestamp))
                {
                    this.CacheEventData(this.m_activeEvent);
                    this.CheckActivePerksMatchEvent();
                    this.TrackRewardsNeedingAutoClaimAtEventEnd();
                }

                if (this.m_eventEndTimestamp < timestamp)
                {
                    this.EndEvent();
                }
                else if (this.m_trackEndTimestamp < timestamp && !this.m_eventTrackFinished)
                {
                    this.FinishEventTrack();
                }
            }

            if (homeState)
            {
                if (this.m_eventStartTHLevel == 0)
                {
                    this.m_eventStartTHLevel = this.m_avatar.GetTownHallLevel();
                }

                if (this.m_eventStartBHLevel == 0)
                {
                    this.m_eventStartBHLevel = this.m_avatar.GetVillage2TownHallLevel();
                }
            }
        }

        private void CheckActivePerksMatchEvent()
        {
            LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllProgressTrackEventPerkData();

            for (int i = 0; i < perks.Size(); i++)
            {
                int count = 0;

                for (int j = 0; j < this.m_tierScores.Size(); j++)
                {
                    count = LogicMath.Max(count, LogicMath.Max(this.GetClaimedPerkCount(j, false, perks[i]), this.GetClaimedPerkCount(j, true, perks[i])));
                }

                if (this.m_avatar.GetVariable(perks[i]) != count)
                {
                    this.m_avatar.SetVariable(perks[i], count);
                }
            }
        }

        private int GetClaimedPerkCount(int tier, bool premium, LogicVariableData perk)
        {
            LogicDataSlot reward = this.GetReward(tier, premium);
            return reward != null && reward.GetData() == perk && this.HasClaimedReward(tier, premium) ? reward.GetCount() : 0;
        }

        public int ScaleTrainingTime(LogicCombatItemData data, int trainingTime)
        {
            return this.IsEventTrackActive() && this.m_activeEvent.IsFreeSuperLicenceGrantedForCombatItem(data, this.m_level)
                ? (100 - this.m_activeEvent.GetFreeSuperTroopTrainingBoostPct()) * trainingTime / 100
                : trainingTime;
        }

        private int GetPassiveEventResourceAvailableForCollecting(long timestamp)
        {
            if (!this.IsEventTrackActive())
            {
                return 0;
            }

            long seconds = timestamp - this.m_resourceLastCollected;
            int resourcePerDay = this.m_activeEvent.GetPassiveEventResourcePerDay();
            int maxResource = this.m_activeEvent.GetPassiveEventResourceMax();

            if (resourcePerDay < 1 || maxResource < 1 || seconds < 1)
            {
                return 0;
            }

            long resourceCount = seconds * resourcePerDay / LogicProgressTrackEventManager.DAY;
            return resourceCount < maxResource ? (int) resourceCount : maxResource;
        }

        public bool CanCollectPassiveEventResource()
        {
            return this.m_avatar != null && this.GetPassiveEventResourceAvailableForCollecting(this.GetCurrentTime()) > 0;
        }

        public int CollectPassiveEventResource()
        {
            if (!this.CanCollectPassiveEventResource())
            {
                return 0;
            }

            int currentTime = this.GetCurrentTime();
            int count = this.GetPassiveEventResourceAvailableForCollecting(currentTime);

            this.m_resourceLastCollected = currentTime;
            this.m_avatar.CommodityCountChangeHelper(0, LogicDataTables.GetSourElixirData(), count);

            return count;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_extraTokenRewardAmount = jsonObject.GetJSONNumber("m_extraTokenRewardAmount")?.GetIntValue() ?? 0;
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("m_extraTokenResourceCosts"), this.m_extraTokenResourceCosts, 0);
            this.m_cachedActiveEventId = jsonObject.GetJSONNumber("m_cachedActiveEventId")?.GetIntValue() ?? 0;
            this.m_debugUnlockAllCombatItems = LogicJSONHelper.GetBool(jsonObject, "m_debugUnlockAllCombatItems");
            this.m_resourceLastCollected = jsonObject.GetJSONNumber("resLastCollected")?.GetLongValue() ?? 0;
            this.m_version = jsonObject.GetJSONNumber("version")?.GetIntValue() ?? 0;
            this.m_eventStartTHLevel = jsonObject.GetJSONNumber("m_eventStartTHLevel")?.GetIntValue() ?? 0;
            this.m_eventStartBHLevel = jsonObject.GetJSONNumber("m_eventStartBHLevel")?.GetIntValue() ?? 0;
            this.m_premium = jsonObject.Get("premium") != null;
            this.m_score = LogicJSONHelper.GetInt(jsonObject, "score", 0);
            this.m_lastSeenScore = LogicJSONHelper.GetInt(jsonObject, "lastSeenScore", 0);
            this.m_eventEndTimestamp = LogicJSONHelper.GetInt(jsonObject, "eventEnd", 0);
            this.m_trackEndTimestamp = LogicJSONHelper.GetInt(jsonObject, "trackEnd", 0);
            this.m_seenEventStart = LogicJSONHelper.GetBool(jsonObject, "seen_event_start");
            // The second key takes precedence.
            this.m_eventTrackFinished = LogicJSONHelper.GetBool(jsonObject, "track_over");
            this.m_extraTokensClaimed = LogicJSONHelper.GetInt(jsonObject, "extra_tokens_claimed", 0);
            this.m_lastPremiumEnded = LogicJSONHelper.GetInt(jsonObject, "lastPremiumEnded", 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("free_rewards"), this.m_freeRewards);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("premium_rewards"), this.m_premiumRewards);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("tier_scores"), this.m_tierScores);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards"), this.m_eventEndRewards);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("event_end_rewards_premium"), this.m_eventEndRewardsPremium);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("free_tier_rewards"), this.m_freeTierRewards);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("premium_tier_rewards"), this.m_premiumTierRewards);
            this.m_trackEndNotification = LogicJSONHelper.GetBool(jsonObject, "track_notif");
            this.m_trackEndDecoNotification = LogicJSONHelper.GetBool(jsonObject, "track_notif_deco");
            this.m_trackEndNotificationTimestamp = LogicJSONHelper.GetInt(jsonObject, "track_notif_time", 0);
            this.m_eventEndNotification = LogicJSONHelper.GetBool(jsonObject, "end_notif");
            this.m_eventEndNotificationGold = LogicJSONHelper.GetInt(jsonObject, "end_notif_gold", 0);
            this.m_eventEndNotificationTimestamp = LogicJSONHelper.GetInt(jsonObject, "end_notif_time", 0);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_extraTokenRewardAmount", new LogicJSONNumber(this.m_extraTokenRewardAmount));

            if (this.m_extraTokenResourceCosts.Size() > 0)
            {
                jsonObject.Put("m_extraTokenResourceCosts", LogicJSONHelper.CreateJSONArray(this.m_extraTokenResourceCosts));
            }

            jsonObject.Put("m_cachedActiveEventId", new LogicJSONNumber(this.m_cachedActiveEventId));
            jsonObject.Put("m_eventTrackFinished", new LogicJSONBoolean(this.m_eventTrackFinished));
            jsonObject.Put("m_debugUnlockAllCombatItems", new LogicJSONBoolean(this.m_debugUnlockAllCombatItems));
            LogicJSONHelper.SetLong(jsonObject, "resLastCollected", this.m_resourceLastCollected);
            jsonObject.Put("version", new LogicJSONNumber(this.m_version));
            jsonObject.Put("m_eventStartTHLevel", new LogicJSONNumber(this.m_eventStartTHLevel));
            jsonObject.Put("m_eventStartBHLevel", new LogicJSONNumber(this.m_eventStartBHLevel));
            this.SaveCustom(jsonObject);

            return jsonObject;
        }

        private void SaveCustom(LogicJSONObject jsonObject)
        {
            if (this.m_premium)
            {
                jsonObject.Put("premium", new LogicJSONBoolean(true));
            }

            if (this.m_score != 0)
            {
                jsonObject.Put("score", new LogicJSONNumber(this.m_score));
            }

            if (this.m_lastSeenScore != 0)
            {
                jsonObject.Put("lastSeenScore", new LogicJSONNumber(this.m_lastSeenScore));
            }

            if (this.m_eventEndTimestamp != 0)
            {
                jsonObject.Put("eventEnd", new LogicJSONNumber(this.m_eventEndTimestamp));
            }

            if (this.m_trackEndTimestamp != 0)
            {
                jsonObject.Put("trackEnd", new LogicJSONNumber(this.m_trackEndTimestamp));
            }

            if (this.m_seenEventStart)
            {
                jsonObject.Put("seen_event_start", new LogicJSONBoolean(true));
            }

            if (this.m_eventTrackFinished)
            {
                jsonObject.Put("track_over", new LogicJSONBoolean(true));
            }

            if (this.m_extraTokensClaimed != 0)
            {
                jsonObject.Put("extra_tokens_claimed", new LogicJSONNumber(this.m_extraTokensClaimed));
            }

            jsonObject.Put("free_rewards", LogicJSONHelper.CreateJSONArray(this.m_freeRewards));
            jsonObject.Put("premium_rewards", LogicJSONHelper.CreateJSONArray(this.m_premiumRewards));

            if (this.m_lastPremiumEnded != 0)
            {
                jsonObject.Put("lastPremiumEnded", new LogicJSONNumber(this.m_lastPremiumEnded));
            }

            if (this.m_tierScores.Size() > 0)
            {
                jsonObject.Put("tier_scores", LogicJSONHelper.CreateJSONArray(this.m_tierScores));
            }

            if (this.m_eventEndRewards.Size() > 0)
            {
                jsonObject.Put("event_end_rewards", LogicProgressTrackEventManager.SaveRewards(this.m_eventEndRewards));
            }

            if (this.m_eventEndRewardsPremium.Size() > 0)
            {
                jsonObject.Put("event_end_rewards_premium", LogicProgressTrackEventManager.SaveRewards(this.m_eventEndRewardsPremium));
            }

            if (this.m_freeTierRewards.Size() > 0)
            {
                jsonObject.Put("free_tier_rewards", LogicProgressTrackEventManager.SaveRewards(this.m_freeTierRewards));
            }

            if (this.m_premiumTierRewards.Size() > 0)
            {
                jsonObject.Put("premium_tier_rewards", LogicProgressTrackEventManager.SaveRewards(this.m_premiumTierRewards));
            }

            if (this.m_trackEndNotification)
            {
                jsonObject.Put("track_notif", new LogicJSONBoolean(true));
            }

            if (this.m_trackEndDecoNotification)
            {
                jsonObject.Put("track_notif_deco", new LogicJSONBoolean(true));
            }

            if (this.m_trackEndNotificationTimestamp != 0)
            {
                jsonObject.Put("track_notif_time", new LogicJSONNumber(this.m_trackEndNotificationTimestamp));
            }

            if (this.m_eventEndNotification)
            {
                jsonObject.Put("end_notif", new LogicJSONBoolean(true));
            }

            if (this.m_eventEndNotificationGold != 0)
            {
                jsonObject.Put("end_notif_gold", new LogicJSONNumber(this.m_eventEndNotificationGold));
            }

            if (this.m_eventEndNotificationTimestamp != 0)
            {
                jsonObject.Put("end_notif_time", new LogicJSONNumber(this.m_eventEndNotificationTimestamp));
            }
        }

        private static LogicJSONArray SaveRewards(LogicArrayList<LogicDataSlot> rewards)
        {
            LogicJSONArray rewardArray = new LogicJSONArray(rewards.Size());

            for (int i = 0; i < rewards.Size(); i++)
            {
                LogicJSONObject rewardObject = new LogicJSONObject();

                rewards[i]?.WriteToJSON(rewardObject);
                rewardArray.Add(rewardObject);
            }

            return rewardArray;
        }
    }
}
