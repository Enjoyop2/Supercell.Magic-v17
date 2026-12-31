namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ReportAllianceStreamMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12705;

        private LogicLong m_streamEntryId = new LogicLong();
        private LogicLong m_reportedAvatarId = new LogicLong();

        public ReportAllianceStreamMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;

        public LogicLong GetReportedAvatarId() => this.m_reportedAvatarId;

        public void SetReportedAvatarId(LogicLong value) => this.m_reportedAvatarId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_streamEntryId = this.m_stream.ReadLong();
            this.m_reportedAvatarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_streamEntryId);
            this.m_stream.WriteLong(this.m_reportedAvatarId);
        }
    }
}
