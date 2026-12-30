using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Util
{
	public class LogicUnitProductionSlot
	{
		private bool b_terminate;

		private int i_count;

		private LogicData m_data;

		public LogicUnitProductionSlot(LogicData data, int count, bool terminate)
		{
			m_data = data;
			i_count = count;
			b_terminate = terminate;
		}

		public void Destruct()
		{
			m_data = null;
			i_count = 0;
		}

		public LogicData GetData() =>
			m_data;

		public int GetCount() =>
			i_count;

		public void SetCount(int count)
		{
			i_count = count;
		}

		public bool IsTerminate() =>
			b_terminate;

		public void SetTerminate(bool terminate)
		{
			b_terminate = terminate;
		}
	}
}