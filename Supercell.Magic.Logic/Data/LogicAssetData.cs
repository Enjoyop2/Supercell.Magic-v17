namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicAssetData : LogicData
    {
        public LogicAssetData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public bool GetHome() => this.GetBooleanValue("Home", 0);
        public bool GetCapital() => this.GetBooleanValue("Capital", 0);
        public bool GetExcludeOnLowMem() => this.GetBooleanValue("ExcludeOnLowMem", 0);
        public bool GetPurgeOnMemoryWarning() => this.GetBooleanValue("PurgeOnMemoryWarning", 0);
        public bool GetLoadGlobally() => this.GetBooleanValue("LoadGlobally", 0);
        public bool GetNoAutoLoad() => this.GetBooleanValue("NoAutoLoad", 0);
        public string GetGameState() => this.GetValue("GameState", 0);
    }
}
