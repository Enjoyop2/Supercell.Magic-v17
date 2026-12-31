namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalRaidSeasonResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21266;

        private int m_value172;
        private CapitalRaidAllianceEntry m_alliance;
        private int m_previousScore;
        private int m_score;
        private LogicArrayList<CapitalRaidSummaryEntry> m_capitalRaidSummaryEntries;
        private int m_raidMedals;
        private LogicArrayList<CapitalRaidMemberEntry> m_capitalRaidMembersList;

        public CapitalRaidSeasonResultsMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetValue172() => this.m_value172;

        public void SetValue172(int value) => this.m_value172 = value;

        public CapitalRaidAllianceEntry GetAlliance() => this.m_alliance;

        public void SetAlliance(CapitalRaidAllianceEntry value) => this.m_alliance = value;

        public int GetPreviousScore() => this.m_previousScore;

        public void SetPreviousScore(int value) => this.m_previousScore = value;

        public int GetScore() => this.m_score;

        public void SetScore(int value) => this.m_score = value;

        public LogicArrayList<CapitalRaidSummaryEntry> GetCapitalRaidSummaryEntries() => this.m_capitalRaidSummaryEntries;

        public void SetCapitalRaidSummaryEntries(LogicArrayList<CapitalRaidSummaryEntry> value) => this.m_capitalRaidSummaryEntries = value;

        public int GetRaidMedals() => this.m_raidMedals;

        public void SetRaidMedals(int value) => this.m_raidMedals = value;

        public LogicArrayList<CapitalRaidMemberEntry> GetCapitalRaidMembersList() => this.m_capitalRaidMembersList;

        public void SetCapitalRaidMembersList(LogicArrayList<CapitalRaidMemberEntry> value) => this.m_capitalRaidMembersList = value;

        public override void Decode()
        {
            base.Decode();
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
            this.m_previousScore = this.m_stream.ReadVInt();
            this.m_alliance = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_alliance?.Decode(this.m_stream);
            this.m_raidMedals = this.m_stream.ReadVInt();
            this.m_score = this.m_stream.ReadVInt();
            this.m_value172 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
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
            this.m_stream.WriteVInt(this.m_previousScore);
            this.m_stream.WriteBoolean(this.m_alliance != null);
            this.m_alliance?.Encode(this.m_stream);
            this.m_stream.WriteVInt(this.m_raidMedals);
            this.m_stream.WriteVInt(this.m_score);
            this.m_stream.WriteVInt(this.m_value172);
        }
    }
}
