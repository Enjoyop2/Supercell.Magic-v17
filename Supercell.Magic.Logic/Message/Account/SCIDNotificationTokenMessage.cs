namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class SCIDNotificationTokenMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29900;

        private byte[] m_notificationToken;

        public SCIDNotificationTokenMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public byte[] GetNotificationToken() => this.m_notificationToken;

        public void SetNotificationToken(byte[] value) => this.m_notificationToken = value;

        public override void Decode()
        {
            base.Decode();
            this.m_notificationToken = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBytes(this.m_notificationToken, this.m_notificationToken?.Length ?? -1);
        }
    }
}
