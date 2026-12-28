namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidMemberMessage (0x100d3311c / 0x100d33174).</summary>
    public sealed class CapitalRaidMemberMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22154;

        private CapitalRaidMemberEntry m_memberEntry;

        public CapitalRaidMemberMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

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
