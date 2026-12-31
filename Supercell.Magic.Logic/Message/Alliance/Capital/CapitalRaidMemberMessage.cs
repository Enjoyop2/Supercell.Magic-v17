namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidMemberMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20116;

        private CapitalRaidMemberEntry m_memberEntry;

        public CapitalRaidMemberMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public CapitalRaidMemberEntry GetMemberEntry() => this.m_memberEntry;

        public void SetMemberEntry(CapitalRaidMemberEntry value) => this.m_memberEntry = value;

        public override void Decode()
        {
            base.Decode();
            this.m_memberEntry = this.m_stream.ReadBoolean() ? new CapitalRaidMemberEntry() : null;
            this.m_memberEntry?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_memberEntry != null);
            this.m_memberEntry?.Encode(this.m_stream);
        }
    }
}
