namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalRaidDistrictUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 28700;

        private CapitalRaidStreamEntry m_streamEntry;
        private CapitalRaidDistrictEntry m_districtEntry;

        public CapitalRaidDistrictUpdateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;

        public CapitalRaidStreamEntry GetStreamEntry() => this.m_streamEntry;

        public void SetStreamEntry(CapitalRaidStreamEntry value) => this.m_streamEntry = value;

        public CapitalRaidDistrictEntry GetDistrictEntry() => this.m_districtEntry;

        public void SetDistrictEntry(CapitalRaidDistrictEntry value) => this.m_districtEntry = value;

        public override void Decode()
        {
            base.Decode();
            this.m_streamEntry = this.m_stream.ReadBoolean() ? new CapitalRaidStreamEntry() : null;
            this.m_streamEntry?.Decode(this.m_stream);
            this.m_districtEntry = this.m_stream.ReadBoolean() ? new CapitalRaidDistrictEntry() : null;
            this.m_districtEntry?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_streamEntry != null);
            this.m_streamEntry?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_districtEntry != null);
            this.m_districtEntry?.Encode(this.m_stream);
        }
    }
}
