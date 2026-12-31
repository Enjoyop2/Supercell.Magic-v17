namespace Supercell.Magic.Logic.Message.Account
{
    public sealed class PushNotificationDeliveryStatusMessage : BasePushNotificationMessage
    {
        public const int MESSAGE_TYPE = 38102;

        private int m_value248 = -1;
        private int m_deliveryErrorCode = -1;
        private long m_value240;

        public PushNotificationDeliveryStatusMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetValue248() => this.m_value248;
        public void SetValue248(int value) => this.m_value248 = value;

        public int GetDeliveryErrorCode() => this.m_deliveryErrorCode;
        public void SetDeliveryErrorCode(int value) => this.m_deliveryErrorCode = value;

        public long GetValue240() => this.m_value240;
        public void SetValue240(long value) => this.m_value240 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value248 = this.m_stream.ReadVInt();
            this.m_deliveryErrorCode = this.m_stream.ReadVInt();
            this.m_value240 = this.m_stream.ReadVLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value248);
            this.m_stream.WriteVInt(this.m_deliveryErrorCode);
            this.m_stream.WriteVLong(this.m_value240);
        }
    }
}
