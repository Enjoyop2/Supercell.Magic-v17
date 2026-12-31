namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Helper;

    public sealed class LogicCraftingEventManager
    {
        private readonly LogicLevel m_level;
        private LogicCalendarEventCrafting m_event;
        private int m_cachedActiveEventId;
        private int m_activeEventEndTime;
        private int m_eventStartTime;
        private int m_nextDailyRefreshTime;
        private bool m_premium;
        private int m_chosenPrimaryResourceGlobalId;

        private int m_score;
        private int m_serveSequenceCounter;
        private bool m_seenInfoPopup;
        private bool m_seenPassUpsell;
        private int m_version;
        private long m_passiveLastCollected;
        private readonly LogicArrayList<int> m_servedServeSequences = new();
        private readonly LogicArrayList<LogicCraftingOrder> m_orders = new();
        private LogicTimer m_tradeReqTime;

        public LogicCraftingEventManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public LogicCalendarEventCrafting GetEvent() => this.m_event;
        public bool HasPass() => this.m_premium;
        public int GetRefreshTime() => this.m_nextDailyRefreshTime;
        public int GetSelectedResource() => this.m_chosenPrimaryResourceGlobalId;

        // The resource of the home owner, also if the player has not started the event.
        public int GetPrimaryResource() => this.m_chosenPrimaryResourceGlobalId != 0 ? this.m_chosenPrimaryResourceGlobalId : this.GetDefaultPrimaryResource();

        private int GetDefaultPrimaryResource()
        {
            var entry = this.m_event;
            if (this.m_level.GetHomeOwnerAvatar() is not LogicClientAvatar owner || owner.GetId() == null)
                return 0;
            if (entry == null)
            {
                entry = this.m_level.GetCalendar()?.GetFirstActiveCalendarEventOfType(LogicCalendarEventCrafting.EVENT_TYPE) as LogicCalendarEventCrafting;
                if (entry == null || this.m_level.GetTownHallLevel(0) < entry.GetMinTownHallLevel())
                    return 0;
            }
            int count = entry.GetCommonResourceCount();
            return count >= 1 ? entry.GetCommonResource(new LogicRandom(entry.GetId() + owner.GetId().GetLowerInt()).Rand(count)).GetGlobalID() : 0;
        }

        public void StartEvent(LogicCalendarEventCrafting entry)
        {
            bool started = entry.GetId() != this.m_cachedActiveEventId;
            int now = this.m_level.GetGameMode().GetCurrentTime();

            if (started)
            {
                this.m_event = this.GetCachedEvent();
                if (this.IsOver(now))
                    this.EndEvent();
                this.ResetEvent();
                this.m_version = 0;
            }

            this.m_event = entry;
            this.m_cachedActiveEventId = entry.GetId();
            this.m_activeEventEndTime = entry.GetEndTime();
            this.m_eventStartTime = entry.GetStartTime();

            if (started)
                this.ClearResources();

            var tracks = this.m_level.GetEventRewardTrackManager();
            var trackIds = new LogicArrayList<int>();
            tracks.GetTrackIds(entry.GetId(), trackIds);
            for (int i = 0; i < trackIds.Size(); i++)
            {
                if ((uint) trackIds[i] >= 2)
                    tracks.RemoveTrack(entry.GetId(), trackIds[i]);
            }
            for (int i = 0; i < 2; i++)
            {
                var track = tracks.GetTrack(entry.GetId(), i);
                if (track == null)
                {
                    if (entry.GetRewardTrack() == null)
                        continue;
                    track = new LogicEventRewardTrack(entry, i == 1, this.m_score, this.m_level);
                    if (track.GetTiers().Size() > 0)
                        tracks.AddTrack(entry.GetId(), i, track);
                }
                track.SetAutoClaimAtEnd(i == 0 || this.m_premium);
                track.SetCommoditySource(4);
                for (int j = 0; j < track.GetTiers().Size(); j++)
                {
                    var tier = track.GetTiers()[j];
                    if (tier != null)
                        tier.SetRewardOverrides(entry.GetEquipmentLevel(i, tier.GetProgress()),
                            entry.GetBoxOverrideAmount(tier.GetReward(), this.m_level, i, j));
                }
            }
            this.ClaimOwnedEquipment();

            if (started)
                this.m_level.GetMissionManager().OnCraftingEventStarted();
            else
            {
                if (this.m_tradeReqTime?.GetRemainingSeconds(this.m_level.GetLogicTime()) > entry.GetTradeCooldown())
                    this.m_tradeReqTime.StartTimer(entry.GetTradeCooldown(), this.m_level.GetLogicTime(), false, -1);
                this.RefreshOrders(now);
            }
        }

        // An event that ended while the player was away still pays its rewards. One that left the calendar early does not.
        internal void LoadingFinished()
        {
            if (this.ValidateHome() == -2)
                return;

            int now = this.m_level.GetGameMode().GetCurrentTime();
            LogicCalendarEventCrafting entry = this.GetActiveEvent(now);

            if (entry != null)
            {
                this.StartEvent(entry);
            }
            else if (this.m_cachedActiveEventId != 0)
            {
                this.m_event = this.GetCachedEvent();
                if (this.IsOver(now))
                    this.EndEvent();
                else
                    this.ResetEvent();
            }
        }

        private LogicCalendarEventCrafting GetActiveEvent(int now)
        {
            var entry = this.m_level.GetCalendar()?.GetFirstActiveCalendarEventOfType(LogicCalendarEventCrafting.EVENT_TYPE) as LogicCalendarEventCrafting;
            return entry != null && this.m_level.GetTownHallLevel(0) >= entry.GetMinTownHallLevel() && entry.IsActive(now) ? entry : null;
        }

        private LogicCalendarEventCrafting GetCachedEvent()
        {
            return this.m_level.GetCalendar()?.GetCalendarEventById(this.m_cachedActiveEventId) as LogicCalendarEventCrafting;
        }

        private bool IsOver(int now)
        {
            return this.m_cachedActiveEventId != 0 && this.m_activeEventEndTime >= 1 && now >= this.m_activeEventEndTime;
        }

        // Equipment of the free track pays nothing if the player has it or gets it from the pass at a higher level.
        internal void ClaimOwnedEquipment()
        {
            var player = this.m_level.GetPlayerAvatar();
            var tracks = this.m_level.GetEventRewardTrackManager();
            var free = tracks.GetTrack(this.m_cachedActiveEventId, 0);
            var pass = this.m_premium ? tracks.GetTrack(this.m_cachedActiveEventId, 1) : null;
            for (int i = 0; player != null && i < (free?.GetTiers().Size() ?? 0); i++)
            {
                var tier = free.GetTiers()[i];
                if (tier?.GetReward()?.GetData() is not LogicCharacterItemData item || tier.GetEquipmentLevel() != 0 || free.GetClaimed().IndexOf(i) != -1)
                    continue;
                bool claimed = player.IsCharacterItemClaimed(item);
                for (int j = 0; pass != null && free.IsTierUnlocked(i, free.GetProgress()) && j < pass.GetTiers().Size(); j++)
                {
                    var other = pass.GetTiers()[j];
                    if (other != null && other.GetProgress() == tier.GetProgress())
                    {
                        claimed |= other.GetReward()?.GetData() == item && other.GetEquipmentLevel() > tier.GetEquipmentLevel();
                        break;
                    }
                }
                if (claimed)
                    free.SetRewardClaimed(i, true);
            }
        }

        private void EndEvent()
        {
            this.ClaimOwnedEquipment();
            this.m_level.GetEventRewardTrackManager().EndEvent(this.m_level, this.m_cachedActiveEventId);
            this.m_level.GetGameListener()?.CraftingEventEnded();
            if (this.m_level.GetCraftingManager()?.GetEventId() == this.m_cachedActiveEventId)
                this.m_level.SetCraftingManager(null);
            this.ResetEvent();
        }

        // Nothing of an event is left for the next one.
        private void ClearResources()
        {
            var player = this.m_level.GetPlayerAvatar();
            if (player == null || this.m_event == null)
                return;
            this.ClearResource(player, this.m_event.GetSoftCurrency());
            for (int i = 0; i < this.m_event.GetCommonResourceCount(); i++)
                this.ClearResource(player, this.m_event.GetCommonResource(i));
            this.ClearResource(player, this.m_event.GetRareResource());
        }

        private void ClearResource(LogicClientAvatar player, LogicResourceData resource)
        {
            if (resource != null)
            {
                player.SetResourceCount(resource, 0);
                player.GetChangeListener()?.CommodityCountChanged(0, resource, 0);
            }
        }

        // The avatar keeps the resources that its open orders need.
        private void UpdateResourceCraftingNeeded()
        {
            var player = this.m_level.GetPlayerAvatar();
            if (player == null)
                return;
            player.ClearResourceCraftingNeeded();
            for (int i = 0; i < this.m_orders.Size() && this.m_event != null; i++)
            {
                var order = this.m_orders[i];
                if (order.GetState() != 0 || order.IsPremium() && !this.m_premium)
                    continue;
                for (int j = 0; j < 3; j++)
                {
                    LogicData resource = order.GetResource(j) != 0 && order.GetAmount(j) >= 1 ? LogicDataTables.GetDataById(order.GetResource(j)) : null;
                    if (resource != null)
                        player.SetResourceCraftingNeeded(resource, player.GetResourceCraftingNeeded(resource) + order.GetAmount(j));
                }
            }
        }

        public void Load(LogicJSONObject json)
        {
            this.m_event = null;
            this.m_cachedActiveEventId = json.GetJSONNumber("m_cachedActiveEventId")?.GetIntValue() ?? 0;
            this.m_activeEventEndTime = json.GetJSONNumber("m_activeEventEndTime")?.GetIntValue() ?? 0;
            this.m_eventStartTime = json.GetJSONNumber("m_eventStartTime")?.GetIntValue() ?? 0;
            this.m_chosenPrimaryResourceGlobalId = json.GetJSONNumber("m_chosenPrimaryResourceGlobalId")?.GetIntValue() ?? 0;
            this.m_nextDailyRefreshTime = json.GetJSONNumber("m_nextDailyRefreshTime")?.GetIntValue() ?? 0;
            this.m_score = json.GetJSONNumber("m_score")?.GetIntValue() ?? 0;
            this.m_serveSequenceCounter = json.GetJSONNumber("m_serveSequenceCounter")?.GetIntValue() ?? 0;
            this.m_seenInfoPopup = LogicJSONHelper.GetBool(json, "m_seenInfoPopup");
            this.m_seenPassUpsell = LogicJSONHelper.GetBool(json, "m_seenPassUpsell");
            this.m_version = json.GetJSONNumber("version")?.GetIntValue() ?? 0;
            this.m_passiveLastCollected = json.GetJSONNumber("passiveLastCollected")?.GetLongValue() ?? 0;
            LogicJSONHelper.CopyIntArray(json.GetJSONArray("m_servedServeSequences"), this.m_servedServeSequences, 0);
            this.m_tradeReqTime = LogicTimer.Load(json, this.m_level.GetLogicTime(), "trade_req_time", "trade_req_time_end", "trade_req_time_ff");
            this.m_orders.Clear();
            var orders = json.GetJSONArray("orders");
            for (int i = 0; i < (orders?.Size() ?? 0); i++)
                if (orders.GetJSONObject(i) is LogicJSONObject order)
                    this.m_orders.Add(new LogicCraftingOrder(order));
            this.m_premium = LogicJSONHelper.GetBool(json, "m_premium");
        }

        public LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            json.Put("m_cachedActiveEventId", new LogicJSONNumber(this.m_cachedActiveEventId));
            json.Put("m_activeEventEndTime", new LogicJSONNumber(this.m_activeEventEndTime));
            json.Put("m_eventStartTime", new LogicJSONNumber(this.m_eventStartTime));
            json.Put("m_chosenPrimaryResourceGlobalId", new LogicJSONNumber(this.m_chosenPrimaryResourceGlobalId));
            json.Put("m_nextDailyRefreshTime", new LogicJSONNumber(this.m_nextDailyRefreshTime));
            json.Put("m_premium", new LogicJSONBoolean(this.m_premium));
            json.Put("m_score", new LogicJSONNumber(this.m_score));
            json.Put("m_serveSequenceCounter", new LogicJSONNumber(this.m_serveSequenceCounter));
            json.Put("m_seenInfoPopup", new LogicJSONBoolean(this.m_seenInfoPopup));
            json.Put("m_seenPassUpsell", new LogicJSONBoolean(this.m_seenPassUpsell));
            json.Put("version", new LogicJSONNumber(this.m_version));
            if (this.m_servedServeSequences.Size() > 0)
                json.Put("m_servedServeSequences", LogicJSONHelper.CreateJSONArray(this.m_servedServeSequences));
            json.Put("passiveLastCollected", new LogicJSONNumber(this.m_passiveLastCollected));
            if (this.m_orders.Size() > 0)
            {
                var orders = new LogicJSONArray();
                for (int i = 0; i < this.m_orders.Size(); i++)
                    orders.Add(this.m_orders[i].Save());
                json.Put("orders", orders);
            }
            if (this.m_tradeReqTime?.GetRemainingSeconds(this.m_level.GetLogicTime()) > 0)
            {
                this.m_tradeReqTime.Save(json, this.m_level.GetLogicTime(), "trade_req_time", "trade_req_time_end", "trade_req_time_ff");
            }

            return json;
        }

        public void SelectResource()
        {
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            if (this.m_event == null || player?.GetId() == null || this.m_chosenPrimaryResourceGlobalId != 0 ||
                this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null || this.m_event.GetCommonResourceCount() == 0)
                return;

            this.m_chosenPrimaryResourceGlobalId = this.GetDefaultPrimaryResource();
            int now = this.m_level.GetGameMode().GetCurrentTime();
            this.m_nextDailyRefreshTime = now + 60 * LogicMath.Max(1, this.m_event.GetOrderRefreshTimeMinutes());
            this.m_passiveLastCollected = now;
            this.m_orders.Clear();
            // The first order asks for the chosen resource.
            bool primary = this.m_event.HasPrimaryOrder();
            for (int i = 0; i < this.m_event.GetTotalOrdersPerDay(); i++)
                if (this.GenerateOrder(this.GetEventDay(now), i, primary && i == 0, 0, 0) is LogicCraftingOrder order)
                    this.m_orders.Add(order);
            this.UpdateResourceCraftingNeeded();
            this.m_level.GetGameListener()?.CraftingEventStarted(this.m_chosenPrimaryResourceGlobalId);
        }

        public void DebugGivePass()
        {
            if (this.m_event != null)
            {
                this.m_premium = true;
                this.m_level.GetEventRewardTrackManager().GetTrack(this.m_cachedActiveEventId, 1)?.SetAutoClaimAtEnd(true);
                this.UpdateResourceCraftingNeeded();
            }
        }

        public int ClampAmount(LogicResourceData resource, int amount)
        {
            int cap = this.m_event.GetResourceCap(resource);
            return cap > 0 ? LogicMath.Min(amount, LogicMath.Max(0, cap - this.m_level.GetPlayerAvatar().GetResourceCount(resource))) : amount;
        }

        private int ValidateHome()
        {
            if (this.m_level.GetPlayerAvatar() == null || this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return -2;
            return this.m_event == null ? -1 : 0;
        }

        public int StartEvent()
        {
            int error = this.ValidateHome();
            if (error != 0)
                return error;
            if (this.m_chosenPrimaryResourceGlobalId != 0)
                return -8;
            this.SelectResource();
            return this.m_chosenPrimaryResourceGlobalId != 0 ? 0 : -9;
        }

        public int MarkTradeRequest(int index)
        {
            int error = this.ValidateHome();
            if (error != 0)
                return error;
            if ((uint) index > 1)
                return -13;
            if (index == 0 ? this.m_seenInfoPopup : this.m_seenPassUpsell)
                return -5;
            if (index == 0)
                this.m_seenInfoPopup = true;
            else
                this.m_seenPassUpsell = true;
            return 0;
        }

        public int GetResourceId() => this.m_chosenPrimaryResourceGlobalId;
        public int GetResourceAmount(int now)
        {
            if (this.m_event == null || this.m_event.GetPassiveRate() <= 0 || this.m_event.GetPassiveMax() <= 0)
                return 0;
            long elapsed = now - (this.m_passiveLastCollected > 0 ? this.m_passiveLastCollected : this.m_eventStartTime);
            return elapsed <= 0 ? 0 : (int) System.Math.Min(this.m_event.GetPassiveMax(), elapsed * this.m_event.GetPassiveRate() / 360000);
        }

        public int GetCollectibleAmount(LogicResourceData resource, int amount)
        {
            return this.m_event == null || resource == null ? 0 : this.ClampAmount(resource, amount);
        }

        public int CollectResources()
        {
            int error = this.ValidateHome();
            if (error != 0)
                return error;
            if (this.GetResourceId() == 0 || LogicDataTables.GetDataById(this.GetResourceId()) is not LogicResourceData resource)
                return -9;
            int now = this.m_level.GetGameMode().GetCurrentTime();
            int amount = this.GetResourceAmount(now);
            if (amount <= 0)
                return -10;
            amount = this.ClampAmount(resource, amount);
            if (amount <= 0)
                return -12;
            this.m_level.GetPlayerAvatar().CommodityCountChangeHelper(0, resource, amount);
            this.m_passiveLastCollected = now;
            this.m_level.GetGameListener()?.CraftingResourcesCollected(amount);
            return 0;
        }

        public void ResourcesCollected(LogicResourceData resource, int amount)
        {
            this.m_level.GetGameObjectManagerAt(0).GetTownHall()?.GetListener()?.ResourcesCollected(resource, amount, false);
        }

        public int GetTradeCooldown() => this.m_tradeReqTime?.GetRemainingSeconds(this.m_level.GetLogicTime()) ?? 0;
        public void StartTradeCooldown()
        {
            if (this.m_event?.GetTradeCooldown() > 0)
            {
                this.m_tradeReqTime ??= new LogicTimer();
                this.m_tradeReqTime.StartTimer(this.m_event.GetTradeCooldown(), this.m_level.GetLogicTime(), false, -1);
            }
        }

        public void ClearTradeCooldown() => this.m_tradeReqTime = null;
        internal void FastForwardTime(int seconds)
        {
            this.m_tradeReqTime?.FastForward(seconds);
            int now = this.m_level.GetGameMode().GetCurrentTime();
            if (this.ValidateHome() == 0 && now < this.m_activeEventEndTime)
                this.RefreshOrders(now);
        }

        public bool HasTradeSlot() => this.m_event != null;
        public bool IsValidTrade(LogicResourceData source, int count, LogicResourceData target, int requested)
        {
            return this.m_event?.IsValidTrade(source, count, target, requested) == true;
        }

        public int GetTradeCost(LogicResourceData source, int amount)
        {
            long price = source != null ? this.m_event?.GetValuePer100(source, true) ?? 0 : 0;
            return price < 1 || amount < 1 ? 0 : (int) System.Math.Min(int.MaxValue, (price * amount + 99) / 100);
        }

        public void InitiateTrade(LogicResourceData source, int count, LogicResourceData target, int requested)
        {
            this.m_level.GetGameListener()?.InitiateCraftingResourceTrade(source, count, target, requested);
        }

        public void Trade(long id, LogicResourceData source, int count, LogicResourceData target, int requested, int diamonds)
        {
            this.m_level.GetGameListener()?.TradeCraftingResources(id, source, count, target, requested, diamonds);
        }

        private int FindOrder(int slot)
        {
            for (int i = 0; i < this.m_orders.Size(); i++)
                if (this.m_orders[i].GetSlot() == slot)
                    return i;
            return -1;
        }

        public int CompleteOrder(int index, bool useDiamonds)
        {
            int error = this.ValidateHome();
            if (error != 0)
                return error;
            int position = this.FindOrder(index);
            if (position == -1)
                return -4;
            var order = this.m_orders[position];
            if (order.GetState() != 0)
                return -5;
            if (order.IsPremium() && !this.m_premium)
                return -11;
            var player = this.m_level.GetPlayerAvatar();
            int cost = 0;
            bool missing = false;
            var resources = new LogicResourceData[3];
            var spent = new int[3];
            for (int i = 0; i < 3; i++)
            {
                int amount = order.GetAmount(i);
                var resource = order.GetResource(i) != 0 ? LogicDataTables.GetDataById(order.GetResource(i)) as LogicResourceData : null;
                if (amount <= 0 || resource == null && i > 0)
                    continue;
                resources[i] = resource;
                spent[i] = resource != null ? LogicMath.Min(player.GetResourceCount(resource), amount) : 0;
                if (spent[i] >= amount)
                    continue;
                if (!useDiamonds)
                    return -6;
                missing = true;
                cost += this.GetTradeCost(resource, amount - spent[i]);
            }
            if (missing)
            {
                if (!player.HasEnoughDiamonds(cost, true, this.m_level))
                    return -7;
                player.UseDiamonds(cost);
                if (cost > 0)
                    player.GetChangeListener().DiamondPurchaseMade(42, order.GetResource(0), index, cost, 0);
            }
            for (int i = 0; i < 3; i++)
                if (resources[i] != null)
                    player.CommodityCountChangeHelper(0, resources[i], -spent[i]);

            var currency = this.m_event.GetSoftCurrency();
            if (currency != null)
                player.CommodityCountChangeHelper(0, currency, order.GetReward());
            this.m_score += order.GetReward();
            var tracks = this.m_level.GetEventRewardTrackManager();
            for (int i = 0; i < 2; i++)
                tracks.GetTrack(this.m_cachedActiveEventId, i)?.AddProgress(order.GetReward());
            this.ClaimOwnedEquipment();
            order.SetState(1);
            if (order.GetStack() > 0)
            {
                int day = this.GetEventDay(this.m_level.GetGameMode().GetCurrentTime());
                var next = this.GenerateOrder(day, index, false, this.GetCatchUpDiscount(), this.m_serveSequenceCounter);
                if (next != null)
                {
                    next.SetStack(order.GetStack() - 1);
                    this.m_orders[position] = next;
                }
            }
            this.UpdateResourceCraftingNeeded();
            this.m_level.GetGameListener()?.CraftingOrderCompleted(index, order.GetResource(0), order.GetAmount(0), order.GetResource(1),
                order.GetAmount(1), order.GetResource(2), order.GetAmount(2), this.m_score, cost);
            return 0;
        }

        // Failed rolls cost nothing.
        public int RefreshOrder(int index)
        {
            int error = this.ValidateHome();
            if (error != 0)
                return error;
            int position = this.FindOrder(index);
            if (position < 0)
                return -4;
            var order = this.m_orders[position];
            if (order.GetState() != 1)
                return -5;
            var player = this.m_level.GetPlayerAvatar();
            int cost = this.m_event.GetRefreshCost();
            if (!player.HasEnoughDiamonds(cost, true, this.m_level))
                return -7;
            int day = this.GetEventDay(this.m_level.GetGameMode().GetCurrentTime());
            var next = this.GenerateOrder(day, index, false, order.GetStack() > 0 ? this.GetCatchUpDiscount() : 0, this.m_serveSequenceCounter);
            if (next == null)
                return -14;
            next.SetStack(LogicMath.Max(0, order.GetStack() - 1));
            player.UseDiamonds(cost);
            if (cost > 0)
                player.GetChangeListener().DiamondPurchaseMade(43, 0, index, cost, 0);
            this.m_orders[position] = next;
            this.UpdateResourceCraftingNeeded();
            this.m_level.GetGameListener()?.CraftingOrderRefreshed(index);
            return 0;
        }

        private int GetEventDay(int time)
        {
            return this.m_eventStartTime < 1 ? 0 : LogicMath.Max(0, time - this.m_eventStartTime) / 86400;
        }

        private int GetEventDays()
        {
            return LogicMath.Max(1, (this.m_activeEventEndTime - this.m_eventStartTime) / 86400);
        }

        // Orders that wait make the next ones cheaper.
        private int GetCatchUpDiscount()
        {
            int stacked = 0;
            for (int i = 0; i < this.m_orders.Size(); i++)
                if (!this.m_orders[i].IsPremium() || this.m_premium)
                    stacked += this.m_orders[i].GetStack();
            return stacked < 1 ? 0 : this.m_event.GetCatchUpDiscount(100 * stacked / LogicMath.Max(1, this.GetEventDays() * this.m_event.GetTotalOrdersPerDay()));
        }

        // Types that another slot shows are left out while there is a choice.
        private int GetRandomOrderType(int day, int slot, bool primary, int seed)
        {
            var types = this.m_event.GetOrderTypes(day, slot, primary);
            var free = new LogicArrayList<int>();
            for (int i = 0; i < types.Size(); i++)
            {
                bool shown = false;
                for (int j = 0; j < this.m_orders.Size(); j++)
                    shown |= this.m_orders[j].GetSlot() != slot && this.m_orders[j].GetOrderType() == this.m_event.GetOrderTypeId(types[i]);
                if (!shown)
                    free.Add(types[i]);
            }
            if (free.Size() > 0)
                types = free;
            return types.Size() == 0 ? -1 : types[new LogicRandom(seed).Rand(types.Size())];
        }

        private LogicResourceData GetRandomResource(int rarity, int seed, int first, int second)
        {
            if (rarity != LogicCalendarEventCrafting.RARITY_COMMON)
                return rarity == LogicCalendarEventCrafting.RARITY_RARE ? this.m_event.GetRareResource() : null;
            if (this.m_event.GetCommonResourceCount() == 0)
                return null;
            var free = new LogicArrayList<LogicResourceData>();
            for (int i = 0; i < this.m_event.GetCommonResourceCount(); i++)
            {
                var resource = this.m_event.GetCommonResource(i);
                if (resource.GetGlobalID() != first && resource.GetGlobalID() != second)
                    free.Add(resource);
            }
            var random = new LogicRandom(seed);
            return free.Size() > 0 ? free[random.Rand(free.Size())] : this.m_event.GetCommonResource(random.Rand(this.m_event.GetCommonResourceCount()));
        }

        // Amounts are multiples of 10.
        private static int GetRandomAmount(int min, int max, int discountPercent, int seed)
        {
            if (discountPercent >= 1)
            {
                min = min * (100 - discountPercent) / 100;
                max = max * (100 - discountPercent) / 100;
            }
            int amount = min + new LogicRandom(seed).Rand(LogicMath.Max(min, max) - min + 1);
            return LogicMath.Max(10, 10 * ((amount + 5) / 10));
        }

        private LogicCraftingOrder GenerateOrder(int day, int slot, bool primary, int discountPercent, int sequence)
        {
            int seed = (day << 6) + 4 * slot + sequence + this.m_cachedActiveEventId + this.m_level.GetPlayerAvatar().GetId().GetLowerInt();
            int type = this.GetRandomOrderType(day, slot, primary, seed);
            if (type == -1)
                return null;
            var config = this.m_event.GetOrderType(type);
            var resources = new int[3];
            var amounts = new int[3];
            int reward = 0;
            for (int i = 0; i < 3; i++)
            {
                int rarity = this.m_event.GetOrderResourceRarity(type, i + 1);
                LogicResourceData data = null;
                if (i == 0 && this.GetResourceId() != 0 && LogicJSONHelper.GetBool(config, "guaranteedPrimaryResource"))
                    data = LogicDataTables.GetDataById(this.GetResourceId()) as LogicResourceData;
                data ??= this.GetRandomResource(rarity, seed + 2 * i + 1, resources[0], resources[1]);
                if (rarity != 0)
                    amounts[i] = LogicCraftingEventManager.GetRandomAmount(LogicJSONHelper.GetInt(config, "resource" + (i + 1) + "Min", 0),
                        LogicJSONHelper.GetInt(config, "resource" + (i + 1) + "Max", 0), discountPercent, seed + 2 * i + 2);
                if (data != null)
                {
                    resources[i] = data.GetGlobalID();
                    reward += this.m_event.GetValuePer100(data, false) * amounts[i] / 100;
                }
            }
            this.m_servedServeSequences.Add(this.m_serveSequenceCounter);
            return new LogicCraftingOrder(this.m_event.GetOrderTypeId(type), resources, amounts, reward, slot,
                LogicJSONHelper.GetBool(config, "isPremiumExclusive"), this.m_serveSequenceCounter++);
        }

        // Finished orders are replaced and the others wait one more day.
        private void RefreshOrders(int now)
        {
            if (this.m_nextDailyRefreshTime < 1)
                return;
            for (int n = 0; now >= this.m_nextDailyRefreshTime && n < 4096; n++)
            {
                int day = this.GetEventDay(this.m_nextDailyRefreshTime);
                int discount = this.GetCatchUpDiscount();
                for (int i = 0; i < this.m_orders.Size(); i++)
                {
                    var order = this.m_orders[i];
                    if (order.GetState() != 1)
                        order.StackOrder(this.GetEventDays());
                    else if (this.GenerateOrder(day, order.GetSlot(), false, order.GetStack() > 0 ? discount : 0, 0) is LogicCraftingOrder next)
                    {
                        next.SetStack(order.GetStack());
                        this.m_orders[i] = next;
                    }
                }
                for (int i = this.m_orders.Size(); i < this.m_event.GetTotalOrdersPerDay(); i++)
                    if (this.GenerateOrder(day, i, false, discount, 0) is LogicCraftingOrder next)
                        this.m_orders.Add(next);
                this.m_nextDailyRefreshTime += 60 * LogicMath.Max(1, this.m_event.GetOrderRefreshTimeMinutes());
            }
            // The calendar may have changed the types.
            for (int i = 0; i < this.m_orders.Size(); i++)
            {
                var order = this.m_orders[i];
                if (!this.m_event.FitsSlot(order.GetOrderType(), order.IsPremium(), order.GetSlot()) &&
                    this.GenerateOrder(this.GetEventDay(this.m_nextDailyRefreshTime), order.GetSlot(), false, 0, this.m_serveSequenceCounter) is LogicCraftingOrder next)
                {
                    next.SetState(order.GetState());
                    next.SetStack(order.GetStack());
                    this.m_orders[i] = next;
                }
            }
            this.UpdateResourceCraftingNeeded();
        }

        private void ResetEvent()
        {
            this.m_level.GetEventRewardTrackManager().RemoveEventTracks(this.m_cachedActiveEventId);
            this.ClearResources();
            this.m_event = null;
            this.m_cachedActiveEventId = this.m_activeEventEndTime = this.m_eventStartTime = 0;
            this.m_orders.Clear();
            this.m_servedServeSequences.Clear();
            this.m_score = this.m_serveSequenceCounter = 0;
            this.m_seenInfoPopup = this.m_seenPassUpsell = false;
            this.m_passiveLastCollected = 0;
            this.m_tradeReqTime = null;
            this.m_chosenPrimaryResourceGlobalId = 0;
            this.m_premium = false;
            this.m_nextDailyRefreshTime = 0;
            this.UpdateResourceCraftingNeeded();
        }

        internal void Tick()
        {
            int error = this.ValidateHome();
            if (error == -2)
                return;
            int now = this.m_level.GetGameMode().GetCurrentTime();
            if (error == -1)
            {
                LogicCalendarEventCrafting entry = this.GetActiveEvent(now);
                if (entry != null && entry.GetId() != this.m_cachedActiveEventId)
                    this.StartEvent(entry);
            }
            else if (now >= this.m_activeEventEndTime)
                this.EndEvent();
            else
                this.RefreshOrders(now);
        }
    }
}
