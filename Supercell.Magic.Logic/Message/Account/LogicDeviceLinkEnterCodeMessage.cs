namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkEnterCodeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19400;

        private string m_code = string.Empty;

        public LogicDeviceLinkEnterCodeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetCode() => this.m_code;
        public void SetCode(string value) => this.m_code = value;

        public override void Decode()
        {
            base.Decode();
            int codeLength = (LogicDataTables.GetTable(LogicDataType.GLOBAL)?.GetDataByName("DEVICE_LINK_CODE_LENGTH", null) as LogicGlobalData)?.GetNumberValue() ?? 12;
            this.m_code = this.m_stream.ReadStringReference(codeLength);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_code ?? string.Empty);
        }
    }
}
