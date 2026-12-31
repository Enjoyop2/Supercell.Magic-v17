namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class LeagueHistoryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20322;

        private LogicArrayList<LeagueHistoryEntry> m_entries;

        public LeagueHistoryMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicArrayList<LeagueHistoryEntry> GetEntries() => this.m_entries;

        public void SetEntries(LogicArrayList<LeagueHistoryEntry> value) => this.m_entries = value;

        public override void Decode()
        {
            base.Decode();
            this.m_entries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_entries = new LogicArrayList<LeagueHistoryEntry>();
                for (int i = 0; i < count; i++)
                {
                    var entry = this.m_stream.ReadBoolean() ? new LeagueHistoryEntry() : null;
                    entry?.Decode(this.m_stream);
                    this.m_entries.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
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
