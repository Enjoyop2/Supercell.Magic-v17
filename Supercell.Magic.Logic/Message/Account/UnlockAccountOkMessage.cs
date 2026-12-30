using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class UnlockAccountOkMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25874;

		private LogicLong m_accountId;
		private string s_passToken;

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

			m_accountId = m_stream.ReadLong();
			s_passToken = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_accountId);
			m_stream.WriteString(s_passToken);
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

			m_accountId = null;
			s_passToken = null;
		}

		public LogicLong RemoveAccountId()
		{
			LogicLong tmp = m_accountId;
			m_accountId = null;
			return tmp;
		}

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
		}

		public string RemovePassToken()
		{
			string tmp = s_passToken;
			s_passToken = null;
			return tmp;
		}

		public void SetPassToken(string value)
		{
			s_passToken = value;
		}
	}
}