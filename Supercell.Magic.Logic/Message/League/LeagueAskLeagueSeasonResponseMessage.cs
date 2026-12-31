namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class LeagueAskLeagueSeasonResponseMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26278;

        private long m_previousSeasonId;
        private long m_value168;
        private int m_value176;
        private LeagueSeasonEntry m_currentSeason;
        private LeagueSeasonEntry m_nextSeason;

        public LeagueAskLeagueSeasonResponseMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 73;

        public long GetPreviousSeasonId() => this.m_previousSeasonId;

        public void SetPreviousSeasonId(long value) => this.m_previousSeasonId = value;

        public long GetValue168() => this.m_value168;

        public void SetValue168(long value) => this.m_value168 = value;

        public int GetValue176() => this.m_value176;

        public void SetValue176(int value) => this.m_value176 = value;

        public LeagueSeasonEntry GetCurrentSeason() => this.m_currentSeason;

        public void SetCurrentSeason(LeagueSeasonEntry value) => this.m_currentSeason = value;

        public LeagueSeasonEntry GetNextSeason() => this.m_nextSeason;

        public void SetNextSeason(LeagueSeasonEntry value) => this.m_nextSeason = value;

        public override void Decode()
        {
            base.Decode();
            this.m_previousSeasonId = this.m_stream.ReadVLong();
            this.m_value168 = this.m_stream.ReadVLong();
            this.m_value176 = this.m_stream.ReadVInt();
            this.m_currentSeason = this.m_stream.ReadBoolean() ? new LeagueSeasonEntry() : null;
            this.m_currentSeason?.Decode(this.m_stream);
            this.m_nextSeason = this.m_stream.ReadBoolean() ? new LeagueSeasonEntry() : null;
            this.m_nextSeason?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_previousSeasonId);
            this.m_stream.WriteVLong(this.m_value168);
            this.m_stream.WriteVInt(this.m_value176);
            this.m_stream.WriteBoolean(this.m_currentSeason != null);
            this.m_currentSeason?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_nextSeason != null);
            this.m_nextSeason?.Encode(this.m_stream);
        }
    }
}
