using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class ReportUserMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12289;

		private int m_value144;
		private LogicLong m_reportedAvatarId;
		private int m_value160;

		public ReportUserMessage() : this(0)
		{
			// ReportUserMessage.
		}

		public ReportUserMessage(short messageVersion) : base(messageVersion)
		{
			m_value160 = -1;
		}

		public override void Decode()
		{
			base.Decode();

			m_value144 = m_stream.ReadInt();
			m_reportedAvatarId = m_stream.ReadLong();

			if (!m_stream.IsAtEnd())
			{
				m_value160 = m_stream.ReadInt();
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_value144);
			m_stream.WriteLong(m_reportedAvatarId ?? new LogicLong());
			m_stream.WriteInt(m_value160);
		}

		public override short GetMessageType()
		{
			return ReportUserMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value144 = 0;
			m_reportedAvatarId = null;
			m_value160 = -1;
		}

		public LogicLong RemoveReportedAvatarId()
		{
			LogicLong tmp = m_reportedAvatarId;
			m_reportedAvatarId = null;
			return tmp;
		}

		public void SetReportedAvatarId(LogicLong value)
		{
			m_reportedAvatarId = value;
		}
	}
}