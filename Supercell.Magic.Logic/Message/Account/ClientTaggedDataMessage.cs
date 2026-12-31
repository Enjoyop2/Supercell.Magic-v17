namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class ClientTaggedDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17338;

        private int m_tag;
        private byte[] m_clientData;

        public ClientTaggedDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetTag() => this.m_tag;

        public void SetTag(int value) => this.m_tag = value;

        public byte[] GetClientData() => this.m_clientData;

        public void SetClientData(byte[] value) => this.m_clientData = value;

        public override void Decode()
        {
            base.Decode();
            this.m_tag = this.m_stream.ReadInt();
            this.m_clientData = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_tag);
            this.m_stream.WriteBytes(this.m_clientData, this.m_clientData?.Length ?? -1);
        }
    }
}
