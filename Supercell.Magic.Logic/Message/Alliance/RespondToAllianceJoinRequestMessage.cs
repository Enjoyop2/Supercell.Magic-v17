using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class RespondToAllianceJoinRequestMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14161;

		private bool b_accepted;

		private LogicLong m_streamId;

		public RespondToAllianceJoinRequestMessage() : this(0)
		{
			// RespondToAllianceJoinRequestMessage.
		}

		public RespondToAllianceJoinRequestMessage(short messageVersion) : base(messageVersion)
		{
			// RespondToAllianceJoinRequestMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_streamId = m_stream.ReadLong();
			b_accepted = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_streamId);
			m_stream.WriteBoolean(b_accepted);
		}

		public override short GetMessageType() =>
			RespondToAllianceJoinRequestMessage.MESSAGE_TYPE;

		public override int GetServiceNodeType() =>
			11;

		public override void Destruct()
		{
			base.Destruct();

			m_streamId = null;
			b_accepted = false;
		}

		public LogicLong GetStreamId() =>
			m_streamId;

		public void SetStreamId(LogicLong value)
		{
			m_streamId = value;
		}

		public bool IsAccepted() =>
			b_accepted;

		public void SetAccepted(bool value)
		{
			b_accepted = value;
		}
	}
}