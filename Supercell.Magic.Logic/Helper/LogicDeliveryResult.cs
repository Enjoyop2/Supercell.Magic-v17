namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Util;

    public class LogicDeliveryResult
    {
        private LogicBillingPackageData m_billingPackage;
        public LogicBillingPackageData GetBillingPackage() => this.m_billingPackage;
        public void SetBillingPackage(LogicBillingPackageData data) => this.m_billingPackage = data;

        private readonly LogicArrayList<LogicDeliverable> m_deliverables = new LogicArrayList<LogicDeliverable>();
        private readonly LogicArrayList<LogicDeliverableBundle> m_compensations = new LogicArrayList<LogicDeliverableBundle>();

        public void AddDeliverable(LogicDeliverable deliverable, LogicDeliverableBundle compensation)
        {
            this.m_deliverables.Add(deliverable);
            this.m_compensations.Add(compensation);
        }

        public int GetDeliverableCount()
        {
            return this.m_deliverables.Size();
        }

        public LogicDeliverable GetDeliverable(int index)
        {
            return this.m_deliverables[index];
        }

        public LogicDeliverableBundle GetCompensation(int index)
        {
            return this.m_compensations[index];
        }
    }
}
