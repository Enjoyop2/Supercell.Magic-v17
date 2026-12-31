namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicSceneryClickableData : LogicData
    {
        private LogicSceneryClickableLocationData m_clickableLocations;

        public LogicSceneryClickableData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_clickableLocations = (LogicSceneryClickableLocationData) LogicDataTables.GetTable(LogicDataType.SCENERY_CLICKABLE_LOCATION).GetDataByName(this.GetValue("ClickableLocations", 0), this);
        }

        public bool GetEnabledByCalendar() => this.GetBooleanValue("EnabledByCalendar", 0);
        public string GetSwf() => this.GetValue("Swf", 0);
        public string GetExportName() => this.GetValue("ExportName", 0);
        public string GetSfx(int index) => this.GetClampedValue("Sfx", index);
        public int GetSfxVolume() => this.GetIntegerValue("SfxVolume", 0);
        public string GetTapAnimSequenceType() => this.GetValue("TapAnimSequenceType", 0);
        public string GetIdleAnimStart(int index) => this.GetClampedValue("IdleAnimStart", index);
        public string GetIdleAnimEnd(int index) => this.GetClampedValue("IdleAnimEnd", index);
        public string GetTapAnimStart(int index) => this.GetClampedValue("TapAnimStart", index);
        public string GetTapAnimEnd(int index) => this.GetClampedValue("TapAnimEnd", index);
        public string GetAnimSfx() => this.GetValue("AnimSfx", 0);
        public int GetAnimSfxVolume() => this.GetIntegerValue("AnimSfxVolume", 0);
        public bool GetIsCountingClicks() => this.GetBooleanValue("IsCountingClicks", 0);
        public LogicSceneryClickableLocationData GetClickableLocation() => this.m_clickableLocations;
    }
}
