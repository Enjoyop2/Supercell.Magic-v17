namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;

    public class LogicSpellArmySlot : LogicUnitArmySlot
    {
        public LogicSpellArmySlot()
        {
            // LogicSpellArmySlot.
        }

        public LogicSpellArmySlot(LogicSpellData data, int count) : base(data, count)
        {
            // LogicSpellArmySlot.
        }

        public override int GetSlotType()
        {
            return LogicArmySlotType.SPELL;
        }
    }
}
