namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class MidasInitiatePurchaseResponseMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24683;

        private string m_value176 = string.Empty;
        private int m_value192 = -1;
        private string m_value160 = string.Empty;
        private string m_value144 = string.Empty;

        public MidasInitiatePurchaseResponseMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetValue176() => this.m_value176;

        public void SetValue176(string value) => this.m_value176 = value;

        public int GetValue192() => this.m_value192;

        public void SetValue192(int value) => this.m_value192 = value;

        public string GetValue160() => this.m_value160;

        public void SetValue160(string value) => this.m_value160 = value;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value176 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value192 = this.m_stream.ReadVInt();
            this.m_value160 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_value144 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value176);
            this.m_stream.WriteVInt(this.m_value192);
            this.m_stream.WriteStringReference(this.m_value160);
            this.m_stream.WriteStringReference(this.m_value144);
        }
    }
}
