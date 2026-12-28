namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class UnlockAccountOkMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25874;

        private LogicLong m_accountId;
        private string m_passToken;

        public UnlockAccountOkMessage() : this(0)
        {
            // UnlockAccountOkMessage.
        }

        public UnlockAccountOkMessage(short messageVersion) : base(messageVersion)
        {
            // UnlockAccountOkMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_accountId = this.m_stream.ReadLong();
            this.m_passToken = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_accountId);
            this.m_stream.WriteString(this.m_passToken);
        }

        public override short GetMessageType()
        {
            return UnlockAccountOkMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_accountId = null;
            this.m_passToken = null;
        }

        public LogicLong RemoveAccountId()
        {
            LogicLong tmp = this.m_accountId;
            this.m_accountId = null;
            return tmp;
        }

        public void SetAccountId(LogicLong value)
        {
            this.m_accountId = value;
        }

        public string RemovePassToken()
        {
            string tmp = this.m_passToken;
            this.m_passToken = null;
            return tmp;
        }

        public void SetPassToken(string value)
        {
            this.m_passToken = value;
        }
    }
}