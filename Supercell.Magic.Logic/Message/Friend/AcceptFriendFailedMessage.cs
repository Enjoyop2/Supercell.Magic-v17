namespace Supercell.Magic.Logic.Message.Friend
{
    public sealed class AcceptFriendFailedMessage : FriendAvatarBaseMessage
    {
        public const int MESSAGE_TYPE = 22425;

        private int m_errorCode;

        public override void Decode()
        {
            base.Decode();
            this.m_errorCode = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_errorCode);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;
    }
}
