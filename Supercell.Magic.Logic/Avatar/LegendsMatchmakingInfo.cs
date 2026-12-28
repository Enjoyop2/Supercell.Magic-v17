namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Matchmaking state included in OwnHomeDataMessage for Legend League players.</summary>
    public sealed class LegendsMatchmakingInfo
    {
        public int TournamentId { get; set; }
        public int CurrentTournamentDay { get; set; }
        public int SecondsToNextMatchmaking { get; set; }
        public int SecondsToNextMinorMatchmaking { get; set; }
        public int TotalCycleLength { get; set; }
        public int TotalMatches { get; set; }
        public int CurrentDayAttacksCompleted { get; set; }

        public void Decode(ByteStream stream)
        {
            this.TournamentId = stream.ReadInt();
            this.CurrentTournamentDay = stream.ReadInt();
            this.SecondsToNextMatchmaking = stream.ReadInt();
            this.SecondsToNextMinorMatchmaking = stream.ReadInt();
            this.TotalCycleLength = stream.ReadInt();
            this.TotalMatches = stream.ReadVInt();
            this.CurrentDayAttacksCompleted = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.TournamentId);
            encoder.WriteInt(this.CurrentTournamentDay);
            encoder.WriteInt(this.SecondsToNextMatchmaking);
            encoder.WriteInt(this.SecondsToNextMinorMatchmaking);
            encoder.WriteInt(this.TotalCycleLength);
            encoder.WriteVInt(this.TotalMatches);
            encoder.WriteVInt(this.CurrentDayAttacksCompleted);
        }

    }
}
