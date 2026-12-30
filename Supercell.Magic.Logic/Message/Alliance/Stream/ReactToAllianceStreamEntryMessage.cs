using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	/// <summary>The player taps a reaction to a message of the clan chat.</summary>
	public class ReactToAllianceStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13904;

		private LogicLong m_streamEntryId;
		private int m_reactionType;

		public ReactToAllianceStreamEntryMessage() : this(0)
		{
			// ReactToAllianceStreamEntryMessage.
		}

		public ReactToAllianceStreamEntryMessage(short messageVersion) : base(messageVersion)
		{
			// ReactToAllianceStreamEntryMessage.
		}

		public override void Decode()
		{
			// v17.360.13 ReactToAllianceStreamEntryMessage::decode (0x100C9E09C)
			base.Decode();

			m_reactionType = m_stream.ReadVInt();
			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			// v17.360.13 ReactToAllianceStreamEntryMessage::encode (0x100C9E030)
			base.Encode();

			m_stream.WriteVInt(m_reactionType);

			m_stream.WriteBoolean(m_streamEntryId != null);

			if (m_streamEntryId != null)
			{
				m_stream.WriteLong(m_streamEntryId);
			}
		}

		public override short GetMessageType()
		{
			return ReactToAllianceStreamEntryMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEntryId = null;
		}

		public void SetStreamEntryId(LogicLong value)
		{
			m_streamEntryId = value;
		}

		public void SetReactionType(int value)
		{
			m_reactionType = value;
		}
	}
}