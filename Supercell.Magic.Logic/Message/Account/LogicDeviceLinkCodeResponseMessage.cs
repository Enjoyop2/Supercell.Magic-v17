namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkCodeResponseMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26442;

        private string m_code = string.Empty;
        private int m_errorCode;
        private int m_codeValidSeconds;

        public LogicDeviceLinkCodeResponseMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetCode() => this.m_code;
        public void SetCode(string value) => this.m_code = value;

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;

        public int GetCodeValidSeconds() => this.m_codeValidSeconds;
        public void SetCodeValidSeconds(int value) => this.m_codeValidSeconds = value;

        public override void Decode()
        {
            base.Decode();
            int codeLength = (LogicDataTables.GetTable(LogicDataType.GLOBAL)?.GetDataByName("DEVICE_LINK_CODE_LENGTH", null) as LogicGlobalData)?.GetNumberValue() ?? 12;
            this.m_code = this.m_stream.ReadStringReference(codeLength);
            this.m_errorCode = this.m_stream.ReadInt();
            this.m_codeValidSeconds = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_code ?? string.Empty);
            this.m_stream.WriteInt(this.m_errorCode);
            this.m_stream.WriteInt(this.m_codeValidSeconds);
        }
    }
}
