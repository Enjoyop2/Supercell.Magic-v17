namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class LegendLeagueSeasonDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22661;

        private int m_value172;
        private LegendLeagueSeasonEntry m_currentSeason;
        private int m_value168;
        private LegendLeagueSeasonEntry m_nextSeason;
        private long m_previousSeasonId;

        public LegendLeagueSeasonDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 78;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public LegendLeagueSeasonEntry GetCurrentSeason() => this.m_currentSeason;

        public void SetCurrentSeason(LegendLeagueSeasonEntry value) => this.m_currentSeason = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public LegendLeagueSeasonEntry GetNextSeason() => this.m_nextSeason;

        public void SetNextSeason(LegendLeagueSeasonEntry value) => this.m_nextSeason = value;

        public long GetPreviousSeasonId() => this.m_previousSeasonId;

        public void SetPreviousSeasonId(long value) => this.m_previousSeasonId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_currentSeason = this.m_stream.ReadBoolean() ? new LegendLeagueSeasonEntry() : null;
            this.m_currentSeason?.Decode(this.m_stream);
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_nextSeason = this.m_stream.ReadBoolean() ? new LegendLeagueSeasonEntry() : null;
            this.m_nextSeason?.Decode(this.m_stream);
            this.m_previousSeasonId = this.m_stream.ReadVLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value172);
            this.m_stream.WriteBoolean(this.m_currentSeason != null);
            this.m_currentSeason?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteBoolean(this.m_nextSeason != null);
            this.m_nextSeason?.Encode(this.m_stream);
            this.m_stream.WriteVLong(this.m_previousSeasonId);
        }
    }
}
