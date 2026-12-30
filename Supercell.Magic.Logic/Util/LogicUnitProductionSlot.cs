using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Util
{
	public class LogicUnitProductionSlot
	{
		private LogicData m_data;

		private int i_count;
		private bool b_terminate;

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

		public LogicData GetData()
		{
			return m_data;
		}

		public int GetCount()
		{
			return i_count;
		}

		public void SetCount(int count)
		{
			i_count = count;
		}

		public bool IsTerminate()
		{
			return b_terminate;
		}

		public void SetTerminate(bool terminate)
		{
			b_terminate = terminate;
		}
	}
}