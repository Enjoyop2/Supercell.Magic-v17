namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicAvatarTournamentStats
    {
        public int BestId { get; set; }
        public int BestMonth { get; set; }
        public int BestYear { get; set; }
        public int BestRank { get; set; }
        public int BestScore { get; set; }
        public int LastId { get; set; }
        public int LastMonth { get; set; }
        public int LastYear { get; set; }
        public int LastRank { get; set; }
        public int LastScore { get; set; }

        public void Decode(ByteStream stream)
        {
            this.BestId = stream.ReadInt();
            this.BestMonth = stream.ReadInt();
            this.BestYear = stream.ReadInt();
            this.BestRank = stream.ReadInt();
            this.BestScore = stream.ReadInt();
            this.LastId = stream.ReadInt();
            this.LastMonth = stream.ReadInt();
            this.LastYear = stream.ReadInt();
            this.LastRank = stream.ReadInt();
            this.LastScore = stream.ReadInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.BestId);
            encoder.WriteInt(this.BestMonth);
            encoder.WriteInt(this.BestYear);
            encoder.WriteInt(this.BestRank);
            encoder.WriteInt(this.BestScore);
            encoder.WriteInt(this.LastId);
            encoder.WriteInt(this.LastMonth);
            encoder.WriteInt(this.LastYear);
            encoder.WriteInt(this.LastRank);
            encoder.WriteInt(this.LastScore);
        }

        internal void Load(LogicJSONObject json)
        {
            this.BestId = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentId", 0);
            this.BestMonth = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentMonth", 0);
            this.BestYear = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentYear", 0);
            this.BestRank = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentRank", 0);
            this.BestScore = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentScore", 0);
            this.LastId = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentId", 0);
            this.LastMonth = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentMonth", 0);
            this.LastYear = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentYear", 0);
            this.LastRank = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentRank", 0);
            this.LastScore = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentScore", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentId", this.BestId);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentMonth", this.BestMonth);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentYear", this.BestYear);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentRank", this.BestRank);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentScore", this.BestScore);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentId", this.LastId);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentMonth", this.LastMonth);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentYear", this.LastYear);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentRank", this.LastRank);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentScore", this.LastScore);
        }
    }
}
