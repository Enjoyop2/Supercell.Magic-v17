namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;

    /// <summary>v17.360.13 CapitalRaidMembersSummaryEntry (0x100d340d4 / 0x100d3417c).</summary>
    public sealed class CapitalRaidMembersSummaryEntry
    {
        private int m_value16;
        private int m_value12;
        private int m_value4;
        private int m_value0;
        private int m_value24;
        private int m_value8;
        private int m_value20;

        public int GetValue16() => this.m_value16;

        public void SetValue16(int value) => this.m_value16 = value;

        public int GetValue12() => this.m_value12;

        public void SetValue12(int value) => this.m_value12 = value;

        public int GetValue4() => this.m_value4;

        public void SetValue4(int value) => this.m_value4 = value;

        public int GetValue0() => this.m_value0;

        public void SetValue0(int value) => this.m_value0 = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public int GetValue8() => this.m_value8;

        public void SetValue8(int value) => this.m_value8 = value;

        public int GetValue20() => this.m_value20;

        public void SetValue20(int value) => this.m_value20 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value16 = stream.ReadVInt();
            this.m_value12 = stream.ReadVInt();
            this.m_value4 = stream.ReadVInt();
            this.m_value0 = stream.ReadVInt();
            this.m_value24 = stream.ReadVInt();
            this.m_value8 = stream.ReadVInt();
            this.m_value20 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value16);
            encoder.WriteVInt(this.m_value12);
            encoder.WriteVInt(this.m_value4);
            encoder.WriteVInt(this.m_value0);
            encoder.WriteVInt(this.m_value24);
            encoder.WriteVInt(this.m_value8);
            encoder.WriteVInt(this.m_value20);
        }
    }
}
