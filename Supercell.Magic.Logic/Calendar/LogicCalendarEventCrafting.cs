namespace Supercell.Magic.Logic.Calendar
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventCrafting : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 75;
        internal const int RARITY_COMMON = 1;
        internal const int RARITY_RARE = 2;

        private readonly LogicArrayList<LogicResourceData> m_commonResources = new LogicArrayList<LogicResourceData>();
        private readonly Dictionary<int, int> m_caps = new Dictionary<int, int>();
        private LogicJSONArray m_resourceValues;
        private LogicJSONArray m_battleOptionsTriggers;
        private LogicResourceData m_rareResource;
        private int m_orderRefreshTimeMinutes;
        private int m_minTownHallLevel;
        private int m_passiveRate;
        private int m_passiveMax;
        private int m_tradeCooldown;
        private int m_tradeMaxMultiplier;
        private int m_refreshCost;
        private int m_ordersPerDay;
        private int m_bonusOrders;
        private LogicResourceData m_softCurrency;
        private LogicJSONArray m_tradeRatios;
        private LogicJSONArray m_orderTypes;
        private LogicJSONArray m_catchUpTiers;
        private LogicJSONArray m_rewardTrack;
        private LogicJSONArray m_oreChests;

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public int GetCommonResourceCount() => this.m_commonResources.Size();
        public LogicResourceData GetCommonResource(int index) => this.m_commonResources[index];
        public LogicResourceData GetRareResource() => this.m_rareResource;
        public int GetMinTownHallLevel() => this.m_minTownHallLevel;
        public int GetOrderRefreshTimeMinutes() => this.m_orderRefreshTimeMinutes;

        public override LogicJSONArray GetBattleOptionsSlots(int pull)
        {
            for (int i = 0; i < (this.m_battleOptionsTriggers?.Size() ?? 0); i++)
            {
                var trigger = this.m_battleOptionsTriggers.GetJSONObject(i);
                if (trigger != null && LogicJSONHelper.GetInt(trigger, "targetTrigger", 0) == pull)
                    return trigger.GetJSONArray("slots");
            }
            return null;
        }

        public override int GetResourceCap(LogicResourceData resource)
        {
            return this.m_caps.TryGetValue(resource.GetGlobalID(), out int cap) ? cap : 0;
        }

        // A resource that the open orders still need.
        public override bool IsBattleOptionRecommended(LogicBattleOption option, LogicClientAvatar player)
        {
            return option.IsRecommended() ||
                   option.GetData() is LogicResourceData resource && player.GetResourceCraftingNeeded(resource) > player.GetResourceCount(resource);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_battleOptionsTriggers = jsonObject.GetJSONArray("battleOptionsTriggers");
            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
            this.m_softCurrency = LogicJSONHelper.GetLogicData(jsonObject, "softCurrency", null) as LogicResourceData;
            this.m_passiveRate = LogicJSONHelper.GetInt(jsonObject, "passiveResourcePer100Hours", 0);
            this.m_passiveMax = LogicJSONHelper.GetInt(jsonObject, "passiveResourceMax", 0);
            this.m_tradeCooldown = LogicJSONHelper.GetInt(jsonObject, "tradeRequestCooldownSeconds", 0);
            this.m_tradeMaxMultiplier = LogicJSONHelper.GetInt(jsonObject, "tradeMaxMultiplier", 0);
            this.m_tradeRatios = jsonObject.GetJSONArray("tradeRatios");
            this.m_rewardTrack = jsonObject.GetJSONArray("rewardTrack");
            this.m_oreChests = jsonObject.GetJSONArray("oreChests");
            this.m_orderTypes = jsonObject.GetJSONArray("orderTypes");
            this.m_catchUpTiers = jsonObject.GetJSONArray("catchUpTiers");
            this.m_bonusOrders = LogicJSONHelper.GetInt(jsonObject, "bonusOrdersPerDayWithPass", 1);
            this.m_ordersPerDay = LogicJSONHelper.GetInt(jsonObject, "ordersPerDay", 4);
            this.m_refreshCost = LogicJSONHelper.GetInt(jsonObject, "refreshCompletedOrderGemCost", 25);
            this.m_orderRefreshTimeMinutes = LogicJSONHelper.GetInt(jsonObject, "orderRefreshTimeMinutes", 1440);
            this.m_rareResource = LogicJSONHelper.GetLogicData(jsonObject, "rareResource", null) as LogicResourceData;
            this.m_commonResources.Clear();
            LogicJSONArray common = jsonObject.GetJSONArray("commonResources");
            for (int i = 0; i < (common?.Size() ?? 0); i++)
            {
                if (LogicJSONHelper.GetDataFromArray(common, i) is LogicResourceData resource)
                    this.m_commonResources.Add(resource);
            }

            this.m_caps.Clear();
            this.m_resourceValues = jsonObject.GetJSONArray("resourceValues");
            for (int i = 0; i < (this.m_resourceValues?.Size() ?? 0); i++)
            {
                LogicJSONObject row = this.m_resourceValues.GetJSONObject(i);
                if (LogicJSONHelper.GetLogicData(row, "resource", null) is LogicResourceData resource)
                    this.m_caps.TryAdd(resource.GetGlobalID(), LogicJSONHelper.GetInt(row, "resourceCap", 0));
            }
        }

        public override bool IsNeededForReplay() => true;

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            if (this.m_battleOptionsTriggers != null)
                json.Put("battleOptionsTriggers", this.m_battleOptionsTriggers);
            json.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));
            json.Put("passiveResourcePer100Hours", new LogicJSONNumber(this.m_passiveRate));
            json.Put("passiveResourceMax", new LogicJSONNumber(this.m_passiveMax));
            json.Put("tradeRequestCooldownSeconds", new LogicJSONNumber(this.m_tradeCooldown));
            json.Put("tradeMaxMultiplier", new LogicJSONNumber(this.m_tradeMaxMultiplier));
            json.Put("bonusOrdersPerDayWithPass", new LogicJSONNumber(this.m_bonusOrders));
            json.Put("ordersPerDay", new LogicJSONNumber(this.m_ordersPerDay));
            json.Put("refreshCompletedOrderGemCost", new LogicJSONNumber(this.m_refreshCost));
            if (this.m_softCurrency != null)
                LogicJSONHelper.SetLogicData(json, "softCurrency", this.m_softCurrency);
            if (this.m_tradeRatios != null)
                json.Put("tradeRatios", this.m_tradeRatios);
            if (this.m_oreChests != null)
                json.Put("oreChests", this.m_oreChests);
            if (this.m_rewardTrack != null)
                json.Put("rewardTrack", this.m_rewardTrack);
            if (this.m_orderTypes != null)
                json.Put("orderTypes", this.m_orderTypes);
            if (this.m_catchUpTiers != null)
                json.Put("catchUpTiers", this.m_catchUpTiers);
            json.Put("orderRefreshTimeMinutes", new LogicJSONNumber(this.m_orderRefreshTimeMinutes));
            if (this.m_rareResource != null)
                json.Put("rareResource", new LogicJSONNumber(this.m_rareResource.GetGlobalID()));
            if (this.m_commonResources.Size() > 0)
            {
                var common = new LogicJSONArray();
                for (int i = 0; i < this.m_commonResources.Size(); i++)
                    LogicJSONHelper.AddDataToArray(common, this.m_commonResources[i]);
                json.Put("commonResources", common);
            }
            if (this.m_resourceValues != null)
                json.Put("resourceValues", this.m_resourceValues);
            return json;
        }

        public LogicCraftingManager CreateManager(LogicClientAvatar avatar)
        {
            LogicCraftingManager manager = new LogicCraftingManager(avatar, this.GetId());
            for (int i = (this.m_resourceValues?.Size() ?? 0) - 1; i >= 0; i--)
            {
                LogicJSONObject row = this.m_resourceValues.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetLogicData(row, "resource", null) is LogicResourceData resource)
                    manager.SetResourceLimit(resource, LogicJSONHelper.GetInt(row, "resourceCap", 0));
            }
            return manager;
        }

        public override bool CanClaimTrack(LogicLevel level, int trackId)
        {
            var manager = level.GetCraftingEventManager();
            return manager?.GetEvent()?.GetId() == this.GetId() && (trackId == 0 || trackId == 1 && manager.HasPass());
        }

        internal int GetPassiveRate() => this.m_passiveRate;
        internal int GetPassiveMax() => this.m_passiveMax;
        internal int GetTradeCooldown() => this.m_tradeCooldown;
        internal int GetRefreshCost() => this.m_refreshCost;
        internal int GetTotalOrdersPerDay() => this.m_ordersPerDay + this.m_bonusOrders;
        internal int GetOrdersPerDay() => this.m_ordersPerDay;
        internal LogicJSONArray GetRewardTrack() => this.m_rewardTrack;
        internal LogicResourceData GetSoftCurrency() => this.m_softCurrency;

        // Both amounts must give the same whole number of trades.
        internal bool IsValidTrade(LogicResourceData source, int count, LogicResourceData target, int requested)
        {
            if (source == null || target == null || source == target || count < 1 || requested < 1)
                return false;
            int from = this.GetRarity(source);
            int to = this.GetRarity(target);
            if (from == 0 || to == 0)
                return false;
            int multiplier = 0;
            for (int i = 0; i < (this.m_tradeRatios?.Size() ?? 0); i++)
            {
                var ratio = this.m_tradeRatios.GetJSONObject(i);
                if (ratio == null || LogicCalendarEventCrafting.GetRarity(ratio, "giveRarity") != from ||
                    LogicCalendarEventCrafting.GetRarity(ratio, "getRarity") != to)
                    continue;
                int give = LogicJSONHelper.GetInt(ratio, "giveAmount", 0);
                int receive = LogicJSONHelper.GetInt(ratio, "getAmount", 0);
                if (give > 0 && receive > 0 && count % give == 0 && count / give * (long) receive == requested &&
                    (multiplier == 0 || count / give < multiplier))
                    multiplier = count / give;
            }
            return multiplier > 0 && (this.m_tradeMaxMultiplier < 1 || multiplier <= this.m_tradeMaxMultiplier);
        }

        private int GetRarity(LogicResourceData resource)
        {
            if (resource == this.m_rareResource)
                return RARITY_RARE;
            return this.m_commonResources.IndexOf(resource) >= 0 ? RARITY_COMMON : 0;
        }

        // A rarity is a name or a number.
        private static int GetRarity(LogicJSONObject row, string key)
        {
            if (row.Get(key) is LogicJSONNumber number)
                return number.GetIntValue() is RARITY_COMMON or RARITY_RARE ? number.GetIntValue() : 0;

            return (row.Get(key) as LogicJSONString)?.GetStringValue()?.ToUpperInvariant() switch
            {
                "COMMON" or "1" => RARITY_COMMON,
                "RARE" or "2" => RARITY_RARE,
                _ => 0
            };
        }

        internal LogicJSONObject GetOrderType(int index) => this.m_orderTypes.GetJSONObject(index);
        internal int GetOrderResourceRarity(int index, int resource) => LogicCalendarEventCrafting.GetRarity(this.GetOrderType(index), "resource" + resource + "Rarity");

        // An order type has a name or a number, else it takes its position.
        internal int GetOrderTypeId(int index)
        {
            LogicJSONNode id = this.GetOrderType(index).Get("id");

            if (id is not LogicJSONString name)
                return (id as LogicJSONNumber)?.GetIntValue() ?? index;

            switch (name.GetStringValue().ToUpperInvariant())
            {
                case "SMALL_COMMON": return 1;
                case "SMALL_COMMON_PRIMARY": return 2;
                case "MEDIUM_COMMON": return 3;
                case "MEDIUM_COMMON_RARE": return 4;
                case "LARGE_COMMON": return 5;
                case "LARGE_RARE": return 6;
            }

            int.TryParse(name.GetStringValue(), System.Globalization.NumberStyles.AllowLeadingSign, System.Globalization.CultureInfo.InvariantCulture, out int value);
            return value >= 0 ? value : index;
        }

        // 1 is a small order, 2 a medium one and 3 a large one.
        internal static int GetOrderSize(int type)
        {
            return type >= 1 && type <= 6 ? (type + 1) / 2 : 0;
        }

        // The first half of the daily orders is small, the other half medium. The orders of the pass are large.
        internal int GetSlotSize(int slot)
        {
            return slot >= this.m_ordersPerDay ? 3 : slot < (this.m_ordersPerDay + 1) / 2 ? 1 : 2;
        }

        internal bool HasPrimaryOrder()
        {
            for (int i = 0; i < (this.m_orderTypes?.Size() ?? 0); i++)
            {
                LogicJSONObject row = this.GetOrderType(i);

                if (row != null && LogicJSONHelper.GetBool(row, "guaranteedPrimaryResource") && !LogicJSONHelper.GetBool(row, "isPremiumExclusive"))
                    return true;
            }

            return false;
        }

        // Types of the size of the slot come first, and a normal order also looks at the day.
        internal LogicArrayList<int> GetOrderTypes(int day, int slot, bool primary)
        {
            LogicArrayList<int> types = new LogicArrayList<int>();

            for (int step = 0; step < 3 && types.Size() == 0; step++)
            {
                for (int i = 0; i < (this.m_orderTypes?.Size() ?? 0); i++)
                {
                    LogicJSONObject row = this.GetOrderType(i);

                    if (row == null || LogicJSONHelper.GetBool(row, "guaranteedPrimaryResource") != primary ||
                        LogicJSONHelper.GetBool(row, "isPremiumExclusive") != slot >= this.m_ordersPerDay)
                        continue;
                    if (step < 2 && LogicCalendarEventCrafting.GetOrderSize(this.GetOrderTypeId(i)) != this.GetSlotSize(slot))
                        continue;

                    int days = LogicJSONHelper.GetInt(row, "appearsEveryNDays", 1);

                    if (step > 0 || primary || days < 2 || day % days == 0)
                        types.Add(i);
                }
            }

            return types;
        }

        // An order of the wrong size, or of the pass in a normal slot, does not fit.
        internal bool FitsSlot(int type, bool premium, int slot)
        {
            int size = this.GetSlotSize(slot);

            if (LogicCalendarEventCrafting.GetOrderSize(type) != size)
            {
                for (int i = 0; i < (this.m_orderTypes?.Size() ?? 0); i++)
                {
                    LogicJSONObject row = this.GetOrderType(i);

                    if (row != null && !LogicJSONHelper.GetBool(row, "guaranteedPrimaryResource") &&
                        LogicJSONHelper.GetBool(row, "isPremiumExclusive") == slot >= this.m_ordersPerDay &&
                        LogicCalendarEventCrafting.GetOrderSize(this.GetOrderTypeId(i)) == size)
                        return false;
                }
            }

            return premium == slot >= this.m_ordersPerDay;
        }

        // The more orders are stacked, the later the tier.
        internal int GetCatchUpDiscount(int stackedPercent)
        {
            int discount = 0;

            for (int i = 0; i < (this.m_catchUpTiers?.Size() ?? 0); i++)
            {
                LogicJSONObject tier = this.m_catchUpTiers.GetJSONObject(i);

                if (tier == null)
                    continue;

                discount = LogicJSONHelper.GetInt(tier, "resourceDiscountPercent", 0);

                if (stackedPercent < LogicJSONHelper.GetInt(tier, "stackedPercentBelow", 0))
                    break;
            }

            return discount;
        }

        internal int GetValuePer100(LogicResourceData resource, bool gems)
        {
            for (int i = 0; i < (this.m_resourceValues?.Size() ?? 0); i++)
            {
                var row = this.m_resourceValues.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetLogicData(row, "resource", null) == resource)
                    return LogicJSONHelper.GetInt(row, gems ? "gemValuePer100" : "softCurrencyValuePer100", 0);
            }
            return 0;
        }

        internal int GetEquipmentLevel(int trackId, long progress)
        {
            for (int i = 0; i < (this.m_rewardTrack?.Size() ?? 0); i++)
            {
                var row = this.m_rewardTrack.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetLong(row, "progress", 0) == progress)
                    return row.GetJSONObject(trackId == 0 ? "freeReward" : "premiumReward")?.GetJSONNumber("equipmentLevel")?.GetIntValue() ?? 0;
            }
            return 0;
        }

        internal int GetBoxOverrideAmount(LogicDataSlot reward, LogicLevel level, int trackId, int index)
        {
            var player = level.GetPlayerAvatar();
            if (this.m_oreChests == null || reward?.GetData() is not LogicRandomRewardBoxData box || player?.GetId() == null)
                return 0;
            for (int i = 0; i < box.GetRewardCount(); i++)
            {
                var item = box.GetReward(i);
                if (item == null || item.GetRewardType() != (int) LogicDataType.RESOURCE ||
                    LogicDataTables.GetResourceByName(item.GetRewardId(), null) is not LogicResourceData ore || !LogicDataTables.IsOre(ore))
                    continue;
                for (int j = 0; j < this.m_oreChests.Size(); j++)
                {
                    var row = this.m_oreChests.GetJSONObject(j);
                    if (row == null || LogicJSONHelper.GetInt(row, "townHallLevel", 0) != player.GetTownHallLevel() + 1 ||
                        LogicJSONHelper.GetLogicData(row, "oreRarity", null) != ore)
                        continue;
                    int min = LogicJSONHelper.GetInt(row, "min", 0);
                    int max = LogicJSONHelper.GetInt(row, "max", 0);
                    if (min < 1 || max < min)
                        continue;
                    int seed = index + trackId + player.GetId().GetLowerInt() + ore.GetGlobalID();
                    return max > min ? min + new Titan.Math.LogicRandom(seed).Rand(max - min + 1) : min;
                }
                break;
            }
            return 0;
        }
    }
}
