using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class RespondToAllianceJoinRequestMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 14161;

		private LogicLong m_streamId;
		private bool m_accepted;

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
			m_accepted = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_streamId);
			m_stream.WriteBoolean(m_accepted);
		}

		public override short GetMessageType()
		{
			return RespondToAllianceJoinRequestMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamId = null;
			m_accepted = false;
		}

		public LogicLong GetStreamId()
		{
			return m_streamId;
		}

		public void SetStreamId(LogicLong value)
		{
			m_streamId = value;
		}

		public bool IsAccepted()
		{
			return m_accepted;
		}

		public void SetAccepted(bool value)
		{
			m_accepted = value;
		}
	}
}