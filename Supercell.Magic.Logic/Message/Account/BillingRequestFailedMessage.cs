namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class BillingRequestFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24550;

        private int m_value144;
        private string m_value152 = string.Empty;
        private int m_value148;

        public BillingRequestFailedMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadInt();
            this.m_value152 = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value148 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_value144);
            this.m_stream.WriteString(this.m_value152);
            this.m_stream.WriteInt(this.m_value148);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetValue144() => this.m_value144;
        public void SetValue144(int value) => this.m_value144 = value;
        public string GetValue152() => this.m_value152;
        public void SetValue152(string value) => this.m_value152 = value;
        public int GetValue148() => this.m_value148;
        public void SetValue148(int value) => this.m_value148 = value;
    }
}
