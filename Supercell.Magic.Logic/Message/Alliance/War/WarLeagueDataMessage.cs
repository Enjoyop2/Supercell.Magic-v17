namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode at 0x100cdac90.</summary>
    public sealed class WarLeagueDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29024;

        private WarLeagueHeaderData m_warLeagueHeaderData;
        private LogicArrayList<WarLeagueAllianceEntry> m_warLeagueAllianceEntryList;
        private LogicArrayList<WarLeagueWarEntry> m_warLeagueWarEntryList;

        public WarLeagueDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_warLeagueHeaderData = new WarLeagueHeaderData();
            this.m_warLeagueHeaderData.Decode(this.m_stream);
            int warLeagueAllianceEntryListCount = this.m_stream.ReadInt();
            this.m_warLeagueAllianceEntryList = new LogicArrayList<WarLeagueAllianceEntry>();
            for (int i = 0; i < warLeagueAllianceEntryListCount; i++)
            {
                WarLeagueAllianceEntry entry = new WarLeagueAllianceEntry();
                entry.Decode(this.m_stream);
                this.m_warLeagueAllianceEntryList.Add(entry);
            }
            int warLeagueWarEntryListCount = this.m_stream.ReadInt();
            this.m_warLeagueWarEntryList = new LogicArrayList<WarLeagueWarEntry>();
            for (int i = 0; i < warLeagueWarEntryListCount; i++)
            {
                WarLeagueWarEntry entry = new WarLeagueWarEntry();
                entry.Decode(this.m_stream);
                this.m_warLeagueWarEntryList.Add(entry);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_warLeagueHeaderData.Encode(this.m_stream);
            int warLeagueAllianceEntryListCount = this.m_warLeagueAllianceEntryList.Size();
            this.m_stream.WriteInt(warLeagueAllianceEntryListCount);
            for (int i = 0; i < warLeagueAllianceEntryListCount; i++)
                this.m_warLeagueAllianceEntryList[i].Encode(this.m_stream);
            int warLeagueWarEntryListCount = this.m_warLeagueWarEntryList.Size();
            this.m_stream.WriteInt(warLeagueWarEntryListCount);
            for (int i = 0; i < warLeagueWarEntryListCount; i++)
                this.m_warLeagueWarEntryList[i].Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 45;

        public override void Destruct()
        {
            base.Destruct();
            this.m_warLeagueHeaderData = null;
            this.m_warLeagueAllianceEntryList = null;
            this.m_warLeagueWarEntryList = null;
        }

        public WarLeagueHeaderData GetWarLeagueHeaderData() => this.m_warLeagueHeaderData;

        public void SetWarLeagueHeaderData(WarLeagueHeaderData value) => this.m_warLeagueHeaderData = value;

        public WarLeagueHeaderData RemoveWarLeagueHeaderData()
        {
            WarLeagueHeaderData value = this.m_warLeagueHeaderData;
            this.m_warLeagueHeaderData = null;
            return value;
        }

        public LogicArrayList<WarLeagueAllianceEntry> GetWarLeagueAllianceEntryList() => this.m_warLeagueAllianceEntryList;

        public void SetWarLeagueAllianceEntryList(LogicArrayList<WarLeagueAllianceEntry> value) => this.m_warLeagueAllianceEntryList = value;

        public void AddWarLeagueAllianceEntry(WarLeagueAllianceEntry value)
        {
            this.m_warLeagueAllianceEntryList ??= new LogicArrayList<WarLeagueAllianceEntry>();
            this.m_warLeagueAllianceEntryList.Add(value);
        }

        public LogicArrayList<WarLeagueAllianceEntry> RemoveWarLeagueAllianceEntryList()
        {
            LogicArrayList<WarLeagueAllianceEntry> value = this.m_warLeagueAllianceEntryList;
            this.m_warLeagueAllianceEntryList = null;
            return value;
        }

        public LogicArrayList<WarLeagueWarEntry> GetWarLeagueWarEntryList() => this.m_warLeagueWarEntryList;

        public void SetWarLeagueWarEntryList(LogicArrayList<WarLeagueWarEntry> value) => this.m_warLeagueWarEntryList = value;

        public void AddWarLeagueWarEntry(WarLeagueWarEntry value)
        {
            this.m_warLeagueWarEntryList ??= new LogicArrayList<WarLeagueWarEntry>();
            this.m_warLeagueWarEntryList.Add(value);
        }

        public LogicArrayList<WarLeagueWarEntry> RemoveWarLeagueWarEntryList()
        {
            LogicArrayList<WarLeagueWarEntry> value = this.m_warLeagueWarEntryList;
            this.m_warLeagueWarEntryList = null;
            return value;
        }
    }
}
