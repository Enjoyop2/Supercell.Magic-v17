namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalRaidSummaryEntry
    {
        private LogicArrayList<CapitalRaidDistrictSummaryEntry> m_districts;
        private LogicLong m_value24;
        private CapitalRaidAllianceEntry m_defenderAlliance;
        private int m_value52;
        private LogicLong m_seasonId;
        private CapitalRaidAllianceEntry m_attackerAlliance;
        private LogicLong m_raidId;
        private int m_value48;

        public LogicArrayList<CapitalRaidDistrictSummaryEntry> GetDistricts() => this.m_districts;

        public void SetDistricts(LogicArrayList<CapitalRaidDistrictSummaryEntry> value) => this.m_districts = value;

        public LogicLong GetValue24() => this.m_value24;

        public void SetValue24(LogicLong value) => this.m_value24 = value;

        public CapitalRaidAllianceEntry GetDefenderAlliance() => this.m_defenderAlliance;

        public void SetDefenderAlliance(CapitalRaidAllianceEntry value) => this.m_defenderAlliance = value;

        public int GetValue52() => this.m_value52;

        public void SetValue52(int value) => this.m_value52 = value;

        public LogicLong GetSeasonId() => this.m_seasonId;

        public void SetSeasonId(LogicLong value) => this.m_seasonId = value;

        public CapitalRaidAllianceEntry GetAttackerAlliance() => this.m_attackerAlliance;

        public void SetAttackerAlliance(CapitalRaidAllianceEntry value) => this.m_attackerAlliance = value;

        public LogicLong GetRaidId() => this.m_raidId;

        public void SetRaidId(LogicLong value) => this.m_raidId = value;

        public int GetValue48() => this.m_value48;

        public void SetValue48(int value) => this.m_value48 = value;

        public void Decode(ByteStream stream)
        {
            this.m_districts = null;
            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                var districtTable = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT);
                if (districtTable != null && count > districtTable.GetItemCount())
                    Debugger.Error("Too many items in array decode.");
                this.m_districts = new LogicArrayList<CapitalRaidDistrictSummaryEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidDistrictSummaryEntry item = null;
                    if (stream.ReadBoolean())
                    {
                        item = new CapitalRaidDistrictSummaryEntry();
                        item.Decode(stream);
                    }
                    this.m_districts.Add(item);
                }
            }
            this.m_defenderAlliance = stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_defenderAlliance?.Decode(stream);
            this.m_value48 = stream.ReadVInt();
            this.m_value52 = stream.ReadVInt();
            this.m_value24 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_seasonId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_raidId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_attackerAlliance = stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_attackerAlliance?.Decode(stream);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_districts != null);
            if (this.m_districts != null)
            {
                encoder.WriteVInt(this.m_districts.Size());
                for (int i = 0; i < this.m_districts.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_districts[i] != null);
                    this.m_districts[i]?.Encode(encoder);
                }
            }
            encoder.WriteBoolean(this.m_defenderAlliance != null);
            this.m_defenderAlliance?.Encode(encoder);
            encoder.WriteVInt(this.m_value48);
            encoder.WriteVInt(this.m_value52);
            encoder.WriteBoolean(this.m_value24 != null);
            if (this.m_value24 != null)
                encoder.WriteLong(this.m_value24);
            encoder.WriteBoolean(this.m_seasonId != null);
            if (this.m_seasonId != null)
                encoder.WriteLong(this.m_seasonId);
            encoder.WriteBoolean(this.m_raidId != null);
            if (this.m_raidId != null)
                encoder.WriteLong(this.m_raidId);
            encoder.WriteBoolean(this.m_attackerAlliance != null);
            this.m_attackerAlliance?.Encode(encoder);
        }
    }
}
