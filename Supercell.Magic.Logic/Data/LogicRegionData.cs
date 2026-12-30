using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicRegionData : LogicData
	{
		private int i_storeGroup;

		private string s_chinaCountryCode;

		public LogicRegionData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRegionData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_chinaCountryCode = GetValue("ChinaCountryCode", 0);
			i_storeGroup = GetIntegerValue("StoreGroup", 0);
		}

		public string GetCountryCode(bool china) =>
			china && s_chinaCountryCode.Length > 0 ? s_chinaCountryCode : GetName();

		public int GetStoreGroup() =>
			i_storeGroup;
	}
}