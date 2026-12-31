namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class LegendLeagueSeasonEntry
    {
        private int m_month;
        private int m_value24;
        private long m_startTime;
        private long m_endTime;
        private int m_year;

        public int GetMonth() => this.m_month;

        public void SetMonth(int value) => this.m_month = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public long GetStartTime() => this.m_startTime;

        public void SetStartTime(long value) => this.m_startTime = value;

        public long GetEndTime() => this.m_endTime;

        public void SetEndTime(long value) => this.m_endTime = value;

        public int GetYear() => this.m_year;

        public void SetYear(int value) => this.m_year = value;

        public void Decode(ByteStream stream)
        {
            this.m_month = stream.ReadVInt();
            this.m_value24 = stream.ReadVInt();
            this.m_startTime = stream.ReadVLong();
            this.m_endTime = stream.ReadVLong();
            this.m_year = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_month);
            stream.WriteVInt(this.m_value24);
            stream.WriteVLong(this.m_startTime);
            stream.WriteVLong(this.m_endTime);
            stream.WriteVInt(this.m_year);
        }
    }
}
