namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkErrorMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28627;

        private bool m_value144;
        private int m_errorCode;

        public LogicDeviceLinkErrorMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public bool GetValue144() => this.m_value144;

        public void SetValue144(bool value) => this.m_value144 = value;

        public int GetErrorCode() => this.m_errorCode;

        public void SetErrorCode(int value) => this.m_errorCode = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
            this.m_errorCode = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
            this.m_stream.WriteInt(this.m_errorCode);
        }
    }
}
