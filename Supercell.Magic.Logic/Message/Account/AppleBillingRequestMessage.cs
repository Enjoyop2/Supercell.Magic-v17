using System;

using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Message.Account
{
	public class AppleBillingRequestMessage : BillingRequestMessage
	{
		public const int MESSAGE_TYPE = 12833;

		private byte[] m_receiptData;
		private int m_receiptDataLength;

		public AppleBillingRequestMessage() : this(0)
		{
			// AppleBillingRequestMessage.
		}

		public AppleBillingRequestMessage(short messageVersion) : base(messageVersion)
		{
			// AppleBillingRequestMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_receiptDataLength = m_stream.ReadBytesLength();

			if (m_receiptDataLength > 300000)
			{
				Debugger.Error("Illegal byte array length encountered.");
			}

			m_receiptData = m_stream.ReadBytes(m_receiptDataLength, 900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBytes(m_receiptData, m_receiptDataLength);
		}

		public override short GetMessageType()
		{
			return AppleBillingRequestMessage.MESSAGE_TYPE;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_receiptData = null;
			m_receiptDataLength = 0;
		}

		public byte[] GetReceiptData()
		{
			return m_receiptData;
		}

		public void SetReceiptData(byte[] data, int length)
		{
			m_receiptData = new byte[length];
			m_receiptDataLength = length;

			Buffer.BlockCopy(data, 0, m_receiptData, 0, length);
		}
	}
}