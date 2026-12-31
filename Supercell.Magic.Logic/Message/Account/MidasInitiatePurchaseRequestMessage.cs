namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class MidasInitiatePurchaseRequestMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15269;

        private string m_value208 = string.Empty;
        private string m_value224 = string.Empty;
        private string m_value160 = string.Empty;
        private string m_value176 = string.Empty;
        private string m_value192 = string.Empty;
        private string m_value144 = string.Empty;

        public MidasInitiatePurchaseRequestMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetValue208() => this.m_value208;

        public void SetValue208(string value) => this.m_value208 = value;

        public string GetValue224() => this.m_value224;

        public void SetValue224(string value) => this.m_value224 = value;

        public string GetValue160() => this.m_value160;

        public void SetValue160(string value) => this.m_value160 = value;

        public string GetValue176() => this.m_value176;

        public void SetValue176(string value) => this.m_value176 = value;

        public string GetValue192() => this.m_value192;

        public void SetValue192(string value) => this.m_value192 = value;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value208 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value224 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value160 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value176 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value192 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value144 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value208);
            this.m_stream.WriteStringReference(this.m_value224);
            this.m_stream.WriteStringReference(this.m_value160);
            this.m_stream.WriteStringReference(this.m_value176);
            this.m_stream.WriteStringReference(this.m_value192);
            this.m_stream.WriteStringReference(this.m_value144);
        }
    }
}
