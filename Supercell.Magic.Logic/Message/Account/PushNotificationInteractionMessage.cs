namespace Supercell.Magic.Logic.Message.Account
{
    public sealed class PushNotificationInteractionMessage : BasePushNotificationMessage
    {
        public const int MESSAGE_TYPE = 38103;

        private int m_value240;

        public PushNotificationInteractionMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetValue240() => this.m_value240;
        public void SetValue240(int value) => this.m_value240 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value240 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value240);
        }
    }
}
