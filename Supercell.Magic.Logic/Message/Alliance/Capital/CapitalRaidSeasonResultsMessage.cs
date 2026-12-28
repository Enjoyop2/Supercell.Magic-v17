namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 CapitalRaidSeasonResultsMessage (0x100d3a62c / 0x100d3a7fc).</summary>
    public sealed class CapitalRaidSeasonResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27660;

        private int m_value172;
        private CapitalRaidAllianceEntry m_value144;
        private int m_value176;
        private int m_value180;
        private LogicArrayList<CapitalRaidSummaryEntry> m_capitalRaidSummaryEntries;
        private int m_value168;
        private LogicArrayList<CapitalRaidMemberEntry> m_capitalRaidMembersList;

        public CapitalRaidSeasonResultsMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public CapitalRaidAllianceEntry GetValue144() => this.m_value144;

        public void SetValue144(CapitalRaidAllianceEntry value) => this.m_value144 = value;

        public int GetValue176() => this.m_value176;

        public void SetValue176(int value) => this.m_value176 = value;

        public int GetValue180() => this.m_value180;

        public void SetValue180(int value) => this.m_value180 = value;

        public LogicArrayList<CapitalRaidSummaryEntry> GetCapitalRaidSummaryEntries() => this.m_capitalRaidSummaryEntries;

        public void SetCapitalRaidSummaryEntries(LogicArrayList<CapitalRaidSummaryEntry> value) => this.m_capitalRaidSummaryEntries = value;

        public int GetValue168() => this.m_value168;

        public void SetValue168(int value) => this.m_value168 = value;

        public LogicArrayList<CapitalRaidMemberEntry> GetCapitalRaidMembersList() => this.m_capitalRaidMembersList;

        public void SetCapitalRaidMembersList(LogicArrayList<CapitalRaidMemberEntry> value) => this.m_capitalRaidMembersList = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value172 = this.m_stream.ReadVInt();
            this.m_value144 = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_value144?.Decode(this.m_stream);
            this.m_value176 = this.m_stream.ReadVInt();
            this.m_value180 = this.m_stream.ReadVInt();
            this.m_capitalRaidSummaryEntries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 100)
                    Debugger.Error("Too many items in array decode.");
                this.m_capitalRaidSummaryEntries = new LogicArrayList<CapitalRaidSummaryEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidSummaryEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidSummaryEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_capitalRaidSummaryEntries.Add(item);
                }
            }
            this.m_value168 = this.m_stream.ReadVInt();
            this.m_capitalRaidMembersList = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 50)
                    Debugger.Error("Too many items in array decode.");
                this.m_capitalRaidMembersList = new LogicArrayList<CapitalRaidMemberEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidMemberEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidMemberEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_capitalRaidMembersList.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value172);
            this.m_stream.WriteBoolean(this.m_value144 != null);
            this.m_value144?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_value176);
            this.m_stream.WriteVInt(this.m_value180);
            this.m_stream.WriteBoolean(this.m_capitalRaidSummaryEntries != null);
            if (this.m_capitalRaidSummaryEntries != null)
            {
                this.m_stream.WriteVInt(this.m_capitalRaidSummaryEntries.Size());
                for (int i = 0; i < this.m_capitalRaidSummaryEntries.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_capitalRaidSummaryEntries[i] != null);
                    this.m_capitalRaidSummaryEntries[i]?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteVInt(this.m_value168);
            this.m_stream.WriteBoolean(this.m_capitalRaidMembersList != null);
            if (this.m_capitalRaidMembersList != null)
            {
                this.m_stream.WriteVInt(this.m_capitalRaidMembersList.Size());
                for (int i = 0; i < this.m_capitalRaidMembersList.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_capitalRaidMembersList[i] != null);
                    this.m_capitalRaidMembersList[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
