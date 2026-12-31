namespace Supercell.Magic.Logic.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicBattleOption
    {
        private readonly int m_type;
        private readonly LogicData m_data;
        private readonly int m_weight;
        private readonly int m_amountMin;
        private readonly int m_amountMax;
        private readonly bool m_unique;
        private readonly bool m_allowedWhenLocked;
        private readonly bool m_useArmyPercent;
        private readonly bool m_useSpellCapacityPercent;
        private readonly bool m_scaleByTownHall;
        private readonly bool m_onlyBattleTHResource;
        private readonly bool m_canBeScaledByEvent;
        private readonly int m_rarity;
        private bool m_recommended;
        private readonly bool m_autoSelectPriority;
        private readonly int m_eventId;
        private int m_resourceCap = -1;
        private int m_percentIncrease;
        private int m_amount;

        public LogicBattleOption(LogicJSONObject row, int eventId)
        {
            this.m_eventId = eventId;
            this.m_type = LogicJSONHelper.GetInt(row, "type", -1);
            this.m_weight = LogicMath.Clamp(LogicJSONHelper.GetInt(row, "weight", 0), 0, 100000);
            this.m_unique = LogicJSONHelper.GetBool(row, "unique", true);
            this.m_allowedWhenLocked = LogicJSONHelper.GetBool(row, "allowedWhenLocked");
            this.m_recommended = LogicJSONHelper.GetBool(row, "recommended");
            this.m_autoSelectPriority = LogicJSONHelper.GetBool(row, "autoSelectPriority");
            this.m_rarity = row.Get("rarity") switch
            {
                LogicJSONNumber number when number.GetIntValue() is 1 or 2 => number.GetIntValue(),
                LogicJSONString text => text.GetStringValue().ToUpperInvariant() switch
                {
                    "COMMON" or "1" => 1,
                    "RARE" or "2" => 2,
                    _ => 0
                },
                _ => 0
            };
            string key = this.m_type switch { 0 => "troop", 1 => "spell", 2 => "resource", _ => null };
            if (key == null || row.GetJSONObject(key) is not LogicJSONObject payload)
                return;
            var data = LogicJSONHelper.GetLogicData(payload, key, null);
            if (this.m_type == 0 && data is LogicCharacterData || this.m_type == 1 && data is LogicSpellData ||
                this.m_type == 2 && data is LogicResourceData)
                this.m_data = data;
            this.m_amountMin = LogicJSONHelper.GetInt(payload, "amountMin", 0);
            this.m_amountMax = LogicJSONHelper.GetInt(payload, "amountMax", 0);
            this.m_useArmyPercent = LogicJSONHelper.GetBool(payload, "useArmyPercent", true);
            this.m_useSpellCapacityPercent = LogicJSONHelper.GetBool(payload, "useSpellCapacityPercent", true);
            this.m_scaleByTownHall = LogicJSONHelper.GetBool(payload, "scaleByTownHall");
            this.m_onlyBattleTHResource = LogicJSONHelper.GetBool(payload, "onlyBattleTHResource");
            this.m_canBeScaledByEvent = LogicJSONHelper.GetBool(payload, "canBeScaledByEvent");
        }

        public int GetEventId() => this.m_eventId;
        public int GetResourceCap() => this.m_resourceCap;

        public void SetResourceCap(int cap)
        {
            if (cap > 0 && (this.m_resourceCap < 0 || cap < this.m_resourceCap))
                this.m_resourceCap = cap;
        }

        public bool IsFull(LogicClientAvatar player)
        {
            if (this.m_data is not LogicResourceData resource)
                return false;
            int cap = this.m_resourceCap;
            if (!resource.IsUncapped())
                cap = cap < 0 ? player.GetResourceCap(resource) : LogicMath.Min(cap, player.GetResourceCap(resource));
            return cap > 0 && player.GetResourceCount(resource) >= cap;
        }

        public LogicData GetData() => this.m_data;
        public int GetWeight() => this.m_weight;
        public int GetAmount() => this.m_amount;
        public bool IsUnique() => this.m_unique;
        public int GetRarity() => this.m_rarity;
        public bool IsRecommended() => this.m_recommended;
        public void SetRecommended(bool recommended) => this.m_recommended = recommended;
        public bool IsAutoSelectPriority() => this.m_autoSelectPriority;

        public bool IsEligible(LogicClientAvatar player, int primaryResource)
        {
            if (this.m_data == null || this.m_weight == 0)
                return false;
            if (this.m_data is LogicResourceData resource)
                return (!this.m_onlyBattleTHResource || primaryResource == 0 || primaryResource == resource.GetGlobalID()) &&
                       (resource.IsUncapped() || player.GetResourceCap(resource) > 0);
            var unit = (LogicCombatItemData) this.m_data;
            if (this.m_allowedWhenLocked || !unit.IsProductionEnabled() || unit.IsEnableByCalendar() || unit.IsEnabledBySuperLicence())
                return true;
            int hall = player.GetTownHallLevel();
            if (unit.GetUnlockByTownHall() >= 0)
                return unit.GetUnlockByTownHall() <= hall;
            return unit.GetProductionHouseData()?.GetMaxUpgradeLevelForTownHallLevel(hall) >= unit.GetRequiredProductionHouseLevel();
        }

        public void SetPercentIncrease(int percent)
        {
            if (this.m_canBeScaledByEvent)
                this.m_percentIncrease = LogicMath.Clamp(percent, 0, 1000);
        }

        public void RollAmount(LogicClientAvatar player, LogicRandom random)
        {
            this.m_amount = this.GetRandomAmount(player, random);
            this.m_amount += this.m_percentIncrease * this.m_amount / 100;
        }

        private int GetRandomAmount(LogicClientAvatar player, LogicRandom random)
        {
            int value = this.m_amountMin;
            if (this.m_amountMax > value)
                value += random.Rand(this.m_amountMax - value + 1);
            int amount = LogicMath.Clamp(value, 0, this.m_type == 2 ? 10000000 : 1000000);
            int hall = player.GetTownHallLevel();
            if (this.m_type == 2 && this.m_scaleByTownHall)
                return LogicMath.Max(1, LogicEventRewardTrackUtil.ScaleReward(this.m_data, amount, hall, player.GetTownHallLevel(1), false));
            if (this.m_type == 0 && this.m_useArmyPercent || this.m_type == 1 && this.m_useSpellCapacityPercent)
            {
                int capacity = 0;
                if (this.m_type == 0)
                    capacity = LogicDataTables.GetTownHallLevel(hall).GetMaxHousingSpace();
                else
                {
                    var buildings = LogicDataTables.GetTable(LogicDataType.BUILDING);
                    for (int i = 0; i < buildings.GetItemCount(); i++)
                    {
                        var forge = (LogicBuildingData) buildings.GetItemAt(i);
                        if (forge.GetVillageType() != 0 || !forge.IsForgesSpells())
                            continue;
                        int max = forge.GetMaxUpgradeLevelForTownHallLevel(hall);
                        if (max >= 0)
                            capacity += forge.GetAltUnitStorageCapacity(max);
                    }
                }
                var unit = (LogicCombatItemData) this.m_data;
                int size = LogicGamePlayUtil.GetHousingSpace(unit, unit.GetMaxUpgradeLevelForTownHallLevel(hall));
                return size < 1 ? 1 : LogicMath.Max(1, (2 * (capacity * amount / 100) + size) / (2 * size));
            }

            return amount;
        }
    }
}
