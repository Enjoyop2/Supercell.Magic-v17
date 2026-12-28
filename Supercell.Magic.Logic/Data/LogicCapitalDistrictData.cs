namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>A district of the Clan Capital.</summary>
    public class LogicCapitalDistrictData : LogicData
    {
        private const int DISTRICT_SIZE_IN_TILES = 50;

        private int m_unlockLevel;
        private int m_layer;
        private int m_wallCostMultiplier;
        private bool m_assignHouseOwners;
        private string m_json;

        private LogicVillageBackgroundData m_villageBackground;
        private LogicVillageBackgroundData m_raidVillageBackground;

        private LogicArrayList<int> m_requiredCapitalHallLevels;
        private LogicCompoundArea m_deployArea;
        private LogicArrayList<LogicVector2> m_roadConnections;

        public LogicCapitalDistrictData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCapitalDistrictData.
        }

        /// <summary>v17.360.13 LogicCapitalDistrictData::createReferences (0x1009E655C) and createReferencesCustom (0x1009E6030).</summary>
        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_unlockLevel = LogicMath.Max(this.GetIntegerValue("UnlockLevel", 0), 1) - 1;
            this.m_layer = this.GetIntegerValue("Layer", 0);
            this.m_json = this.GetValue("Json", 0);
            this.m_wallCostMultiplier = this.GetIntegerValue("WallCostMultiplier", 0);
            this.m_villageBackground = LogicDataTables.GetVillageBackgroundByName(this.GetValue("VillageBackground", 0), this);
            this.m_raidVillageBackground = LogicDataTables.GetVillageBackgroundByName(this.GetValue("RaidVillageBackground", 0), this);
            this.m_assignHouseOwners = this.GetBooleanValue("AssignHouseOwners", 0);

            int levelCount = this.GetArraySize("RequiredCapitalHallLevels");
            this.m_requiredCapitalHallLevels = new LogicArrayList<int>(levelCount);

            for (int i = 0; i < levelCount; i++)
            {
                this.m_requiredCapitalHallLevels.Add(LogicMath.Max(this.GetIntegerValue("RequiredCapitalHallLevels", i), 1) - 1);
            }

            int areaCount = this.GetArraySize("DeployAreaX");
            this.m_deployArea = areaCount >= 1 ? new LogicCompoundArea() : null;

            for (int i = 0; i < areaCount; i++)
            {
                this.m_deployArea.AddArea(this.GetIntegerValue("DeployAreaX", i), this.GetIntegerValue("DeployAreaY", i),
                                          this.GetIntegerValue("DeployAreaWidth", i), this.GetIntegerValue("DeployAreaHeight", i));
            }

            int roadCount = this.GetArraySize("RoadConnectionX");
            this.m_roadConnections = new LogicArrayList<LogicVector2>(roadCount);

            for (int i = 0; i < roadCount; i++)
            {
                int x = this.GetIntegerValue("RoadConnectionX", i);
                int y = this.GetIntegerValue("RoadConnectionY", i);

                if ((uint) x < LogicCapitalDistrictData.DISTRICT_SIZE_IN_TILES && (uint) y < LogicCapitalDistrictData.DISTRICT_SIZE_IN_TILES)
                {
                    this.m_roadConnections.Add(new LogicVector2(x, y));
                }
            }
        }

        /// <summary>v17.360.13 LogicCapitalDistrictData::getDistrictByName.</summary>
        public static LogicCapitalDistrictData GetDistrictByName(string name, LogicData data)
        {
            return (LogicCapitalDistrictData) LogicDataTables.GetDataByName(name, (int) LogicDataType.CAPITAL_DISTRICT, data);
        }

        /// <summary>v17.360.13 LogicCapitalDistrictData::getRequiredCapitalHallLevel (0x1009E6018).</summary>
        public int GetRequiredCapitalHallLevel(int districtHallLevel)
        {
            return this.m_requiredCapitalHallLevels[districtHallLevel];
        }

        public int GetUnlockLevel()
        {
            return this.m_unlockLevel;
        }

        public int GetLayer()
        {
            return this.m_layer;
        }

        public string GetJson()
        {
            return this.m_json;
        }

        public int GetWallCostMultiplier()
        {
            return this.m_wallCostMultiplier;
        }

        public bool IsAssignHouseOwners()
        {
            return this.m_assignHouseOwners;
        }

        public LogicVillageBackgroundData GetVillageBackground()
        {
            return this.m_villageBackground;
        }

        public LogicVillageBackgroundData GetRaidVillageBackground()
        {
            return this.m_raidVillageBackground;
        }

        public LogicCompoundArea GetDeployArea()
        {
            return this.m_deployArea;
        }

        public LogicArrayList<LogicVector2> GetRoadConnections()
        {
            return this.m_roadConnections;
        }
    }
}
