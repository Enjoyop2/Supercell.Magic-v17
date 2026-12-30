using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAlliancePortalData : LogicGameObjectData
	{
		private string s_swf;
		private string s_exportName;

		private int i_width;
		private int i_height;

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

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}
	}
}