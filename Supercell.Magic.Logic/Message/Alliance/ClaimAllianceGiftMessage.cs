namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ClaimAllianceGiftMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16893;

        private LogicLong m_streamId = new LogicLong();

        public ClaimAllianceGiftMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicLong GetStreamId() => this.m_streamId;

        public void SetStreamId(LogicLong value) => this.m_streamId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_streamId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_streamId);
        }
    }
}
