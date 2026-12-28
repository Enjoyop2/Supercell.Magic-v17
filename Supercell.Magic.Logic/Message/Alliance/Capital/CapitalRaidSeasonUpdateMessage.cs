namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 CapitalRaidSeasonUpdateMessage (0x100d3d440 / 0x100d3d4c4).</summary>
    public sealed class CapitalRaidSeasonUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24766;

        private CapitalRaidSummaryEntry m_summaryEntry;
        private LogicLong m_seasonId;

        public CapitalRaidSeasonUpdateMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public CapitalRaidSummaryEntry GetSummaryEntry() => this.m_summaryEntry;

        public void SetSummaryEntry(CapitalRaidSummaryEntry value) => this.m_summaryEntry = value;

        public LogicLong GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(LogicLong value) => this.m_seasonId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_summaryEntry = this.m_stream.ReadBoolean() ? new CapitalRaidSummaryEntry() : null;
            this.m_summaryEntry?.Decode(this.m_stream);
            this.m_seasonId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_summaryEntry != null);
            this.m_summaryEntry?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_seasonId != null);
            if (this.m_seasonId != null)
                this.m_stream.WriteLong(this.m_seasonId);
        }
    }
}
