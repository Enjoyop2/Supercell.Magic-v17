namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLeagueLeaderboardMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17294;

        private long m_seasonId;
        private int m_value184;
        private string m_country;
        private int m_value160;
        private LogicLong m_value152;
        private int m_townHallLevel;
        private int m_value164;

        public AskForLeagueLeaderboardMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 75;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public int GetValue184() => this.m_value184;

        public void SetValue184(int value) => this.m_value184 = value;

        public string GetCountry() => this.m_country;

        public void SetCountry(string value) => this.m_country = value;

        public int GetValue160() => this.m_value160;

        public void SetValue160(int value) => this.m_value160 = value;

        public LogicLong GetValue152() => this.m_value152;

        public void SetValue152(LogicLong value) => this.m_value152 = value;

        public int GetTownHallLevel() => this.m_townHallLevel;

        public void SetTownHallLevel(int value) => this.m_townHallLevel = value;

        public int GetValue164() => this.m_value164;

        public void SetValue164(int value) => this.m_value164 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_seasonId = this.m_stream.ReadVLong();
            this.m_value184 = this.m_stream.ReadVInt();
            this.m_country = this.m_stream.ReadString(900000);
            this.m_value160 = this.m_stream.ReadVInt();
            this.m_value152 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_townHallLevel = this.m_stream.ReadVInt();
            this.m_value164 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_seasonId);
            this.m_stream.WriteVInt(this.m_value184);
            this.m_stream.WriteString(this.m_country);
            this.m_stream.WriteVInt(this.m_value160);
            this.m_stream.WriteBoolean(this.m_value152 != null);
            if (this.m_value152 != null)
                this.m_stream.WriteLong(this.m_value152);
            this.m_stream.WriteVInt(this.m_townHallLevel);
            this.m_stream.WriteVInt(this.m_value164);
        }
    }
}
