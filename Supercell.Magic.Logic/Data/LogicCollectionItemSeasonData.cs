namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicCollectionItemSeasonData : LogicData
    {
        private LogicCollectionItemData[] m_collectionItem;

        public LogicCollectionItemSeasonData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_collectionItem = new LogicCollectionItemData[this.GetArraySize("CollectionItem")];
            for (int i = 0; i < this.m_collectionItem.Length; i++)
                this.m_collectionItem[i] = (LogicCollectionItemData) LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM).GetDataByName(this.GetValue("CollectionItem", i), this);
        }

        public int GetSeasonId() => this.GetIntegerValue("SeasonId", 0);
        public LogicCollectionItemData GetCollectionItem(int index) => this.m_collectionItem[index];
        public string GetIconSWF() => this.GetValue("IconSWF", 0);
        public string GetHUDIconSWF() => this.GetValue("HUDIconSWF", 0);
        public string GetHUDIconExportName() => this.GetValue("HUDIconExportName", 0);
        public string GetInfoPopupSWF() => this.GetValue("InfoPopupSWF", 0);
        public string GetInfoPopupExportName() => this.GetValue("InfoPopupExportName", 0);
        public string GetTitleTID() => this.GetValue("TitleTID", 0);
    }
}
