using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	/// <summary>A member of the clan reacted to a message of the chat.</summary>
	public class ReactionToAllianceStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20873;

		private LogicLong m_streamEntryId;
		private LogicLong m_avatarId;
		private int i_reactionType;

		public ReactionToAllianceStreamEntryMessage() : this(0)
		{
			// ReactionToAllianceStreamEntryMessage.
		}

		public ReactionToAllianceStreamEntryMessage(short messageVersion) : base(messageVersion)
		{
			// ReactionToAllianceStreamEntryMessage.
		}

		public override void Decode()
		{
			// v17.360.13 ReactionToAllianceStreamEntryMessage::decode (0x100C9F0E4)
			base.Decode();

			i_reactionType = m_stream.ReadVInt();
			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_avatarId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			// v17.360.13 ReactionToAllianceStreamEntryMessage::encode (0x100C9F04C)
			base.Encode();

			m_stream.WriteVInt(i_reactionType);

			m_stream.WriteBoolean(m_streamEntryId != null);

			if (m_streamEntryId != null)
			{
				m_stream.WriteLong(m_streamEntryId);
			}

			m_stream.WriteBoolean(m_avatarId != null);

			if (m_avatarId != null)
			{
				m_stream.WriteLong(m_avatarId);
			}
		}

		public override short GetMessageType()
		{
			return ReactionToAllianceStreamEntryMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEntryId = null;
			m_avatarId = null;
		}

		public LogicLong GetStreamEntryId()
		{
			return m_streamEntryId;
		}

		public void SetStreamEntryId(LogicLong value)
		{
			m_streamEntryId = value;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public int GetReactionType()
		{
			return i_reactionType;
		}

		public void SetReactionType(int value)
		{
			i_reactionType = value;
		}
	}
}