namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class LeagueSeasonDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26638;

        private LogicLeagueTierData m_leagueTier;
        private long m_value184;
        private LeagueSeasonEntry m_nextSeason;
        private int m_value180;
        private long m_previousSeasonId;
        private int m_value176;
        private LeagueSeasonEntry m_currentSeason;

        public LeagueSeasonDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 74;

        public LogicLeagueTierData GetLeagueTier() => this.m_leagueTier;

        public void SetLeagueTier(LogicLeagueTierData value) => this.m_leagueTier = value;

        public long GetValue184() => this.m_value184;

        public void SetValue184(long value) => this.m_value184 = value;

        public LeagueSeasonEntry GetNextSeason() => this.m_nextSeason;

        public void SetNextSeason(LeagueSeasonEntry value) => this.m_nextSeason = value;

        public int GetValue180() => this.m_value180;

        public void SetValue180(int value) => this.m_value180 = value;

        public long GetPreviousSeasonId() => this.m_previousSeasonId;

        public void SetPreviousSeasonId(long value) => this.m_previousSeasonId = value;

        public int GetValue176() => this.m_value176;

        public void SetValue176(int value) => this.m_value176 = value;

        public LeagueSeasonEntry GetCurrentSeason() => this.m_currentSeason;

        public void SetCurrentSeason(LeagueSeasonEntry value) => this.m_currentSeason = value;

        public override void Decode()
        {
            base.Decode();
            this.m_leagueTier = (LogicLeagueTierData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.LEAGUE_TIER);
            this.m_value184 = this.m_stream.ReadVLong();
            this.m_nextSeason = this.m_stream.ReadBoolean() ? new LeagueSeasonEntry() : null;
            this.m_nextSeason?.Decode(this.m_stream);
            this.m_value180 = this.m_stream.ReadVInt();
            this.m_previousSeasonId = this.m_stream.ReadVLong();
            this.m_value176 = this.m_stream.ReadVInt();
            this.m_currentSeason = this.m_stream.ReadBoolean() ? new LeagueSeasonEntry() : null;
            this.m_currentSeason?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_leagueTier);
            this.m_stream.WriteVLong(this.m_value184);
            this.m_stream.WriteBoolean(this.m_nextSeason != null);
            this.m_nextSeason?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value180);
            this.m_stream.WriteVLong(this.m_previousSeasonId);
            this.m_stream.WriteVInt(this.m_value176);
            this.m_stream.WriteBoolean(this.m_currentSeason != null);
            this.m_currentSeason?.Encode(this.m_stream);
        }
    }
}
