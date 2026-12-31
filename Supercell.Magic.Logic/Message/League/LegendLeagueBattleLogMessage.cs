namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class LegendLeagueBattleLogMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27271;

        private int m_value164;
        private int m_value168;
        private long m_seasonId;
        private LogicArrayList<LegendLeagueBattleLogEntry> m_entries;
        private bool m_value160;

        public LegendLeagueBattleLogMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 78;

        public int GetValue164() => this.m_value164;

        public void SetValue164(int value) => this.m_value164 = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public long GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(long value) => this.m_seasonId = value;

        public LogicArrayList<LegendLeagueBattleLogEntry> GetEntries() => this.m_entries;

        public void SetEntries(LogicArrayList<LegendLeagueBattleLogEntry> value) => this.m_entries = value;

        public bool GetValue160() => this.m_value160;

        public void SetValue160(bool value) => this.m_value160 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value164 = this.m_stream.ReadVInt();
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_seasonId = this.m_stream.ReadVLong();
            this.m_entries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_entries = new LogicArrayList<LegendLeagueBattleLogEntry>();
                for (int i = 0; i < count; i++)
                {
                    var entry = this.m_stream.ReadBoolean() ? new LegendLeagueBattleLogEntry() : null;
                    entry?.Decode(this.m_stream);
                    this.m_entries.Add(entry);
                }
            }
            this.m_value160 = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value164);
            this.m_stream.WriteVInt(this.m_value168);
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
            this.m_stream.WriteBoolean(this.m_value160);
        }
    }
}
