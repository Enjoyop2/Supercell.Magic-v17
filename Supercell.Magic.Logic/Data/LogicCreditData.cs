namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicCreditData : LogicData
    {
        public LogicCreditData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public int GetX() => this.GetIntegerValue("X", 0);
    }
}
