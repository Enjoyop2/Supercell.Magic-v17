using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarDuelTournamentResultEntry : TournamentResultEntry
	{
		private int m_value32;
		private int m_expLevel;
		private int m_duelWinCount;
		private int m_duelDrawCount;
		private int m_duelLoseCount;
		private string m_country;
		private LogicLong m_homeId;
		private int m_value92;
		private int m_value96;
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeData;

		public AvatarDuelTournamentResultEntry()
		{
			m_allianceBadgeData = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value32 = stream.ReadInt();
			m_expLevel = stream.ReadInt();
			m_duelWinCount = stream.ReadInt();
			m_duelDrawCount = stream.ReadInt();
			m_duelLoseCount = stream.ReadInt();
			m_country = stream.ReadString(900000);
			m_homeId = stream.ReadLong();
			m_value92 = stream.ReadInt();
			m_value96 = stream.ReadInt();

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
			stream.WriteInt(m_duelWinCount);
			stream.WriteInt(m_duelDrawCount);
			stream.WriteInt(m_duelLoseCount);
			stream.WriteString(m_country);
			stream.WriteLong(m_homeId);
			stream.WriteInt(m_value92);
			stream.WriteInt(m_value96);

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
			m_duelWinCount = 0;
			m_duelDrawCount = 0;
			m_duelLoseCount = 0;
			m_country = null;
			m_homeId = null;
			m_value92 = 0;
			m_value96 = 0;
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

		public int GetDuelWinCount()
		{
			return m_duelWinCount;
		}

		public void SetDuelWinCount(int value)
		{
			m_duelWinCount = value;
		}

		public int GetDuelDrawCount()
		{
			return m_duelDrawCount;
		}

		public void SetDuelDrawCount(int value)
		{
			m_duelDrawCount = value;
		}

		public int GetDuelLoseCount()
		{
			return m_duelLoseCount;
		}

		public void SetDuelLoseCount(int value)
		{
			m_duelLoseCount = value;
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