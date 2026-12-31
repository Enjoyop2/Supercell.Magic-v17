namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class ContentUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20460;

        private bool m_value176;
        private string m_value144 = string.Empty;
        private string m_value160 = string.Empty;

        public ContentUpdateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool GetValue176() => this.m_value176;

        public void SetValue176(bool value) => this.m_value176 = value;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public string GetValue160() => this.m_value160;

        public void SetValue160(string value) => this.m_value160 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value176 = this.m_stream.ReadBoolean();
            this.m_value144 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value160 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value176);
            this.m_stream.WriteStringReference(this.m_value144);
            this.m_stream.WriteStringReference(this.m_value160);
        }
    }
}
