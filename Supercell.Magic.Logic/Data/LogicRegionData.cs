using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicRegionData : LogicData
	{
		private string m_chinaCountryCode;
		private int m_storeGroup;

		public LogicRegionData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRegionData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_chinaCountryCode = GetValue("ChinaCountryCode", 0);
			m_storeGroup = GetIntegerValue("StoreGroup", 0);
		}

		public string GetCountryCode(bool china)
		{
			return china && m_chinaCountryCode.Length > 0 ? m_chinaCountryCode : GetName();
		}

		public int GetStoreGroup()
		{
			return m_storeGroup;
		}
	}
}