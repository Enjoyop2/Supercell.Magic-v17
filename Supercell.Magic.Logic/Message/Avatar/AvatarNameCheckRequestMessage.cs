using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AvatarNameCheckRequestMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17173;

		private string s_name;

		public AvatarNameCheckRequestMessage() : this(0)
		{
			// AvatarNameCheckRequestMessage.
		}

		public AvatarNameCheckRequestMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarNameCheckRequestMessage.
		}

		public override void Decode()
		{
			base.Decode();
			s_name = m_stream.ReadString(900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteString(s_name);
		}

		public override short GetMessageType()
		{
			return AvatarNameCheckRequestMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			s_name = null;
		}

		public string GetName()
		{
			return s_name;
		}

		public void SetName(string value)
		{
			s_name = value;
		}
	}
}