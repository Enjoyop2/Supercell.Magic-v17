namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 CapitalRaidDataMessage (0x100d28a54 / 0x100d28c3c).</summary>
    public sealed class CapitalRaidDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20838;

        private CapitalRaidAllianceEntry m_value152;
        private LogicArrayList<CapitalRaidDistrictEntry> m_capitalRaidDistrictEntries;
        private LogicArrayList<CapitalRaidStreamEntry> m_capitalRaidStreamEntries;
        private CapitalRaidAllianceEntry m_value160;
        private CapitalRaidHeaderData m_capitalRaidHeaderData;

        public CapitalRaidDataMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public CapitalRaidAllianceEntry GetValue152() => this.m_value152;

        public void SetValue152(CapitalRaidAllianceEntry value) => this.m_value152 = value;

        public LogicArrayList<CapitalRaidDistrictEntry> GetCapitalRaidDistrictEntries() => this.m_capitalRaidDistrictEntries;

        public void SetCapitalRaidDistrictEntries(LogicArrayList<CapitalRaidDistrictEntry> value) => this.m_capitalRaidDistrictEntries = value;

        public LogicArrayList<CapitalRaidStreamEntry> GetCapitalRaidStreamEntries() => this.m_capitalRaidStreamEntries;

        public void SetCapitalRaidStreamEntries(LogicArrayList<CapitalRaidStreamEntry> value) => this.m_capitalRaidStreamEntries = value;

        public CapitalRaidAllianceEntry GetValue160() => this.m_value160;

        public void SetValue160(CapitalRaidAllianceEntry value) => this.m_value160 = value;

        public CapitalRaidHeaderData GetCapitalRaidHeaderData() => this.m_capitalRaidHeaderData;

        public void SetCapitalRaidHeaderData(CapitalRaidHeaderData value) => this.m_capitalRaidHeaderData = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_value152?.Decode(this.m_stream);
            this.m_capitalRaidDistrictEntries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemCount())
                    Debugger.Error("Too many items in array decode.");
                this.m_capitalRaidDistrictEntries = new LogicArrayList<CapitalRaidDistrictEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidDistrictEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidDistrictEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_capitalRaidDistrictEntries.Add(item);
                }
            }
            this.m_capitalRaidStreamEntries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 1024)
                    Debugger.Error("Too many items in array decode.");
                this.m_capitalRaidStreamEntries = new LogicArrayList<CapitalRaidStreamEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidStreamEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidStreamEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_capitalRaidStreamEntries.Add(item);
                }
            }
            this.m_value160 = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_value160?.Decode(this.m_stream);
            this.m_capitalRaidHeaderData = this.m_stream.ReadBoolean() ? new CapitalRaidHeaderData() : null;
            this.m_capitalRaidHeaderData?.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value152 != null);
            this.m_value152?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_capitalRaidDistrictEntries != null);
            if (this.m_capitalRaidDistrictEntries != null)
            {
                this.m_stream.WriteVInt(this.m_capitalRaidDistrictEntries.Size());
                for (int i = 0; i < this.m_capitalRaidDistrictEntries.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_capitalRaidDistrictEntries[i] != null);
                    this.m_capitalRaidDistrictEntries[i]?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteBoolean(this.m_capitalRaidStreamEntries != null);
            if (this.m_capitalRaidStreamEntries != null)
            {
                this.m_stream.WriteVInt(this.m_capitalRaidStreamEntries.Size());
                for (int i = 0; i < this.m_capitalRaidStreamEntries.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_capitalRaidStreamEntries[i] != null);
                    this.m_capitalRaidStreamEntries[i]?.Encode(this.m_stream);
                }
            }
            this.m_stream.WriteBoolean(this.m_value160 != null);
            this.m_value160?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_capitalRaidHeaderData != null);
            this.m_capitalRaidHeaderData?.Encode(this.m_stream);
        }
    }
}
