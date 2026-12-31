namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicChatRulesData : LogicData
    {
        public LogicChatRulesData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public int GetVersion() => this.GetIntegerValue("Version", 0);
        public string GetRules(int index) => this.GetClampedValue("Rules", index);
    }
}
