namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicBBUnitSlotData : LogicData
    {
        public LogicBBUnitSlotData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public bool GetHero() => this.GetBooleanValue("Hero", 0);
    }
}
