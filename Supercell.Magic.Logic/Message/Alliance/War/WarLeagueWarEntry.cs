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
		private int i_warDay;
		private int i_value20;
		private int i_allianceAStars;
		private int i_allianceADestructionPercentage;
		private int i_allianceAAttacks;
		private int i_allianceBStars;
		private int i_allianceBDestructionPercentage;
		private int i_allianceBAttacks;
		private int i_prepDayStartTime;
		private LogicArrayList<LogicWarStats> m_warStats;

		public void Decode(ByteStream stream)
		{
			m_allianceIdA = stream.ReadLong();
			m_allianceIdB = stream.ReadLong();
			i_warDay = stream.ReadInt();
			i_value20 = stream.ReadInt();
			i_allianceAStars = stream.ReadVInt();
			i_allianceADestructionPercentage = stream.ReadVInt();
			i_allianceAAttacks = stream.ReadVInt();
			i_allianceBStars = stream.ReadVInt();
			i_allianceBDestructionPercentage = stream.ReadVInt();
			i_allianceBAttacks = stream.ReadVInt();
			i_prepDayStartTime = stream.ReadInt();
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
			encoder.WriteInt(i_warDay);
			encoder.WriteInt(i_value20);
			encoder.WriteVInt(i_allianceAStars);
			encoder.WriteVInt(i_allianceADestructionPercentage);
			encoder.WriteVInt(i_allianceAAttacks);
			encoder.WriteVInt(i_allianceBStars);
			encoder.WriteVInt(i_allianceBDestructionPercentage);
			encoder.WriteVInt(i_allianceBAttacks);
			encoder.WriteInt(i_prepDayStartTime);
			int warStatsCount = m_warStats?.Size() ?? -1;
			encoder.WriteInt(warStatsCount);
			for (int i = 0; i < warStatsCount; i++)
				m_warStats[i].Encode(encoder);
		}

		public void Destruct()
		{
			m_allianceIdA = null;
			m_allianceIdB = null;
			i_warDay = 0;
			i_value20 = 0;
			i_allianceAStars = 0;
			i_allianceADestructionPercentage = 0;
			i_allianceAAttacks = 0;
			i_allianceBStars = 0;
			i_allianceBDestructionPercentage = 0;
			i_allianceBAttacks = 0;
			i_prepDayStartTime = 0;
			m_warStats = null;
		}

		public LogicLong GetAllianceIdA() => m_allianceIdA;

		public void SetAllianceIdA(LogicLong value) => m_allianceIdA = value;

		public LogicLong GetAllianceIdB() => m_allianceIdB;

		public void SetAllianceIdB(LogicLong value) => m_allianceIdB = value;

		public int GetWarDay() => i_warDay;

		public void SetWarDay(int value) => i_warDay = value;

		public int GetValue20() => i_value20;

		public void SetValue20(int value) => i_value20 = value;

		public int GetAllianceAStars() => i_allianceAStars;

		public void SetAllianceAStars(int value) => i_allianceAStars = value;

		public int GetAllianceADestructionPercentage() => i_allianceADestructionPercentage;

		public void SetAllianceADestructionPercentage(int value) => i_allianceADestructionPercentage = value;

		public int GetAllianceAAttacks() => i_allianceAAttacks;

		public void SetAllianceAAttacks(int value) => i_allianceAAttacks = value;

		public int GetAllianceBStars() => i_allianceBStars;

		public void SetAllianceBStars(int value) => i_allianceBStars = value;

		public int GetAllianceBDestructionPercentage() => i_allianceBDestructionPercentage;

		public void SetAllianceBDestructionPercentage(int value) => i_allianceBDestructionPercentage = value;

		public int GetAllianceBAttacks() => i_allianceBAttacks;

		public void SetAllianceBAttacks(int value) => i_allianceBAttacks = value;

		public int GetPrepDayStartTime() => i_prepDayStartTime;

		public void SetPrepDayStartTime(int value) => i_prepDayStartTime = value;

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
			if (i_value20 != 2)
				return 0;
			if (WarLeagueResultUtil.IsWinner(i_allianceAStars, i_allianceADestructionPercentage, i_allianceBStars, i_allianceBDestructionPercentage))
				return 1;
			return WarLeagueResultUtil.IsWinner(i_allianceBStars, i_allianceBDestructionPercentage, i_allianceAStars, i_allianceADestructionPercentage) ? 2 : 3;
		}

		public bool DidAllianceWin(LogicLong id)
		{
			return LogicLong.Equals(m_allianceIdA, id) ? GetResult() == 1 : LogicLong.Equals(m_allianceIdB, id) && GetResult() == 2;
		}
	}
}