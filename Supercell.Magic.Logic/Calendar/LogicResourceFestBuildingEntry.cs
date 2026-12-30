using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicResourceFestBuildingEntry: how much more a building makes in a Resource Fest, in percent.</summary>
	public class LogicResourceFestBuildingEntry
	{
		private readonly LogicData m_building;
		private readonly int m_modifier;

		public LogicResourceFestBuildingEntry(LogicData building, int modifier)
		{
			m_building = building;
			m_modifier = modifier;
		}

		public LogicData GetBuilding()
		{
			return m_building;
		}

		public int GetModifier()
		{
			return m_modifier;
		}
	}
}