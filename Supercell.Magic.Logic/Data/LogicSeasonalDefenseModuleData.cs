namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    /// <summary>v17.360.13 LogicSeasonalDefenseModuleData (seasonal_defense_modules): one part of an archetype with its upgrade levels.</summary>
    public class LogicSeasonalDefenseModuleData : LogicData
    {
        private int m_levelCount;

        private LogicResourceData m_buildResource;
        private LogicSpecialAbilityData m_specialAbility;

        private int[] m_buildTime;
        private int[] m_buildCost;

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

            for (int i = 0; i < this.m_levelCount; i++)
            {
                this.m_buildTime[i] = 86400 * this.GetClampedIntegerValue("BuildTimeD", i) +
                                      3600 * this.GetClampedIntegerValue("BuildTimeH", i) +
                                      60 * this.GetClampedIntegerValue("BuildTimeM", i) +
                                      this.GetClampedIntegerValue("BuildTimeS", i);
                this.m_buildCost[i] = this.GetClampedIntegerValue("BuildCost", i);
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
    }
}
