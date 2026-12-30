using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Facebook
{
	public class BindFacebookAccountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17135;

		private bool b_force;
		private string s_facebookId;
		private string s_authentificationToken;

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

			b_force = m_stream.ReadBoolean();
			s_facebookId = m_stream.ReadString(900000);
			s_authentificationToken = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(b_force);
			m_stream.WriteString(s_facebookId);
			m_stream.WriteString(s_authentificationToken);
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

			b_force = false;
			s_facebookId = null;
			s_authentificationToken = null;
		}

		public bool GetForce()
		{
			return b_force;
		}

		public void SetForce(bool value)
		{
			b_force = value;
		}

		public string RemoveFacebookId()
		{
			string tmp = s_facebookId;
			s_facebookId = null;
			return tmp;
		}

		public void SetFacebookId(string value)
		{
			s_facebookId = value;
		}

		public string RemoveAuthentificationToken()
		{
			string tmp = s_authentificationToken;
			s_authentificationToken = null;
			return tmp;
		}

		public void SetAuthentificationToken(string value)
		{
			s_authentificationToken = value;
		}
	}
}