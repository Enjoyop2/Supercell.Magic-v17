namespace Supercell.Magic.Logic.Message.Account
{
    public sealed class TencentBillingRequestMessage : BillingRequestMessage
    {
        public const int MESSAGE_TYPE = 10292;

        private string m_value232 = string.Empty;
        private string m_value248 = string.Empty;

        public TencentBillingRequestMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_value232 = this.m_stream.ReadStringReference(900000);
            this.m_value248 = this.m_stream.ReadStringReference(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value232);
            this.m_stream.WriteStringReference(this.m_value248);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public string GetValue232() => this.m_value232;
        public void SetValue232(string value) => this.m_value232 = value;
        public string GetValue248() => this.m_value248;
        public void SetValue248(string value) => this.m_value248 = value;
    }
}
