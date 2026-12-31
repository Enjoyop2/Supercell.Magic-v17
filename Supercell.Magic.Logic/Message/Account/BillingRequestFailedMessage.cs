namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class BillingRequestFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24550;

        private int m_errorCode;
        private string m_prodId = string.Empty;
        private int m_value148;

        public BillingRequestFailedMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_errorCode = this.m_stream.ReadInt();
            this.m_prodId = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value148 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_errorCode);
            this.m_stream.WriteString(this.m_prodId);
            this.m_stream.WriteInt(this.m_value148);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;
        public string GetProdId() => this.m_prodId;
        public void SetProdId(string value) => this.m_prodId = value;
        public int GetValue148() => this.m_value148;
        public void SetValue148(int value) => this.m_value148 = value;
    }
}
