namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceDataFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28661;

        private int m_reason;
        private LogicLong m_allianceId = new LogicLong();

        public AllianceDataFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetReason() => this.m_reason;

        public void SetReason(int value) => this.m_reason = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_reason = this.m_stream.ReadInt();
            this.m_allianceId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_reason);
            this.m_stream.WriteLong(this.m_allianceId);
        }
    }
}
