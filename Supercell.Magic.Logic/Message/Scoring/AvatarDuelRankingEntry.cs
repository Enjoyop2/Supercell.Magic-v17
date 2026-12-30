using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarDuelRankingEntry : RankingEntry
	{
		private int i_expLevel;
		private int i_duelWinCount;
		private int i_duelDrawCount;
		private int i_duelLoseCount;
		private int i_allianceBadgeData;
		private int i_value92;
		private int i_value96;

		private string s_country;
		private string s_allianceName;

		private LogicLong m_homeId;
		private LogicLong m_allianceId;

		public AvatarDuelRankingEntry()
		{
			i_allianceBadgeData = -1;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_expLevel);
			encoder.WriteInt(i_duelWinCount);
			encoder.WriteInt(i_duelDrawCount);
			encoder.WriteInt(i_duelLoseCount);
			encoder.WriteString(s_country);
			encoder.WriteLong(m_homeId);
			encoder.WriteInt(i_value92);
			encoder.WriteInt(i_value96);

			if (m_allianceId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_allianceId);
				encoder.WriteString(s_allianceName);
				encoder.WriteInt(i_allianceBadgeData);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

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

		public override RankingEntry Clone()
		{
			AvatarDuelRankingEntry clone = new AvatarDuelRankingEntry();

			clone.SetId(GetId().Clone());
			clone.SetName(GetName());
			clone.SetOrder(GetOrder());
			clone.SetScore(GetScore());
			clone.SetPreviousOrder(GetPreviousOrder());

			clone.i_expLevel = i_expLevel;
			clone.i_duelWinCount = i_duelWinCount;
			clone.i_duelDrawCount = i_duelDrawCount;
			clone.i_duelLoseCount = i_duelLoseCount;
			clone.i_value92 = i_value92;
			clone.i_value96 = i_value96;
			clone.s_country = s_country;
			clone.s_allianceName = s_allianceName;
			clone.i_allianceBadgeData = i_allianceBadgeData;
			clone.m_homeId = m_homeId.Clone();
			clone.m_allianceId = m_allianceId?.Clone();

			return clone;
		}

		public override void Destruct()
		{
			base.Destruct();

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

		public int GetDuelLoseCount()
		{
			return i_duelLoseCount;
		}

		public void SetDuelLoseCount(int value)
		{
			i_duelLoseCount = value;
		}

		public int GetDuelDrawCount()
		{
			return i_duelDrawCount;
		}

		public void SetDuelDrawCount(int value)
		{
			i_duelDrawCount = value;
		}

		public int GetAllianceBadgeData()
		{
			return i_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}

		public string GetCountry()
		{
			return s_country;
		}

		public void SetCountry(string value)
		{
			s_country = value;
		}

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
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