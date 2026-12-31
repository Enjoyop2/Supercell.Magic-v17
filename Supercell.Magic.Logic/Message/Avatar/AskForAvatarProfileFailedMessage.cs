namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForAvatarProfileFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28072;

        private int m_errorCode;
        private LogicLong m_failedId = new LogicLong();

        public AskForAvatarProfileFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetErrorCode() => this.m_errorCode;

        public void SetErrorCode(int value) => this.m_errorCode = value;

        public LogicLong GetFailedId() => this.m_failedId;

        public void SetFailedId(LogicLong value) => this.m_failedId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_errorCode = this.m_stream.ReadInt();
            this.m_failedId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_errorCode);
            this.m_stream.WriteLong(this.m_failedId);
        }
    }
}
