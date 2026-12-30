namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicDynamicTaskData: a task that an event of the calendar describes.</summary>
	public class LogicDynamicTaskData : LogicTaskData
	{
		public LogicDynamicTaskData() : base(null, null)
		{
			// LogicDynamicTaskData.
		}

		public void SetType(LogicTaskObjectiveType value)
		{
			m_type = value;
		}

		public void SetProgressType(int value)
		{
			m_progressType = value;
		}

		public void SetQuantity(int value)
		{
			m_quantity = value;
		}

		public void SetQuantity2(int value)
		{
			m_quantity2 = value;
		}

		public void SetData1(LogicData data)
		{
			m_data1 = data != null ? data.GetGlobalID() : 0;
		}

		public void SetData2(LogicData data)
		{
			m_data2 = data != null ? data.GetGlobalID() : 0;
		}
	}
}