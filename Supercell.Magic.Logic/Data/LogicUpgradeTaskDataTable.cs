namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicUpgradeTaskDataTable : LogicDataTable
    {
        public LogicUpgradeTaskDataTable(CSVTable table, LogicDataType index) : base(table, index)
        {
            // LogicUpgradeTaskDataTable.
        }

        public LogicTaskData GetTaskData(int index)
        {
            return (LogicTaskData) this.m_items[index];
        }
    }
}
