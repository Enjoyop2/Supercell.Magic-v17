namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.Util;

    /// <summary>
    ///     The buildings used up when a building reaches <see cref="UpgradeLevel" /> (CSV column MergeRequirement,
    ///     "name:level:gear up level" entries separated by ';').
    /// </summary>
    public class LogicMergeRequirement
    {
        public int UpgradeLevel { get; }
        public LogicArrayList<LogicBuildingData> Buildings { get; } = new LogicArrayList<LogicBuildingData>();
        public LogicArrayList<int> BuildingLevels { get; } = new LogicArrayList<int>();
        public LogicArrayList<int> GearUpLevels { get; } = new LogicArrayList<int>();

        public LogicMergeRequirement(int upgradeLevel, string value, LogicData source)
        {
            this.UpgradeLevel = upgradeLevel;

            foreach (string entry in value.Split(';'))
            {
                string[] parts = entry.Split(':');

                this.Buildings.Add(LogicDataTables.GetBuildingByName(parts[0], source));
                this.BuildingLevels.Add(LogicStringUtil.ConvertToInt(parts[1]) - 1);
                this.GearUpLevels.Add(LogicStringUtil.ConvertToInt(parts[2]));
            }
        }
    }
}
