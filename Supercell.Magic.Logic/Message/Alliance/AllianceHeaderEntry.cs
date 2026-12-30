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
		private string s_allianceName;
		private int i_allianceBadgeInfo;
		private AllianceType m_allianceType;
		private int i_numberOfMembers;
		private int i_score;
		private int i_duelScore;
		private int i_requiredScore;
		private int i_requiredDuelScore;
		private int i_requiredTownHallLevel;
		private int i_warWinCount;
		private int i_warLostCount;
		private int i_warTieCount;
		private LogicData m_localeData;
		private LogicData m_chatLanguage;
		private int i_allianceWarFrequency;
		private LogicData m_region;
		private int i_expPoints;
		private int i_expLevel;
		private int i_warWinStreak;
		private bool b_publishWarLog;
		private int i_warNotAllowedTimer;
		private bool b_allowWarChallenges;
		private int i_warLeague;
		private bool b_districtsEnabled;
		private int i_capitalScore;
		private bool b_familyFriendly;
		private LogicArrayList<LogicData> m_tagList;

		public AllianceHeaderEntry()
		{
			m_allianceId = new LogicLong();
			i_requiredTownHallLevel = 1;
			i_expLevel = 1;
			b_allowWarChallenges = true;
			m_tagList = new LogicArrayList<LogicData>();
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			s_allianceName = stream.ReadString(900000);
			i_allianceBadgeInfo = stream.ReadInt();
			m_allianceType = (AllianceType)stream.ReadInt();
			i_numberOfMembers = stream.ReadInt();
			i_score = stream.ReadInt();
			i_duelScore = stream.ReadInt();
			i_requiredScore = stream.ReadInt();
			i_requiredDuelScore = stream.ReadInt();
			i_requiredTownHallLevel = stream.ReadInt();
			i_warWinCount = stream.ReadInt();
			i_warLostCount = stream.ReadInt();
			i_warTieCount = stream.ReadInt();
			m_localeData = ByteStreamHelper.ReadDataReference(stream);
			m_chatLanguage = ByteStreamHelper.ReadDataReference(stream);
			i_allianceWarFrequency = stream.ReadInt();
			m_region = ByteStreamHelper.ReadDataReference(stream);
			i_expPoints = stream.ReadInt();
			i_expLevel = stream.ReadInt();
			i_warWinStreak = stream.ReadInt();
			b_publishWarLog = stream.ReadBoolean();
			i_warNotAllowedTimer = stream.ReadInt();
			b_allowWarChallenges = stream.ReadBoolean();
			i_warLeague = stream.ReadInt();
			b_districtsEnabled = stream.ReadBoolean();
			i_capitalScore = stream.ReadInt();
			b_familyFriendly = stream.ReadBoolean();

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
			encoder.WriteString(s_allianceName);
			encoder.WriteInt(i_allianceBadgeInfo);
			encoder.WriteInt((int)m_allianceType);
			encoder.WriteInt(i_numberOfMembers);
			encoder.WriteInt(i_score);
			encoder.WriteInt(i_duelScore);
			encoder.WriteInt(i_requiredScore);
			encoder.WriteInt(i_requiredDuelScore);
			encoder.WriteInt(i_requiredTownHallLevel);
			encoder.WriteInt(i_warWinCount);
			encoder.WriteInt(i_warLostCount);
			encoder.WriteInt(i_warTieCount);
			ByteStreamHelper.WriteDataReference(encoder, m_localeData);
			ByteStreamHelper.WriteDataReference(encoder, m_chatLanguage);
			encoder.WriteInt(i_allianceWarFrequency);
			ByteStreamHelper.WriteDataReference(encoder, m_region);
			encoder.WriteInt(i_expPoints);
			encoder.WriteInt(i_expLevel);
			encoder.WriteInt(i_warWinStreak);
			encoder.WriteBoolean(b_publishWarLog);
			encoder.WriteInt(i_warNotAllowedTimer);
			encoder.WriteBoolean(b_allowWarChallenges);
			encoder.WriteInt(i_warLeague);
			encoder.WriteBoolean(b_districtsEnabled);
			encoder.WriteInt(i_capitalScore);
			encoder.WriteBoolean(b_familyFriendly);

			encoder.WriteByte((byte)m_tagList.Size());

			for (int i = 0; i < m_tagList.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(encoder, m_tagList[i]);
			}
		}

		public void Destruct()
		{
			m_allianceId = new LogicLong();
			s_allianceName = null;
			i_allianceBadgeInfo = 0;
			m_allianceType = 0;
			i_numberOfMembers = 0;
			i_score = 0;
			i_duelScore = 0;
			i_requiredScore = 0;
			i_requiredDuelScore = 0;
			i_requiredTownHallLevel = 1;
			i_warWinCount = 0;
			i_warLostCount = 0;
			i_warTieCount = 0;
			m_localeData = null;
			m_chatLanguage = null;
			i_allianceWarFrequency = 0;
			m_region = null;
			i_expPoints = 0;
			i_expLevel = 1;
			i_warWinStreak = 0;
			b_publishWarLog = false;
			i_warNotAllowedTimer = 0;
			b_allowWarChallenges = true;
			i_warLeague = 0;
			b_districtsEnabled = false;
			i_capitalScore = 0;
			b_familyFriendly = false;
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
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceBadgeInfo()
		{
			return i_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			i_allianceBadgeInfo = value;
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
			return i_numberOfMembers;
		}

		public void SetNumberOfMembers(int value)
		{
			i_numberOfMembers = value;
		}

		public int GetScore()
		{
			return i_score;
		}

		public void SetScore(int value)
		{
			i_score = value;
		}

		public int GetDuelScore()
		{
			return i_duelScore;
		}

		public void SetDuelScore(int value)
		{
			i_duelScore = value;
		}

		public int GetRequiredScore()
		{
			return i_requiredScore;
		}

		public void SetRequiredScore(int value)
		{
			i_requiredScore = value;
		}

		public int GetRequiredDuelScore()
		{
			return i_requiredDuelScore;
		}

		public void SetRequiredDuelScore(int value)
		{
			i_requiredDuelScore = value;
		}

		public int GetRequiredTownHallLevel()
		{
			return i_requiredTownHallLevel;
		}

		public void SetRequiredTownHallLevel(int value)
		{
			i_requiredTownHallLevel = value;
		}

		public int GetWarWinCount()
		{
			return i_warWinCount;
		}

		public void SetWarWinCount(int value)
		{
			i_warWinCount = value;
		}

		public int GetWarLostCount()
		{
			return i_warLostCount;
		}

		public void SetWarLostCount(int value)
		{
			i_warLostCount = value;
		}

		public int GetWarTieCount()
		{
			return i_warTieCount;
		}

		public void SetWarTieCount(int value)
		{
			i_warTieCount = value;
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
			return i_allianceWarFrequency;
		}

		public void SetAllianceWarFrequency(int value)
		{
			i_allianceWarFrequency = value;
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
			return i_expPoints;
		}

		public void SetExpPoints(int value)
		{
			i_expPoints = value;
		}

		public int GetExpLevel()
		{
			return i_expLevel;
		}

		public void SetExpLevel(int value)
		{
			i_expLevel = value;
		}

		public int GetWarWinStreak()
		{
			return i_warWinStreak;
		}

		public void SetWarWinStreak(int value)
		{
			i_warWinStreak = value;
		}

		public bool GetPublishWarLog()
		{
			return b_publishWarLog;
		}

		public void SetPublishWarLog(bool value)
		{
			b_publishWarLog = value;
		}

		public int GetWarNotAllowedTimer()
		{
			return i_warNotAllowedTimer;
		}

		public void SetWarNotAllowedTimer(int value)
		{
			i_warNotAllowedTimer = value;
		}

		public bool GetAllowWarChallenges()
		{
			return b_allowWarChallenges;
		}

		public void SetAllowWarChallenges(bool value)
		{
			b_allowWarChallenges = value;
		}

		public bool GetDistrictsEnabled()
		{
			return b_districtsEnabled;
		}

		public void SetDistrictsEnabled(bool value)
		{
			b_districtsEnabled = value;
		}

		public int GetCapitalScore()
		{
			return i_capitalScore;
		}

		public void SetCapitalScore(int value)
		{
			i_capitalScore = value;
		}

		public bool GetFamilyFriendly()
		{
			return b_familyFriendly;
		}

		public void SetFamilyFriendly(bool value)
		{
			b_familyFriendly = value;
		}

		public LogicArrayList<LogicData> GetTagList()
		{
			return m_tagList;
		}

		public void SetTagList(LogicArrayList<LogicData> value)
		{
			m_tagList = value;
		}

		public void SetWarLeague(int value) => i_warLeague = value;

		public int GetWarLeague() => i_warLeague;

		public LogicData GetWarLeagueData()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR_LEAGUE);

			if (i_warLeague < 0 || i_warLeague >= table.GetItemCount())
			{
				Debugger.Error("Alliance league ranking out of bounds");
			}

			return table.GetItemAt(i_warLeague);
		}

		public bool IsDeleted()
		{
			return i_numberOfMembers == 0;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			s_allianceName = jsonObject.GetJSONString("alliance_name").GetStringValue();
			i_allianceBadgeInfo = jsonObject.GetJSONNumber("badge_id").GetIntValue();
			m_allianceType = (AllianceType)jsonObject.GetJSONNumber("type").GetIntValue();
			i_numberOfMembers = jsonObject.GetJSONNumber("member_count").GetIntValue();
			i_score = jsonObject.GetJSONNumber("score").GetIntValue();
			i_duelScore = jsonObject.GetJSONNumber("duel_score").GetIntValue();
			i_requiredScore = jsonObject.GetJSONNumber("required_score").GetIntValue();
			i_requiredDuelScore = jsonObject.GetJSONNumber("required_duel_score").GetIntValue();
			i_requiredTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "required_town_hall_level", 1, false);
			i_warWinCount = jsonObject.GetJSONNumber("win_war_count").GetIntValue();
			i_warLostCount = jsonObject.GetJSONNumber("lost_war_count").GetIntValue();
			i_warTieCount = jsonObject.GetJSONNumber("draw_war_count").GetIntValue();
			i_allianceWarFrequency = jsonObject.GetJSONNumber("war_freq").GetIntValue();
			i_expLevel = jsonObject.GetJSONNumber("xp_level").GetIntValue();
			i_expPoints = jsonObject.GetJSONNumber("xp_points").GetIntValue();
			i_warWinStreak = jsonObject.GetJSONNumber("cons_win_war_count").GetIntValue();
			b_publishWarLog = jsonObject.GetJSONBoolean("public_war_log").IsTrue();
			b_allowWarChallenges = jsonObject.GetJSONBoolean("amical_war_enabled").IsTrue();
			i_warNotAllowedTimer = LogicJSONHelper.GetInt(jsonObject, "war_not_allowed_timer", 0, false);
			i_warLeague = LogicJSONHelper.GetInt(jsonObject, "war_league", 0, false);
			b_districtsEnabled = LogicJSONHelper.GetBool(jsonObject, "districts_enabled");
			i_capitalScore = LogicJSONHelper.GetInt(jsonObject, "capital_score", 0, false);
			b_familyFriendly = LogicJSONHelper.GetBool(jsonObject, "family_friendly");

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
			jsonObject.Put("alliance_name", new LogicJSONString(s_allianceName));
			jsonObject.Put("badge_id", new LogicJSONNumber(i_allianceBadgeInfo));
			jsonObject.Put("type", new LogicJSONNumber((int)m_allianceType));
			jsonObject.Put("member_count", new LogicJSONNumber(i_numberOfMembers));
			jsonObject.Put("score", new LogicJSONNumber(i_score));
			jsonObject.Put("duel_score", new LogicJSONNumber(i_duelScore));
			jsonObject.Put("required_score", new LogicJSONNumber(i_requiredScore));
			jsonObject.Put("required_duel_score", new LogicJSONNumber(i_requiredDuelScore));
			jsonObject.Put("required_town_hall_level", new LogicJSONNumber(i_requiredTownHallLevel));
			jsonObject.Put("win_war_count", new LogicJSONNumber(i_warWinCount));
			jsonObject.Put("lost_war_count", new LogicJSONNumber(i_warLostCount));
			jsonObject.Put("draw_war_count", new LogicJSONNumber(i_warTieCount));
			jsonObject.Put("war_freq", new LogicJSONNumber(i_allianceWarFrequency));
			jsonObject.Put("xp_level", new LogicJSONNumber(i_expLevel));
			jsonObject.Put("xp_points", new LogicJSONNumber(i_expPoints));
			jsonObject.Put("cons_win_war_count", new LogicJSONNumber(i_warWinStreak));
			jsonObject.Put("public_war_log", new LogicJSONBoolean(b_publishWarLog));
			jsonObject.Put("amical_war_enabled", new LogicJSONBoolean(b_allowWarChallenges));
			jsonObject.Put("war_not_allowed_timer", new LogicJSONNumber(i_warNotAllowedTimer));
			jsonObject.Put("war_league", new LogicJSONNumber(i_warLeague));
			jsonObject.Put("districts_enabled", new LogicJSONBoolean(b_districtsEnabled));
			jsonObject.Put("capital_score", new LogicJSONNumber(i_capitalScore));
			jsonObject.Put("family_friendly", new LogicJSONBoolean(b_familyFriendly));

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