namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalRaidDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27376;

        private CapitalRaidAllianceEntry m_attackerAlliance;
        private LogicArrayList<CapitalRaidDistrictEntry> m_capitalRaidDistrictEntries;
        private LogicArrayList<CapitalRaidStreamEntry> m_capitalRaidStreamEntries;
        private CapitalRaidAllianceEntry m_defenderAlliance;
        private CapitalRaidHeaderData m_capitalRaidHeaderData;

        public CapitalRaidDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public CapitalRaidAllianceEntry GetAttackerAlliance() => this.m_attackerAlliance;

        public void SetAttackerAlliance(CapitalRaidAllianceEntry value) => this.m_attackerAlliance = value;

        public LogicArrayList<CapitalRaidDistrictEntry> GetCapitalRaidDistrictEntries() => this.m_capitalRaidDistrictEntries;

        public void SetCapitalRaidDistrictEntries(LogicArrayList<CapitalRaidDistrictEntry> value) => this.m_capitalRaidDistrictEntries = value;

        public LogicArrayList<CapitalRaidStreamEntry> GetCapitalRaidStreamEntries() => this.m_capitalRaidStreamEntries;

        public void SetCapitalRaidStreamEntries(LogicArrayList<CapitalRaidStreamEntry> value) => this.m_capitalRaidStreamEntries = value;

        public CapitalRaidAllianceEntry GetDefenderAlliance() => this.m_defenderAlliance;

        public void SetDefenderAlliance(CapitalRaidAllianceEntry value) => this.m_defenderAlliance = value;

        public CapitalRaidHeaderData GetCapitalRaidHeaderData() => this.m_capitalRaidHeaderData;

        public void SetCapitalRaidHeaderData(CapitalRaidHeaderData value) => this.m_capitalRaidHeaderData = value;

        public override void Decode()
        {
            base.Decode();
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
            this.m_capitalRaidHeaderData = this.m_stream.ReadBoolean() ? new CapitalRaidHeaderData() : null;
            this.m_capitalRaidHeaderData?.Decode(this.m_stream);
            this.m_attackerAlliance = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_attackerAlliance?.Decode(this.m_stream);
            this.m_defenderAlliance = this.m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
            this.m_defenderAlliance?.Decode(this.m_stream);
            this.m_capitalRaidDistrictEntries = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                var districtTable = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT);
                if (districtTable != null && count > districtTable.GetItemCount())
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
        }

        public override void Encode()
        {
            base.Encode();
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
            this.m_stream.WriteBoolean(this.m_capitalRaidHeaderData != null);
            this.m_capitalRaidHeaderData?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_attackerAlliance != null);
            this.m_attackerAlliance?.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_defenderAlliance != null);
            this.m_defenderAlliance?.Encode(this.m_stream);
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
        }
    }
}
