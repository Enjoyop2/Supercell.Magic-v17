namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicButtonTagData : LogicData
    {
        public LogicButtonTagData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetSWF() => this.GetValue("SWF", 0);
        public string GetExportName() => this.GetValue("ExportName", 0);
        public string GetAnimationMode() => this.GetValue("AnimationMode", 0);
        public string GetAnchor() => this.GetValue("Anchor", 0);
        public int GetOffsetX() => this.GetIntegerValue("OffsetX", 0);
        public int GetOffsetY() => this.GetIntegerValue("OffsetY", 0);
    }
}
