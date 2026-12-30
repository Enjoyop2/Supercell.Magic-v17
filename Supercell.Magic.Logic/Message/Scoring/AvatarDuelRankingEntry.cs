using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarDuelRankingEntry : RankingEntry
	{
		private int m_expLevel;
		private int m_duelWinCount;
		private int m_duelDrawCount;
		private int m_duelLoseCount;
		private int m_allianceBadgeData;
		private int m_value92;
		private int m_value96;

		private string m_country;
		private string m_allianceName;

		private LogicLong m_homeId;
		private LogicLong m_allianceId;

		public AvatarDuelRankingEntry()
		{
			m_allianceBadgeData = -1;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_expLevel);
			encoder.WriteInt(m_duelWinCount);
			encoder.WriteInt(m_duelDrawCount);
			encoder.WriteInt(m_duelLoseCount);
			encoder.WriteString(m_country);
			encoder.WriteLong(m_homeId);
			encoder.WriteInt(m_value92);
			encoder.WriteInt(m_value96);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteString(m_allianceName);
				encoder.WriteInt(m_allianceBadgeData);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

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

		public override RankingEntry Clone()
		{
			AvatarDuelRankingEntry clone = new AvatarDuelRankingEntry();

			clone.SetId(GetId().Clone());
			clone.SetName(GetName());
			clone.SetOrder(GetOrder());
			clone.SetScore(GetScore());
			clone.SetPreviousOrder(GetPreviousOrder());

			clone.m_expLevel = m_expLevel;
			clone.m_duelWinCount = m_duelWinCount;
			clone.m_duelDrawCount = m_duelDrawCount;
			clone.m_duelLoseCount = m_duelLoseCount;
			clone.m_value92 = m_value92;
			clone.m_value96 = m_value96;
			clone.m_country = m_country;
			clone.m_allianceName = m_allianceName;
			clone.m_allianceBadgeData = m_allianceBadgeData;
			clone.m_homeId = m_homeId.Clone();
			clone.m_allianceId = m_allianceId?.Clone();

			return clone;
		}

		public override void Destruct()
		{
			base.Destruct();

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

		public int GetDuelLoseCount()
		{
			return m_duelLoseCount;
		}

		public void SetDuelLoseCount(int value)
		{
			m_duelLoseCount = value;
		}

		public int GetDuelDrawCount()
		{
			return m_duelDrawCount;
		}

		public void SetDuelDrawCount(int value)
		{
			m_duelDrawCount = value;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			m_allianceBadgeData = value;
		}

		public string GetCountry()
		{
			return m_country;
		}

		public void SetCountry(string value)
		{
			m_country = value;
		}

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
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
	}
}