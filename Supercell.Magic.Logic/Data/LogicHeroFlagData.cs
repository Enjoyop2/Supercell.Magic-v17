using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicHeroFlagData (hero_flags).</summary>
	public class LogicHeroFlagData : LogicGameObjectData
	{
		private int m_width;
		private int m_height;
		private int m_passableSubtilesAtEdge;

		public LogicHeroFlagData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicHeroFlagData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_width = GetIntegerValue("Width", 0);
			m_height = GetIntegerValue("Height", 0);
			m_passableSubtilesAtEdge = GetIntegerValue("PassableSubtilesAtEdge", 0);
		}

		public int GetWidth()
		{
			return m_width;
		}

		public int GetHeight()
		{
			return m_height;
		}

		public int GetPassableSubtilesAtEdge()
		{
			return m_passableSubtilesAtEdge;
		}
	}
}