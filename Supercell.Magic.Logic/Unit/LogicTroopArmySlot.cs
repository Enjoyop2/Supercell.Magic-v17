namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;

    public class LogicTroopArmySlot : LogicUnitArmySlot
    {
        public LogicTroopArmySlot()
        {
            // LogicTroopArmySlot.
        }

        public LogicTroopArmySlot(LogicCharacterData data, int count) : base(data, count)
        {
            // LogicTroopArmySlot.
        }

        public override int GetSlotType()
        {
            return LogicArmySlotType.TROOP;
        }
    }
}
