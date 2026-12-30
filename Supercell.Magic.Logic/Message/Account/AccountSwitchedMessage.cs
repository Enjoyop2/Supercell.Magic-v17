using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class AccountSwitchedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 18392;

		private LogicLong m_switchedToAccountId;
		private bool b_deleteOldAccount;
		private bool b_moveOpenIdIfPossible;
		private string s_value160;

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
			b_deleteOldAccount = m_stream.ReadBoolean();
			b_moveOpenIdIfPossible = m_stream.ReadBoolean();
			s_value160 = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_switchedToAccountId ?? new LogicLong());
			m_stream.WriteBoolean(b_deleteOldAccount);
			m_stream.WriteBoolean(b_moveOpenIdIfPossible);
			m_stream.WriteString(s_value160);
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
			b_deleteOldAccount = false;
			b_moveOpenIdIfPossible = false;
			s_value160 = null;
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
			return b_deleteOldAccount;
		}

		public void SetDeleteOldAccount(bool value)
		{
			b_deleteOldAccount = value;
		}

		public bool GetMoveOpenIdIfPossible()
		{
			return b_moveOpenIdIfPossible;
		}

		public void SetMoveOpenIdIfPossible(bool value)
		{
			b_moveOpenIdIfPossible = value;
		}
	}
}