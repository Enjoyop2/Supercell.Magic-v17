using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicHeroFlagData (hero_flags).</summary>
	public class LogicHeroFlagData : LogicGameObjectData
	{
		private int
			i_width,
			i_height,
			i_passableSubtilesAtEdge;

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

		public int GetWidth() =>
			i_width;

		public int GetHeight() =>
			i_height;

		public int GetPassableSubtilesAtEdge() =>
			i_passableSubtilesAtEdge;
	}
}