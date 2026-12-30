using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicHeroFlagData (hero_flags).</summary>
	public class LogicHeroFlagData : LogicGameObjectData
	{
		private int i_width;
		private int i_height;
		private int i_passableSubtilesAtEdge;

		public LogicHeroFlagData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicHeroFlagData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_width = GetIntegerValue("Width", 0);
			i_height = GetIntegerValue("Height", 0);
			i_passableSubtilesAtEdge = GetIntegerValue("PassableSubtilesAtEdge", 0);
		}

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}

		public int GetPassableSubtilesAtEdge()
		{
			return i_passableSubtilesAtEdge;
		}
	}
}