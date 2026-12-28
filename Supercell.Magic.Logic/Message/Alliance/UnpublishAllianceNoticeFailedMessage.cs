namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    // v17.360.13 0x100CBE5D0 / 0x100CBE600
    public sealed class UnpublishAllianceNoticeFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29668;
        private int m_errorCode;

        public UnpublishAllianceNoticeFailedMessage() : this(0) { }
        public UnpublishAllianceNoticeFailedMessage(short messageVersion) : base(messageVersion) { }

        public override void Decode()
        {
            base.Decode();
            this.m_errorCode = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_errorCode);
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;

        public override void Destruct()
        {
            base.Destruct();
            this.m_errorCode = 0;
        }

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;
    }
}
