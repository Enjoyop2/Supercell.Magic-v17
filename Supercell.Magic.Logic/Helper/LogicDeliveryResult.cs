namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicDeliveryResult: what a delivery gave, and what the player got instead of a reward that did not fit.</summary>
    public class LogicDeliveryResult
    {
        private readonly LogicArrayList<LogicDeliverable> m_deliverables = new LogicArrayList<LogicDeliverable>();
        private readonly LogicArrayList<LogicDeliverableBundle> m_compensations = new LogicArrayList<LogicDeliverableBundle>();

        /// <param name="compensation">Null when the deliverable itself was given.</param>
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
