namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 CapitalRaidAllianceEntry (0x100d21df8 / 0x100d21e7c).</summary>
    public sealed class CapitalRaidAllianceEntry
    {
        private int m_value24;
        private LogicLong m_value0;
        private int m_value28;
        private string m_value8 = string.Empty;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public LogicLong GetValue0() => this.m_value0;

        public void SetValue0(LogicLong value) => this.m_value0 = value;

        public int GetValue28() => this.m_value28;

        public void SetValue28(int value) => this.m_value28 = value;

        public string GetValue8() => this.m_value8;

        public void SetValue8(string value) => this.m_value8 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value24 = stream.ReadVInt();
            this.m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value28 = stream.ReadVInt();
            this.m_value8 = stream.ReadStringReference(900000);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value24);
            encoder.WriteBoolean(this.m_value0 != null);
            if (this.m_value0 != null)
                encoder.WriteLong(this.m_value0);
            encoder.WriteVInt(this.m_value28);
            encoder.WriteStringReference(this.m_value8);
        }
    }
}
