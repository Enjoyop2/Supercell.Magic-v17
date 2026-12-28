namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 CapitalRaidSummaryEntry (0x100d4240c / 0x100d425cc).</summary>
    public sealed class CapitalRaidSummaryEntry
    {
        private LogicArrayList<CapitalRaidDistrictSummaryEntry> m_value40;
        private LogicLong m_value24;
        private CapitalRaidAllianceEntry m_value32;
        private int m_value52;
        private LogicLong m_value8;
        private CapitalRaidAllianceEntry m_value16;
        private LogicLong m_value0;
        private int m_value48;

        public LogicArrayList<CapitalRaidDistrictSummaryEntry> GetValue40() => this.m_value40;

        public void SetValue40(LogicArrayList<CapitalRaidDistrictSummaryEntry> value) => this.m_value40 = value;

        public LogicLong GetValue24() => this.m_value24;

        public void SetValue24(LogicLong value) => this.m_value24 = value;

        public CapitalRaidAllianceEntry GetValue32() => this.m_value32;

        public void SetValue32(CapitalRaidAllianceEntry value) => this.m_value32 = value;

        public int GetValue52() => this.m_value52;

        public void SetValue52(int value) => this.m_value52 = value;

        public LogicLong GetValue8() => this.m_value8;

        public void SetValue8(LogicLong value) => this.m_value8 = value;

        public CapitalRaidAllianceEntry GetValue16() => this.m_value16;

        public void SetValue16(CapitalRaidAllianceEntry value) => this.m_value16 = value;

        public LogicLong GetValue0() => this.m_value0;

        public void SetValue0(LogicLong value) => this.m_value0 = value;

        public int GetValue48() => this.m_value48;

        public void SetValue48(int value) => this.m_value48 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value40 = null;
            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                if (count > LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemCount())
                    Debugger.Error("Too many items in array decode.");
                this.m_value40 = new LogicArrayList<CapitalRaidDistrictSummaryEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidDistrictSummaryEntry item = null;
                    if (stream.ReadBoolean())
                    {
                        item = new CapitalRaidDistrictSummaryEntry();
                        item.Decode(stream);
                    }
                    this.m_value40.Add(item);
                }
            }
            this.m_value24 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value32 = stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_value32?.Decode(stream);
            this.m_value52 = stream.ReadVInt();
            this.m_value8 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value16 = stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_value16?.Decode(stream);
            this.m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value48 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_value40 != null);
            if (this.m_value40 != null)
            {
                encoder.WriteVInt(this.m_value40.Size());
                for (int i = 0; i < this.m_value40.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_value40[i] != null);
                    this.m_value40[i]?.Encode(encoder);
                }
            }
            encoder.WriteBoolean(this.m_value24 != null);
            if (this.m_value24 != null)
                encoder.WriteLong(this.m_value24);
            encoder.WriteBoolean(this.m_value32 != null);
            this.m_value32?.Encode(encoder);
            encoder.WriteVInt(this.m_value52);
            encoder.WriteBoolean(this.m_value8 != null);
            if (this.m_value8 != null)
                encoder.WriteLong(this.m_value8);
            encoder.WriteBoolean(this.m_value16 != null);
            this.m_value16?.Encode(encoder);
            encoder.WriteBoolean(this.m_value0 != null);
            if (this.m_value0 != null)
                encoder.WriteLong(this.m_value0);
            encoder.WriteVInt(this.m_value48);
        }
    }
}
