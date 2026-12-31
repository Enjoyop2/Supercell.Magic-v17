namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LeagueGroupBattleEntry
    {
        private int m_value28;
        private LogicLong m_value8;
        private string m_value40 = string.Empty;
        private int m_value20;
        private int m_value24;
        private int m_value16;
        private long m_value56;
        private int m_value32;

        public int GetValue28() => this.m_value28;

        public void SetValue28(int value) => this.m_value28 = value;

        public LogicLong GetValue8() => this.m_value8;

        public void SetValue8(LogicLong value) => this.m_value8 = value;

        public string GetValue40() => this.m_value40;

        public void SetValue40(string value) => this.m_value40 = value;

        public int GetValue20() => this.m_value20;

        public void SetValue20(int value) => this.m_value20 = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public int GetValue16() => this.m_value16;

        public void SetValue16(int value) => this.m_value16 = value;

        public long GetValue56() => this.m_value56;

        public void SetValue56(long value) => this.m_value56 = value;

        public int GetValue32() => this.m_value32;

        public void SetValue32(int value) => this.m_value32 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value28 = stream.ReadVInt();
            this.m_value8 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value40 = stream.ReadStringReference(900000);
            this.m_value20 = stream.ReadVInt();
            this.m_value24 = stream.ReadVInt();
            this.m_value16 = stream.ReadVInt();
            this.m_value56 = stream.ReadVLong();
            this.m_value32 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value28);
            stream.WriteBoolean(this.m_value8 != null);
            if (this.m_value8 != null)
                stream.WriteLong(this.m_value8);
            stream.WriteStringReference(this.m_value40);
            stream.WriteVInt(this.m_value20);
            stream.WriteVInt(this.m_value24);
            stream.WriteVInt(this.m_value16);
            stream.WriteVLong(this.m_value56);
            stream.WriteVInt(this.m_value32);
        }
    }
}
