using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100cdf398.</summary>
	public sealed class WarLeagueWarEntry
	{
		private LogicLong m_allianceIdA;
		private LogicLong m_allianceIdB;
		private int m_warDay;
		private int m_value20;
		private int m_allianceAStars;
		private int m_allianceADestructionPercentage;
		private int m_allianceAAttacks;
		private int m_allianceBStars;
		private int m_allianceBDestructionPercentage;
		private int m_allianceBAttacks;
		private int m_prepDayStartTime;
		private LogicArrayList<LogicWarStats> m_warStats;

		public void Decode(ByteStream stream)
		{
			m_allianceIdA = stream.ReadLong();
			m_allianceIdB = stream.ReadLong();
			m_warDay = stream.ReadInt();
			m_value20 = stream.ReadInt();
			m_allianceAStars = stream.ReadVInt();
			m_allianceADestructionPercentage = stream.ReadVInt();
			m_allianceAAttacks = stream.ReadVInt();
			m_allianceBStars = stream.ReadVInt();
			m_allianceBDestructionPercentage = stream.ReadVInt();
			m_allianceBAttacks = stream.ReadVInt();
			m_prepDayStartTime = stream.ReadInt();
			int warStatsCount = stream.ReadInt();
			if (warStatsCount >= 500)
				Debugger.Error("Too many war stat entries");
			m_warStats = warStatsCount < 0 ? null : new LogicArrayList<LogicWarStats>();
			for (int i = 0; i < warStatsCount; i++)
			{
				LogicWarStats entry = new LogicWarStats();
				entry.Decode(stream);
				m_warStats.Add(entry);
			}
		}

		public void Encode(ByteStream encoder)
		{
			encoder.WriteLong(m_allianceIdA);
			encoder.WriteLong(m_allianceIdB);
			encoder.WriteInt(m_warDay);
			encoder.WriteInt(m_value20);
			encoder.WriteVInt(m_allianceAStars);
			encoder.WriteVInt(m_allianceADestructionPercentage);
			encoder.WriteVInt(m_allianceAAttacks);
			encoder.WriteVInt(m_allianceBStars);
			encoder.WriteVInt(m_allianceBDestructionPercentage);
			encoder.WriteVInt(m_allianceBAttacks);
			encoder.WriteInt(m_prepDayStartTime);
			int warStatsCount = m_warStats?.Size() ?? -1;
			encoder.WriteInt(warStatsCount);
			for (int i = 0; i < warStatsCount; i++)
				m_warStats[i].Encode(encoder);
		}

		public void Destruct()
		{
			m_allianceIdA = null;
			m_allianceIdB = null;
			m_warDay = 0;
			m_value20 = 0;
			m_allianceAStars = 0;
			m_allianceADestructionPercentage = 0;
			m_allianceAAttacks = 0;
			m_allianceBStars = 0;
			m_allianceBDestructionPercentage = 0;
			m_allianceBAttacks = 0;
			m_prepDayStartTime = 0;
			m_warStats = null;
		}

		public LogicLong GetAllianceIdA() => m_allianceIdA;

		public void SetAllianceIdA(LogicLong value) => m_allianceIdA = value;

		public LogicLong GetAllianceIdB() => m_allianceIdB;

		public void SetAllianceIdB(LogicLong value) => m_allianceIdB = value;

		public int GetWarDay() => m_warDay;

		public void SetWarDay(int value) => m_warDay = value;

		public int GetValue20() => m_value20;

		public void SetValue20(int value) => m_value20 = value;

		public int GetAllianceAStars() => m_allianceAStars;

		public void SetAllianceAStars(int value) => m_allianceAStars = value;

		public int GetAllianceADestructionPercentage() => m_allianceADestructionPercentage;

		public void SetAllianceADestructionPercentage(int value) => m_allianceADestructionPercentage = value;

		public int GetAllianceAAttacks() => m_allianceAAttacks;

		public void SetAllianceAAttacks(int value) => m_allianceAAttacks = value;

		public int GetAllianceBStars() => m_allianceBStars;

		public void SetAllianceBStars(int value) => m_allianceBStars = value;

		public int GetAllianceBDestructionPercentage() => m_allianceBDestructionPercentage;

		public void SetAllianceBDestructionPercentage(int value) => m_allianceBDestructionPercentage = value;

		public int GetAllianceBAttacks() => m_allianceBAttacks;

		public void SetAllianceBAttacks(int value) => m_allianceBAttacks = value;

		public int GetPrepDayStartTime() => m_prepDayStartTime;

		public void SetPrepDayStartTime(int value) => m_prepDayStartTime = value;

		public LogicArrayList<LogicWarStats> GetWarStats() => m_warStats;

		public void SetWarStats(LogicArrayList<LogicWarStats> value) => m_warStats = value;

		public void AddLogicWarStats(LogicWarStats value)
		{
			m_warStats ??= new LogicArrayList<LogicWarStats>();
			m_warStats.Add(value);
		}

		public LogicArrayList<LogicWarStats> PeekWarStats() => m_warStats;

		public int GetResult()
		{
			if (m_value20 != 2)
				return 0;
			if (WarLeagueResultUtil.IsWinner(m_allianceAStars, m_allianceADestructionPercentage, m_allianceBStars, m_allianceBDestructionPercentage))
				return 1;
			return WarLeagueResultUtil.IsWinner(m_allianceBStars, m_allianceBDestructionPercentage, m_allianceAStars, m_allianceADestructionPercentage) ? 2 : 3;
		}

		public bool DidAllianceWin(LogicLong id)
		{
			return LogicLong.Equals(m_allianceIdA, id) ? GetResult() == 1 : LogicLong.Equals(m_allianceIdB, id) && GetResult() == 2;
		}
	}
}