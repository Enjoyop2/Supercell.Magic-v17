using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode at 0x100cdc0c0.</summary>
	public sealed class WarLeagueHeaderData
	{
		private LogicLong m_warLeagueId;
		private int i_warLeagueState;
		private int i_warLeagueType;
		private int i_warDay;
		private int i_maxWarDays;
		private int i_value32;
		private int i_value36;
		private int i_warDuration;
		private int i_warSize;
		private int i_warBracketSize;
		private int i_value52;
		private int i_value56;
		private int i_value60;
		private int i_value64;

		public void Decode(ByteStream stream)
		{
			m_warLeagueId = stream.ReadLong();
			i_warLeagueState = stream.ReadInt();
			i_warLeagueType = stream.ReadInt();
			i_warDay = stream.ReadInt();
			i_maxWarDays = stream.ReadInt();
			i_value32 = stream.ReadInt();
			i_value36 = stream.ReadInt();
			i_warDuration = stream.ReadInt();
			i_warSize = stream.ReadInt();
			i_warBracketSize = stream.ReadInt();
			i_value52 = stream.ReadInt();
			i_value56 = stream.ReadInt();
			i_value60 = stream.ReadInt();
			i_value64 = stream.ReadInt();
		}

		public void Encode(ByteStream encoder)
		{
			encoder.WriteLong(m_warLeagueId);
			encoder.WriteInt(i_warLeagueState);
			encoder.WriteInt(i_warLeagueType);
			encoder.WriteInt(i_warDay);
			encoder.WriteInt(i_maxWarDays);
			encoder.WriteInt(i_value32);
			encoder.WriteInt(i_value36);
			encoder.WriteInt(i_warDuration);
			encoder.WriteInt(i_warSize);
			encoder.WriteInt(i_warBracketSize);
			encoder.WriteInt(i_value52);
			encoder.WriteInt(i_value56);
			encoder.WriteInt(i_value60);
			encoder.WriteInt(i_value64);
		}

		public void Destruct()
		{
			m_warLeagueId = null;
			i_warLeagueState = 0;
			i_warLeagueType = 0;
			i_warDay = 0;
			i_maxWarDays = 0;
			i_value32 = 0;
			i_value36 = 0;
			i_warDuration = 0;
			i_warSize = 0;
			i_warBracketSize = 0;
			i_value52 = 0;
			i_value56 = 0;
			i_value60 = 0;
			i_value64 = 0;
		}

		public LogicLong GetWarLeagueId() => m_warLeagueId;

		public void SetWarLeagueId(LogicLong value) => m_warLeagueId = value;

		public int GetWarLeagueState() => i_warLeagueState;

		public void SetWarLeagueState(int value) => i_warLeagueState = value;

		public int GetWarLeagueType() => i_warLeagueType;

		public void SetWarLeagueType(int value) => i_warLeagueType = value;

		public int GetWarDay() => i_warDay;

		public void SetWarDay(int value) => i_warDay = value;

		public int GetMaxWarDays() => i_maxWarDays;

		public void SetMaxWarDays(int value) => i_maxWarDays = value;

		public int GetValue32() => i_value32;

		public void SetValue32(int value) => i_value32 = value;

		public int GetValue36() => i_value36;

		public void SetValue36(int value) => i_value36 = value;

		public int GetWarDuration() => i_warDuration;

		public void SetWarDuration(int value) => i_warDuration = value;

		public int GetWarSize() => i_warSize;

		public void SetWarSize(int value) => i_warSize = value;

		public int GetWarBracketSize() => i_warBracketSize;

		public void SetWarBracketSize(int value) => i_warBracketSize = value;

		public int GetValue52() => i_value52;

		public void SetValue52(int value) => i_value52 = value;

		public int GetValue56() => i_value56;

		public void SetValue56(int value) => i_value56 = value;

		public int GetValue60() => i_value60;

		public void SetValue60(int value) => i_value60 = value;

		public int GetValue64() => i_value64;

		public void SetValue64(int value) => i_value64 = value;

		public int GetBonusExpiryTime() => i_value32 + 86400 * LogicDataTables.GetClientGlobalByName("WL_BONUS_EXPIRY_DURATION_DAYS", null).GetNumberValue();
	}
}