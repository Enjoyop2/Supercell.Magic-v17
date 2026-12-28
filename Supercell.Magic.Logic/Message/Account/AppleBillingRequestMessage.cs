namespace Supercell.Magic.Logic.Message.Account
{
    using System;
    using Supercell.Magic.Titan.Debug;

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

            this.m_receiptDataLength = this.m_stream.ReadBytesLength();

            if (this.m_receiptDataLength > 300000)
            {
                Debugger.Error("Illegal byte array length encountered.");
            }

            this.m_receiptData = this.m_stream.ReadBytes(this.m_receiptDataLength, 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_receiptData, this.m_receiptDataLength);
        }

        public override short GetMessageType()
        {
            return AppleBillingRequestMessage.MESSAGE_TYPE;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_receiptData = null;
            this.m_receiptDataLength = 0;
        }

        public byte[] GetReceiptData()
        {
            return this.m_receiptData;
        }

        public void SetReceiptData(byte[] data, int length)
        {
            this.m_receiptData = new byte[length];
            this.m_receiptDataLength = length;

            Buffer.BlockCopy(data, 0, this.m_receiptData, 0, length);
        }
    }
}