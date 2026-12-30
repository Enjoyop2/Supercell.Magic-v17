namespace Supercell.Magic.Logic.Util
{
	public class LogicGregDate
	{
		private int m_year;
		private int m_month;
		private int m_day;

		private int m_index;

		public LogicGregDate(int year, int month, int day)
		{
			SetDate(year, month, day);
		}

		public LogicGregDate(int index)
		{
			SetIndex(index);
		}

		public void SetIndex(int index)
		{
			int days = 4 * index + 2877875;
			int century = days / 146097;
			int centuryDays = (days % 146097 + (days % 146097 < 0 ? 3 : 0)) | 3;
			int yearDays = centuryDays % 1461;
			int monthDays = 5 * ((yearDays + 4) / 4);
			int month = (monthDays - 3) / 153;

			m_index = index;
			m_day = (monthDays - 153 * month + 2) / 5;
			m_year = centuryDays / 1461 + 100 * century;

			if (yearDays > 1223)
			{
				m_year += 1;
				m_month = month - 9;
			}
			else
			{
				m_month = month + 3;
			}
		}

		public void SetDate(int year, int month, int day)
		{
			m_year = year;
			m_month = month;
			m_day = day;

			if (month <= 2)
			{
				--year;
			}

			m_index = 1461 * (year % 100) / 4
						   + (153 * (month + (month <= 2 ? 9 : -3)) + 2) / 5
						   + day
						   + 146097 * (year / 100) / 4
						   - 719469;
		}

		public int GetYear()
		{
			return m_year;
		}

		public int GetMonth()
		{
			return m_month;
		}

		public int GetDay()
		{
			return m_day;
		}

		public int GetIndex()
		{
			return m_index;
		}
	}
}