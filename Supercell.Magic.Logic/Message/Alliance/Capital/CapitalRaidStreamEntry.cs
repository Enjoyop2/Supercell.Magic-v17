namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 CapitalRaidStreamEntry (0x100d46bb4 / 0x100d46dac).</summary>
    public sealed class CapitalRaidStreamEntry
    {
        private LogicLong m_value24;
        private string m_value40 = string.Empty;
        private int m_value72;
        private int m_value76;
        private int m_value80;
        private int m_value84;
        private LogicLong m_value104;
        private int m_value112;
        private int m_value100;
        private LogicLong m_value32;
        private LogicLong m_value16;
        private int m_value96;
        private LogicLong m_value8;
        private LogicCapitalDistrictData m_value64;
        private int m_value92;
        private LogicLong m_value56;
        private int m_value88;

        public LogicLong GetValue24() => this.m_value24;

        public void SetValue24(LogicLong value) => this.m_value24 = value;

        public string GetValue40() => this.m_value40;

        public void SetValue40(string value) => this.m_value40 = value;

        public int GetValue72() => this.m_value72;

        public void SetValue72(int value) => this.m_value72 = value;

        public int GetValue76() => this.m_value76;

        public void SetValue76(int value) => this.m_value76 = value;

        public int GetValue80() => this.m_value80;

        public void SetValue80(int value) => this.m_value80 = value;

        public int GetValue84() => this.m_value84;

        public void SetValue84(int value) => this.m_value84 = value;

        public LogicLong GetValue104() => this.m_value104;

        public void SetValue104(LogicLong value) => this.m_value104 = value;

        public int GetValue112() => this.m_value112;

        public void SetValue112(int value) => this.m_value112 = value;

        public int GetValue100() => this.m_value100;

        public void SetValue100(int value) => this.m_value100 = value;

        public LogicLong GetValue32() => this.m_value32;

        public void SetValue32(LogicLong value) => this.m_value32 = value;

        public LogicLong GetValue16() => this.m_value16;

        public void SetValue16(LogicLong value) => this.m_value16 = value;

        public int GetValue96() => this.m_value96;

        public void SetValue96(int value) => this.m_value96 = value;

        public LogicLong GetValue8() => this.m_value8;

        public void SetValue8(LogicLong value) => this.m_value8 = value;

        public LogicCapitalDistrictData GetValue64() => this.m_value64;

        public void SetValue64(LogicCapitalDistrictData value) => this.m_value64 = value;

        public int GetValue92() => this.m_value92;

        public void SetValue92(int value) => this.m_value92 = value;

        public LogicLong GetValue56() => this.m_value56;

        public void SetValue56(LogicLong value) => this.m_value56 = value;

        public int GetValue88() => this.m_value88;

        public void SetValue88(int value) => this.m_value88 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value24 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value40 = stream.ReadStringReference(900000);
            this.m_value72 = stream.ReadVInt();
            this.m_value76 = stream.ReadVInt();
            this.m_value80 = stream.ReadVInt();
            this.m_value84 = stream.ReadVInt();
            this.m_value104 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value112 = stream.ReadVInt();
            this.m_value100 = stream.ReadVInt();
            this.m_value32 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value16 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value96 = stream.ReadVInt();
            this.m_value8 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value64 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value92 = stream.ReadVInt();
            this.m_value56 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value88 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_value24 != null);
            if (this.m_value24 != null)
                encoder.WriteLong(this.m_value24);
            encoder.WriteStringReference(this.m_value40);
            encoder.WriteVInt(this.m_value72);
            encoder.WriteVInt(this.m_value76);
            encoder.WriteVInt(this.m_value80);
            encoder.WriteVInt(this.m_value84);
            encoder.WriteBoolean(this.m_value104 != null);
            if (this.m_value104 != null)
                encoder.WriteLong(this.m_value104);
            encoder.WriteVInt(this.m_value112);
            encoder.WriteVInt(this.m_value100);
            encoder.WriteBoolean(this.m_value32 != null);
            if (this.m_value32 != null)
                encoder.WriteLong(this.m_value32);
            encoder.WriteBoolean(this.m_value16 != null);
            if (this.m_value16 != null)
                encoder.WriteLong(this.m_value16);
            encoder.WriteVInt(this.m_value96);
            encoder.WriteBoolean(this.m_value8 != null);
            if (this.m_value8 != null)
                encoder.WriteLong(this.m_value8);
            ByteStreamHelper.WriteDataReference(encoder, this.m_value64);
            encoder.WriteVInt(this.m_value92);
            encoder.WriteBoolean(this.m_value56 != null);
            if (this.m_value56 != null)
                encoder.WriteLong(this.m_value56);
            encoder.WriteVInt(this.m_value88);
        }
    }
}
