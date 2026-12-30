using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Google
{
	public class GoogleServiceAccountAlreadyBoundMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23494;

		private string s_googleServiceId;
		private LogicLong m_accountId;
		private string s_passToken;
		private bool b_value176;
		private LogicClientAvatar m_avatar;

		public GoogleServiceAccountAlreadyBoundMessage() : this(0)
		{
			// GoogleServiceAccountAlreadyBoundMessage.
		}

		public GoogleServiceAccountAlreadyBoundMessage(short messageVersion) : base(messageVersion)
		{
			// GoogleServiceAccountAlreadyBoundMessage.
		}

		public override void Decode()
		{
			base.Decode();

			s_googleServiceId = m_stream.ReadString(900000);

			if (m_stream.ReadBoolean())
			{
				m_accountId = m_stream.ReadLong();
			}

			s_passToken = m_stream.ReadString(900000);
			b_value176 = m_stream.ReadBoolean();

			m_avatar = new LogicClientAvatar();
			m_avatar.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(s_googleServiceId);

			if (m_accountId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_accountId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			m_stream.WriteString(s_passToken);
			m_stream.WriteBoolean(b_value176);
			m_avatar.Encode(m_stream);
		}

		public override short GetMessageType()
		{
			return GoogleServiceAccountAlreadyBoundMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			s_googleServiceId = null;
			m_accountId = null;
			s_passToken = null;
			b_value176 = false;
			m_avatar = null;
		}

		public string RemoveGoogleServiceId()
		{
			string tmp = s_googleServiceId;
			s_googleServiceId = null;
			return tmp;
		}

		public void SetGoogleServiceId(string value)
		{
			s_googleServiceId = value;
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

		public LogicClientAvatar RemoveLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_avatar;
			m_avatar = null;
			return tmp;
		}

		public void SetAvatar(LogicClientAvatar value)
		{
			m_avatar = value;
		}
	}
}