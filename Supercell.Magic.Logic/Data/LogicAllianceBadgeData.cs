using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAllianceBadgeData : LogicData
	{
		private string
			m_iconLayer0,
			m_iconLayer1,
			m_iconLayer2;

		public LogicAllianceBadgeData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicAllianceBadgeData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_iconLayer0 = GetValue("IconLayer0", 0);
			m_iconLayer1 = GetValue("IconLayer1", 0);
			m_iconLayer2 = GetValue("IconLayer2", 0);
		}

		public string GetIconLayer0() =>
			m_iconLayer0;


		public string GetIconLayer1() =>
			m_iconLayer1;


		public string GetIconLayer2() =>
			m_iconLayer2;
	}
}