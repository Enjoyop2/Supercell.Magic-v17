namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicCapitalSpellData : LogicSpellData
    {
        private int m_capitalAttackCount;

        public LogicCapitalSpellData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCapitalSpellData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_capitalAttackCount = this.GetIntegerValue("CapitalAttackCount", 0);
        }

        public override int GetCapitalAttackCount()
        {
            return this.m_capitalAttackCount;
        }
    }
}
