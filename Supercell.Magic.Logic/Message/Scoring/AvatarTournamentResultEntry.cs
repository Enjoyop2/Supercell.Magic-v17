using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarTournamentResultEntry : TournamentResultEntry
	{
		private int m_value32;
		private int m_expLevel;
		private int m_attackWinCount;
		private int m_attackLoseCount;
		private int m_defenseWinCount;
		private int m_defenseLoseCount;
		private int m_leagueType;
		private string m_country;
		private LogicLong m_homeId;
		private int m_value100;
		private int m_value104;
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeData;

		public AvatarTournamentResultEntry()
		{
			m_allianceBadgeData = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value32 = stream.ReadInt();
			m_expLevel = stream.ReadInt();
			m_attackWinCount = stream.ReadInt();
			m_attackLoseCount = stream.ReadInt();
			m_defenseWinCount = stream.ReadInt();
			m_defenseLoseCount = stream.ReadInt();
			m_leagueType = stream.ReadInt();
			m_country = stream.ReadString(900000);
			m_homeId = stream.ReadLong();
			m_value100 = stream.ReadInt();
			m_value104 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_allianceId = stream.ReadLong();
				m_allianceName = stream.ReadString(900000);
				m_allianceBadgeData = stream.ReadInt();
			}
		}

		public override void Encode(ByteStream stream)
		{
			base.Encode(stream);

			stream.WriteInt(m_value32);
			stream.WriteInt(m_expLevel);
			stream.WriteInt(m_attackWinCount);
			stream.WriteInt(m_attackLoseCount);
			stream.WriteInt(m_defenseWinCount);
			stream.WriteInt(m_defenseLoseCount);
			stream.WriteInt(m_leagueType);
			stream.WriteString(m_country);
			stream.WriteLong(m_homeId);
			stream.WriteInt(m_value100);
			stream.WriteInt(m_value104);

			if (m_allianceId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_allianceId);
				stream.WriteString(m_allianceName);
				stream.WriteInt(m_allianceBadgeData);
			}
			else
			{
				stream.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value32 = 0;
			m_expLevel = 0;
			m_attackWinCount = 0;
			m_attackLoseCount = 0;
			m_defenseWinCount = 0;
			m_defenseLoseCount = 0;
			m_leagueType = 0;
			m_country = null;
			m_homeId = null;
			m_value100 = 0;
			m_value104 = 0;
			m_allianceId = null;
			m_allianceName = null;
			m_allianceBadgeData = -1;
		}

		public int GetExpLevel()
		{
			return m_expLevel;
		}

		public void SetExpLevel(int value)
		{
			m_expLevel = value;
		}

		public int GetAttackWinCount()
		{
			return m_attackWinCount;
		}

		public void SetAttackWinCount(int value)
		{
			m_attackWinCount = value;
		}

		public int GetAttackLoseCount()
		{
			return m_attackLoseCount;
		}

		public void SetAttackLoseCount(int value)
		{
			m_attackLoseCount = value;
		}

		public int GetDefenseWinCount()
		{
			return m_defenseWinCount;
		}

		public void SetDefenseWinCount(int value)
		{
			m_defenseWinCount = value;
		}

		public int GetDefenseLoseCount()
		{
			return m_defenseLoseCount;
		}

		public void SetDefenseLoseCount(int value)
		{
			m_defenseLoseCount = value;
		}

		public int GetLeagueType()
		{
			return m_leagueType;
		}

		public void SetLeagueType(int value)
		{
			m_leagueType = value;
		}

		public string GetCountry()
		{
			return m_country;
		}

		public void SetCountry(string value)
		{
			m_country = value;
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
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			m_allianceBadgeData = value;
		}
	}
}