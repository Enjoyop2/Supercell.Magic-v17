namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LeagueHistoryEntry
    {
        private int m_value60;
        private int m_value24;
        private int m_value48;
        private int m_value32;
        private int m_value16;
        private long m_value8;
        private int m_value68;
        private int m_value20;
        private int m_value44;
        private int m_value76;
        private int m_value64;
        private long m_seasonId;
        private int m_value52;
        private int m_value28;
        private int m_value36;
        private LogicLong m_leagueGroupId;
        private int m_value56;
        private int m_value72;
        private int m_value40;

        public int GetValue60() => this.m_value60;

        public void SetValue60(int value) => this.m_value60 = value;

        public int GetValue24() => this.m_value24;

        public void SetValue24(int value) => this.m_value24 = value;

        public int GetValue48() => this.m_value48;

        public void SetValue48(int value) => this.m_value48 = value;

        public int GetValue32() => this.m_value32;

        public void SetValue32(int value) => this.m_value32 = value;

        public int GetValue16() => this.m_value16;

        public void SetValue16(int value) => this.m_value16 = value;

        public long GetValue8() => this.m_value8;

        public void SetValue8(long value) => this.m_value8 = value;

        public int GetValue68() => this.m_value68;

        public void SetValue68(int value) => this.m_value68 = value;

        public int GetValue20() => this.m_value20;

        public void SetValue20(int value) => this.m_value20 = value;

        public int GetValue44() => this.m_value44;

        public void SetValue44(int value) => this.m_value44 = value;

        public int GetValue76() => this.m_value76;

        public void SetValue76(int value) => this.m_value76 = value;

        public int GetValue64() => this.m_value64;

        public void SetValue64(int value) => this.m_value64 = value;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public int GetValue52() => this.m_value52;

        public void SetValue52(int value) => this.m_value52 = value;

        public int GetValue28() => this.m_value28;

        public void SetValue28(int value) => this.m_value28 = value;

        public int GetValue36() => this.m_value36;

        public void SetValue36(int value) => this.m_value36 = value;

        public LogicLong GetLeagueGroupId() => this.m_leagueGroupId;

        public void SetLeagueGroupId(LogicLong value) => this.m_leagueGroupId = value;

        public int GetValue56() => this.m_value56;

        public void SetValue56(int value) => this.m_value56 = value;

        public int GetValue72() => this.m_value72;

        public void SetValue72(int value) => this.m_value72 = value;

        public int GetValue40() => this.m_value40;

        public void SetValue40(int value) => this.m_value40 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value60 = stream.ReadVInt();
            this.m_value24 = stream.ReadVInt();
            this.m_value48 = stream.ReadVInt();
            this.m_value32 = stream.ReadVInt();
            this.m_value16 = stream.ReadVInt();
            this.m_value8 = stream.ReadVLong();
            this.m_value68 = stream.ReadVInt();
            this.m_value20 = stream.ReadVInt();
            this.m_value44 = stream.ReadVInt();
            this.m_value76 = stream.ReadVInt();
            this.m_value64 = stream.ReadVInt();
            this.m_seasonId = stream.ReadVLong();
            this.m_value52 = stream.ReadVInt();
            this.m_value28 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
            this.m_leagueGroupId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value56 = stream.ReadVInt();
            this.m_value72 = stream.ReadVInt();
            this.m_value40 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.m_value60);
            stream.WriteVInt(this.m_value24);
            stream.WriteVInt(this.m_value48);
            stream.WriteVInt(this.m_value32);
            stream.WriteVInt(this.m_value16);
            stream.WriteVLong(this.m_value8);
            stream.WriteVInt(this.m_value68);
            stream.WriteVInt(this.m_value20);
            stream.WriteVInt(this.m_value44);
            stream.WriteVInt(this.m_value76);
            stream.WriteVInt(this.m_value64);
            stream.WriteVLong(this.m_seasonId);
            stream.WriteVInt(this.m_value52);
            stream.WriteVInt(this.m_value28);
            stream.WriteVInt(this.m_value36);
            stream.WriteBoolean(this.m_leagueGroupId != null);
            if (this.m_leagueGroupId != null)
                stream.WriteLong(this.m_leagueGroupId);
            stream.WriteVInt(this.m_value56);
            stream.WriteVInt(this.m_value72);
            stream.WriteVInt(this.m_value40);
        }
    }
}
