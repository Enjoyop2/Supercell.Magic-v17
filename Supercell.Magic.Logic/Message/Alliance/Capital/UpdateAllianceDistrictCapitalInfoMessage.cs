namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class UpdateAllianceDistrictCapitalInfoMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28699;

        private CapitalLoadingContext m_capitalLoadingContext;

        public UpdateAllianceDistrictCapitalInfoMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public CapitalLoadingContext GetCapitalLoadingContext() => this.m_capitalLoadingContext;

        public void SetCapitalLoadingContext(CapitalLoadingContext value) => this.m_capitalLoadingContext = value;

        public override void Decode()
        {
            base.Decode();
            this.m_capitalLoadingContext = this.m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
            this.m_capitalLoadingContext?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_capitalLoadingContext != null);
            this.m_capitalLoadingContext?.Encode(this.m_stream);
        }
    }
}
