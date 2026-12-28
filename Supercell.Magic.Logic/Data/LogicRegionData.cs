namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicRegionData : LogicData
    {
        private string m_chinaCountryCode;
        private int m_storeGroup;

        public LogicRegionData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicRegionData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_chinaCountryCode = this.GetValue("ChinaCountryCode", 0);
            this.m_storeGroup = this.GetIntegerValue("StoreGroup", 0);
        }

        public string GetCountryCode(bool china)
        {
            return china && this.m_chinaCountryCode.Length > 0 ? this.m_chinaCountryCode : this.GetName();
        }

        public int GetStoreGroup()
        {
            return this.m_storeGroup;
        }
    }
}