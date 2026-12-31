namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicCollectionItemData : LogicData
    {
        private LogicCollectionRarityData m_rarity;

        public LogicCollectionItemData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_rarity = (LogicCollectionRarityData) LogicDataTables.GetTable(LogicDataType.COLLECTION_RARITY).GetDataByName(this.GetValue("Rarity", 0), this);
        }

        public string GetDescriptionTID() => this.GetValue("DescriptionTID", 0);
        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public string GetLargeIconSWF() => this.GetValue("LargeIconSWF", 0);
        public string GetLargeIconExportName() => this.GetValue("LargeIconExportName", 0);
        public LogicCollectionRarityData GetRarity() => this.m_rarity;
        public int GetCardNumber() => this.GetIntegerValue("CardNumber", 0);
        public int GetSortOrder() => this.GetIntegerValue("SortOrder", 0);
        public int GetGemCost() => this.GetIntegerValue("GemCost", 0);
        public string GetCardVariantLabel() => this.GetValue("CardVariantLabel", 0);
    }
}
