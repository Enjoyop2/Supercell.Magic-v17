namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicSceneryClickableLocationData : LogicData
    {
        public LogicSceneryClickableLocationData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public bool GetEnabledByCalendar() => this.GetBooleanValue("EnabledByCalendar", 0);
        public string GetTriggerInstanceName() => this.GetValue("TriggerInstanceName", 0);
        public string GetSpawnInstanceName() => this.GetValue("SpawnInstanceName", 0);
        public string GetStartTime() => this.GetValue("StartTime", 0);
        public string GetEndTime() => this.GetValue("EndTime", 0);
    }
}
