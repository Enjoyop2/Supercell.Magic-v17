namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidScoutDistrictFailedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21283;

        private int m_reason;

        public CapitalRaidScoutDistrictFailedMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;

        public int GetReason() => this.m_reason;

        public void SetReason(int value) => this.m_reason = value;

        public override void Decode()
        {
            base.Decode();
            this.m_reason = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_reason);
        }
    }
}
