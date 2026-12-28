namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class CafeBazaarBillingProcessedByServerMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25134;

        private string m_tid = string.Empty;
        private string m_prodId = string.Empty;
        private int m_value176 = -1;

        public CafeBazaarBillingProcessedByServerMessage() : base(0) { }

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

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetTID() => this.m_tid;
        public void SetTID(string value) => this.m_tid = value;
        public string GetProdId() => this.m_prodId;
        public void SetProdId(string value) => this.m_prodId = value;
        public int GetValue176() => this.m_value176;
        public void SetValue176(int value) => this.m_value176 = value;
    }
}
