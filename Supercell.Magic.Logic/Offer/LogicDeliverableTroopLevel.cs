namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeliverableTroopLevel : LogicDeliverable
    {
        private LogicCharacterData m_troop;
        private int m_level;

        public override int GetDeliverableType() => 26;
        public override LogicData GetData() => this.m_troop;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_level = stream.ReadVInt();
            this.m_troop = (LogicCharacterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_level);
            ByteStreamHelper.WriteDataReference(encoder, this.m_troop);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_troop = LogicJSONHelper.GetLogicData(jsonObject, "troop", null) as LogicCharacterData;
            int level = LogicJSONHelper.GetInt(jsonObject, "level", 0);
            this.m_level = System.Math.Max(0, System.Math.Min(level, (this.m_troop?.GetUpgradeLevelCount() ?? 1) - 1));
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "troop", this.m_troop);
            jsonObject.Put("level", new LogicJSONNumber(this.m_level));
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return LogicDeliverableTroopLevel.CanUpgrade(this.m_troop, this.m_level, level.GetPlayerAvatar())
                   && level.GetCalendar()?.IsProductionEnabled(this.m_troop) != false
                   && LogicDeliverableTroopLevel.GetEffectiveLevel(level, this.m_troop) < this.m_level;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits) => this.IsAvailable(level, 0);

        public override bool Deliver(LogicLevel level)
        {
            return !this.IsRevoke() && this.IsAvailable(level, 0)
                   && LogicDeliverableTroopLevel.FinishResearch(level, this.m_troop)
                   && LogicDeliverableTroopLevel.Upgrade(level, this.m_troop, this.m_level);
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            return this.m_troop == null ? new LogicDeliverableBundle()
                : LogicDeliverableTroopLevel.GetUpgradeCosts(level, this.m_troop, LogicDeliverableTroopLevel.GetEffectiveLevel(level, this.m_troop), this.m_level);
        }

        internal static bool CanUpgrade(LogicCombatItemData data, int target, LogicClientAvatar avatar)
        {
            if (data == null || avatar == null || data.IsDeprecated() || data.UseUpgradeLevelByTownHall() ||
                data.IsEnabledBySuperLicence() || avatar.GetUnitUpgradeLevel(data) >= target)
                return false;

            int village = data.GetVillageType();
            int production, laboratory;
            if (data is LogicPetData)
            {
                if (data.IsEnableByCalendar() || ((LogicPetData) data).IsSecondaryTroop())
                    return false;
                production = laboratory = avatar.GetPetShopLevel();
            }
            else
            {
                laboratory = village == 0 ? avatar.GetLaboratoryLevel() : avatar.GetLaboratoryLevelVillage2();
                if (village != 0)
                    production = avatar.GetVillage2BarrackLevel();
                else if (data is LogicSpellData)
                    production = data.GetUnitOfType() == 2 ? avatar.GetDarkSpellFactoryLevel() : avatar.GetSpellFactoryLevel();
                else if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                    production = avatar.GetWorkshopLevel();
                else
                {
                    production = data.GetUnitOfType() switch
                    {
                        2 => avatar.GetDarkBarrackLevel(),
                        4 => avatar.GetSquadBarrackLevel(),
                        _ => avatar.GetBarrackLevel()
                    };
                }
            }

            return production >= 0 && target <= data.GetMaxUpgradeLevelForLaboratoryLevel(laboratory) &&
                   (data.GetUnlockByTownHall() >= 0 ? data.GetUnlockByTownHall() <= avatar.GetTownHallLevel(village)
                                                   : data.GetRequiredProductionHouseLevel() <= production);
        }

        internal static int GetEffectiveLevel(LogicLevel level, LogicCombatItemData data)
        {
            var avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return 0;
            var manager = level.GetGameObjectManagerAt(data.GetVillageType());
            var component = (data is LogicPetData ? manager.GetPetShop() : manager.GetLaboratory())?.GetUnitUpgradeComponent();
            bool busy = component?.GetCurrentlyUpgradedUnit() == data || component?.GetTemporaryUpgradeSlot()?.GetUnit() == data;
            return avatar.GetUnitUpgradeLevel(data) + (busy ? 1 : 0);
        }

        internal static bool FinishResearch(LogicLevel level, LogicCombatItemData data)
        {
            var manager = level.GetGameObjectManagerAt(data.GetVillageType());
            var component = (data is LogicPetData ? manager.GetPetShop() : manager.GetLaboratory())?.GetUnitUpgradeComponent();
            if (component == null)
                return true;
            if (component.GetCurrentlyUpgradedUnit() == data)
                component.FinishUpgrading(false);
            else if (component.GetTemporaryUpgradeSlot()?.GetUnit() == data)
                component.FinishTempUpgrading(false);
            return component.GetCurrentlyUpgradedUnit() != data && component.GetTemporaryUpgradeSlot()?.GetUnit() != data;
        }

        internal static bool Upgrade(LogicLevel level, LogicCombatItemData data, int target)
        {
            if (level.GetHomeOwnerAvatar() is not LogicClientAvatar avatar)
                return false;
            int start = avatar.GetUnitUpgradeLevel(data);
            for (int i = start; i < target; i++)
                if (avatar.CommodityCountChangeHelper(1, data, 1) <= 0)
                    break;
            int reached = avatar.GetUnitUpgradeLevel(data);
            if (reached <= start)
                return false;
            level.UpgradeCompleted(data, reached, false);
            return true;
        }

        internal static LogicDeliverableBundle GetUpgradeCosts(LogicLevel level, LogicCombatItemData data, int start, int target)
        {
            var bundle = new LogicDeliverableBundle();
            for (int i = System.Math.Max(0, start); i < target && i < data.GetUpgradeLevelCount() - 1; i++)
            {
                var resource = data.GetUpgradeResource(i);
                if (resource != null)
                    LogicDeliverableBuilding.AddCost(bundle, resource, data.GetUpgradeCost(i, level));
            }
            return bundle;
        }
    }
}
