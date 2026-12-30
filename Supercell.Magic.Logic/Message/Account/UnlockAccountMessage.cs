using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class UnlockAccountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16123;

		private string
			s_passToken,
			s_unlockCode,
			s_supercellIDToken;

		private LogicLong m_accountId;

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
			s_passToken = m_stream.ReadString(900000);
			s_unlockCode = m_stream.ReadString(900000);
			s_supercellIDToken = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_accountId);
			m_stream.WriteString(s_passToken);
			m_stream.WriteString(s_unlockCode);
			m_stream.WriteString(s_supercellIDToken);
		}

		public override short GetMessageType() =>
			UnlockAccountMessage.MESSAGE_TYPE;

		public override int GetServiceNodeType() =>
			1;

		public override void Destruct()
		{
			base.Destruct();

			m_accountId = null;
			s_passToken = null;
			s_unlockCode = null;
			s_supercellIDToken = null;
		}

		public LogicLong GetAccountId() =>
			m_accountId;

		public void SetAccountId(LogicLong value)
		{
			m_accountId = value;
		}

		public string GetPassToken() =>
			s_passToken;

		public void SetPassToken(string value)
		{
			s_passToken = value;
		}

		public string GetUnlockCode() =>
			s_unlockCode;

		public void SetUnlockCode(string value)
		{
			s_unlockCode = value;
		}

		public string GetSupercellIDToken() =>
			s_supercellIDToken;

		public void SetSupercellIDToken(string value)
		{
			s_supercellIDToken = value;
		}
	}
}