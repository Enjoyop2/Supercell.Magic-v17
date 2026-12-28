namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;

    public class LogicResourcePackData : LogicData
    {
        private LogicResourceData m_resourceData;
        private int m_capacityPercentage;
        private int m_villageType;

        public LogicResourcePackData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicResourcePackData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_resourceData = LogicDataTables.GetResourceByName(this.GetValue("Resource", 0), this);
            this.m_capacityPercentage = this.GetIntegerValue("CapacityPercentage", 0);
            this.m_villageType = this.GetIntegerValue("VillageType", 0);

            if ((uint) this.m_villageType >= 2)
            {
                Debugger.Error("invalid VillageType");
            }
        }

        public LogicResourceData GetResourceData()
        {
            return this.m_resourceData;
        }

        public int GetCapacityPercentage()
        {
            return this.m_capacityPercentage;
        }

        public bool GetAvailableFor(int villageType)
        {
            return this.m_villageType == villageType;
        }

        public int GetResourceCount(LogicClientAvatar avatar)
        {
            int count = avatar.GetResourceCount(this.m_resourceData);
            int cap = avatar.GetResourceCap(this.m_resourceData);

            return this.m_capacityPercentage == 100 ? cap - count : this.m_capacityPercentage * cap / 100;
        }

        public bool ShowInShop(LogicClientAvatar avatar)
        {
            int packCount = this.GetResourceCount(avatar);

            if (packCount < 1)
            {
                return false;
            }

            if (this.m_resourceData == LogicDataTables.GetDarkElixirData() && !avatar.IsDarkElixirUnlocked())
            {
                return false;
            }

            int count = avatar.GetResourceCount(this.m_resourceData);
            int cap = avatar.GetResourceCap(this.m_resourceData);

            return (cap > count || this.m_capacityPercentage != 100) &&
                   (packCount <= cap - count || cap <= count || this.m_capacityPercentage > 99);
        }
    }
}
