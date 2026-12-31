namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class ClientDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17339;

        private byte[] m_clientData;

        public ClientDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public byte[] GetClientData() => this.m_clientData;

        public void SetClientData(byte[] value) => this.m_clientData = value;

        public override void Decode()
        {
            base.Decode();
            this.m_clientData = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_clientData, this.m_clientData?.Length ?? -1);
        }
    }
}
