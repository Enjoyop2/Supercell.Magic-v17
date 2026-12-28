namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode at 0x100ce18f4.</summary>
    public sealed class WarLeagueWarHeaderUpdatedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29026;

        private WarLeagueHeaderData m_warLeagueHeaderData;
        private LogicArrayList<WarLeagueAllianceEntry> m_updatedWarLeagueAllianceEntries;

        public WarLeagueWarHeaderUpdatedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_warLeagueHeaderData = new WarLeagueHeaderData();
            this.m_warLeagueHeaderData.Decode(this.m_stream);
            int updatedWarLeagueAllianceEntriesCount = this.m_stream.ReadVInt();
            // Game.i64 0x100ce1988 checks for overflow despite the reversed wording in the error.
            if (updatedWarLeagueAllianceEntriesCount >= 0 && updatedWarLeagueAllianceEntriesCount > this.m_warLeagueHeaderData.GetWarBracketSize())
                Debugger.Error("Number of alliances cannot be smaller than war league bracket size");
            this.m_updatedWarLeagueAllianceEntries = updatedWarLeagueAllianceEntriesCount < 0 ? null : new LogicArrayList<WarLeagueAllianceEntry>();
            for (int i = 0; i < updatedWarLeagueAllianceEntriesCount; i++)
            {
                WarLeagueAllianceEntry entry = new WarLeagueAllianceEntry();
                entry.Decode(this.m_stream);
                this.m_updatedWarLeagueAllianceEntries.Add(entry);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_warLeagueHeaderData.Encode(this.m_stream);
            int updatedWarLeagueAllianceEntriesCount = this.m_updatedWarLeagueAllianceEntries?.Size() ?? -1;
            this.m_stream.WriteVInt(updatedWarLeagueAllianceEntriesCount);
            for (int i = 0; i < updatedWarLeagueAllianceEntriesCount; i++)
                this.m_updatedWarLeagueAllianceEntries[i].Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 45;

        public override void Destruct()
        {
            base.Destruct();
            this.m_warLeagueHeaderData = null;
            this.m_updatedWarLeagueAllianceEntries = null;
        }

        public WarLeagueHeaderData GetWarLeagueHeaderData() => this.m_warLeagueHeaderData;

        public void SetWarLeagueHeaderData(WarLeagueHeaderData value) => this.m_warLeagueHeaderData = value;

        public WarLeagueHeaderData RemoveWarLeagueHeaderData()
        {
            WarLeagueHeaderData value = this.m_warLeagueHeaderData;
            this.m_warLeagueHeaderData = null;
            return value;
        }

        public LogicArrayList<WarLeagueAllianceEntry> GetUpdatedWarLeagueAllianceEntries() => this.m_updatedWarLeagueAllianceEntries;

        public void SetUpdatedWarLeagueAllianceEntries(LogicArrayList<WarLeagueAllianceEntry> value) => this.m_updatedWarLeagueAllianceEntries = value;

        public void AddWarLeagueAllianceEntry(WarLeagueAllianceEntry value)
        {
            this.m_updatedWarLeagueAllianceEntries ??= new LogicArrayList<WarLeagueAllianceEntry>();
            this.m_updatedWarLeagueAllianceEntries.Add(value);
        }

        public LogicArrayList<WarLeagueAllianceEntry> RemoveUpdatedWarLeagueAllianceEntries()
        {
            LogicArrayList<WarLeagueAllianceEntry> value = this.m_updatedWarLeagueAllianceEntries;
            this.m_updatedWarLeagueAllianceEntries = null;
            return value;
        }
    }
}
