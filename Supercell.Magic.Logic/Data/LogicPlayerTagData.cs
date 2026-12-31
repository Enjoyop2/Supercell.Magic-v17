namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicPlayerTagData : LogicData
    {
        public LogicPlayerTagData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public int GetSortKey() => this.GetIntegerValue("SortKey", 0);
    }
}
