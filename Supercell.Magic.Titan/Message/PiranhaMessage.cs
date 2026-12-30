using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Titan.Message
{
	public class PiranhaMessage
	{
		protected ByteStream m_stream;
		protected int m_version;

		public PiranhaMessage(short messageVersion)
		{
			m_stream = new ByteStream(10);
			m_version = messageVersion;
		}

		public virtual void Decode()
		{
		}

		public virtual void Encode()
		{
		}

		public virtual short GetMessageType()
		{
			return 0;
		}

		public virtual void Destruct()
		{
			m_stream.Destruct();
		}

		public virtual int GetServiceNodeType()
		{
			return -1;
		}

		public int GetMessageVersion()
		{
			return m_version;
		}

		public void SetMessageVersion(int version)
		{
			m_version = version;
		}

		public bool IsServerToClientMessage()
		{
			return GetMessageType() >= 20000;
		}

		public byte[] GetMessageBytes()
		{
			return m_stream.GetByteArray();
		}

		public int GetEncodingLength()
		{
			return m_stream.GetLength();
		}

		public ByteStream GetByteStream()
		{
			return m_stream;
		}
	}
}