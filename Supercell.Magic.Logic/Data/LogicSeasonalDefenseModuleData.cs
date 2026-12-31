namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicSeasonalDefenseModuleData : LogicData
    {
        private int m_levelCount;

        private LogicResourceData m_buildResource;
        private LogicSpecialAbilityData m_specialAbility;

        private int[] m_buildTime;
        private int[] m_buildCost;
        private int[] m_townHallLevel;

        public LogicSeasonalDefenseModuleData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicSeasonalDefenseModuleData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_levelCount = this.m_row.GetBiggestArraySize();
            this.m_buildResource = LogicDataTables.GetResourceByName(this.GetValue("BuildResource", 0), this);
            this.m_specialAbility = LogicDataTables.GetSpecialAbilityByName(this.GetValue("SpecialAbility", 0), this);
            this.m_buildTime = new int[this.m_levelCount];
            this.m_buildCost = new int[this.m_levelCount];
            this.m_townHallLevel = new int[this.m_levelCount];

            for (int i = 0; i < this.m_levelCount; i++)
            {
                this.m_buildTime[i] = 86400 * this.GetClampedIntegerValue("BuildTimeD", i) +
                                      3600 * this.GetClampedIntegerValue("BuildTimeH", i) +
                                      60 * this.GetClampedIntegerValue("BuildTimeM", i) +
                                      this.GetClampedIntegerValue("BuildTimeS", i);
                this.m_buildCost[i] = this.GetClampedIntegerValue("BuildCost", i);

                string townHallLevel = this.GetClampedValue("TownHallLevel", i);
                this.m_townHallLevel[i] = (townHallLevel == "MAX" ? LogicDataTables.GetTownHallLevelCount() : int.TryParse(townHallLevel, out int number) ? number : 0) - 1;
            }
        }

        public int GetLevelCount()
        {
            return this.m_levelCount;
        }

        public LogicResourceData GetBuildResource()
        {
            return this.m_buildResource;
        }

        public LogicSpecialAbilityData GetSpecialAbility()
        {
            return this.m_specialAbility;
        }

        public int GetBuildTime(int level)
        {
            return this.m_buildTime[level];
        }

        public int GetBuildCost(int level)
        {
            return this.m_buildCost[level];
        }

        public string GetNextLevelShownStatTypes() => GetValue("NextLevelShownStatTypes", 0);

        public int GetRequiredTownHallLevel(int index)
        {
            return this.m_townHallLevel[index];
        }

        public int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
        {
            for (int i = this.m_levelCount - 1; i >= 0; i--)
            {
                if (this.m_townHallLevel[i] <= townHallLevel)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
