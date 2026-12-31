namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicRegionData : LogicData
    {
        private string m_displayName;
        private string m_chinaDisplayName;
        private string m_chinaCountryCode;
        private bool m_isCountry;
        private bool m_hs;
        private int m_storeGroup;

        public LogicRegionData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicRegionData.
        }

        public string GetDisplayName() => this.m_displayName;
        public string GetChinaDisplayName() => this.m_chinaDisplayName;
        public bool IsCountry() => this.m_isCountry;
        public bool IsHS() => this.m_hs;

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_displayName = this.GetValue("DisplayName", 0);
            this.m_chinaDisplayName = this.GetValue("ChinaDisplayName", 0);
            this.m_chinaCountryCode = this.GetValue("ChinaCountryCode", 0);
            this.m_isCountry = this.GetBooleanValue("IsCountry", 0);
            this.m_hs = this.GetBooleanValue("HS", 0);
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