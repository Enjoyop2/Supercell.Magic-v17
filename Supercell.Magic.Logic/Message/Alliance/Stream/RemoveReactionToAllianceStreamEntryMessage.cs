using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	/// <summary>The player takes a reaction back.</summary>
	public class RemoveReactionToAllianceStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11672;

		private LogicLong m_streamEntryId;

		public RemoveReactionToAllianceStreamEntryMessage() : this(0)
		{
			// RemoveReactionToAllianceStreamEntryMessage.
		}

		public RemoveReactionToAllianceStreamEntryMessage(short messageVersion) : base(messageVersion)
		{
			// RemoveReactionToAllianceStreamEntryMessage.
		}

		public override void Decode()
		{
			// v17.360.13 RemoveReactionToAllianceStreamEntryMessage::decode (0x100CA20DC)
			base.Decode();

			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			// v17.360.13 RemoveReactionToAllianceStreamEntryMessage::encode (0x100CA2084)
			base.Encode();

			m_stream.WriteBoolean(m_streamEntryId != null);

			if (m_streamEntryId != null)
			{
				m_stream.WriteLong(m_streamEntryId);
			}
		}

		public override short GetMessageType()
		{
			return RemoveReactionToAllianceStreamEntryMessage.MESSAGE_TYPE;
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
	}
}