namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class LegendLeagueLeaderboardMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22416;

        private int m_value152;
        private LeagueLeaderboardEntry m_playerEntry;
        private int m_rank;
        private int m_topPercent;
        private LogicArrayList<LeagueLeaderboardEntry> m_entries;

        public LegendLeagueLeaderboardMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 77;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;

        public LeagueLeaderboardEntry GetPlayerEntry() => this.m_playerEntry;

        public void SetPlayerEntry(LeagueLeaderboardEntry value) => this.m_playerEntry = value;

        public int GetRank() => this.m_rank;

        public void SetRank(int value) => this.m_rank = value;

        public int GetTopPercent() => this.m_topPercent;

        public void SetTopPercent(int value) => this.m_topPercent = value;

        public LogicArrayList<LeagueLeaderboardEntry> GetEntries() => this.m_entries;

        public void SetEntries(LogicArrayList<LeagueLeaderboardEntry> value) => this.m_entries = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadVInt();
            this.m_playerEntry = this.m_stream.ReadBoolean() ? new LeagueLeaderboardEntry() : null;
            this.m_playerEntry?.Decode(this.m_stream);
            this.m_rank = this.m_stream.ReadVInt();
            this.m_topPercent = this.m_stream.ReadVInt();
            this.m_entries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_entries = new LogicArrayList<LeagueLeaderboardEntry>();
                for (int i = 0; i < count; i++)
                {
                    var entry = this.m_stream.ReadBoolean() ? new LeagueLeaderboardEntry() : null;
                    entry?.Decode(this.m_stream);
                    this.m_entries.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value152);
            this.m_stream.WriteBoolean(this.m_playerEntry != null);
            this.m_playerEntry?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_rank);
            this.m_stream.WriteVInt(this.m_topPercent);
            this.m_stream.WriteBoolean(this.m_entries != null);
            if (this.m_entries != null)
            {
                this.m_stream.WriteVInt(this.m_entries.Size());
                for (int i = 0; i < this.m_entries.Size(); i++)
                {
                    var entry = this.m_entries[i];
                    this.m_stream.WriteBoolean(entry != null);
                    entry?.Encode(this.m_stream);
                }
            }
        }
    }
}
