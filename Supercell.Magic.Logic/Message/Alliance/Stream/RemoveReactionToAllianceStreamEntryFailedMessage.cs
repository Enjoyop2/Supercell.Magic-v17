namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class RemoveReactionToAllianceStreamEntryFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25715;

        private int m_reason;
        private LogicLong m_streamEntryId;

        public RemoveReactionToAllianceStreamEntryFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetReason() => this.m_reason;

        public void SetReason(int value) => this.m_reason = value;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_reason = this.m_stream.ReadVInt();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_reason);
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);
            if (this.m_streamEntryId != null)
                this.m_stream.WriteLong(this.m_streamEntryId);
        }
    }
}
