namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Message;

    public sealed class AddFriendFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20302;

        private int m_errorCode;

        public AddFriendFailedMessage() : base(0) { }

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

        public override int GetServiceNodeType() => 1;

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;
    }
}
