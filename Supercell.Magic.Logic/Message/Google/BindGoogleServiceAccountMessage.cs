using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Google
{
	public class BindGoogleServiceAccountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12524;

		private bool b_force;
		private string s_googleServiceId;
		private string s_accessToken;

		public BindGoogleServiceAccountMessage() : this(0)
		{
			// BindGoogleServiceAccountMessage.
		}

		public BindGoogleServiceAccountMessage(short messageVersion) : base(messageVersion)
		{
			// BindGoogleServiceAccountMessage.
		}

		public override void Decode()
		{
			base.Decode();

			b_force = m_stream.ReadBoolean();
			s_googleServiceId = m_stream.ReadString(900000);
			s_accessToken = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(b_force);
			m_stream.WriteString(s_googleServiceId);
			m_stream.WriteString(s_accessToken);
		}

		public override short GetMessageType()
		{
			return BindGoogleServiceAccountMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			b_force = false;
			s_googleServiceId = null;
			s_accessToken = null;
		}

		public bool GetForce()
		{
			return b_force;
		}

		public void SetForce(bool value)
		{
			b_force = value;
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

		public string RemoveAccessToken()
		{
			string tmp = s_accessToken;
			s_accessToken = null;
			return tmp;
		}

		public void SetAccessToken(string value)
		{
			s_accessToken = value;
		}
	}
}