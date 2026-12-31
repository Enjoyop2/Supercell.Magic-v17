namespace Supercell.Magic.Logic.Message.Debug
{
    using Supercell.Magic.Titan.Message;

    public sealed class LayoutExpirationDateDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24750;

        private string m_expirationDate = string.Empty;

        public LayoutExpirationDateDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetExpirationDate() => this.m_expirationDate;

        public void SetExpirationDate(string value) => this.m_expirationDate = value;

        public override void Decode()
        {
            base.Decode();
            this.m_expirationDate = this.m_stream.ReadStringReference(1024) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_expirationDate);
        }
    }
}
