namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;

    public class LogicSiegeArmySlot : LogicUnitArmySlot
    {
        public LogicSiegeArmySlot()
        {
            // LogicSiegeArmySlot.
        }

        public LogicSiegeArmySlot(LogicCharacterData data, int count) : base(data, count)
        {
            // LogicSiegeArmySlot.
        }

        public override int GetSlotType()
        {
            return LogicArmySlotType.SIEGE;
        }
    }
}
