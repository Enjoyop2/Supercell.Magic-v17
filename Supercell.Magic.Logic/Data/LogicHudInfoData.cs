namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicHudInfoData : LogicData
    {
        public LogicHudInfoData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetButtonId() => this.GetValue("ButtonId", 0);
        public string GetBuildingName() => this.GetValue("BuildingName", 0);
    }
}
