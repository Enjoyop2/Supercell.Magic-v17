namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceStreamEntryPinStateUpdatedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23786;

        private int m_pinState;
        private LogicLong m_streamEntryId;

        public AllianceStreamEntryPinStateUpdatedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetPinState() => this.m_pinState;

        public void SetPinState(int value) => this.m_pinState = value;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_pinState = this.m_stream.ReadVInt();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_pinState);
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);
            if (this.m_streamEntryId != null)
                this.m_stream.WriteLong(this.m_streamEntryId);
        }
    }
}
