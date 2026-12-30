using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAllianceBadgeData : LogicData
	{
		private string
			s_iconLayer0,
			s_iconLayer1,
			s_iconLayer2;

		public LogicAllianceBadgeData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicAllianceBadgeData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_iconLayer0 = GetValue("IconLayer0", 0);
			s_iconLayer1 = GetValue("IconLayer1", 0);
			s_iconLayer2 = GetValue("IconLayer2", 0);
		}

		public string GetIconLayer0() =>
			s_iconLayer0;


		public string GetIconLayer1() =>
			s_iconLayer1;


		public string GetIconLayer2() =>
			s_iconLayer2;
	}
}