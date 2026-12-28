namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicBBStageData (bb_stages): how many buildings fit on one stage of the Builder Base.</summary>
    public class LogicBBStageData : LogicData
    {
        private LogicVillageBackgroundData m_defaultScenery;
        private int[] m_maxTrapCount;
        private int[] m_maxDefenseCount;
        private LogicArrayList<LogicBuildingData> m_buildings;
        private LogicArrayList<int[]> m_maxBuildingCounts;

        public LogicBBStageData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_buildings = new LogicArrayList<LogicBuildingData>();
            this.m_maxBuildingCounts = new LogicArrayList<int[]>();
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_defaultScenery = LogicDataTables.GetVillageBackgroundByName(this.GetValue("DefaultScenery", 0), this);

            int levelCount = this.m_row.GetArraySize("BuilderHallLevel");
            int firstLevel = this.GetIntegerValue("BuilderHallLevel", 0) - 1;

            this.m_maxDefenseCount = this.FillArray("Defenses", levelCount, firstLevel);
            this.m_maxTrapCount = this.FillArray("Traps", levelCount, firstLevel);

            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

            for (int i = 0; i < buildingTable.GetItemCount(); i++)
            {
                LogicBuildingData buildingData = (LogicBuildingData) buildingTable.GetItemAt(i);

                if (buildingData.GetVillageType() == 1 && this.m_row.GetColumnIndexByName(buildingData.GetName()) != -1)
                {
                    this.m_buildings.Add(buildingData);
                    this.m_maxBuildingCounts.Add(this.FillArray(buildingData.GetName(), levelCount, firstLevel));
                }
            }
        }

        /// <summary>One entry per Builder Hall level. The first stage has no limits before the second one opens.</summary>
        private int[] FillArray(string columnName, int levelCount, int firstLevel)
        {
            int[] counts = new int[firstLevel + levelCount];
            int maxCount = 0;

            for (int i = 0; i < firstLevel; i++)
            {
                counts[i] = this.GetInstanceID() == 0 ? 255 : 0;
            }

            for (int i = 0; i < levelCount; i++)
            {
                maxCount = LogicMath.Max(this.GetIntegerValue(columnName, i), maxCount);
                counts[firstLevel + i] = maxCount;
            }

            return counts;
        }

        public LogicVillageBackgroundData GetDefaultScenery()
        {
            return this.m_defaultScenery;
        }

        public LogicArrayList<LogicBuildingData> GetBuildings()
        {
            return this.m_buildings;
        }

        public int GetMaxTrapCount(int builderHallLevel)
        {
            return this.m_maxTrapCount[builderHallLevel];
        }

        public int GetMaxDefenseCount(int builderHallLevel)
        {
            return this.m_maxDefenseCount[builderHallLevel];
        }

        /// <summary>All traps share one limit, and so do all defenses.</summary>
        public int GetMaxBuildingCount(LogicData data, int builderHallLevel)
        {
            LogicBuildingData buildingData = data as LogicBuildingData;

            if (buildingData == null)
            {
                return data.GetDataType() == LogicDataType.TRAP ? this.GetMaxTrapCount(builderHallLevel) : 0;
            }

            if (buildingData.IsDefenseForBuildingLimits())
            {
                return this.GetMaxDefenseCount(builderHallLevel);
            }

            int index = this.m_buildings.IndexOf(buildingData);
            return index != -1 ? this.m_maxBuildingCounts[index][builderHallLevel] : 0;
        }
    }
}
