using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	/// <summary>A member of the clan took a reaction back.</summary>
	public class ReactionToAllianceStreamEntryRemovedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25040;

		private LogicLong m_streamEntryId;
		private LogicLong m_avatarId;

		public ReactionToAllianceStreamEntryRemovedMessage() : this(0)
		{
			// ReactionToAllianceStreamEntryRemovedMessage.
		}

		public ReactionToAllianceStreamEntryRemovedMessage(short messageVersion) : base(messageVersion)
		{
			// ReactionToAllianceStreamEntryRemovedMessage.
		}

		public override void Decode()
		{
			// v17.360.13 ReactionToAllianceStreamEntryRemovedMessage::decode (0x100CA011C)
			base.Decode();

			m_avatarId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			// v17.360.13 ReactionToAllianceStreamEntryRemovedMessage::encode (0x100CA0098)
			base.Encode();

			m_stream.WriteBoolean(m_avatarId != null);

			if (m_avatarId != null)
			{
				m_stream.WriteLong(m_avatarId);
			}

			m_stream.WriteBoolean(m_streamEntryId != null);

			if (m_streamEntryId != null)
			{
				m_stream.WriteLong(m_streamEntryId);
			}
		}

		public override short GetMessageType()
		{
			return ReactionToAllianceStreamEntryRemovedMessage.MESSAGE_TYPE;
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
	}
}