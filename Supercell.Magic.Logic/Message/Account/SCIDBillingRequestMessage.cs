namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;

    public sealed class SCIDBillingRequestMessage : BillingRequestMessage
    {
        public const int MESSAGE_TYPE = 10271;

        private LogicBillingPackageData m_billingPackage;
        private string m_purchaseToken = string.Empty;

        public SCIDBillingRequestMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_billingPackage = (LogicBillingPackageData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BILLING_PACKAGE);
            this.m_purchaseToken = this.m_stream.ReadStringReference(4096);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_billingPackage);
            this.m_stream.WriteStringReference(this.m_purchaseToken);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public LogicBillingPackageData GetBillingPackage() => this.m_billingPackage;
        public void SetBillingPackage(LogicBillingPackageData value) => this.m_billingPackage = value;
        public string GetPurchaseToken() => this.m_purchaseToken;
        public void SetPurchaseToken(string value) => this.m_purchaseToken = value;
    }
}
