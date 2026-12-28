namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class AccountSwitchedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18392;

        private LogicLong m_switchedToAccountId;
        private bool m_deleteOldAccount;
        private bool m_moveOpenIdIfPossible;
        private string m_value160;

        public AccountSwitchedMessage() : this(0)
        {
            // AccountSwitchedMessage.
        }

        public AccountSwitchedMessage(short messageVersion) : base(messageVersion)
        {
            // AccountSwitchedMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_switchedToAccountId = this.m_stream.ReadLong();
            this.m_deleteOldAccount = this.m_stream.ReadBoolean();
            this.m_moveOpenIdIfPossible = this.m_stream.ReadBoolean();
            this.m_value160 = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_switchedToAccountId ?? new LogicLong());
            this.m_stream.WriteBoolean(this.m_deleteOldAccount);
            this.m_stream.WriteBoolean(this.m_moveOpenIdIfPossible);
            this.m_stream.WriteString(this.m_value160);
        }

        public override short GetMessageType()
        {
            return AccountSwitchedMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_switchedToAccountId = null;
            this.m_deleteOldAccount = false;
            this.m_moveOpenIdIfPossible = false;
            this.m_value160 = null;
        }

        public LogicLong RemoveSwitchedToAccountId()
        {
            LogicLong tmp = this.m_switchedToAccountId;
            this.m_switchedToAccountId = null;
            return tmp;
        }

        public void SetSwitchedToAccountId(LogicLong value)
        {
            this.m_switchedToAccountId = value;
        }

        public bool GetDeleteOldAccount()
        {
            return this.m_deleteOldAccount;
        }

        public void SetDeleteOldAccount(bool value)
        {
            this.m_deleteOldAccount = value;
        }

        public bool GetMoveOpenIdIfPossible()
        {
            return this.m_moveOpenIdIfPossible;
        }

        public void SetMoveOpenIdIfPossible(bool value)
        {
            this.m_moveOpenIdIfPossible = value;
        }
    }
}