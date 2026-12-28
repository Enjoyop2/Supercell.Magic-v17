namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 CapitalRaidHistoryMessage (0x100d2f44c / 0x100d2f54c).</summary>
    public sealed class CapitalRaidHistoryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27367;

        private LogicArrayList<CapitalRaidSeasonSummaryEntry> m_seasonEntries;
        private LogicLong m_value144;

        public CapitalRaidHistoryMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<CapitalRaidSeasonSummaryEntry> GetSeasonEntries() => this.m_seasonEntries;

        public void SetSeasonEntries(LogicArrayList<CapitalRaidSeasonSummaryEntry> value) => this.m_seasonEntries = value;

        public LogicLong GetValue144() => this.m_value144;

        public void SetValue144(LogicLong value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_seasonEntries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 20)
                    Debugger.Error("Too many items in array decode.");
                this.m_seasonEntries = new LogicArrayList<CapitalRaidSeasonSummaryEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidSeasonSummaryEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidSeasonSummaryEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_seasonEntries.Add(item);
                }
            }
            this.m_value144 = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_seasonEntries != null);
            if (this.m_seasonEntries != null)
            {
                this.m_stream.WriteVInt(this.m_seasonEntries.Size());
                for (int i = 0; i < this.m_seasonEntries.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_seasonEntries[i] != null);
                    this.m_seasonEntries[i]?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteBoolean(this.m_value144 != null);
            if (this.m_value144 != null)
                this.m_stream.WriteLong(this.m_value144);
        }
    }
}
