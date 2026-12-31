namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalRaidSeasonSummaryEntry
    {
        private int m_value16;
        private CapitalRaidMembersSummaryEntry m_membersSummary;
        private int m_raidMedals;
        private LogicArrayList<CapitalRaidSummaryEntry> m_raids;
        private int m_scoreChange;
        private CapitalRaidAllianceEntry m_alliance;
        private LogicLong m_seasonId;
        private int m_endTime;

        public int GetValue16() => this.m_value16;

        public void SetValue16(int value) => this.m_value16 = value;

        public CapitalRaidMembersSummaryEntry GetMembersSummary() => this.m_membersSummary;

        public void SetMembersSummary(CapitalRaidMembersSummaryEntry value) => this.m_membersSummary = value;

        public int GetRaidMedals() => this.m_raidMedals;

        public void SetRaidMedals(int value) => this.m_raidMedals = value;

        public LogicArrayList<CapitalRaidSummaryEntry> GetRaids() => this.m_raids;

        public void SetRaids(LogicArrayList<CapitalRaidSummaryEntry> value) => this.m_raids = value;

        public int GetScoreChange() => this.m_scoreChange;

        public void SetScoreChange(int value) => this.m_scoreChange = value;

        public CapitalRaidAllianceEntry GetAlliance() => this.m_alliance;

        public void SetAlliance(CapitalRaidAllianceEntry value) => this.m_alliance = value;

        public LogicLong GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(LogicLong value) => this.m_seasonId = value;

        public int GetEndTime() => this.m_endTime;

        public void SetEndTime(int value) => this.m_endTime = value;

        public void Decode(ByteStream stream)
        {
            this.m_raidMedals = stream.ReadVInt();
            this.m_raids = null;
            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                if (count > 100)
                    Debugger.Error("Too many items in array decode.");
                this.m_raids = new LogicArrayList<CapitalRaidSummaryEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidSummaryEntry item = null;
                    if (stream.ReadBoolean())
                    {
                        item = new CapitalRaidSummaryEntry();
                        item.Decode(stream);
                    }
                    this.m_raids.Add(item);
                }
            }
            this.m_alliance = stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_alliance?.Decode(stream);
            this.m_membersSummary = stream.ReadBoolean() ? new CapitalRaidMembersSummaryEntry() : null;
            this.m_membersSummary?.Decode(stream);
            this.m_value16 = stream.ReadVInt();
            this.m_seasonId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_endTime = stream.ReadVInt();
            this.m_scoreChange = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_raidMedals);
            encoder.WriteBoolean(this.m_raids != null);
            if (this.m_raids != null)
            {
                encoder.WriteVInt(this.m_raids.Size());
                for (int i = 0; i < this.m_raids.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_raids[i] != null);
                    this.m_raids[i]?.Encode(encoder);
                }
            }
            encoder.WriteBoolean(this.m_alliance != null);
            this.m_alliance?.Encode(encoder);
            encoder.WriteBoolean(this.m_membersSummary != null);
            this.m_membersSummary?.Encode(encoder);
            encoder.WriteVInt(this.m_value16);
            encoder.WriteBoolean(this.m_seasonId != null);
            if (this.m_seasonId != null)
                encoder.WriteLong(this.m_seasonId);
            encoder.WriteVInt(this.m_endTime);
            encoder.WriteVInt(this.m_scoreChange);
        }
    }
}
