namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Message;

    public sealed class LayoutShareCodeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21112;

        private string m_layoutShareCode;

        public LayoutShareCodeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetLayoutShareCode() => this.m_layoutShareCode;

        public void SetLayoutShareCode(string value) => this.m_layoutShareCode = value;

        public override void Decode()
        {
            base.Decode();
            if (this.m_stream.ReadBoolean())
                this.m_layoutShareCode = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_layoutShareCode != null);
            if (this.m_layoutShareCode != null)
                this.m_stream.WriteString(this.m_layoutShareCode);
        }
    }
}
