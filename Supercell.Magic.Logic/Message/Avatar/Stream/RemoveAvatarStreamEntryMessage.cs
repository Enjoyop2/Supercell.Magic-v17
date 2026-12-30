using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class RemoveAvatarStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16580;

		private LogicLong m_streamEntryId;
		private AvatarStreamEntryType m_streamEntryType;

		public RemoveAvatarStreamEntryMessage() : this(0)
		{
			// RemoveAvatarStreamEntryMessage.
		}

		public RemoveAvatarStreamEntryMessage(short messageVersion) : base(messageVersion)
		{
			m_streamEntryType = AvatarStreamEntryType.ALLIANCE_INVITATION;
		}

		public override void Decode()
		{
			base.Decode();

			m_streamEntryId = m_stream.ReadLong();
			m_streamEntryType = (AvatarStreamEntryType)m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_streamEntryId);
			m_stream.WriteInt((int)m_streamEntryType);
		}

		public override short GetMessageType()
		{
			return RemoveAvatarStreamEntryMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEntryId = null;
			m_streamEntryType = AvatarStreamEntryType.ALLIANCE_INVITATION;
		}

		public LogicLong GetStreamEntryId()
		{
			return m_streamEntryId;
		}

		public void SetStreamEntryId(LogicLong value)
		{
			m_streamEntryId = value;
		}

		public AvatarStreamEntryType GetStreamEntryType()
		{
			return m_streamEntryType;
		}

		public void SetStreamEntryType(AvatarStreamEntryType value)
		{
			m_streamEntryType = value;
		}
	}
}