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

		private int m_expLevel;
		private int m_attackWinCount;
		private int m_attackLoseCount;
		private int m_defenseWinCount;
		private int m_defenseLoseCount;
		private int m_leagueType;
		private int m_allianceBadgeData;
		private int m_value100;
		private int m_value104;

		private string m_country;
		private string m_allianceName;

		private LogicLong m_homeId;
		private LogicLong m_allianceId;

		public AvatarRankingEntry()
		{
			m_allianceBadgeData = -1;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_expLevel);
			encoder.WriteInt(m_attackWinCount);
			encoder.WriteInt(m_attackLoseCount);
			encoder.WriteInt(m_defenseWinCount);
			encoder.WriteInt(m_defenseLoseCount);
			encoder.WriteInt(m_leagueType);
			encoder.WriteString(m_country);
			encoder.WriteLong(m_homeId);
			encoder.WriteInt(m_value100);
			encoder.WriteInt(m_value104);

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

		public override RankingEntry Clone()
		{
			AvatarRankingEntry clone = new AvatarRankingEntry();

			clone.SetId(GetId().Clone());
			clone.SetName(GetName());
			clone.SetOrder(GetOrder());
			clone.SetScore(GetScore());
			clone.SetPreviousOrder(GetPreviousOrder());

			clone.m_expLevel = m_expLevel;
			clone.m_attackWinCount = m_attackWinCount;
			clone.m_attackLoseCount = m_attackLoseCount;
			clone.m_defenseWinCount = m_defenseWinCount;
			clone.m_defenseLoseCount = m_defenseLoseCount;
			clone.m_leagueType = m_leagueType;
			clone.m_value100 = m_value100;
			clone.m_value104 = m_value104;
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

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL, new LogicJSONNumber(m_expLevel));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_WIN_COUNT, new LogicJSONNumber(m_attackWinCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_LOSE_COUNT, new LogicJSONNumber(m_attackLoseCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_WIN_COUNT, new LogicJSONNumber(m_defenseWinCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT, new LogicJSONNumber(m_defenseLoseCount));
			jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_LEAGUE_TYPE, new LogicJSONNumber(m_leagueType));

			if (m_allianceId != null)
			{
				LogicJSONObject allianceObject = new LogicJSONObject();
				LogicJSONArray allianceIdArray = new LogicJSONArray(2);

				allianceIdArray.Add(new LogicJSONNumber(m_allianceId.GetHigherInt()));
				allianceIdArray.Add(new LogicJSONNumber(m_allianceId.GetLowerInt()));

				allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_ID, allianceIdArray);
				allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_NAME, new LogicJSONString(m_allianceName));
				allianceObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_BADGE_ID, new LogicJSONNumber(m_allianceBadgeData));

				jsonObject.Put(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE, allianceObject);
			}

			return jsonObject;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_expLevel = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL).GetIntValue();
			m_attackWinCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_WIN_COUNT).GetIntValue();
			m_attackLoseCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ATTACK_LOSE_COUNT).GetIntValue();
			m_defenseWinCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_WIN_COUNT).GetIntValue();
			m_defenseLoseCount = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_DEFENSE_LOSE_COUNT).GetIntValue();
			m_leagueType = jsonObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_LEAGUE_TYPE).GetIntValue();

			LogicJSONObject allianceObject = jsonObject.GetJSONObject(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE);

			if (allianceObject != null)
			{
				LogicJSONArray allianceIdArray = allianceObject.GetJSONArray(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_ID);

				m_allianceId = new LogicLong(allianceIdArray.GetJSONNumber(0).GetIntValue(), allianceIdArray.GetJSONNumber(1).GetIntValue());
				m_allianceName = allianceObject.GetJSONString(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_NAME).GetStringValue();
				m_allianceBadgeData = allianceObject.GetJSONNumber(AvatarRankingEntry.JSON_ATTRIBUTE_ALLIANCE_BADGE_ID).GetIntValue();
			}

			m_homeId = GetId().Clone();
		}
	}
}