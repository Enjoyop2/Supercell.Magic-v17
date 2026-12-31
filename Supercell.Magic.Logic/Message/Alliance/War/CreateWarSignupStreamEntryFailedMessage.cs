namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class CreateWarSignupStreamEntryFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20598;

        private int m_reason;
        private LogicLong m_allianceId;

        public CreateWarSignupStreamEntryFailedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_reason = this.m_stream.ReadVInt();
            this.m_allianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteVInt(this.m_reason);
            this.m_stream.WriteBoolean(this.m_allianceId != null);

            if (this.m_allianceId != null)
            {
                this.m_stream.WriteLong(this.m_allianceId);
            }
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_reason = 0;
            this.m_allianceId = null;
        }

        public int GetReason() => this.m_reason;

        public void SetReason(int value) => this.m_reason = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;
    }
}
