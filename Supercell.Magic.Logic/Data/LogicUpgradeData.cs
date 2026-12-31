namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicUpgradeData : LogicData
    {
        private LogicResourceData[] m_upgradeResource;
        private LogicResourceData[] m_altUpgradeResource;

        public LogicUpgradeData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
            // Reuse the last resource for later levels.
            int levels = this.m_row.GetBiggestArraySize();
            this.m_upgradeResource = new LogicResourceData[levels];
            this.m_altUpgradeResource = new LogicResourceData[levels];
            for (int i = 0; i < levels; i++)
            {
                this.m_upgradeResource[i] = LogicDataTables.GetResourceByName(this.GetClampedValue("UpgradeResource", i), this);
                this.m_altUpgradeResource[i] = LogicDataTables.GetResourceByName(this.GetClampedValue("AltUpgradeResource", i), this);
            }
        }

        public int GetUpgradeLevel(int index) => this.GetClampedIntegerValue("UpgradeLevel", index);
        public string GetUpgradeType() => this.GetValue("UpgradeType", 0);
        public int GetUpgradeTimeDays(int index) => this.GetClampedIntegerValue("UpgradeTimeDays", index);
        public int GetUpgradeTimeHours(int index) => this.GetClampedIntegerValue("UpgradeTimeHours", index);
        public int GetUpgradeTimeMinutes(int index) => this.GetClampedIntegerValue("UpgradeTimeMinutes", index);
        public int GetUpgradeTimeSeconds(int index) => this.GetClampedIntegerValue("UpgradeTimeSeconds", index);
        public LogicResourceData GetUpgradeResource(int index) => this.m_upgradeResource[index];
        public LogicResourceData GetAltUpgradeResource(int index) => this.m_altUpgradeResource[index];
        public int GetUpgradeCost(int index) => this.GetClampedIntegerValue("UpgradeCost", index);
        public int GetUpgradePriority(int index) => this.GetClampedIntegerValue("UpgradePriority", index);
        public int GetRequiredTownHallLevel(int index) => this.GetClampedIntegerValue("RequiredTownHallLevel", index);
    }
}
