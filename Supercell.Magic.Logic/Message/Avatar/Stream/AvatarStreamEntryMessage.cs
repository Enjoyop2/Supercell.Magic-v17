using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AvatarStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26659;

		private AvatarStreamEntry m_streamEntry;

		public AvatarStreamEntryMessage() : this(0)
		{
			// AvatarStreamEntryMessage.
		}

		public AvatarStreamEntryMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarStreamEntryMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_streamEntry = AvatarStreamEntryFactory.CreateStreamEntryByType((AvatarStreamEntryType)m_stream.ReadInt());
			m_streamEntry.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt((int)m_streamEntry.GetStreamEntryType());
			m_streamEntry.Encode(m_stream);
		}

		public override short GetMessageType()
		{
			return AvatarStreamEntryMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEntry = null;
		}

		public AvatarStreamEntry RemoveStreamEntry()
		{
			AvatarStreamEntry tmp = m_streamEntry;
			m_streamEntry = null;
			return tmp;
		}

		public void SetStreamEntry(AvatarStreamEntry value)
		{
			m_streamEntry = value;
		}
	}
}