namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicLeagueTierMigrationData : LogicData
    {
        public LogicLeagueTierMigrationData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public int GetTownHall() => this.GetIntegerValue("TownHall", 0);
        public int GetMinTrophies() => this.GetIntegerValue("MinTrophies", 0);
        public int GetLeagueTier() => this.GetIntegerValue("LeagueTier", 0);
    }
}
