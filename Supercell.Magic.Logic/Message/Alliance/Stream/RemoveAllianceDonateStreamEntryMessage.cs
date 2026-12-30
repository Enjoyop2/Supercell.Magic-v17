using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	/// <summary>The player removes their own request for troops.</summary>
	public class RemoveAllianceDonateStreamEntryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17832;

		private LogicLong m_streamEntryId;

		public RemoveAllianceDonateStreamEntryMessage() : this(0)
		{
			// RemoveAllianceDonateStreamEntryMessage.
		}

		public RemoveAllianceDonateStreamEntryMessage(short messageVersion) : base(messageVersion)
		{
			// RemoveAllianceDonateStreamEntryMessage.
		}

		public override void Decode()
		{
			// v17.360.13 RemoveAllianceDonateStreamEntryMessage::decode (0x100C611C0)
			base.Decode();

			m_streamEntryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			// v17.360.13 RemoveAllianceDonateStreamEntryMessage::encode (0x100C61168)
			base.Encode();

			m_stream.WriteBoolean(m_streamEntryId != null);

			if (m_streamEntryId != null)
			{
				m_stream.WriteLong(m_streamEntryId);
			}
		}

		public override short GetMessageType()
		{
			return RemoveAllianceDonateStreamEntryMessage.MESSAGE_TYPE;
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