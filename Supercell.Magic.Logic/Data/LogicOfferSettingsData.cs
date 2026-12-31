namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicOfferSettingsData : LogicData
    {
        public LogicOfferSettingsData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetValue(int index) => this.GetClampedValue("Value", index);
        public int GetIntValue(int index) => this.GetClampedIntegerValue("IntValue", index);
    }
}
