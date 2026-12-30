using System;

using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class SetDeviceTokenMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13708;

		private byte[] m_deviceToken;
		private int m_deviceTokenLength;
		private int m_antihackFlags;

		public SetDeviceTokenMessage() : this(0)
		{
			// SetDeviceTokenMessage.
		}

		public SetDeviceTokenMessage(short messageVersion) : base(messageVersion)
		{
			// SetDeviceTokenMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_deviceTokenLength = m_stream.ReadBytesLength();

			if (m_deviceTokenLength > 1000)
			{
				Debugger.Error("Illegal byte array length encountered.");
			}

			m_deviceToken = m_stream.ReadBytes(m_deviceTokenLength, 900000);
			m_antihackFlags = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBytes(m_deviceToken, m_deviceTokenLength);
			m_stream.WriteInt(m_antihackFlags);
		}

		public override short GetMessageType()
		{
			return SetDeviceTokenMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_deviceToken = null;
			m_deviceTokenLength = 0;
			m_antihackFlags = 0;
		}

		public byte[] GetDeviceToken()
		{
			return m_deviceToken;
		}

		public int GetDeviceTokenLength()
		{
			return m_deviceTokenLength;
		}

		public int GetAntihackFlags()
		{
			return m_antihackFlags;
		}

		public void SetAntihackFlags(int value)
		{
			m_antihackFlags = value;
		}

		public void SetDeviceToken(byte[] value, int length)
		{
			m_deviceToken = null;
			m_deviceTokenLength = length;

			if (value != null)
			{
				m_deviceToken = new byte[length];
				Buffer.BlockCopy(value, 0, m_deviceToken, 0, length);
			}
		}
	}
}