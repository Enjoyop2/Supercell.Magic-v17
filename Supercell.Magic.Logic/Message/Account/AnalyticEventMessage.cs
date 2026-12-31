namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class AnalyticEventMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16203;

        private AnalyticEvent m_analyticEvent = new AnalyticEvent();

        public AnalyticEventMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public AnalyticEvent GetAnalyticEvent() => this.m_analyticEvent;
        public void SetAnalyticEvent(AnalyticEvent value) => this.m_analyticEvent = value;

        public override void Decode()
        {
            base.Decode();
            this.m_analyticEvent = new AnalyticEvent();
            this.m_analyticEvent.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_analyticEvent.Encode(this.m_stream);
        }
    }
}
