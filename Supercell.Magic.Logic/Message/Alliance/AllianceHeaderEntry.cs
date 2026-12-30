using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class AllianceHeaderEntry
	{
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeInfo;
		private AllianceType m_allianceType;
		private int m_numberOfMembers;
		private int m_score;
		private int m_duelScore;
		private int m_requiredScore;
		private int m_requiredDuelScore;
		private int m_requiredTownHallLevel;
		private int m_warWinCount;
		private int m_warLostCount;
		private int m_warTieCount;
		private LogicData m_localeData;
		private LogicData m_chatLanguage;
		private int m_allianceWarFrequency;
		private LogicData m_region;
		private int m_expPoints;
		private int m_expLevel;
		private int m_warWinStreak;
		private bool m_publishWarLog;
		private int m_warNotAllowedTimer;
		private bool m_allowWarChallenges;
		private int m_warLeague;
		private bool m_districtsEnabled;
		private int m_capitalScore;
		private bool m_familyFriendly;
		private LogicArrayList<LogicData> m_tagList;

		public AllianceHeaderEntry()
		{
			m_allianceId = new LogicLong();
			m_requiredTownHallLevel = 1;
			m_expLevel = 1;
			m_allowWarChallenges = true;
			m_tagList = new LogicArrayList<LogicData>();
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_allianceName = stream.ReadString(900000);
			m_allianceBadgeInfo = stream.ReadInt();
			m_allianceType = (AllianceType)stream.ReadInt();
			m_numberOfMembers = stream.ReadInt();
			m_score = stream.ReadInt();
			m_duelScore = stream.ReadInt();
			m_requiredScore = stream.ReadInt();
			m_requiredDuelScore = stream.ReadInt();
			m_requiredTownHallLevel = stream.ReadInt();
			m_warWinCount = stream.ReadInt();
			m_warLostCount = stream.ReadInt();
			m_warTieCount = stream.ReadInt();
			m_localeData = ByteStreamHelper.ReadDataReference(stream);
			m_chatLanguage = ByteStreamHelper.ReadDataReference(stream);
			m_allianceWarFrequency = stream.ReadInt();
			m_region = ByteStreamHelper.ReadDataReference(stream);
			m_expPoints = stream.ReadInt();
			m_expLevel = stream.ReadInt();
			m_warWinStreak = stream.ReadInt();
			m_publishWarLog = stream.ReadBoolean();
			m_warNotAllowedTimer = stream.ReadInt();
			m_allowWarChallenges = stream.ReadBoolean();
			m_warLeague = stream.ReadInt();
			m_districtsEnabled = stream.ReadBoolean();
			m_capitalScore = stream.ReadInt();
			m_familyFriendly = stream.ReadBoolean();

			m_tagList.Clear();

			for (int i = 0, tagCount = (sbyte)stream.ReadByte(); i < tagCount; i++)
			{
				LogicData tagData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CLAN_TAG);

				if (tagData != null)
				{
					m_tagList.Add(tagData);
				}
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_allianceId);
			encoder.WriteString(m_allianceName);
			encoder.WriteInt(m_allianceBadgeInfo);
			encoder.WriteInt((int)m_allianceType);
			encoder.WriteInt(m_numberOfMembers);
			encoder.WriteInt(m_score);
			encoder.WriteInt(m_duelScore);
			encoder.WriteInt(m_requiredScore);
			encoder.WriteInt(m_requiredDuelScore);
			encoder.WriteInt(m_requiredTownHallLevel);
			encoder.WriteInt(m_warWinCount);
			encoder.WriteInt(m_warLostCount);
			encoder.WriteInt(m_warTieCount);
			ByteStreamHelper.WriteDataReference(encoder, m_localeData);
			ByteStreamHelper.WriteDataReference(encoder, m_chatLanguage);
			encoder.WriteInt(m_allianceWarFrequency);
			ByteStreamHelper.WriteDataReference(encoder, m_region);
			encoder.WriteInt(m_expPoints);
			encoder.WriteInt(m_expLevel);
			encoder.WriteInt(m_warWinStreak);
			encoder.WriteBoolean(m_publishWarLog);
			encoder.WriteInt(m_warNotAllowedTimer);
			encoder.WriteBoolean(m_allowWarChallenges);
			encoder.WriteInt(m_warLeague);
			encoder.WriteBoolean(m_districtsEnabled);
			encoder.WriteInt(m_capitalScore);
			encoder.WriteBoolean(m_familyFriendly);

			encoder.WriteByte((byte)m_tagList.Size());

			for (int i = 0; i < m_tagList.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(encoder, m_tagList[i]);
			}
		}

		public void Destruct()
		{
			m_allianceId = new LogicLong();
			m_allianceName = null;
			m_allianceBadgeInfo = 0;
			m_allianceType = 0;
			m_numberOfMembers = 0;
			m_score = 0;
			m_duelScore = 0;
			m_requiredScore = 0;
			m_requiredDuelScore = 0;
			m_requiredTownHallLevel = 1;
			m_warWinCount = 0;
			m_warLostCount = 0;
			m_warTieCount = 0;
			m_localeData = null;
			m_chatLanguage = null;
			m_allianceWarFrequency = 0;
			m_region = null;
			m_expPoints = 0;
			m_expLevel = 1;
			m_warWinStreak = 0;
			m_publishWarLog = false;
			m_warNotAllowedTimer = 0;
			m_allowWarChallenges = true;
			m_warLeague = 0;
			m_districtsEnabled = false;
			m_capitalScore = 0;
			m_familyFriendly = false;
			m_tagList = new LogicArrayList<LogicData>();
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

		public int GetAllianceBadgeInfo()
		{
			return m_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			m_allianceBadgeInfo = value;
		}

		public AllianceType GetAllianceType()
		{
			return m_allianceType;
		}

		public void SetAllianceType(AllianceType value)
		{
			m_allianceType = value;
		}

		public int GetNumberOfMembers()
		{
			return m_numberOfMembers;
		}

		public void SetNumberOfMembers(int value)
		{
			m_numberOfMembers = value;
		}

		public int GetScore()
		{
			return m_score;
		}

		public void SetScore(int value)
		{
			m_score = value;
		}

		public int GetDuelScore()
		{
			return m_duelScore;
		}

		public void SetDuelScore(int value)
		{
			m_duelScore = value;
		}

		public int GetRequiredScore()
		{
			return m_requiredScore;
		}

		public void SetRequiredScore(int value)
		{
			m_requiredScore = value;
		}

		public int GetRequiredDuelScore()
		{
			return m_requiredDuelScore;
		}

		public void SetRequiredDuelScore(int value)
		{
			m_requiredDuelScore = value;
		}

		public int GetRequiredTownHallLevel()
		{
			return m_requiredTownHallLevel;
		}

		public void SetRequiredTownHallLevel(int value)
		{
			m_requiredTownHallLevel = value;
		}

		public int GetWarWinCount()
		{
			return m_warWinCount;
		}

		public void SetWarWinCount(int value)
		{
			m_warWinCount = value;
		}

		public int GetWarLostCount()
		{
			return m_warLostCount;
		}

		public void SetWarLostCount(int value)
		{
			m_warLostCount = value;
		}

		public int GetWarTieCount()
		{
			return m_warTieCount;
		}

		public void SetWarTieCount(int value)
		{
			m_warTieCount = value;
		}

		public LogicData GetLocaleData() => m_localeData;
		public void SetLocaleData(LogicData value) => m_localeData = value;

		public LogicData GetChatLanguage()
		{
			return m_chatLanguage;
		}

		public void SetChatLanguage(LogicData value)
		{
			m_chatLanguage = value;
		}

		public int GetAllianceWarFrequency()
		{
			return m_allianceWarFrequency;
		}

		public void SetAllianceWarFrequency(int value)
		{
			m_allianceWarFrequency = value;
		}

		public LogicData GetRegion()
		{
			return m_region;
		}

		public void SetRegion(LogicData value)
		{
			m_region = value;
		}

		public int GetExpPoints()
		{
			return m_expPoints;
		}

		public void SetExpPoints(int value)
		{
			m_expPoints = value;
		}

		public int GetExpLevel()
		{
			return m_expLevel;
		}

		public void SetExpLevel(int value)
		{
			m_expLevel = value;
		}

		public int GetWarWinStreak()
		{
			return m_warWinStreak;
		}

		public void SetWarWinStreak(int value)
		{
			m_warWinStreak = value;
		}

		public bool GetPublishWarLog()
		{
			return m_publishWarLog;
		}

		public void SetPublishWarLog(bool value)
		{
			m_publishWarLog = value;
		}

		public int GetWarNotAllowedTimer()
		{
			return m_warNotAllowedTimer;
		}

		public void SetWarNotAllowedTimer(int value)
		{
			m_warNotAllowedTimer = value;
		}

		public bool GetAllowWarChallenges()
		{
			return m_allowWarChallenges;
		}

		public void SetAllowWarChallenges(bool value)
		{
			m_allowWarChallenges = value;
		}

		public bool GetDistrictsEnabled()
		{
			return m_districtsEnabled;
		}

		public void SetDistrictsEnabled(bool value)
		{
			m_districtsEnabled = value;
		}

		public int GetCapitalScore()
		{
			return m_capitalScore;
		}

		public void SetCapitalScore(int value)
		{
			m_capitalScore = value;
		}

		public bool GetFamilyFriendly()
		{
			return m_familyFriendly;
		}

		public void SetFamilyFriendly(bool value)
		{
			m_familyFriendly = value;
		}

		public LogicArrayList<LogicData> GetTagList()
		{
			return m_tagList;
		}

		public void SetTagList(LogicArrayList<LogicData> value)
		{
			m_tagList = value;
		}

		public void SetWarLeague(int value) => m_warLeague = value;

		public int GetWarLeague() => m_warLeague;

		public LogicData GetWarLeagueData()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR_LEAGUE);

			if (m_warLeague < 0 || m_warLeague >= table.GetItemCount())
			{
				Debugger.Error("Alliance league ranking out of bounds");
			}

			return table.GetItemAt(m_warLeague);
		}

		public bool IsDeleted()
		{
			return m_numberOfMembers == 0;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_allianceName = jsonObject.GetJSONString("alliance_name").GetStringValue();
			m_allianceBadgeInfo = jsonObject.GetJSONNumber("badge_id").GetIntValue();
			m_allianceType = (AllianceType)jsonObject.GetJSONNumber("type").GetIntValue();
			m_numberOfMembers = jsonObject.GetJSONNumber("member_count").GetIntValue();
			m_score = jsonObject.GetJSONNumber("score").GetIntValue();
			m_duelScore = jsonObject.GetJSONNumber("duel_score").GetIntValue();
			m_requiredScore = jsonObject.GetJSONNumber("required_score").GetIntValue();
			m_requiredDuelScore = jsonObject.GetJSONNumber("required_duel_score").GetIntValue();
			m_requiredTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "required_town_hall_level", 1, false);
			m_warWinCount = jsonObject.GetJSONNumber("win_war_count").GetIntValue();
			m_warLostCount = jsonObject.GetJSONNumber("lost_war_count").GetIntValue();
			m_warTieCount = jsonObject.GetJSONNumber("draw_war_count").GetIntValue();
			m_allianceWarFrequency = jsonObject.GetJSONNumber("war_freq").GetIntValue();
			m_expLevel = jsonObject.GetJSONNumber("xp_level").GetIntValue();
			m_expPoints = jsonObject.GetJSONNumber("xp_points").GetIntValue();
			m_warWinStreak = jsonObject.GetJSONNumber("cons_win_war_count").GetIntValue();
			m_publishWarLog = jsonObject.GetJSONBoolean("public_war_log").IsTrue();
			m_allowWarChallenges = jsonObject.GetJSONBoolean("amical_war_enabled").IsTrue();
			m_warNotAllowedTimer = LogicJSONHelper.GetInt(jsonObject, "war_not_allowed_timer", 0, false);
			m_warLeague = LogicJSONHelper.GetInt(jsonObject, "war_league", 0, false);
			m_districtsEnabled = LogicJSONHelper.GetBool(jsonObject, "districts_enabled");
			m_capitalScore = LogicJSONHelper.GetInt(jsonObject, "capital_score", 0, false);
			m_familyFriendly = LogicJSONHelper.GetBool(jsonObject, "family_friendly");

			LogicJSONNumber localeObject = jsonObject.GetJSONNumber("locale");

			if (localeObject != null)
			{
				m_localeData = LogicDataTables.GetDataById(localeObject.GetIntValue());
			}

			LogicJSONNumber chatLanguageObject = jsonObject.GetJSONNumber("chat_language");

			if (chatLanguageObject != null)
			{
				m_chatLanguage = LogicDataTables.GetDataById(chatLanguageObject.GetIntValue());
			}

			LogicJSONNumber originObject = jsonObject.GetJSONNumber("origin");

			if (originObject != null)
			{
				m_region = LogicDataTables.GetDataById(originObject.GetIntValue());
			}

			LogicJSONArray tagArray = jsonObject.GetJSONArray("tags");

			m_tagList.Clear();

			if (tagArray != null)
			{
				for (int i = 0; i < tagArray.Size(); i++)
				{
					LogicData tagData = LogicDataTables.GetDataById(tagArray.GetJSONNumber(i).GetIntValue(), LogicDataType.CLAN_TAG);

					if (tagData != null)
					{
						m_tagList.Add(tagData);
					}
				}
			}
		}

		public void Save(LogicJSONObject jsonObject)
		{
			jsonObject.Put("alliance_name", new LogicJSONString(m_allianceName));
			jsonObject.Put("badge_id", new LogicJSONNumber(m_allianceBadgeInfo));
			jsonObject.Put("type", new LogicJSONNumber((int)m_allianceType));
			jsonObject.Put("member_count", new LogicJSONNumber(m_numberOfMembers));
			jsonObject.Put("score", new LogicJSONNumber(m_score));
			jsonObject.Put("duel_score", new LogicJSONNumber(m_duelScore));
			jsonObject.Put("required_score", new LogicJSONNumber(m_requiredScore));
			jsonObject.Put("required_duel_score", new LogicJSONNumber(m_requiredDuelScore));
			jsonObject.Put("required_town_hall_level", new LogicJSONNumber(m_requiredTownHallLevel));
			jsonObject.Put("win_war_count", new LogicJSONNumber(m_warWinCount));
			jsonObject.Put("lost_war_count", new LogicJSONNumber(m_warLostCount));
			jsonObject.Put("draw_war_count", new LogicJSONNumber(m_warTieCount));
			jsonObject.Put("war_freq", new LogicJSONNumber(m_allianceWarFrequency));
			jsonObject.Put("xp_level", new LogicJSONNumber(m_expLevel));
			jsonObject.Put("xp_points", new LogicJSONNumber(m_expPoints));
			jsonObject.Put("cons_win_war_count", new LogicJSONNumber(m_warWinStreak));
			jsonObject.Put("public_war_log", new LogicJSONBoolean(m_publishWarLog));
			jsonObject.Put("amical_war_enabled", new LogicJSONBoolean(m_allowWarChallenges));
			jsonObject.Put("war_not_allowed_timer", new LogicJSONNumber(m_warNotAllowedTimer));
			jsonObject.Put("war_league", new LogicJSONNumber(m_warLeague));
			jsonObject.Put("districts_enabled", new LogicJSONBoolean(m_districtsEnabled));
			jsonObject.Put("capital_score", new LogicJSONNumber(m_capitalScore));
			jsonObject.Put("family_friendly", new LogicJSONBoolean(m_familyFriendly));

			if (m_localeData != null)
			{
				jsonObject.Put("locale", new LogicJSONNumber(m_localeData.GetGlobalID()));
			}

			if (m_chatLanguage != null)
			{
				jsonObject.Put("chat_language", new LogicJSONNumber(m_chatLanguage.GetGlobalID()));
			}

			if (m_region != null)
			{
				jsonObject.Put("origin", new LogicJSONNumber(m_region.GetGlobalID()));
			}

			LogicJSONArray tagArray = new LogicJSONArray(m_tagList.Size());

			for (int i = 0; i < m_tagList.Size(); i++)
			{
				tagArray.Add(new LogicJSONNumber(m_tagList[i].GetGlobalID()));
			}

			jsonObject.Put("tags", tagArray);
		}
	}
}