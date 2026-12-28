namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public class AppleBillingProcessedByServerMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21111;

        private string m_tid;
        private string m_prodId;
        private int m_value176;

        public AppleBillingProcessedByServerMessage() : this(0)
        {
            // AppleBillingProcessedByServerMessage.
        }

        public AppleBillingProcessedByServerMessage(short messageVersion) : base(messageVersion)
        {
            this.m_tid = string.Empty;
            this.m_prodId = string.Empty;
            this.m_value176 = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_tid = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_prodId = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_value176 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_tid);
            this.m_stream.WriteString(this.m_prodId);
            this.m_stream.WriteInt(this.m_value176);
        }

        public override short GetMessageType()
        {
            return AppleBillingProcessedByServerMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_tid = string.Empty;
            this.m_prodId = string.Empty;
            this.m_value176 = -1;
        }

        public int GetValue176() => this.m_value176;
        public void SetValue176(int value) => this.m_value176 = value;

        public string GetTID()
        {
            return this.m_tid;
        }

        public void SetTID(string value)
        {
            this.m_tid = value;
        }

        public string GetProdId()
        {
            return this.m_prodId;
        }

        public void SetProdId(string value)
        {
            this.m_prodId = value;
        }
    }
}