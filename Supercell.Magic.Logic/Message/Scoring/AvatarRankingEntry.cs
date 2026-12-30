using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AvatarRankingEntry : RankingEntry
	{
		private const string JSON_ATTRIBUTE_EXP_LEVEL = "xpLvl";
		private const string JSON_ATTRIBUTE_ATTACK_WIN_COUNT = "attWinCnt";
		private const string JSON_ATTRIBUTE_ATTACK_LOSE_COUNT = "attLoseCnt";
		private const string JSON_ATTRIBUTE_DEFENSE_WIN_COUNT = "defWinCnt";
		private const string JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT = "defLoseCnt";
		private const string JSON_ATTRIBUTE_LEAGUE_TYPE = "leagueT";
		private const string JSON_ATTRIBUTE_ALLIANCE = "alli";
		private const string JSON_ATTRIBUTE_ALLIANCE_ID = "id";
		private const string JSON_ATTRIBUTE_ALLIANCE_NAME = "name";
		private const string JSON_ATTRIBUTE_ALLIANCE_BADGE_ID = "badgeId";

		private int i_expLevel;
		private int i_attackWinCount;
		private int i_attackLoseCount;
		private int i_defenseWinCount;
		private int i_defenseLoseCount;
		private int i_leagueType;
		private int i_allianceBadgeData;
		private int i_value100;
		private int i_value104;

		private string s_country;
		private string s_allianceName;

		private LogicLong m_homeId;
		private LogicLong m_allianceId;

		public AvatarRankingEntry()
		{
			i_allianceBadgeData = -1;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_expLevel);
			encoder.WriteInt(i_attackWinCount);
			encoder.WriteInt(i_attackLoseCount);
			encoder.WriteInt(i_defenseWinCount);
			encoder.WriteInt(i_defenseLoseCount);
			encoder.WriteInt(i_leagueType);
			encoder.WriteString(s_country);
			encoder.WriteLong(m_homeId);
			encoder.WriteInt(i_value100);
			encoder.WriteInt(i_value104);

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

		public override RankingEntry Clone()
		{
			AvatarRankingEntry clone = new AvatarRankingEntry();

			clone.SetId(GetId().Clone());
			clone.SetName(GetName());
			clone.SetOrder(GetOrder());
			clone.SetScore(GetScore());
			clone.SetPreviousOrder(GetPreviousOrder());

			clone.i_expLevel = i_expLevel;
			clone.i_attackWinCount = i_attackWinCount;
			clone.i_attackLoseCount = i_attackLoseCount;
			clone.i_defenseWinCount = i_defenseWinCount;
			clone.i_defenseLoseCount = i_defenseLoseCount;
			clone.i_leagueType = i_leagueType;
			clone.i_value100 = i_value100;
			clone.i_value104 = i_value104;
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

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL, new LogicJSONNumber(i_expLevel));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_WIN_COUNT, new LogicJSONNumber(i_attackWinCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_LOSE_COUNT, new LogicJSONNumber(i_attackLoseCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_WIN_COUNT, new LogicJSONNumber(i_defenseWinCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT, new LogicJSONNumber(i_defenseLoseCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_LEAGUE_TYPE, new LogicJSONNumber(i_leagueType));

			if (m_allianceId != null)
			{
				LogicJSONObject allianceObject = new LogicJSONObject();
				LogicJSONArray allianceIdArray = new LogicJSONArray(2);

				allianceIdArray.Add(new LogicJSONNumber(m_allianceId.GetHigherInt()));
				allianceIdArray.Add(new LogicJSONNumber(m_allianceId.GetLowerInt()));

				allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_ID, allianceIdArray);
				allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_NAME, new LogicJSONString(s_allianceName));
				allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_BADGE_ID, new LogicJSONNumber(i_allianceBadgeData));

				jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE, allianceObject);
			}

			return jsonObject;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_expLevel = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL).GetIntValue();
			i_attackWinCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_WIN_COUNT).GetIntValue();
			i_attackLoseCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_LOSE_COUNT).GetIntValue();
			i_defenseWinCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_WIN_COUNT).GetIntValue();
			i_defenseLoseCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT).GetIntValue();
			i_leagueType = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_LEAGUE_TYPE).GetIntValue();

			LogicJSONObject allianceObject = jsonObject.GetJSONObject(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE);

			if (allianceObject != null)
			{
				LogicJSONArray allianceIdArray = allianceObject.GetJSONArray(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_ID);

				m_allianceId = new LogicLong(allianceIdArray.GetJSONNumber(0).GetIntValue(), allianceIdArray.GetJSONNumber(1).GetIntValue());
				s_allianceName = allianceObject.GetJSONString(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_NAME).GetStringValue();
				i_allianceBadgeData = allianceObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_BADGE_ID).GetIntValue();
			}

			m_homeId = GetId().Clone();
		}
	}
}