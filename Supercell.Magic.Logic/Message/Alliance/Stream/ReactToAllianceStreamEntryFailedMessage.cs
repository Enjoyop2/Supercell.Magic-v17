namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ReactToAllianceStreamEntryFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25928;

        private int m_value152;
        private int m_value156;
        private LogicLong m_streamEntryId;

        public ReactToAllianceStreamEntryFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public int GetValue156() => this.m_value156;

        public void SetValue156(int value) => this.m_value156 = value;

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_value156 = this.m_stream.ReadVInt();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value152);
            this.m_stream.WriteVInt(this.m_value156);
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);
            if (this.m_streamEntryId != null)
                this.m_stream.WriteLong(this.m_streamEntryId);
        }
    }
}
