namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 VisitedAllianceDistrictDataMessage (0x100d60448 / 0x100d60534).</summary>
    public sealed class VisitedAllianceDistrictDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26580;

        private LogicClientAvatar m_visitorAvatar;
        private CapitalLoadingContext m_capitalContext;
        private LogicClientHome m_logicClientHome;
        private LogicClientAvatar m_ownerAvatar;

        public VisitedAllianceDistrictDataMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public LogicClientAvatar GetVisitorAvatar() => this.m_visitorAvatar;

        public void SetVisitorAvatar(LogicClientAvatar value) => this.m_visitorAvatar = value;

        public CapitalLoadingContext GetCapitalContext() => this.m_capitalContext;

        public void SetCapitalContext(CapitalLoadingContext value) => this.m_capitalContext = value;

        public LogicClientHome GetLogicClientHome() => this.m_logicClientHome;

        public void SetLogicClientHome(LogicClientHome value) => this.m_logicClientHome = value;

        public LogicClientAvatar GetOwnerAvatar() => this.m_ownerAvatar;

        public void SetOwnerAvatar(LogicClientAvatar value) => this.m_ownerAvatar = value;

        public override void Decode()
        {
            base.Decode();
            this.m_visitorAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_visitorAvatar?.Decode(this.m_stream);
            this.m_capitalContext = this.m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
            this.m_capitalContext?.Decode(this.m_stream);
            this.m_logicClientHome = this.m_stream.ReadBoolean() ? new LogicClientHome() : null;
            this.m_logicClientHome?.Decode(this.m_stream);
            this.m_ownerAvatar = this.m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
            this.m_ownerAvatar?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_visitorAvatar != null);
            this.m_visitorAvatar?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_capitalContext != null);
            this.m_capitalContext?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_logicClientHome != null);
            this.m_logicClientHome?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_ownerAvatar != null);
            this.m_ownerAvatar?.Encode(this.m_stream);
        }
    }
}
