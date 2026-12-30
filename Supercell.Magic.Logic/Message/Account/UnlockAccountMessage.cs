using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class UnlockAccountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16123;

		private LogicLong m_accountId;
		private string m_passToken;
		private string m_unlockCode;
		private string m_supercellIDToken;

		public UnlockAccountMessage() : this(0)
		{
			// UnlockAccountMessage.
		}

		public UnlockAccountMessage(short messageVersion) : base(messageVersion)
		{
			// UnlockAccountMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_accountId = m_stream.ReadLong();
			m_passToken = m_stream.ReadString(900000);
			m_unlockCode = m_stream.ReadString(900000);
			m_supercellIDToken = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_accountId);
			m_stream.WriteString(m_passToken);
			m_stream.WriteString(m_unlockCode);
			m_stream.WriteString(m_supercellIDToken);
		}

		public override short GetMessageType()
		{
			return UnlockAccountMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_accountId = null;
			m_passToken = null;
			m_unlockCode = null;
			m_supercellIDToken = null;
		}

		public LogicLong GetAccountId()
		{
			return m_accountId;
		}

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
		}

		public string GetPassToken()
		{
			return m_passToken;
		}

		public void SetPassToken(string value)
		{
			m_passToken = value;
		}

		public string GetUnlockCode()
		{
			return m_unlockCode;
		}

		public void SetUnlockCode(string value)
		{
			m_unlockCode = value;
		}

		public string GetSupercellIDToken()
		{
			return m_supercellIDToken;
		}

		public void SetSupercellIDToken(string value)
		{
			m_supercellIDToken = value;
		}
	}
}