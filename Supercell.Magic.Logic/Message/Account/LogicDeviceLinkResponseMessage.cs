namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkResponseMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21730;

        private string m_code = string.Empty;
        private string m_villageName = string.Empty;
        private int m_villageLevel;
        private int m_expLevel;
        private int m_errorCode;
        private string m_passToken = string.Empty;
        private LogicLong m_accountId = new LogicLong();

        public LogicDeviceLinkResponseMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetCode() => this.m_code;
        public void SetCode(string value) => this.m_code = value;

        public string GetVillageName() => this.m_villageName;
        public void SetVillageName(string value) => this.m_villageName = value;

        public int GetVillageLevel() => this.m_villageLevel;
        public void SetVillageLevel(int value) => this.m_villageLevel = value;

        public int GetExpLevel() => this.m_expLevel;
        public void SetExpLevel(int value) => this.m_expLevel = value;

        public int GetErrorCode() => this.m_errorCode;
        public void SetErrorCode(int value) => this.m_errorCode = value;

        public string GetPassToken() => this.m_passToken;
        public void SetPassToken(string value) => this.m_passToken = value;

        public LogicLong GetAccountId() => this.m_accountId;
        public void SetAccountId(LogicLong value) => this.m_accountId = value;

        public override void Decode()
        {
            base.Decode();
            int codeLength = (LogicDataTables.GetTable(LogicDataType.GLOBAL)?.GetDataByName("DEVICE_LINK_CODE_LENGTH", null) as LogicGlobalData)?.GetNumberValue() ?? 12;
            this.m_code = this.m_stream.ReadStringReference(codeLength);
            this.m_villageName = this.m_stream.ReadStringReference(900000);
            this.m_villageLevel = this.m_stream.ReadInt();
            this.m_expLevel = this.m_stream.ReadInt();
            this.m_errorCode = this.m_stream.ReadInt();
            this.m_passToken = this.m_stream.ReadStringReference(900000);
            this.m_accountId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_code ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_villageName ?? string.Empty);
            this.m_stream.WriteInt(this.m_villageLevel);
            this.m_stream.WriteInt(this.m_expLevel);
            this.m_stream.WriteInt(this.m_errorCode);
            this.m_stream.WriteStringReference(this.m_passToken ?? string.Empty);
            this.m_stream.WriteLong(this.m_accountId);
        }
    }
}
