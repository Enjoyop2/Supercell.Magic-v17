namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class RankedBattleStreamEntry : AvatarStreamEntry
    {
        private int m_value100;
        private int m_value136;
        private int m_value132;
        private LogicLong m_value120;
        private int m_value108;
        private int m_value128;
        private int m_value64;
        private string m_value152;
        private int m_value112 = -1;
        private bool m_value160;
        private string m_value144;
        private int m_value164;
        private LogicLong m_value80;
        private int m_value104;
        private int m_value68 = 1;
        private string m_value88;
        private LogicLong m_value72;
        private long m_value56;
        private int m_value96;

        private readonly AvatarStreamEntryType m_streamEntryType;

        public RankedBattleStreamEntry(AvatarStreamEntryType type)
        {
            this.m_streamEntryType = type;
        }

        public override AvatarStreamEntryType GetStreamEntryType() => this.m_streamEntryType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_value100 = stream.ReadVInt();
            this.m_value136 = stream.ReadVInt();
            this.m_value132 = stream.ReadVInt();
            this.m_value120 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value108 = stream.ReadVInt();
            this.m_value128 = stream.ReadVInt();
            this.m_value64 = stream.ReadVInt();
            this.m_value152 = stream.ReadString(900000);
            this.m_value112 = stream.ReadVInt();
            this.m_value160 = stream.ReadBoolean();
            this.m_value144 = stream.ReadString(900000);
            this.m_value164 = stream.ReadVInt();
            this.m_value80 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value104 = stream.ReadVInt();
            this.m_value68 = stream.ReadVInt();
            this.m_value88 = stream.ReadString(2048);
            this.m_value72 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value56 = stream.ReadVLong();
            this.m_value96 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_value100);
            encoder.WriteVInt(this.m_value136);
            encoder.WriteVInt(this.m_value132);
            encoder.WriteBoolean(this.m_value120 != null);
            if (this.m_value120 != null)
                encoder.WriteLong(this.m_value120);
            encoder.WriteVInt(this.m_value108);
            encoder.WriteVInt(this.m_value128);
            encoder.WriteVInt(this.m_value64);
            encoder.WriteString(this.m_value152);
            encoder.WriteVInt(this.m_value112);
            encoder.WriteBoolean(this.m_value160);
            encoder.WriteString(this.m_value144);
            encoder.WriteVInt(this.m_value164);
            encoder.WriteBoolean(this.m_value80 != null);
            if (this.m_value80 != null)
                encoder.WriteLong(this.m_value80);
            encoder.WriteVInt(this.m_value104);
            encoder.WriteVInt(this.m_value68);
            encoder.WriteString(this.m_value88);
            encoder.WriteBoolean(this.m_value72 != null);
            if (this.m_value72 != null)
                encoder.WriteLong(this.m_value72);
            encoder.WriteVLong(this.m_value56);
            encoder.WriteVInt(this.m_value96);
        }

        public int GetValue100() => this.m_value100;
        public void SetValue100(int value) => this.m_value100 = value;
        public int GetValue136() => this.m_value136;
        public void SetValue136(int value) => this.m_value136 = value;
        public int GetValue132() => this.m_value132;
        public void SetValue132(int value) => this.m_value132 = value;
        public LogicLong GetValue120() => this.m_value120;
        public void SetValue120(LogicLong value) => this.m_value120 = value;
        public int GetValue108() => this.m_value108;
        public void SetValue108(int value) => this.m_value108 = value;
        public int GetValue128() => this.m_value128;
        public void SetValue128(int value) => this.m_value128 = value;
        public int GetValue64() => this.m_value64;
        public void SetValue64(int value) => this.m_value64 = value;
        public string GetValue152() => this.m_value152;
        public void SetValue152(string value) => this.m_value152 = value;
        public int GetValue112() => this.m_value112;
        public void SetValue112(int value) => this.m_value112 = value;
        public bool GetValue160() => this.m_value160;
        public void SetValue160(bool value) => this.m_value160 = value;
        public string GetValue144() => this.m_value144;
        public void SetValue144(string value) => this.m_value144 = value;
        public int GetValue164() => this.m_value164;
        public void SetValue164(int value) => this.m_value164 = value;
        public LogicLong GetValue80() => this.m_value80;
        public void SetValue80(LogicLong value) => this.m_value80 = value;
        public int GetValue104() => this.m_value104;
        public void SetValue104(int value) => this.m_value104 = value;
        public int GetValue68() => this.m_value68;
        public void SetValue68(int value) => this.m_value68 = value;
        public string GetValue88() => this.m_value88;
        public void SetValue88(string value) => this.m_value88 = value;
        public LogicLong GetValue72() => this.m_value72;
        public void SetValue72(LogicLong value) => this.m_value72 = value;
        public long GetValue56() => this.m_value56;
        public void SetValue56(long value) => this.m_value56 = value;
        public int GetValue96() => this.m_value96;
        public void SetValue96(int value) => this.m_value96 = value;
    }
}
