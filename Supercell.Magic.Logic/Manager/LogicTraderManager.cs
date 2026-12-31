namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    public class LogicTraderManager
    {
        private const int SOURCE_CAPITAL_REWARD = 7;
        private const int SOURCE_DIAMONDS = 20;
        private const int SOURCE_FREE_DIAMONDS = 21;
        private const int REWARD_BOX_SOURCE = 13;

        private readonly LogicLevel m_level;
        private LogicCalendarEventTraderOffer m_event;

        private int m_eventId;
        private bool m_seen;
        private long m_hash;

        private readonly Dictionary<int, int> m_purchased = new Dictionary<int, int>();
        private readonly Dictionary<int, int> m_purchasedEvent = new Dictionary<int, int>();
        private readonly Dictionary<int, int> m_purchasedEventFreeItems = new Dictionary<int, int>();
        private readonly Dictionary<int, int> m_purchasedSpecialEvent = new Dictionary<int, int>();

        public LogicTraderManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void LoadingFinished()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            if (this.m_event != null && this.m_level.GetGameMode().GetCurrentTime() > this.m_event.GetEndTime())
            {
                this.EventChanged();
            }
            else if (this.m_eventId == 0)
            {
                this.CheckChronosEvent();
            }

            if (this.m_eventId >= 1 && this.m_event == null)
            {
                this.m_event = this.m_level.GetCalendar().GetCalendarEventById(this.m_eventId) as LogicCalendarEventTraderOffer;

                if (this.m_event != null)
                {
                    this.m_event.SetActiveFreeItemMask(this.m_hash);
                }
                else
                {
                    this.m_eventId = 0;
                }
            }
        }

        private void CheckChronosEvent()
        {
            if (this.m_eventId != 0 || this.m_event != null)
            {
                return;
            }

            LogicCalendarEventTraderOffer calendarEvent =
                (LogicCalendarEventTraderOffer) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventTraderOffer.EVENT_TYPE);

            if (calendarEvent != null && (!calendarEvent.IsPersonallyTargeted() || this.m_level.GetShopPersonalisation()))
            {
                this.m_event = calendarEvent;
                this.m_eventId = calendarEvent.GetId();
                this.m_purchasedEvent.Clear();
                this.m_purchasedEventFreeItems.Clear();
                this.m_seen = false;
                this.m_hash = 0;
            }
        }

        private void EventChanged()
        {
            this.m_eventId = 0;
            this.m_event = null;
            this.m_hash = 0;
            this.CheckChronosEvent();
            this.m_purchased.Clear();
            this.m_purchasedEvent.Clear();
            this.m_purchasedEventFreeItems.Clear();
        }

        public void Tick()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            if (this.m_event == null)
            {
                this.CheckChronosEvent();
            }
            else if (this.m_event.IsPersonallyTargeted() && !this.m_level.GetShopPersonalisation())
            {
                this.m_event = null;
                this.m_eventId = 0;
                this.m_seen = true;
            }
            else if (this.m_level.GetGameMode().GetCurrentTime() > this.m_event.GetEndTime())
            {
                this.EventChanged();
            }

            if (this.m_event != null && this.m_event.UpdateActiveFreeItems(LogicMath.Max(this.m_level.GetGameMode().GetCurrentTime() - this.m_event.GetStartTime(), 0) / 60))
            {
                this.m_seen = false;
                this.m_hash = this.m_event.GetActiveFreeItemMask();
            }
        }

        public bool IsTraderAvailable()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            return globals.IsTraderEnabled() && this.m_level.GetState() == 1 && this.m_level.GetTownHallLevel(0) >= globals.GetMinTownHallLevelForTrader();
        }

        public bool IsTraderGemOffersAvailable()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            return globals.IsTraderEnabled() && this.m_level.GetState() == 1 && this.m_level.GetTownHallLevel(0) >= globals.GetMinTownHallLevelForTraderGemOffers();
        }

        public int GetSecondsToCycleChange()
        {
            return this.m_event == null ? 0 : LogicMath.Max(0, this.m_event.GetEndTime() - this.m_level.GetGameMode().GetCurrentTime());
        }

        public int GetTimeLeftForItem(int id)
        {
            if (this.m_event == null || !this.m_event.IsFreeItem(id))
                return -1;

            int end = this.m_event.GetFreeItemEndTime(id);
            int now = this.m_level.GetGameMode().GetCurrentTime();
            return end < now ? -1 : end - now;
        }

        public bool HasSeenCurrentCycle()
        {
            return this.m_seen || this.m_event == null;
        }

        public void SetSeenCurrentCycle()
        {
            this.m_seen = true;
        }

        public LogicCalendarEventTraderOffer GetCurrentCycle()
        {
            return this.m_event;
        }

        public int GetBoughtItemCount(int id)
        {
            if (this.m_event == null)
            {
                return 0;
            }

            if (this.m_event.IsFreeItem(id))
            {
                return this.m_purchasedEventFreeItems.GetValueOrDefault(id);
            }

            return (this.m_eventId != 0 ? this.m_purchasedEvent : this.m_purchased).GetValueOrDefault(id);
        }

        public int GetBoughtSpecialItemCount(int index)
        {
            return this.m_purchasedSpecialEvent.GetValueOrDefault(index);
        }

        public void BoughtSpecialItem(int index)
        {
            this.m_purchasedSpecialEvent[index] = this.GetBoughtSpecialItemCount(index) + 1;
        }

        public bool CanBuyItem(int id)
        {
            return this.GetItemPurchaseStatus(id) == 0;
        }

        // 0 available, 1 sold out, 2 unavailable, 3 too expensive, 4 no room.
        public int GetItemPurchaseStatus(int id)
        {
            LogicData data = this.IsTraderAvailable() ? this.m_event?.GetItem(id) : null;

            if (data == null)
            {
                return 2;
            }

            int count = this.m_event.GetItemCount(id);
            int boughtCount = this.GetBoughtItemCount(id);
            int cost = this.m_event.GetItemCost(id, boughtCount);
            bool costsDiamonds = this.m_event.GetSection(id) <= 1;

            if (costsDiamonds && !this.IsTraderGemOffersAvailable())
            {
                return 2;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (boughtCount >= this.m_event.GetItemTotalAvailableBuys(id) && (!(data is LogicCharacterItemData itemData) || playerAvatar.IsCharacterItemClaimed(itemData)))
            {
                return 1;
            }

            switch (data)
            {
                case LogicBoosterData boosterData:
                    if (playerAvatar.GetBoosterCount(boosterData) + count > boosterData.GetMaxItems())
                    {
                        return 4;
                    }

                    break;
                case LogicResourceData resourceData:
                    int room = playerAvatar.GetUnusedResourceCap(resourceData);

                    if (!resourceData.IsPremiumCurrency() && !resourceData.IsUncapped() && (cost >= 1 && room < count || cost == 0 && room == 0))
                    {
                        return 4;
                    }

                    break;
                case LogicBuildingPartData buildingPartData:
                    if (playerAvatar.IsBuildingPartOwned(buildingPartData))
                    {
                        return 4;
                    }

                    break;
                case LogicDecoData decoData:
                    if (count > decoData.GetMaxCount() - this.m_level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()))
                    {
                        return 4;
                    }

                    break;
                case LogicCharacterItemData characterItemData:
                    if (!characterItemData.IsClaimable() || playerAvatar.IsCharacterItemClaimed(characterItemData))
                    {
                        return 4;
                    }

                    break;
                case LogicSkinData skinData:
                    if (this.m_level.HasSkin(skinData))
                    {
                        return 4;
                    }

                    break;
                case LogicEmoteData emoteData:
                    if (!this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("Emotes", true) || this.m_level.GetEmoteManager().HasEmote(emoteData) ||
                        emoteData.IsExcludedFromOffers())
                    {
                        return 4;
                    }

                    break;
                case LogicRandomRewardBoxData _:
                case LogicRandomRewardPoolData _:
                    if (LogicCollectionItemAvailability.HasUnavailableCollectionItem(data, this.m_level))
                    {
                        return 2;
                    }

                    break;
                case LogicVillageBackgroundData backgroundData:
                    if (this.m_level.HasVillageBackground(backgroundData, false))
                    {
                        return 4;
                    }

                    break;
            }

            return costsDiamonds
                ? playerAvatar.HasEnoughDiamonds(cost, false, this.m_level) ? 0 : 3
                : playerAvatar.HasEnoughResources(LogicDataTables.GetCapitalRewardData(), cost, false, null, false) ? 0 : 3;
        }

        public bool BuyItem(int id)
        {
            if (this.m_event == null || this.GetItemPurchaseStatus(id) != 0)
            {
                return false;
            }

            LogicData data = this.m_event.GetItem(id);
            int count = this.m_event.GetItemCount(id);
            int cost = this.m_event.GetItemCost(id, this.GetBoughtItemCount(id));
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (this.m_event.GetSection(id) <= 1)
            {
                int source = playerAvatar.GetDiamonds() - playerAvatar.GetFreeDiamonds() < cost ? LogicTraderManager.SOURCE_DIAMONDS : LogicTraderManager.SOURCE_FREE_DIAMONDS;

                playerAvatar.UseDiamonds(cost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(20, data.GetGlobalID(), count, cost, this.m_level.GetVillageType());
                LogicTraderManager.GiveGoodsForItem(this.m_level, data, count, source, LogicDataTables.GetDiamondsData(), cost);
            }
            else
            {
                playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetCapitalRewardData(), -cost);
                LogicTraderManager.GiveGoodsForItem(this.m_level, data, count, LogicTraderManager.SOURCE_CAPITAL_REWARD, LogicDataTables.GetCapitalRewardData(), cost);
            }

            if (this.m_event.IsFreeItem(id))
            {
                this.m_purchasedEventFreeItems[id] = this.m_purchasedEventFreeItems.GetValueOrDefault(id) + 1;
            }
            else
            {
                Dictionary<int, int> purchased = this.m_eventId != 0 ? this.m_purchasedEvent : this.m_purchased;
                purchased[id] = purchased.GetValueOrDefault(id) + 1;
            }

            this.m_level.GetGameListener().PurchasedTraderOffer(this.m_event, id);
            return true;
        }

        public static void GiveGoodsForItem(LogicLevel level, LogicData data, int count, int source, LogicResourceData costResourceData, int cost)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            switch (data)
            {
                case LogicBoosterData boosterData:
                    playerAvatar.CommodityCountChangeHelper(0, boosterData, count);
                    playerAvatar.GetChangeListener().BoosterAdded(boosterData, source, count, playerAvatar.GetBoosterCount(boosterData), costResourceData, cost);
                    break;
                case LogicResourceData resourceData:
                    if (!resourceData.IsUncapped())
                    {
                        count = LogicMath.Min(count, playerAvatar.GetUnusedResourceCap(resourceData));
                    }

                    if (resourceData == LogicDataTables.GetCapitalResourceData())
                    {
                        playerAvatar.AddCapitalResource(count);
                    }
                    else
                    {
                        playerAvatar.CommodityCountChangeHelper(0, resourceData, count);
                    }

                    break;
                case LogicBuildingPartData _:
                    playerAvatar.CommodityCountChangeHelper(0, data, 1);
                    break;
                case LogicDecoData decoData:
                    int decoCount = LogicMath.Min(count, decoData.GetMaxCount() - level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()));

                    for (int i = 0; i < decoCount; i++)
                    {
                        level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
                    }

                    break;
                case LogicSkinData skinData:
                    level.AddSkin(skinData);
                    break;
                case LogicEmoteData emoteData:
                    level.GetEmoteManager().AddEmote(emoteData, 2, cost > 0 ? costResourceData : null, cost);
                    break;
                case LogicRandomRewardBoxData _:
                    level.GetRewardBoxManager().GiveSpecificBox(data.GetName(), count, 0, 0, 0, LogicTraderManager.REWARD_BOX_SOURCE);
                    break;
                case LogicRandomRewardPoolData _:
                    level.GetRewardBoxManager().GiveBox(data.GetName(), count, 0, 0, 0, LogicTraderManager.REWARD_BOX_SOURCE);
                    break;
                case LogicCharacterItemData characterItemData:
                    playerAvatar.CommodityCountChangeHelper(0, characterItemData, 1);
                    playerAvatar.GetChangeListener().CharacterItemReceived(characterItemData);
                    level.GetGameListener().OnCharacterItemClaimed(characterItemData);
                    break;
                case LogicVillageBackgroundData backgroundData:
                    level.AddVillageBackground(backgroundData);
                    level.GetGameListener().OnVillageBackgroundPurchased(backgroundData);
                    break;
                default:
                    Debugger.Warning($"No goods received for item type {(int) data.GetDataType()} !");
                    break;
            }
        }

        public void ClearSpecialItemPurchases()
        {
            this.m_purchasedSpecialEvent.Clear();
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_eventId = LogicMath.Max(LogicJSONHelper.GetInt(jsonObject, "event", 0), 0);
            this.m_seen = LogicJSONHelper.GetBool(jsonObject, "seen");
            this.m_hash = LogicJSONHelper.GetLong(jsonObject, "hash", 0);
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased"), this.m_purchased);
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased_event"), this.m_purchasedEvent);
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased_event_free_items"), this.m_purchasedEventFreeItems);
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("purchased_special_event"), this.m_purchasedSpecialEvent);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("event", new LogicJSONNumber(this.m_eventId));
            jsonObject.Put("seen", new LogicJSONBoolean(this.m_seen));

            if (this.m_hash != 0)
            {
                LogicJSONHelper.SetLong(jsonObject, "hash", this.m_hash);
            }

            if (this.m_purchased.Count > 0)
            {
                jsonObject.Put("purchased", LogicJSONHelper.CreateJSONFromMap(this.m_purchased));
            }

            if (this.m_purchasedEvent.Count > 0)
            {
                jsonObject.Put("purchased_event", LogicJSONHelper.CreateJSONFromMap(this.m_purchasedEvent));
            }

            if (this.m_purchasedEventFreeItems.Count > 0)
            {
                jsonObject.Put("purchased_event_free_items", LogicJSONHelper.CreateJSONFromMap(this.m_purchasedEventFreeItems));
            }

            if (this.m_purchasedSpecialEvent.Count > 0)
            {
                jsonObject.Put("purchased_special_event", LogicJSONHelper.CreateJSONFromMap(this.m_purchasedSpecialEvent));
            }

            return jsonObject;
        }
    }
}
