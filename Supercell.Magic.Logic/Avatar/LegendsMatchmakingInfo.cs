namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Titan.DataStream;

    public sealed class LegendsMatchmakingInfo
    {
        private int m_tournamentId;
        private int m_currentTournamentDay;
        private int m_secondsToNextMatchmaking;
        private int m_secondsToNextMinorMatchmaking;
        private int m_totalCycleLength;
        private int m_totalMatches;
        private int m_currentDayAttacksCompleted;

        public void Decode(ByteStream stream)
        {
            this.m_tournamentId = stream.ReadInt();
            this.m_currentTournamentDay = stream.ReadInt();
            this.m_secondsToNextMatchmaking = stream.ReadInt();
            this.m_secondsToNextMinorMatchmaking = stream.ReadInt();
            this.m_totalCycleLength = stream.ReadInt();
            this.m_totalMatches = stream.ReadVInt();
            this.m_currentDayAttacksCompleted = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_tournamentId);
            encoder.WriteInt(this.m_currentTournamentDay);
            encoder.WriteInt(this.m_secondsToNextMatchmaking);
            encoder.WriteInt(this.m_secondsToNextMinorMatchmaking);
            encoder.WriteInt(this.m_totalCycleLength);
            encoder.WriteVInt(this.m_totalMatches);
            encoder.WriteVInt(this.m_currentDayAttacksCompleted);
        }


        public int GetTournamentId() => this.m_tournamentId;
        public void SetTournamentId(int value) => this.m_tournamentId = value;
        public int GetCurrentTournamentDay() => this.m_currentTournamentDay;
        public void SetCurrentTournamentDay(int value) => this.m_currentTournamentDay = value;
        public int GetSecondsToNextMatchmaking() => this.m_secondsToNextMatchmaking;
        public void SetSecondsToNextMatchmaking(int value) => this.m_secondsToNextMatchmaking = value;
        public int GetSecondsToNextMinorMatchmaking() => this.m_secondsToNextMinorMatchmaking;
        public void SetSecondsToNextMinorMatchmaking(int value) => this.m_secondsToNextMinorMatchmaking = value;
        public int GetTotalCycleLength() => this.m_totalCycleLength;
        public void SetTotalCycleLength(int value) => this.m_totalCycleLength = value;
        public int GetTotalMatches() => this.m_totalMatches;
        public void SetTotalMatches(int value) => this.m_totalMatches = value;
        public int GetCurrentDayAttacksCompleted() => this.m_currentDayAttacksCompleted;
        public void SetCurrentDayAttacksCompleted(int value) => this.m_currentDayAttacksCompleted = value;
    }
}
