using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAlliancePortalData : LogicGameObjectData
	{
		private int
			i_width,
			i_height;

		private string
			s_swf,
			s_exportName;

		public LogicAlliancePortalData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicAlliancePortalData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_swf = GetValue("SWF", 0);
			s_exportName = GetValue("ExportName", 0);
			i_width = GetIntegerValue("Width", 0);
			i_height = GetIntegerValue("Height", 0);
		}

		public int GetWidth() =>
			i_width;

		public int GetHeight() =>
			i_height;
	}
}