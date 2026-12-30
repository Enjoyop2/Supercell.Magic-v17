namespace Supercell.Magic.Logic.Util
{
	public class LogicGregDate
	{
		private int i_year;
		private int i_month;
		private int i_day;

		private int i_index;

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

			i_index = index;
			i_day = (monthDays - 153 * month + 2) / 5;
			i_year = centuryDays / 1461 + 100 * century;

			if (yearDays > 1223)
			{
				i_year += 1;
				i_month = month - 9;
			}
			else
			{
				i_month = month + 3;
			}
		}

		public void SetDate(int year, int month, int day)
		{
			i_year = year;
			i_month = month;
			i_day = day;

			if (month <= 2)
			{
				--year;
			}

			i_index = 1461 * (year % 100) / 4
						   + (153 * (month + (month <= 2 ? 9 : -3)) + 2) / 5
						   + day
						   + 146097 * (year / 100) / 4
						   - 719469;
		}

		public int GetYear()
		{
			return i_year;
		}

		public int GetMonth()
		{
			return i_month;
		}

		public int GetDay()
		{
			return i_day;
		}

		public int GetIndex()
		{
			return i_index;
		}
	}
}