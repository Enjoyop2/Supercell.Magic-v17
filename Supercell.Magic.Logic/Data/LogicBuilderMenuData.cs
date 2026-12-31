namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicBuilderMenuData : LogicData
    {
        public LogicBuilderMenuData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public int GetPanelMinWidthPercent() => this.GetIntegerValue("PanelMinWidthPercent", 0);
        public int GetPanelMaxWidthPercent() => this.GetIntegerValue("PanelMaxWidthPercent", 0);
        public int GetHudPaddingBottom() => this.GetIntegerValue("HudPaddingBottom", 0);
    }
}
