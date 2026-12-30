using System;

using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class SetDeviceTokenMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13708;

		private int
			i_deviceTokenLength,
			i_antihackFlags;

		private byte[] m_deviceToken;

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

			i_deviceTokenLength = m_stream.ReadBytesLength();

			if (i_deviceTokenLength > 1000)
			{
				Debugger.Error("Illegal byte array length encountered.");
			}

			m_deviceToken = m_stream.ReadBytes(i_deviceTokenLength, 900000);
			i_antihackFlags = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBytes(m_deviceToken, i_deviceTokenLength);
			m_stream.WriteInt(i_antihackFlags);
		}

		public override short GetMessageType() =>
			SetDeviceTokenMessage.MESSAGE_TYPE;

		public override int GetServiceNodeType() =>
			1;

		public override void Destruct()
		{
			base.Destruct();

			m_deviceToken = null;
			i_deviceTokenLength = 0;
			i_antihackFlags = 0;
		}

		public byte[] GetDeviceToken() =>
			m_deviceToken;

		public int GetDeviceTokenLength() =>
			i_deviceTokenLength;

		public int GetAntihackFlags() =>
			i_antihackFlags;

		public void SetAntihackFlags(int value)
		{
			i_antihackFlags = value;
		}

		public void SetDeviceToken(byte[] value, int length)
		{
			m_deviceToken = null;
			i_deviceTokenLength = length;

			if (value != null)
			{
				m_deviceToken = new byte[length];
				Buffer.BlockCopy(value, 0, m_deviceToken, 0, length);
			}
		}
	}
}