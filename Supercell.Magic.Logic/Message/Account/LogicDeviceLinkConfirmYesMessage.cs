namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkConfirmYesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10900;

        private string m_code = string.Empty;
        private string m_passToken = string.Empty;
        private string m_newDeviceName = string.Empty;
        private LogicLong m_accountId = new LogicLong();

        public LogicDeviceLinkConfirmYesMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetCode() => this.m_code;
        public void SetCode(string value) => this.m_code = value;

        public string GetPassToken() => this.m_passToken;
        public void SetPassToken(string value) => this.m_passToken = value;

        public string GetNewDeviceName() => this.m_newDeviceName;
        public void SetNewDeviceName(string value) => this.m_newDeviceName = value;

        public LogicLong GetAccountId() => this.m_accountId;
        public void SetAccountId(LogicLong value) => this.m_accountId = value;

        public override void Decode()
        {
            base.Decode();
            int codeLength = (LogicDataTables.GetTable(LogicDataType.GLOBAL)?.GetDataByName("DEVICE_LINK_CODE_LENGTH", null) as LogicGlobalData)?.GetNumberValue() ?? 12;
            this.m_code = this.m_stream.ReadStringReference(codeLength);
            this.m_passToken = this.m_stream.ReadStringReference(900000);
            this.m_newDeviceName = this.m_stream.ReadStringReference(900000);
            this.m_accountId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_code ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_passToken ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_newDeviceName ?? string.Empty);
            this.m_stream.WriteLong(this.m_accountId);
        }
    }
}
