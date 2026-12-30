using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarTournamentResultEntry : TournamentResultEntry
	{
		private int i_value32;
		private int i_expLevel;
		private int i_attackWinCount;
		private int i_attackLoseCount;
		private int i_defenseWinCount;
		private int i_defenseLoseCount;
		private int i_leagueType;
		private string s_country;
		private LogicLong m_homeId;
		private int i_value100;
		private int i_value104;
		private LogicLong m_allianceId;
		private string s_allianceName;
		private int i_allianceBadgeData;

		public AvatarTournamentResultEntry()
		{
			i_allianceBadgeData = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value32 = stream.ReadInt();
			i_expLevel = stream.ReadInt();
			i_attackWinCount = stream.ReadInt();
			i_attackLoseCount = stream.ReadInt();
			i_defenseWinCount = stream.ReadInt();
			i_defenseLoseCount = stream.ReadInt();
			i_leagueType = stream.ReadInt();
			s_country = stream.ReadString(900000);
			m_homeId = stream.ReadLong();
			i_value100 = stream.ReadInt();
			i_value104 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				s_allianceName = stream.ReadString(900000);
				i_allianceBadgeData = stream.ReadInt();
			}
		}

		public override void Encode(ByteStream stream)
		{
			base.Encode(stream);

			stream.WriteInt(i_value32);
			stream.WriteInt(i_expLevel);
			stream.WriteInt(i_attackWinCount);
			stream.WriteInt(i_attackLoseCount);
			stream.WriteInt(i_defenseWinCount);
			stream.WriteInt(i_defenseLoseCount);
			stream.WriteInt(i_leagueType);
			stream.WriteString(s_country);
			stream.WriteLong(m_homeId);
			stream.WriteInt(i_value100);
			stream.WriteInt(i_value104);

			if (m_allianceId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_allianceId);
				stream.WriteString(s_allianceName);
				stream.WriteInt(i_allianceBadgeData);
			}
			else
			{
				stream.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value32 = 0;
			i_expLevel = 0;
			i_attackWinCount = 0;
			i_attackLoseCount = 0;
			i_defenseWinCount = 0;
			i_defenseLoseCount = 0;
			i_leagueType = 0;
			s_country = null;
			m_homeId = null;
			i_value100 = 0;
			i_value104 = 0;
			m_allianceId = null;
			s_allianceName = null;
			i_allianceBadgeData = -1;
		}

		public int GetExpLevel()
		{
			return i_expLevel;
		}

		public void SetExpLevel(int value)
		{
			i_expLevel = value;
		}

		public int GetAttackWinCount()
		{
			return i_attackWinCount;
		}

		public void SetAttackWinCount(int value)
		{
			i_attackWinCount = value;
		}

		public int GetAttackLoseCount()
		{
			return i_attackLoseCount;
		}

		public void SetAttackLoseCount(int value)
		{
			i_attackLoseCount = value;
		}

		public int GetDefenseWinCount()
		{
			return i_defenseWinCount;
		}

		public void SetDefenseWinCount(int value)
		{
			i_defenseWinCount = value;
		}

		public int GetDefenseLoseCount()
		{
			return i_defenseLoseCount;
		}

		public void SetDefenseLoseCount(int value)
		{
			i_defenseLoseCount = value;
		}

		public int GetLeagueType()
		{
			return i_leagueType;
		}

		public void SetLeagueType(int value)
		{
			i_leagueType = value;
		}

		public string GetCountry()
		{
			return s_country;
		}

		public void SetCountry(string value)
		{
			s_country = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceBadgeData()
		{
			return i_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}
	}
}