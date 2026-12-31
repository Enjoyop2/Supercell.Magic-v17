namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public abstract class BasePushNotificationMessage : PiranhaMessage
    {
        private string m_value152 = string.Empty;
        private string m_value168 = string.Empty;
        private int m_value184 = -1;
        private int m_value188 = -1;
        private string m_value200 = string.Empty;
        private long m_value144 = -1;
        private int m_value192 = -1;
        private string m_value216 = string.Empty;
        private int m_value196 = -1;

        private readonly ClientEventAttributes m_attributes = new ClientEventAttributes();

        protected BasePushNotificationMessage(short version) : base(version) { }

        public ClientEventAttributes GetAttributes() => this.m_attributes;

        public string GetValue152() => this.m_value152;
        public void SetValue152(string value) => this.m_value152 = value;

        public string GetValue168() => this.m_value168;
        public void SetValue168(string value) => this.m_value168 = value;

        public int GetValue184() => this.m_value184;
        public void SetValue184(int value) => this.m_value184 = value;

        public int GetValue188() => this.m_value188;
        public void SetValue188(int value) => this.m_value188 = value;

        public string GetValue200() => this.m_value200;
        public void SetValue200(string value) => this.m_value200 = value;

        public long GetValue144() => this.m_value144;
        public void SetValue144(long value) => this.m_value144 = value;

        public int GetValue192() => this.m_value192;
        public void SetValue192(int value) => this.m_value192 = value;

        public string GetValue216() => this.m_value216;
        public void SetValue216(string value) => this.m_value216 = value;

        public int GetValue196() => this.m_value196;
        public void SetValue196(int value) => this.m_value196 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadStringReference(256);
            this.m_value168 = this.m_stream.ReadStringReference(256);
            this.m_value184 = this.m_stream.ReadVInt();
            this.m_value188 = this.m_stream.ReadVInt();
            this.m_value200 = this.m_stream.ReadStringReference(128);
            this.m_value144 = this.m_stream.ReadVLong();
            this.m_value192 = this.m_stream.ReadVInt();
            this.m_value216 = this.m_stream.ReadStringReference(2048);
            this.m_value196 = this.m_stream.ReadVInt();
            this.m_attributes.Decode(this.m_stream, 64, 128);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value152 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value168 ?? string.Empty);
            this.m_stream.WriteVInt(this.m_value184);
            this.m_stream.WriteVInt(this.m_value188);
            this.m_stream.WriteStringReference(this.m_value200 ?? string.Empty);
            this.m_stream.WriteVLong(this.m_value144);
            this.m_stream.WriteVInt(this.m_value192);
            this.m_stream.WriteStringReference(this.m_value216 ?? string.Empty);
            this.m_stream.WriteVInt(this.m_value196);
            this.m_attributes.Encode(this.m_stream, 64, 128);
        }
    }
}
