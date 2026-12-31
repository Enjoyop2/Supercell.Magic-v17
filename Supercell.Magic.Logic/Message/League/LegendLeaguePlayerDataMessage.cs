namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class LegendLeaguePlayerDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29632;

        private int m_value156;
        private int m_value192;
        private int m_value172;
        private int m_value148;
        private int m_value176;
        private int m_value180;
        private int m_value200;
        private int m_value144;
        private int m_value196;
        private int m_value152;
        private int m_value164;
        private int m_value160;
        private bool m_value204;
        private long m_value184;
        private int m_value168;

        public LegendLeaguePlayerDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 78;

        public int GetValue156() => this.m_value156;

        public void SetValue156(int value) => this.m_value156 = value;

        public int GetValue192() => this.m_value192;

        public void SetValue192(int value) => this.m_value192 = value;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public int GetValue148() => this.m_value148;

        public void SetValue148(int value) => this.m_value148 = value;

        public int GetValue176() => this.m_value176;

        public void SetValue176(int value) => this.m_value176 = value;

        public int GetValue180() => this.m_value180;

        public void SetValue180(int value) => this.m_value180 = value;

        public int GetValue200() => this.m_value200;

        public void SetValue200(int value) => this.m_value200 = value;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public int GetValue196() => this.m_value196;

        public void SetValue196(int value) => this.m_value196 = value;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public int GetValue164() => this.m_value164;

        public void SetValue164(int value) => this.m_value164 = value;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;

        public bool GetValue204() => this.m_value204;

        public void SetValue204(bool value) => this.m_value204 = value;

        public long GetValue184() => this.m_value184;

        public void SetValue184(long value) => this.m_value184 = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value156 = this.m_stream.ReadVInt();
            this.m_value192 = this.m_stream.ReadVInt();
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_value148 = this.m_stream.ReadVInt();
            this.m_value176 = this.m_stream.ReadVInt();
            this.m_value180 = this.m_stream.ReadVInt();
            this.m_value200 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadVInt();
            this.m_value196 = this.m_stream.ReadVInt();
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_value164 = this.m_stream.ReadVInt();
            this.m_value160 = this.m_stream.ReadVInt();
            this.m_value204 = this.m_stream.ReadBoolean();
            this.m_value184 = this.m_stream.ReadVLong();
            this.m_value168 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value156);
            this.m_stream.WriteVInt(this.m_value192);
            this.m_stream.WriteVInt(this.m_value172);
            this.m_stream.WriteVInt(this.m_value148);
            this.m_stream.WriteVInt(this.m_value176);
            this.m_stream.WriteVInt(this.m_value180);
            this.m_stream.WriteVInt(this.m_value200);
            this.m_stream.WriteVInt(this.m_value144);
            this.m_stream.WriteVInt(this.m_value196);
            this.m_stream.WriteVInt(this.m_value152);
            this.m_stream.WriteVInt(this.m_value164);
            this.m_stream.WriteVInt(this.m_value160);
            this.m_stream.WriteBoolean(this.m_value204);
            this.m_stream.WriteVLong(this.m_value184);
            this.m_stream.WriteVInt(this.m_value168);
        }
    }
}
