namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class TencentBillingProcessedByServerMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21962;

        private string m_value144 = string.Empty;
        private string m_value160 = string.Empty;
        private int m_value176 = -1;

        public TencentBillingProcessedByServerMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadStringReference(900000);
            this.m_value160 = this.m_stream.ReadStringReference(900000);
            this.m_value176 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value144);
            this.m_stream.WriteStringReference(this.m_value160);
            this.m_stream.WriteInt(this.m_value176);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetValue144() => this.m_value144;
        public void SetValue144(string value) => this.m_value144 = value;
        public string GetValue160() => this.m_value160;
        public void SetValue160(string value) => this.m_value160 = value;
        public int GetValue176() => this.m_value176;
        public void SetValue176(int value) => this.m_value176 = value;
    }
}
