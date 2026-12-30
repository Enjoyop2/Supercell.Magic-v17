using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100cd8388.</summary>
	public sealed class WarLeagueAllianceEntry
	{
		private LogicLong m_allianceId;
		private string m_allianceName = string.Empty;
		private int i_allianceBadgeData;
		private int i_allianceExpLevel;
		private bool b_value60;
		private int i_value64;
		private int i_value68;
		private LogicArrayList<AllianceWarMemberEntry> m_memberList;
		private LogicArrayList<LogicMultiWarStats> m_warLeagueStats;

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_allianceName = stream.ReadStringReference(900000);
			i_allianceBadgeData = stream.ReadInt();
			i_allianceExpLevel = stream.ReadInt();
			b_value60 = stream.ReadBoolean();
			i_value64 = stream.ReadInt();
			i_value68 = stream.ReadInt();
			int memberListCount = stream.ReadInt();
			if ((uint)memberListCount >= 51)
				Debugger.Error("Invalid amount of alliance member entries for WarLeagueAllianceEntry");
			m_memberList = new LogicArrayList<AllianceWarMemberEntry>();
			for (int i = 0; i < memberListCount; i++)
			{
				AllianceWarMemberEntry entry = new AllianceWarMemberEntry();
				entry.Decode(stream);
				m_memberList.Add(entry);
			}
			int warLeagueStatsCount = stream.ReadInt();
			if (warLeagueStatsCount >= 51)
				Debugger.Error("Invalid amount of alliance member entries for war league stats");
			m_warLeagueStats = warLeagueStatsCount < 0 ? null : new LogicArrayList<LogicMultiWarStats>();
			for (int i = 0; i < warLeagueStatsCount; i++)
			{
				LogicMultiWarStats entry = new LogicMultiWarStats();
				entry.Decode(stream);
				m_warLeagueStats.Add(entry);
			}
		}

		public void Encode(ByteStream encoder)
		{
			encoder.WriteLong(m_allianceId);
			encoder.WriteStringReference(m_allianceName);
			encoder.WriteInt(i_allianceBadgeData);
			encoder.WriteInt(i_allianceExpLevel);
			encoder.WriteBoolean(b_value60);
			encoder.WriteInt(i_value64);
			encoder.WriteInt(i_value68);
			int memberListCount = m_memberList.Size();
			encoder.WriteInt(memberListCount);
			for (int i = 0; i < memberListCount; i++)
				m_memberList[i].Encode(encoder);
			int warLeagueStatsCount = m_warLeagueStats?.Size() ?? -1;
			encoder.WriteInt(warLeagueStatsCount);
			for (int i = 0; i < warLeagueStatsCount; i++)
				m_warLeagueStats[i].Encode(encoder);
		}

		public void Destruct()
		{
			m_allianceId = null;
			m_allianceName = string.Empty;
			i_allianceBadgeData = 0;
			i_allianceExpLevel = 0;
			b_value60 = false;
			i_value64 = 0;
			i_value68 = 0;
			m_memberList = null;
			m_warLeagueStats = null;
		}

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public string GetAllianceName() => m_allianceName;

		public void SetAllianceName(string value) => m_allianceName = value;

		public int GetAllianceBadgeData() => i_allianceBadgeData;

		public void SetAllianceBadgeData(int value) => i_allianceBadgeData = value;

		public int GetAllianceExpLevel() => i_allianceExpLevel;

		public void SetAllianceExpLevel(int value) => i_allianceExpLevel = value;

		public bool GetValue60() => b_value60;

		public void SetValue60(bool value) => b_value60 = value;

		public int GetValue64() => i_value64;

		public void SetValue64(int value) => i_value64 = value;

		public int GetValue68() => i_value68;

		public void SetValue68(int value) => i_value68 = value;

		public LogicArrayList<AllianceWarMemberEntry> PeekMemberList() => m_memberList;

		public LogicArrayList<LogicMultiWarStats> PeekWarLeagueStats() => m_warLeagueStats;

		public LogicArrayList<AllianceWarMemberEntry> GetMemberList() => m_memberList;

		public void SetMemberList(LogicArrayList<AllianceWarMemberEntry> value) => m_memberList = value;

		public void AddAllianceWarMemberEntry(AllianceWarMemberEntry value)
		{
			m_memberList ??= new LogicArrayList<AllianceWarMemberEntry>();
			m_memberList.Add(value);
		}

		public LogicArrayList<AllianceWarMemberEntry> RemoveMemberList()
		{
			LogicArrayList<AllianceWarMemberEntry> value = m_memberList;
			m_memberList = null;
			return value;
		}

		public LogicArrayList<LogicMultiWarStats> GetWarLeagueStats() => m_warLeagueStats;

		public void SetWarLeagueStats(LogicArrayList<LogicMultiWarStats> value) => m_warLeagueStats = value;

		public void AddLogicMultiWarStats(LogicMultiWarStats value)
		{
			m_warLeagueStats ??= new LogicArrayList<LogicMultiWarStats>();
			m_warLeagueStats.Add(value);
		}

		public LogicArrayList<LogicMultiWarStats> RemoveWarLeagueStats()
		{
			LogicArrayList<LogicMultiWarStats> value = m_warLeagueStats;
			m_warLeagueStats = null;
			return value;
		}
	}
}