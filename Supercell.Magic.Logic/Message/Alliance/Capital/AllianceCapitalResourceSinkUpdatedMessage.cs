namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceCapitalResourceSinkUpdatedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27869;

        private int m_value160;
        private string m_value144 = string.Empty;

        public AllianceCapitalResourceSinkUpdatedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value160 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadStringReference(900000) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value160);
            this.m_stream.WriteStringReference(this.m_value144);
        }
    }
}
