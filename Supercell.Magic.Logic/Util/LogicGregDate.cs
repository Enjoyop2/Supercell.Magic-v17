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
            this.SetDate(year, month, day);
        }

        public LogicGregDate(int index)
        {
            this.SetIndex(index);
        }

        public void SetIndex(int index)
        {
            int days = 4 * index + 2877875;
            int century = days / 146097;
            int centuryDays = (days % 146097 + (days % 146097 < 0 ? 3 : 0)) | 3;
            int yearDays = centuryDays % 1461;
            int monthDays = 5 * ((yearDays + 4) / 4);
            int month = (monthDays - 3) / 153;

            this.m_index = index;
            this.m_day = (monthDays - 153 * month + 2) / 5;
            this.m_year = centuryDays / 1461 + 100 * century;

            if (yearDays > 1223)
            {
                this.m_year += 1;
                this.m_month = month - 9;
            }
            else
            {
                this.m_month = month + 3;
            }
        }

        public void SetDate(int year, int month, int day)
        {
            this.m_year = year;
            this.m_month = month;
            this.m_day = day;

            if (month <= 2)
            {
                --year;
            }

            this.m_index = 1461 * (year % 100) / 4
                           + (153 * (month + (month <= 2 ? 9 : -3)) + 2) / 5
                           + day
                           + 146097 * (year / 100) / 4
                           - 719469;
        }

        public int GetYear()
        {
            return this.m_year;
        }

        public int GetMonth()
        {
            return this.m_month;
        }

        public int GetDay()
        {
            return this.m_day;
        }

        public int GetIndex()
        {
            return this.m_index;
        }
    }
}