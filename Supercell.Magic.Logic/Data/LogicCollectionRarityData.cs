namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicCollectionRarityData : LogicData
    {
        public LogicCollectionRarityData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public int GetSortOrder() => this.GetIntegerValue("SortOrder", 0);
        public string GetCardFrameLabel() => this.GetValue("CardFrameLabel", 0);
        public string GetCardBackgroundName() => this.GetValue("CardBackgroundName", 0);
        public string GetCardGlowName() => this.GetValue("CardGlowName", 0);
        public string GetCardVariantClipName() => this.GetValue("CardVariantClipName", 0);
        public string GetCounterExportName() => this.GetValue("CounterExportName", 0);
    }
}
