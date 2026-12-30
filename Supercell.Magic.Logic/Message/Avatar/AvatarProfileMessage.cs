using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AvatarProfileMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26443;

		private AvatarProfileFullEntry m_avatarProfileFullEntry;

		public AvatarProfileMessage() : this(0)
		{
			// AvatarProfileMessage.
		}

		public AvatarProfileMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarProfileMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_avatarProfileFullEntry = new AvatarProfileFullEntry();
			m_avatarProfileFullEntry.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_avatarProfileFullEntry.Encode(m_stream);
		}

		public override short GetMessageType()
		{
			return AvatarProfileMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_avatarProfileFullEntry = null;
		}

		public AvatarProfileFullEntry RemoveAvatarProfileFullEntry()
		{
			AvatarProfileFullEntry tmp = m_avatarProfileFullEntry;
			m_avatarProfileFullEntry = null;
			return tmp;
		}

		public void SetAvatarProfileFullEntry(AvatarProfileFullEntry value)
		{
			m_avatarProfileFullEntry = value;
		}
	}
}