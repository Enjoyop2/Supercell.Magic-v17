namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;

    /// <summary>v17.360.13 LogicResourceFestBuildingEntry: how much more a building makes in a Resource Fest, in percent.</summary>
    public class LogicResourceFestBuildingEntry
    {
        private readonly LogicData m_building;
        private readonly int m_modifier;

        public LogicResourceFestBuildingEntry(LogicData building, int modifier)
        {
            this.m_building = building;
            this.m_modifier = modifier;
        }

        public LogicData GetBuilding()
        {
            return this.m_building;
        }

        public int GetModifier()
        {
            return this.m_modifier;
        }
    }
}
