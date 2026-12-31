namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicAvatarTournamentStats
    {
        private int m_bestAvatarTournamentDay;
        private int m_lastAvatarTournamentDay;

        public int GetBestAvatarTournamentDay() => this.m_bestAvatarTournamentDay;
        public int GetLastAvatarTournamentDay() => this.m_lastAvatarTournamentDay;
        public void SetBestAvatarTournamentDay(int value) => this.m_bestAvatarTournamentDay = value;
        public void SetLastAvatarTournamentDay(int value) => this.m_lastAvatarTournamentDay = value;
        private int m_bestAvatarTournamentId;
        private int m_bestAvatarTournamentMonth;
        private int m_bestAvatarTournamentYear;
        private int m_bestAvatarTournamentRank;
        private int m_bestAvatarTournamentScore;
        private int m_lastAvatarTournamentId;
        private int m_lastAvatarTournamentMonth;
        private int m_lastAvatarTournamentYear;
        private int m_lastAvatarTournamentRank;
        private int m_lastAvatarTournamentScore;

        public void Decode(ByteStream stream)
        {
            this.m_bestAvatarTournamentId = stream.ReadInt();
            this.m_bestAvatarTournamentDay = stream.ReadInt();
            this.m_bestAvatarTournamentMonth = stream.ReadInt();
            this.m_bestAvatarTournamentYear = stream.ReadInt();
            this.m_bestAvatarTournamentRank = stream.ReadInt();
            this.m_bestAvatarTournamentScore = stream.ReadInt();
            this.m_lastAvatarTournamentId = stream.ReadInt();
            this.m_lastAvatarTournamentDay = stream.ReadInt();
            this.m_lastAvatarTournamentMonth = stream.ReadInt();
            this.m_lastAvatarTournamentYear = stream.ReadInt();
            this.m_lastAvatarTournamentRank = stream.ReadInt();
            this.m_lastAvatarTournamentScore = stream.ReadInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_bestAvatarTournamentId);
            encoder.WriteInt(this.m_bestAvatarTournamentDay);
            encoder.WriteInt(this.m_bestAvatarTournamentMonth);
            encoder.WriteInt(this.m_bestAvatarTournamentYear);
            encoder.WriteInt(this.m_bestAvatarTournamentRank);
            encoder.WriteInt(this.m_bestAvatarTournamentScore);
            encoder.WriteInt(this.m_lastAvatarTournamentId);
            encoder.WriteInt(this.m_lastAvatarTournamentDay);
            encoder.WriteInt(this.m_lastAvatarTournamentMonth);
            encoder.WriteInt(this.m_lastAvatarTournamentYear);
            encoder.WriteInt(this.m_lastAvatarTournamentRank);
            encoder.WriteInt(this.m_lastAvatarTournamentScore);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_bestAvatarTournamentId = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentId", 0);
            this.m_bestAvatarTournamentDay = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentDay", 0);
            this.m_bestAvatarTournamentMonth = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentMonth", 0);
            this.m_bestAvatarTournamentYear = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentYear", 0);
            this.m_bestAvatarTournamentRank = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentRank", 0);
            this.m_bestAvatarTournamentScore = LogicJSONHelper.GetInt(json, "m_bestAvatarTournamentScore", 0);
            this.m_lastAvatarTournamentId = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentId", 0);
            this.m_lastAvatarTournamentDay = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentDay", 0);
            this.m_lastAvatarTournamentMonth = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentMonth", 0);
            this.m_lastAvatarTournamentYear = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentYear", 0);
            this.m_lastAvatarTournamentRank = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentRank", 0);
            this.m_lastAvatarTournamentScore = LogicJSONHelper.GetInt(json, "m_lastAvatarTournamentScore", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentId", this.m_bestAvatarTournamentId);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentDay", this.m_bestAvatarTournamentDay);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentMonth", this.m_bestAvatarTournamentMonth);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentYear", this.m_bestAvatarTournamentYear);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentRank", this.m_bestAvatarTournamentRank);
            LogicJSONHelper.SetInt(json, "m_bestAvatarTournamentScore", this.m_bestAvatarTournamentScore);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentId", this.m_lastAvatarTournamentId);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentDay", this.m_lastAvatarTournamentDay);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentMonth", this.m_lastAvatarTournamentMonth);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentYear", this.m_lastAvatarTournamentYear);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentRank", this.m_lastAvatarTournamentRank);
            LogicJSONHelper.SetInt(json, "m_lastAvatarTournamentScore", this.m_lastAvatarTournamentScore);
        }

        public int GetBestAvatarTournamentId() => this.m_bestAvatarTournamentId;
        public void SetBestAvatarTournamentId(int value) => this.m_bestAvatarTournamentId = value;
        public int GetBestAvatarTournamentMonth() => this.m_bestAvatarTournamentMonth;
        public void SetBestAvatarTournamentMonth(int value) => this.m_bestAvatarTournamentMonth = value;
        public int GetBestAvatarTournamentYear() => this.m_bestAvatarTournamentYear;
        public void SetBestAvatarTournamentYear(int value) => this.m_bestAvatarTournamentYear = value;
        public int GetBestAvatarTournamentRank() => this.m_bestAvatarTournamentRank;
        public void SetBestAvatarTournamentRank(int value) => this.m_bestAvatarTournamentRank = value;
        public int GetBestAvatarTournamentScore() => this.m_bestAvatarTournamentScore;
        public void SetBestAvatarTournamentScore(int value) => this.m_bestAvatarTournamentScore = value;
        public int GetLastAvatarTournamentId() => this.m_lastAvatarTournamentId;
        public void SetLastAvatarTournamentId(int value) => this.m_lastAvatarTournamentId = value;
        public int GetLastAvatarTournamentMonth() => this.m_lastAvatarTournamentMonth;
        public void SetLastAvatarTournamentMonth(int value) => this.m_lastAvatarTournamentMonth = value;
        public int GetLastAvatarTournamentYear() => this.m_lastAvatarTournamentYear;
        public void SetLastAvatarTournamentYear(int value) => this.m_lastAvatarTournamentYear = value;
        public int GetLastAvatarTournamentRank() => this.m_lastAvatarTournamentRank;
        public void SetLastAvatarTournamentRank(int value) => this.m_lastAvatarTournamentRank = value;
        public int GetLastAvatarTournamentScore() => this.m_lastAvatarTournamentScore;
        public void SetLastAvatarTournamentScore(int value) => this.m_lastAvatarTournamentScore = value;
    }
}
