namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidScoutDistrictDataMessage (0x100d3609c / 0x100d36194).</summary>
    public sealed class CapitalRaidScoutDistrictDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23717;

        private int m_value176;
        private CapitalRaidAllianceEntry m_visitedAllianceEntry;
        private CapitalLoadingContext m_visitedCapitalContext;
        private LogicClientHome m_visitedClientHome;
        private LogicClientAvatar m_visitorAvatar;

        public CapitalRaidScoutDistrictDataMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;

        public int GetValue176() => this.m_value176;

        public void SetValue176(int value) => this.m_value176 = value;

        public CapitalRaidAllianceEntry GetVisitedAllianceEntry() => this.m_visitedAllianceEntry;

        public void SetVisitedAllianceEntry(CapitalRaidAllianceEntry value) => this.m_visitedAllianceEntry = value;

        public CapitalLoadingContext GetVisitedCapitalContext() => this.m_visitedCapitalContext;

        public void SetVisitedCapitalContext(CapitalLoadingContext value) => this.m_visitedCapitalContext = value;

        public LogicClientHome GetVisitedClientHome() => this.m_visitedClientHome;

        public void SetVisitedClientHome(LogicClientHome value) => this.m_visitedClientHome = value;

        public LogicClientAvatar GetVisitorAvatar() => this.m_visitorAvatar;

        public void SetVisitorAvatar(LogicClientAvatar value) => this.m_visitorAvatar = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value176 = this.m_stream.ReadVInt();
            this.m_visitedAllianceEntry = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_visitedAllianceEntry?.Decode(this.m_stream);
            this.m_visitedCapitalContext = this.m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
            this.m_visitedCapitalContext?.Decode(this.m_stream);
            this.m_visitedClientHome = this.m_stream.ReadBoolean() ? new LogicClientHome() : null;
            this.m_visitedClientHome?.Decode(this.m_stream);
            this.m_visitorAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_visitorAvatar?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value176);
            this.m_stream.WriteBoolean(this.m_visitedAllianceEntry != null);
            this.m_visitedAllianceEntry?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_visitedCapitalContext != null);
            this.m_visitedCapitalContext?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_visitedClientHome != null);
            this.m_visitedClientHome?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_visitorAvatar != null);
            this.m_visitorAvatar?.Encode(this.m_stream);
        }
    }
}
