using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarDuelTournamentResultEntry : TournamentResultEntry
	{
		private int i_value32;
		private int i_expLevel;
		private int i_duelWinCount;
		private int i_duelDrawCount;
		private int i_duelLoseCount;
		private string s_country;
		private LogicLong m_homeId;
		private int i_value92;
		private int i_value96;
		private LogicLong m_allianceId;
		private string s_allianceName;
		private int i_allianceBadgeData;

		public AvatarDuelTournamentResultEntry()
		{
			i_allianceBadgeData = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value32 = stream.ReadInt();
			i_expLevel = stream.ReadInt();
			i_duelWinCount = stream.ReadInt();
			i_duelDrawCount = stream.ReadInt();
			i_duelLoseCount = stream.ReadInt();
			s_country = stream.ReadString(900000);
			m_homeId = stream.ReadLong();
			i_value92 = stream.ReadInt();
			i_value96 = stream.ReadInt();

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
			stream.WriteInt(i_duelWinCount);
			stream.WriteInt(i_duelDrawCount);
			stream.WriteInt(i_duelLoseCount);
			stream.WriteString(s_country);
			stream.WriteLong(m_homeId);
			stream.WriteInt(i_value92);
			stream.WriteInt(i_value96);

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
			i_duelWinCount = 0;
			i_duelDrawCount = 0;
			i_duelLoseCount = 0;
			s_country = null;
			m_homeId = null;
			i_value92 = 0;
			i_value96 = 0;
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

		public int GetDuelWinCount()
		{
			return i_duelWinCount;
		}

		public void SetDuelWinCount(int value)
		{
			i_duelWinCount = value;
		}

		public int GetDuelDrawCount()
		{
			return i_duelDrawCount;
		}

		public void SetDuelDrawCount(int value)
		{
			i_duelDrawCount = value;
		}

		public int GetDuelLoseCount()
		{
			return i_duelLoseCount;
		}

		public void SetDuelLoseCount(int value)
		{
			i_duelLoseCount = value;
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