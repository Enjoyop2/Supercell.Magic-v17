namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    // v17.360.13 0x100CBB694 / 0x100CBB6EC
    public sealed class RequestAllianceNoticesMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15292;
        private AllianceSearchPreferences m_searchPreferences;

        public RequestAllianceNoticesMessage() : this(0) { }
        public RequestAllianceNoticesMessage(short messageVersion) : base(messageVersion) { }

        public override void Decode()
        {
            base.Decode();
            this.m_searchPreferences = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_searchPreferences = new AllianceSearchPreferences();
                this.m_searchPreferences.Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_searchPreferences != null);
            this.m_searchPreferences?.Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;

        public override void Destruct()
        {
            base.Destruct();
            this.m_searchPreferences = null;
        }

        public AllianceSearchPreferences GetSearchPreferences() => this.m_searchPreferences;
        public void SetSearchPreferences(AllianceSearchPreferences value) => this.m_searchPreferences = value;
    }
}
