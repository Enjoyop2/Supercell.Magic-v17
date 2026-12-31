namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ReportAllianceNoticeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17043;
        private LogicLong m_reportedAllianceId;

        public ReportAllianceNoticeMessage() : this(0) { }
        public ReportAllianceNoticeMessage(short messageVersion) : base(messageVersion) { }

        public override void Decode()
        {
            base.Decode();
            this.m_reportedAllianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_reportedAllianceId != null);
            if (this.m_reportedAllianceId != null)
                this.m_stream.WriteLong(this.m_reportedAllianceId);
        }

        public override int GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;

        public override void Destruct()
        {
            base.Destruct();
            this.m_reportedAllianceId = null;
        }

        public LogicLong GetReportedAllianceId() => this.m_reportedAllianceId;
        public void SetReportedAllianceId(LogicLong value) => this.m_reportedAllianceId = value;
    }
}
