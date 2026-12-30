using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CB9774 / 0x100CB97CC
	public sealed class ReportAllianceNoticeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10846;

		private LogicLong m_reportedAllianceId;

		public ReportAllianceNoticeMessage() : this(0) { }
		public ReportAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

		public override void Decode()
		{
			base.Decode();
			m_reportedAllianceId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_reportedAllianceId != null);
			if (m_reportedAllianceId != null)
				m_stream.WriteLong(m_reportedAllianceId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;

		public override void Destruct()
		{
			base.Destruct();
			m_reportedAllianceId = null;
		}

		public LogicLong GetReportedAllianceId() => m_reportedAllianceId;
		public void SetReportedAllianceId(LogicLong value) => m_reportedAllianceId = value;
	}
}