using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>One price with a billing package for each price group of countries.</summary>
	public class LogicPricePointData : LogicData
	{
		private LogicArrayList<int> m_storeGroups;
		private LogicArrayList<LogicBillingPackageData> m_billingPackages;

		public LogicPricePointData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicPricePointData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int size = GetArraySize("StoreGroup");

			m_storeGroups = new LogicArrayList<int>(size);

			for (int i = 0; i < size; i++)
			{
				m_storeGroups.Add(GetIntegerValue("StoreGroup", i));
			}
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();

			int size = GetArraySize("BillingPackage");

			m_billingPackages = new LogicArrayList<LogicBillingPackageData>(size);

			for (int i = 0; i < size; i++)
			{
				m_billingPackages.Add(LogicDataTables.GetBillingPackageByName(GetValue("BillingPackage", i), null));
			}
		}

		public LogicBillingPackageData GetBillingPackage(int storeGroup)
		{
			for (int i = 0; i < m_storeGroups.Size(); i++)
			{
				if (m_storeGroups[i] == storeGroup)
				{
					return m_billingPackages[i];
				}
			}

			return null;
		}
	}
}