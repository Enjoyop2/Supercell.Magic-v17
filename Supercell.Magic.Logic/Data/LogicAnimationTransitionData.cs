namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicAnimationTransitionData : LogicData
    {
        public LogicAnimationTransitionData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetFrom(int index) => this.GetClampedValue("From", index);
        public string GetTo(int index) => this.GetClampedValue("To", index);
        public string GetCondition(int index) => this.GetClampedValue("Condition", index);
    }
}
