namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicChatLocaleData : LogicData
    {
        public LogicChatLocaleData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetDisplayName() => this.GetValue("DisplayName", 0);
        public string GetRelatedLocale() => this.GetValue("RelatedLocale", 0);
    }
}
