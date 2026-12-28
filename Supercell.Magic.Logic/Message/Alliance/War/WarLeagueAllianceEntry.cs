namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode at 0x100cd8388.</summary>
    public sealed class WarLeagueAllianceEntry
    {
        private LogicLong m_allianceId;
        private string m_allianceName = string.Empty;
        private int m_allianceBadgeData;
        private int m_allianceExpLevel;
        private bool m_value60;
        private int m_value64;
        private int m_value68;
        private LogicArrayList<AllianceWarMemberEntry> m_memberList;
        private LogicArrayList<LogicMultiWarStats> m_warLeagueStats;

        public void Decode(ByteStream stream)
        {
            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadStringReference(900000);
            this.m_allianceBadgeData = stream.ReadInt();
            this.m_allianceExpLevel = stream.ReadInt();
            this.m_value60 = stream.ReadBoolean();
            this.m_value64 = stream.ReadInt();
            this.m_value68 = stream.ReadInt();
            int memberListCount = stream.ReadInt();
            if ((uint)memberListCount >= 51)
                Debugger.Error("Invalid amount of alliance member entries for WarLeagueAllianceEntry");
            this.m_memberList = new LogicArrayList<AllianceWarMemberEntry>();
            for (int i = 0; i < memberListCount; i++)
            {
                AllianceWarMemberEntry entry = new AllianceWarMemberEntry();
                entry.Decode(stream);
                this.m_memberList.Add(entry);
            }
            int warLeagueStatsCount = stream.ReadInt();
            if (warLeagueStatsCount >= 51)
                Debugger.Error("Invalid amount of alliance member entries for war league stats");
            this.m_warLeagueStats = warLeagueStatsCount < 0 ? null : new LogicArrayList<LogicMultiWarStats>();
            for (int i = 0; i < warLeagueStatsCount; i++)
            {
                LogicMultiWarStats entry = new LogicMultiWarStats();
                entry.Decode(stream);
                this.m_warLeagueStats.Add(entry);
            }
        }

        public void Encode(ByteStream encoder)
        {
            encoder.WriteLong(this.m_allianceId);
            encoder.WriteStringReference(this.m_allianceName);
            encoder.WriteInt(this.m_allianceBadgeData);
            encoder.WriteInt(this.m_allianceExpLevel);
            encoder.WriteBoolean(this.m_value60);
            encoder.WriteInt(this.m_value64);
            encoder.WriteInt(this.m_value68);
            int memberListCount = this.m_memberList.Size();
            encoder.WriteInt(memberListCount);
            for (int i = 0; i < memberListCount; i++)
                this.m_memberList[i].Encode(encoder);
            int warLeagueStatsCount = this.m_warLeagueStats?.Size() ?? -1;
            encoder.WriteInt(warLeagueStatsCount);
            for (int i = 0; i < warLeagueStatsCount; i++)
                this.m_warLeagueStats[i].Encode(encoder);
        }

        public void Destruct()
        {
            this.m_allianceId = null;
            this.m_allianceName = string.Empty;
            this.m_allianceBadgeData = 0;
            this.m_allianceExpLevel = 0;
            this.m_value60 = false;
            this.m_value64 = 0;
            this.m_value68 = 0;
            this.m_memberList = null;
            this.m_warLeagueStats = null;
        }

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public string GetAllianceName() => this.m_allianceName;

        public void SetAllianceName(string value) => this.m_allianceName = value;

        public int GetAllianceBadgeData() => this.m_allianceBadgeData;

        public void SetAllianceBadgeData(int value) => this.m_allianceBadgeData = value;

        public int GetAllianceExpLevel() => this.m_allianceExpLevel;

        public void SetAllianceExpLevel(int value) => this.m_allianceExpLevel = value;

        public bool GetValue60() => this.m_value60;

        public void SetValue60(bool value) => this.m_value60 = value;

        public int GetValue64() => this.m_value64;

        public void SetValue64(int value) => this.m_value64 = value;

        public int GetValue68() => this.m_value68;

        public void SetValue68(int value) => this.m_value68 = value;

        public LogicArrayList<AllianceWarMemberEntry> PeekMemberList() => this.m_memberList;

        public LogicArrayList<LogicMultiWarStats> PeekWarLeagueStats() => this.m_warLeagueStats;

        public LogicArrayList<AllianceWarMemberEntry> GetMemberList() => this.m_memberList;

        public void SetMemberList(LogicArrayList<AllianceWarMemberEntry> value) => this.m_memberList = value;

        public void AddAllianceWarMemberEntry(AllianceWarMemberEntry value)
        {
            this.m_memberList ??= new LogicArrayList<AllianceWarMemberEntry>();
            this.m_memberList.Add(value);
        }

        public LogicArrayList<AllianceWarMemberEntry> RemoveMemberList()
        {
            LogicArrayList<AllianceWarMemberEntry> value = this.m_memberList;
            this.m_memberList = null;
            return value;
        }

        public LogicArrayList<LogicMultiWarStats> GetWarLeagueStats() => this.m_warLeagueStats;

        public void SetWarLeagueStats(LogicArrayList<LogicMultiWarStats> value) => this.m_warLeagueStats = value;

        public void AddLogicMultiWarStats(LogicMultiWarStats value)
        {
            this.m_warLeagueStats ??= new LogicArrayList<LogicMultiWarStats>();
            this.m_warLeagueStats.Add(value);
        }

        public LogicArrayList<LogicMultiWarStats> RemoveWarLeagueStats()
        {
            LogicArrayList<LogicMultiWarStats> value = this.m_warLeagueStats;
            this.m_warLeagueStats = null;
            return value;
        }
    }
}
