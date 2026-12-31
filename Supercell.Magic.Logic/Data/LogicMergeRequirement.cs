namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.Util;

    public class LogicMergeRequirement
    {
        private readonly int m_upgradeLevel;
        private readonly LogicArrayList<LogicBuildingData> m_buildings = new LogicArrayList<LogicBuildingData>();
        private readonly LogicArrayList<int> m_buildingLevels = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_gearUpLevels = new LogicArrayList<int>();

        public LogicMergeRequirement(int upgradeLevel, string value, LogicData source)
        {
            this.m_upgradeLevel = upgradeLevel;

            foreach (string entry in value.Split(';'))
            {
                string[] parts = entry.Split(':');

                this.m_buildings.Add(LogicDataTables.GetBuildingByName(parts[0], source));
                this.m_buildingLevels.Add(LogicStringUtil.ConvertToInt(parts[1]) - 1);
                this.m_gearUpLevels.Add(LogicStringUtil.ConvertToInt(parts[2]));
            }
        }

        public int GetUpgradeLevel() => this.m_upgradeLevel;
        public LogicArrayList<LogicBuildingData> GetBuildings() => this.m_buildings;
        public LogicArrayList<int> GetBuildingLevels() => this.m_buildingLevels;
        public LogicArrayList<int> GetGearUpLevels() => this.m_gearUpLevels;
    }
}
