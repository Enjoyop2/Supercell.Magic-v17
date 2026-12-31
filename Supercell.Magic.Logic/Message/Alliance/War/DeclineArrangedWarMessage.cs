namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class DeclineArrangedWarMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12673;

        private LogicLong m_streamId;

        public DeclineArrangedWarMessage() : base(0)
        {
        }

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

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamId = null;
        }

        public LogicLong GetStreamId() => this.m_streamId;

        public void SetStreamId(LogicLong value) => this.m_streamId = value;
    }
}
