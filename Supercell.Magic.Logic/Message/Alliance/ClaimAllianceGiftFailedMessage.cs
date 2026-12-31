namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class ClaimAllianceGiftFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20019;

        private int m_error;

        public ClaimAllianceGiftFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetError() => this.m_error;

        public void SetError(int value) => this.m_error = value;

        public override void Decode()
        {
            base.Decode();
            this.m_error = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_error);
        }
    }
}
