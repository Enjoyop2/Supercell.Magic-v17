namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class BindTencentAccountMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17405;

        private string m_value144;
        private string m_value152;
        private int m_value160;

        public BindTencentAccountMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public string GetValue152() => this.m_value152;

        public void SetValue152(string value) => this.m_value152 = value;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadString(900000);
            this.m_value152 = this.m_stream.ReadString(900000);
            this.m_value160 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_value144);
            this.m_stream.WriteString(this.m_value152);
            this.m_stream.WriteVInt(this.m_value160);
        }
    }
}
