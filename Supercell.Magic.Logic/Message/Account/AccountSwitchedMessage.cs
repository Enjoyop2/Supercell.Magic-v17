using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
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

			m_switchedToAccountId = m_stream.ReadLong();
			m_deleteOldAccount = m_stream.ReadBoolean();
			m_moveOpenIdIfPossible = m_stream.ReadBoolean();
			m_value160 = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_switchedToAccountId ?? new LogicLong());
			m_stream.WriteBoolean(m_deleteOldAccount);
			m_stream.WriteBoolean(m_moveOpenIdIfPossible);
			m_stream.WriteString(m_value160);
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

			m_switchedToAccountId = null;
			m_deleteOldAccount = false;
			m_moveOpenIdIfPossible = false;
			m_value160 = null;
		}

		public LogicLong RemoveSwitchedToAccountId()
		{
			LogicLong tmp = m_switchedToAccountId;
			m_switchedToAccountId = null;
			return tmp;
		}

		public void SetSwitchedToAccountId(LogicLong value)
		{
			m_switchedToAccountId = value;
		}

		public bool GetDeleteOldAccount()
		{
			return m_deleteOldAccount;
		}

		public void SetDeleteOldAccount(bool value)
		{
			m_deleteOldAccount = value;
		}

		public bool GetMoveOpenIdIfPossible()
		{
			return m_moveOpenIdIfPossible;
		}

		public void SetMoveOpenIdIfPossible(bool value)
		{
			m_moveOpenIdIfPossible = value;
		}
	}
}