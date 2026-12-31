namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class LogicDeviceLinkDoneMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26172;

        private string m_passToken = string.Empty;
        private LogicLong m_accountId = new LogicLong();

        public LogicDeviceLinkDoneMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 1;

        public string GetPassToken() => this.m_passToken;

        public void SetPassToken(string value) => this.m_passToken = value;

        public LogicLong GetAccountId() => this.m_accountId;

        public void SetAccountId(LogicLong value) => this.m_accountId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_passToken = this.m_stream.ReadStringReference(900000) ?? string.Empty;
            this.m_accountId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_passToken);
            this.m_stream.WriteLong(this.m_accountId);
        }
    }
}
