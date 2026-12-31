namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class CapitalRaidHeaderData
    {
        private int m_value40;
        private long m_endTime;
        private LogicLong m_value32;
        private LogicLong m_seasonId;
        private int m_state;
        private LogicLong m_raidId;

        public int GetValue40() => this.m_value40;

        public void SetValue40(int value) => this.m_value40 = value;

        public long GetEndTime() => this.m_endTime;

        public void SetEndTime(long value) => this.m_endTime = value;

        public LogicLong GetValue32() => this.m_value32;

        public void SetValue32(LogicLong value) => this.m_value32 = value;

        public LogicLong GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(LogicLong value) => this.m_seasonId = value;

        public int GetState() => this.m_state;

        public void SetState(int value) => this.m_state = value;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public void Decode(ByteStream stream)
        {
            this.m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_endTime = stream.ReadVLong();
            this.m_state = stream.ReadVInt();
            this.m_value40 = stream.ReadVInt();
            this.m_seasonId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value32 = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                encoder.WriteLong(this.m_raidId);
            encoder.WriteVLong(this.m_endTime);
            encoder.WriteVInt(this.m_state);
            encoder.WriteVInt(this.m_value40);
            encoder.WriteBoolean(this.m_seasonId != null);
            if (this.m_seasonId != null)
                encoder.WriteLong(this.m_seasonId);
            encoder.WriteBoolean(this.m_value32 != null);
            if (this.m_value32 != null)
                encoder.WriteLong(this.m_value32);
        }
    }
}
