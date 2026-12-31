namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class LeagueLeaderboardMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26880;

        private long m_seasonId;
        private LogicArrayList<LeagueLeaderboardEntry> m_entries;
        private int m_value156;
        private int m_townHallLevel;
        private bool m_local;
        private int m_topPercent;

        public LeagueLeaderboardMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public LogicArrayList<LeagueLeaderboardEntry> GetEntries() => this.m_entries;

        public void SetEntries(LogicArrayList<LeagueLeaderboardEntry> value) => this.m_entries = value;

        public int GetValue156() => this.m_value156;

        public void SetValue156(int value) => this.m_value156 = value;

        public int GetTownHallLevel() => this.m_townHallLevel;

        public void SetTownHallLevel(int value) => this.m_townHallLevel = value;

        public bool IsLocal() => this.m_local;

        public void SetLocal(bool value) => this.m_local = value;

        public int GetTopPercent() => this.m_topPercent;

        public void SetTopPercent(int value) => this.m_topPercent = value;

        public override void Decode()
        {
            base.Decode();
            this.m_seasonId = this.m_stream.ReadVLong();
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
            this.m_value156 = this.m_stream.ReadVInt();
            this.m_townHallLevel = this.m_stream.ReadVInt();
            this.m_local = this.m_stream.ReadBoolean();
            this.m_topPercent = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_seasonId);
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
            this.m_stream.WriteVInt(this.m_value156);
            this.m_stream.WriteVInt(this.m_townHallLevel);
            this.m_stream.WriteBoolean(this.m_local);
            this.m_stream.WriteVInt(this.m_topPercent);
        }
    }
}
