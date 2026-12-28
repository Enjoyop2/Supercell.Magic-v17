namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Util;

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

            int size = this.GetArraySize("StoreGroup");

            this.m_storeGroups = new LogicArrayList<int>(size);

            for (int i = 0; i < size; i++)
            {
                this.m_storeGroups.Add(this.GetIntegerValue("StoreGroup", i));
            }
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            int size = this.GetArraySize("BillingPackage");

            this.m_billingPackages = new LogicArrayList<LogicBillingPackageData>(size);

            for (int i = 0; i < size; i++)
            {
                this.m_billingPackages.Add(LogicDataTables.GetBillingPackageByName(this.GetValue("BillingPackage", i), null));
            }
        }

        public LogicBillingPackageData GetBillingPackage(int storeGroup)
        {
            for (int i = 0; i < this.m_storeGroups.Size(); i++)
            {
                if (this.m_storeGroups[i] == storeGroup)
                {
                    return this.m_billingPackages[i];
                }
            }

            return null;
        }
    }
}
