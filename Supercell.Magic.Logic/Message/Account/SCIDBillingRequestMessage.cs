namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;

    public sealed class SCIDBillingRequestMessage : BillingRequestMessage
    {
        public const int MESSAGE_TYPE = 10271;

        private LogicBillingPackageData m_value248;
        private string m_value232 = string.Empty;

        public SCIDBillingRequestMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_value248 = (LogicBillingPackageData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BILLING_PACKAGE);
            this.m_value232 = this.m_stream.ReadStringReference(4096);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value248);
            this.m_stream.WriteStringReference(this.m_value232);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public LogicBillingPackageData GetValue248() => this.m_value248;
        public void SetValue248(LogicBillingPackageData value) => this.m_value248 = value;
        public string GetValue232() => this.m_value232;
        public void SetValue232(string value) => this.m_value232 = value;
    }
}
