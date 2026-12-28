namespace Supercell.Magic.Titan.Message.Security
{
    public class ServerHelloMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20100;

        private byte[] m_serverNonce;
        private int m_serverNonceLength;

        public ServerHelloMessage() : this(0)
        {
            // ServerHelloMessage.
        }

        public ServerHelloMessage(short messageVersion) : base(messageVersion)
        {
            // ServerHelloMessage.
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_serverNonce, this.m_serverNonceLength);
        }

        public override void Decode()
        {
            base.Decode();
            this.m_serverNonceLength = this.m_stream.ReadBytesLength();
            this.m_serverNonce = this.m_stream.ReadBytes(this.m_serverNonceLength, 1000);
        }

        public byte[] GetServerNonce()
        {
            return this.m_serverNonce;
        }

        public void SetServerNonce(byte[] value)
        {
            this.m_serverNonce = value;
            this.m_serverNonceLength = value != null ? value.Length : 0;
        }

        public override short GetMessageType()
        {
            return ServerHelloMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_serverNonce = null;
            this.m_serverNonceLength = 0;
        }
    }
}