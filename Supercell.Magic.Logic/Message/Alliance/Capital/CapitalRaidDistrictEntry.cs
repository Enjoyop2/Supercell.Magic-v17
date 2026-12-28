namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>v17.360.13 CapitalRaidDistrictEntry (0x100d2a308 / 0x100d2a3a8).</summary>
    public sealed class CapitalRaidDistrictEntry
    {
        private int m_value8;
        private int m_value16;
        private int m_value20;
        private string m_value32 = string.Empty;
        private LogicCapitalDistrictData m_value0;
        private int m_value12;
        private int m_value24;

        public int GetValue8() => this.m_value8;

        public void SetValue8(int value) => this.m_value8 = value;

        public int GetValue16() => this.m_value16;

        public void SetValue16(int value) => this.m_value16 = value;

        public int GetValue20() => this.m_value20;

        public void SetValue20(int value) => this.m_value20 = value;

        public string GetValue32() => this.m_value32;

        public void SetValue32(string value) => this.m_value32 = value;

        public LogicCapitalDistrictData GetValue0() => this.m_value0;

        public void SetValue0(LogicCapitalDistrictData value) => this.m_value0 = value;

        public int GetValue12() => this.m_value12;

        public void SetValue12(int value) => this.m_value12 = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadVInt();
            this.m_value16 = stream.ReadVInt();
            this.m_value20 = stream.ReadVInt();
            this.m_value32 = stream.ReadStringReference(900000);
            this.m_value0 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value12 = stream.ReadVInt();
            this.m_value24 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value8);
            encoder.WriteVInt(this.m_value16);
            encoder.WriteVInt(this.m_value20);
            encoder.WriteStringReference(this.m_value32);
            ByteStreamHelper.WriteDataReference(encoder, this.m_value0);
            encoder.WriteVInt(this.m_value12);
            encoder.WriteVInt(this.m_value24);
        }
    }
}
