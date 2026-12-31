namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicExpendableCombatItemData : LogicData
    {
        private LogicCombatItemData m_combatItem;

        public LogicExpendableCombatItemData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_combatItem = LogicDataTables.GetCombatItemByName(this.GetValue("CombatItem", 0), this);
        }

        public LogicCombatItemData GetCombatItem() => this.m_combatItem;
    }
}
