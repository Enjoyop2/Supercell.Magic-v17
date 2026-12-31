namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public sealed class VisitHomeFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25357;

        private int m_errorCode;

        public VisitHomeFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public int GetErrorCode() => this.m_errorCode;

        public void SetErrorCode(int value) => this.m_errorCode = value;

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
    }
}
