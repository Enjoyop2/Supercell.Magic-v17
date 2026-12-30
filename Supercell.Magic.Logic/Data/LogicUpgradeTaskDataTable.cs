using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicUpgradeTaskDataTable: the tasks that a building asks for before its upgrades.</summary>
	public class LogicUpgradeTaskDataTable : LogicDataTable
	{
		public LogicUpgradeTaskDataTable(CSVTable table, LogicDataType index) : base(table, index)
		{
			// LogicUpgradeTaskDataTable.
		}

		public LogicTaskData GetTaskData(int index)
		{
			return (LogicTaskData)m_items[index];
		}
	}
}