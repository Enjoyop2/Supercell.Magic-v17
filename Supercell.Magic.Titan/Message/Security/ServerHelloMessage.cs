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
			m_stream.WriteBytes(m_serverNonce, m_serverNonceLength);
		}

		public override void Decode()
		{
			base.Decode();
			m_serverNonceLength = m_stream.ReadBytesLength();
			m_serverNonce = m_stream.ReadBytes(m_serverNonceLength, 1000);
		}

		public byte[] GetServerNonce()
		{
			return m_serverNonce;
		}

		public void SetServerNonce(byte[] value)
		{
			m_serverNonce = value;
			m_serverNonceLength = value != null ? value.Length : 0;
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

			m_serverNonce = null;
			m_serverNonceLength = 0;
		}
	}
}