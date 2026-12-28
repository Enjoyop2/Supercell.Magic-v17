namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Debug;

    /// <summary>v17.360.13 LogicArmySlotType: the kinds of slots in an army loadout.</summary>
    public static class LogicArmySlotType
    {
        public const int TROOP = 0;
        public const int SPELL = 1;
        public const int SIEGE = 2;
        public const int CLAN_CASTLE = 3;
        public const int HERO = 4;
        public const int COUNT = 5;

        public static bool IsDonation(int type)
        {
            return type == LogicArmySlotType.CLAN_CASTLE;
        }

        public static bool IsUnit(int type)
        {
            return (uint) type < LogicArmySlotType.HERO;
        }

        /// <summary>The slot type of the units of a production queue.</summary>
        public static int GetUnitSlotType(int queueType)
        {
            switch (queueType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    return LogicArmySlotType.TROOP;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    return LogicArmySlotType.SPELL;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    return LogicArmySlotType.SIEGE;
                default:
                    Debugger.Error("LogicArmySlotType::getUnitSlotType: Combat item type is not unit type");
                    return LogicArmySlotType.COUNT;
            }
        }

        /// <summary>The production queue of the units in a slot for troops, spells or siege machines.</summary>
        public static int GetQueueType(int unitSlotType)
        {
            return unitSlotType == LogicArmySlotType.SIEGE ? LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE : unitSlotType;
        }

        public static bool IsCombatItemAllowed(int type, LogicCombatItemData data)
        {
            if (data == null)
            {
                return type == LogicArmySlotType.HERO;
            }

            if (data.GetVillageType() != 0 ||
                type == LogicArmySlotType.CLAN_CASTLE && !data.CanBeDonated())
            {
                return false;
            }

            int queueType = data.GetProductionQueueType();

            if (queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER && ((LogicCharacterData) data).IsSecondaryTroop())
            {
                return false;
            }

            switch (type)
            {
                case LogicArmySlotType.TROOP:
                    return queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER;
                case LogicArmySlotType.SPELL:
                    return queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL;
                case LogicArmySlotType.SIEGE:
                    return queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
                case LogicArmySlotType.CLAN_CASTLE:
                    return queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ||
                           queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL ||
                           queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
                case LogicArmySlotType.HERO:
                    return queueType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO;
                default:
                    return false;
            }
        }
    }
}
