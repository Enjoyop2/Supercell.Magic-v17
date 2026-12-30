using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Facebook
{
	public class BindFacebookAccountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17135;

		private bool m_force;
		private string m_facebookId;
		private string m_authentificationToken;

		public BindFacebookAccountMessage() : this(0)
		{
			// BindFacebookAccountMessage.
		}

		public BindFacebookAccountMessage(short messageVersion) : base(messageVersion)
		{
			// BindFacebookAccountMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_force = m_stream.ReadBoolean();
			m_facebookId = m_stream.ReadString(900000);
			m_authentificationToken = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(m_force);
			m_stream.WriteString(m_facebookId);
			m_stream.WriteString(m_authentificationToken);
		}

		public override short GetMessageType()
		{
			return BindFacebookAccountMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_force = false;
			m_facebookId = null;
			m_authentificationToken = null;
		}

		public bool GetForce()
		{
			return m_force;
		}

		public void SetForce(bool value)
		{
			m_force = value;
		}

		public string RemoveFacebookId()
		{
			string tmp = m_facebookId;
			m_facebookId = null;
			return tmp;
		}

		public void SetFacebookId(string value)
		{
			m_facebookId = value;
		}

		public string RemoveAuthentificationToken()
		{
			string tmp = m_authentificationToken;
			m_authentificationToken = null;
			return tmp;
		}

		public void SetAuthentificationToken(string value)
		{
			m_authentificationToken = value;
		}
	}
}