using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100cdc0c0.</summary>
	public sealed class WarLeagueHeaderData
	{
		private LogicLong m_warLeagueId;
		private int m_warLeagueState;
		private int m_warLeagueType;
		private int m_warDay;
		private int m_maxWarDays;
		private int m_value32;
		private int m_value36;
		private int m_warDuration;
		private int m_warSize;
		private int m_warBracketSize;
		private int m_value52;
		private int m_value56;
		private int m_value60;
		private int m_value64;

		public void Decode(ByteStream stream)
		{
			m_warLeagueId = stream.ReadLong();
			m_warLeagueState = stream.ReadInt();
			m_warLeagueType = stream.ReadInt();
			m_warDay = stream.ReadInt();
			m_maxWarDays = stream.ReadInt();
			m_value32 = stream.ReadInt();
			m_value36 = stream.ReadInt();
			m_warDuration = stream.ReadInt();
			m_warSize = stream.ReadInt();
			m_warBracketSize = stream.ReadInt();
			m_value52 = stream.ReadInt();
			m_value56 = stream.ReadInt();
			m_value60 = stream.ReadInt();
			m_value64 = stream.ReadInt();
		}

		public void Encode(ByteStream encoder)
		{
			encoder.WriteLong(m_warLeagueId);
			encoder.WriteInt(m_warLeagueState);
			encoder.WriteInt(m_warLeagueType);
			encoder.WriteInt(m_warDay);
			encoder.WriteInt(m_maxWarDays);
			encoder.WriteInt(m_value32);
			encoder.WriteInt(m_value36);
			encoder.WriteInt(m_warDuration);
			encoder.WriteInt(m_warSize);
			encoder.WriteInt(m_warBracketSize);
			encoder.WriteInt(m_value52);
			encoder.WriteInt(m_value56);
			encoder.WriteInt(m_value60);
			encoder.WriteInt(m_value64);
		}

		public void Destruct()
		{
			m_warLeagueId = null;
			m_warLeagueState = 0;
			m_warLeagueType = 0;
			m_warDay = 0;
			m_maxWarDays = 0;
			m_value32 = 0;
			m_value36 = 0;
			m_warDuration = 0;
			m_warSize = 0;
			m_warBracketSize = 0;
			m_value52 = 0;
			m_value56 = 0;
			m_value60 = 0;
			m_value64 = 0;
		}

		public LogicLong GetWarLeagueId() => m_warLeagueId;

		public void SetWarLeagueId(LogicLong value) => m_warLeagueId = value;

		public int GetWarLeagueState() => m_warLeagueState;

		public void SetWarLeagueState(int value) => m_warLeagueState = value;

		public int GetWarLeagueType() => m_warLeagueType;

		public void SetWarLeagueType(int value) => m_warLeagueType = value;

		public int GetWarDay() => m_warDay;

		public void SetWarDay(int value) => m_warDay = value;

		public int GetMaxWarDays() => m_maxWarDays;

		public void SetMaxWarDays(int value) => m_maxWarDays = value;

		public int GetValue32() => m_value32;

		public void SetValue32(int value) => m_value32 = value;

		public int GetValue36() => m_value36;

		public void SetValue36(int value) => m_value36 = value;

		public int GetWarDuration() => m_warDuration;

		public void SetWarDuration(int value) => m_warDuration = value;

		public int GetWarSize() => m_warSize;

		public void SetWarSize(int value) => m_warSize = value;

		public int GetWarBracketSize() => m_warBracketSize;

		public void SetWarBracketSize(int value) => m_warBracketSize = value;

		public int GetValue52() => m_value52;

		public void SetValue52(int value) => m_value52 = value;

		public int GetValue56() => m_value56;

		public void SetValue56(int value) => m_value56 = value;

		public int GetValue60() => m_value60;

		public void SetValue60(int value) => m_value60 = value;

		public int GetValue64() => m_value64;

		public void SetValue64(int value) => m_value64 = value;

		public int GetBonusExpiryTime() => m_value32 + 86400 * LogicDataTables.GetClientGlobalByName("WL_BONUS_EXPIRY_DURATION_DAYS", null).GetNumberValue();
	}
}