using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicClientGlobals : LogicDataTable
	{
		private bool b_powerSaveModeLessEndTurnMessages;

		public LogicClientGlobals(CSVTable table, LogicDataType index) : base(table, index)
		{
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_powerSaveModeLessEndTurnMessages = GetBoolValue("POWER_SAVE_MODE_LESS_ENDTURN_MESSAGES");
		}

		private LogicGlobalData GetGlobalData(string name)
		{
			return LogicDataTables.GetClientGlobalByName(name, null);
		}

		private bool GetBoolValue(string name)
		{
			LogicGlobalData data = GetGlobalData(name);
			return data != null && data.GetBooleanValue();
		}

		private int GetIntValue(string name)
		{
			LogicGlobalData data = GetGlobalData(name);
			return data != null ? data.GetNumberValue() : 0;
		}

		public bool PowerSaveModeLessEndTurnMessages()
		{
			return b_powerSaveModeLessEndTurnMessages;
		}
	}
}