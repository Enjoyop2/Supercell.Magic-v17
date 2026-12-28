namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 CapitalRaidHeaderData (0x100d2e2cc / 0x100d2e3b4).</summary>
    public sealed class CapitalRaidHeaderData
    {
        private int m_value40;
        private long m_value16;
        private LogicLong m_value32;
        private LogicLong m_value0;
        private int m_value24;
        private LogicLong m_raidId;

        public int GetValue40() => this.m_value40;

        public void SetValue40(int value) => this.m_value40 = value;

        public long GetValue16() => this.m_value16;

        public void SetValue16(long value) => this.m_value16 = value;

        public LogicLong GetValue32() => this.m_value32;

        public void SetValue32(LogicLong value) => this.m_value32 = value;

        public LogicLong GetValue0() => this.m_value0;

        public void SetValue0(LogicLong value) => this.m_value0 = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public void Decode(ByteStream stream)
        {
            this.m_value40 = stream.ReadVInt();
            this.m_value16 = stream.ReadVLong();
            this.m_value32 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value24 = stream.ReadVInt();
            this.m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value40);
            encoder.WriteVLong(this.m_value16);
            encoder.WriteBoolean(this.m_value32 != null);
            if (this.m_value32 != null)
                encoder.WriteLong(this.m_value32);
            encoder.WriteBoolean(this.m_value0 != null);
            if (this.m_value0 != null)
                encoder.WriteLong(this.m_value0);
            encoder.WriteVInt(this.m_value24);
            encoder.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                encoder.WriteLong(this.m_raidId);
        }
    }
}
