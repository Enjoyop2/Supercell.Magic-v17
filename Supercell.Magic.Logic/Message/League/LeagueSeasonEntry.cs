namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class LeagueSeasonEntry
    {
        private long m_startTime;
        private long m_value24;
        private long m_seasonId;
        private long m_value32;
        private long m_endTime;

        public long GetStartTime() => this.m_startTime;

        public void SetStartTime(long value) => this.m_startTime = value;

        public long GetValue24() => this.m_value24;

        public void SetValue24(long value) => this.m_value24 = value;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public long GetValue32() => this.m_value32;

        public void SetValue32(long value) => this.m_value32 = value;

        public long GetEndTime() => this.m_endTime;

        public void SetEndTime(long value) => this.m_endTime = value;

        public void Decode(ByteStream stream)
        {
            this.m_startTime = stream.ReadVLong();
            this.m_value24 = stream.ReadVLong();
            this.m_seasonId = stream.ReadVLong();
            this.m_value32 = stream.ReadVLong();
            this.m_endTime = stream.ReadVLong();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVLong(this.m_startTime);
            stream.WriteVLong(this.m_value24);
            stream.WriteVLong(this.m_seasonId);
            stream.WriteVLong(this.m_value32);
            stream.WriteVLong(this.m_endTime);
        }
    }
}
