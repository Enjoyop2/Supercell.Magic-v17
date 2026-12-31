namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public sealed class ReportClientStateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12480;

        private string m_value152;
        private string m_value144;

        public ReportClientStateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public string GetValue152() => this.m_value152;

        public void SetValue152(string value) => this.m_value152 = value;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadString(900000);
            this.m_value144 = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_value152);
            this.m_stream.WriteString(this.m_value144);
        }
    }
}
