namespace Supercell.Magic.Logic.Message.Debug
{
    using Supercell.Magic.Titan.Message;

    public sealed class RequestLayoutExpirationDateDebugMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10867;

        private string m_value144 = string.Empty;

        public RequestLayoutExpirationDateDebugMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetValue144() => this.m_value144;

        public void SetValue144(string value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadStringReference(1024) ?? string.Empty;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value144);
        }
    }
}
