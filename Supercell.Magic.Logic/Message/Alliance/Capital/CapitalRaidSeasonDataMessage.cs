namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 CapitalRaidSeasonDataMessage (0x100d3913c / 0x100d3923c).</summary>
    public sealed class CapitalRaidSeasonDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24174;

        private LogicArrayList<CapitalRaidSummaryEntry> m_summaryEntries;
        private LogicLong m_seasonId;

        public CapitalRaidSeasonDataMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<CapitalRaidSummaryEntry> GetSummaryEntries() => this.m_summaryEntries;

        public void SetSummaryEntries(LogicArrayList<CapitalRaidSummaryEntry> value) => this.m_summaryEntries = value;

        public LogicLong GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(LogicLong value) => this.m_seasonId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_summaryEntries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 100)
                    Debugger.Error("Too many items in array decode.");
                this.m_summaryEntries = new LogicArrayList<CapitalRaidSummaryEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidSummaryEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidSummaryEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_summaryEntries.Add(item);
                }
            }
            this.m_seasonId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_summaryEntries != null);
            if (this.m_summaryEntries != null)
            {
                this.m_stream.WriteVInt(this.m_summaryEntries.Size());
                for (int i = 0; i < this.m_summaryEntries.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_summaryEntries[i] != null);
                    this.m_summaryEntries[i]?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteBoolean(this.m_seasonId != null);
            if (this.m_seasonId != null)
                this.m_stream.WriteLong(this.m_seasonId);
        }
    }
}
