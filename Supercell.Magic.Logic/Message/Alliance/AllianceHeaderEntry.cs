namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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
        private int m_value44;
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
            this.m_allianceId = new LogicLong();
            this.m_requiredTownHallLevel = 1;
            this.m_expLevel = 1;
            this.m_allowWarChallenges = true;
            this.m_tagList = new LogicArrayList<LogicData>();
        }

        public void Decode(ByteStream stream)
        {
            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadString(900000);
            this.m_allianceBadgeInfo = stream.ReadInt();
            this.m_allianceType = (AllianceType) stream.ReadInt();
            this.m_numberOfMembers = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_duelScore = stream.ReadInt();
            this.m_requiredScore = stream.ReadInt();
            this.m_requiredDuelScore = stream.ReadInt();
            this.m_value44 = stream.ReadInt();
            this.m_requiredTownHallLevel = stream.ReadInt();
            this.m_warWinCount = stream.ReadInt();
            this.m_warLostCount = stream.ReadInt();
            this.m_warTieCount = stream.ReadInt();
            this.m_localeData = ByteStreamHelper.ReadDataReference(stream);
            this.m_chatLanguage = ByteStreamHelper.ReadDataReference(stream);
            this.m_allianceWarFrequency = stream.ReadInt();
            this.m_region = ByteStreamHelper.ReadDataReference(stream);
            this.m_expPoints = stream.ReadInt();
            this.m_expLevel = stream.ReadInt();
            this.m_warWinStreak = stream.ReadInt();
            this.m_publishWarLog = stream.ReadBoolean();
            this.m_warNotAllowedTimer = stream.ReadInt();
            this.m_allowWarChallenges = stream.ReadBoolean();
            this.m_warLeague = stream.ReadInt();
            this.m_districtsEnabled = stream.ReadBoolean();
            this.m_capitalScore = stream.ReadInt();
            this.m_familyFriendly = stream.ReadBoolean();

            this.m_tagList.Clear();

            for (int i = 0, tagCount = (sbyte) stream.ReadByte(); i < tagCount; i++)
            {
                LogicData tagData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CLAN_TAG);

                if (tagData != null)
                {
                    this.m_tagList.Add(tagData);
                }
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_allianceId);
            encoder.WriteString(this.m_allianceName);
            encoder.WriteInt(this.m_allianceBadgeInfo);
            encoder.WriteInt((int) this.m_allianceType);
            encoder.WriteInt(this.m_numberOfMembers);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_duelScore);
            encoder.WriteInt(this.m_requiredScore);
            encoder.WriteInt(this.m_requiredDuelScore);
            encoder.WriteInt(this.m_value44);
            encoder.WriteInt(this.m_requiredTownHallLevel);
            encoder.WriteInt(this.m_warWinCount);
            encoder.WriteInt(this.m_warLostCount);
            encoder.WriteInt(this.m_warTieCount);
            ByteStreamHelper.WriteDataReference(encoder, this.m_localeData);
            ByteStreamHelper.WriteDataReference(encoder, this.m_chatLanguage);
            encoder.WriteInt(this.m_allianceWarFrequency);
            ByteStreamHelper.WriteDataReference(encoder, this.m_region);
            encoder.WriteInt(this.m_expPoints);
            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_warWinStreak);
            encoder.WriteBoolean(this.m_publishWarLog);
            encoder.WriteInt(this.m_warNotAllowedTimer);
            encoder.WriteBoolean(this.m_allowWarChallenges);
            encoder.WriteInt(this.m_warLeague);
            encoder.WriteBoolean(this.m_districtsEnabled);
            encoder.WriteInt(this.m_capitalScore);
            encoder.WriteBoolean(this.m_familyFriendly);

            encoder.WriteByte((byte) this.m_tagList.Size());

            for (int i = 0; i < this.m_tagList.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(encoder, this.m_tagList[i]);
            }
        }

        public void Destruct()
        {
            this.m_value44 = 0;
            this.m_allianceId = new LogicLong();
            this.m_allianceName = null;
            this.m_allianceBadgeInfo = 0;
            this.m_allianceType = 0;
            this.m_numberOfMembers = 0;
            this.m_score = 0;
            this.m_duelScore = 0;
            this.m_requiredScore = 0;
            this.m_requiredDuelScore = 0;
            this.m_requiredTownHallLevel = 1;
            this.m_warWinCount = 0;
            this.m_warLostCount = 0;
            this.m_warTieCount = 0;
            this.m_localeData = null;
            this.m_chatLanguage = null;
            this.m_allianceWarFrequency = 0;
            this.m_region = null;
            this.m_expPoints = 0;
            this.m_expLevel = 1;
            this.m_warWinStreak = 0;
            this.m_publishWarLog = false;
            this.m_warNotAllowedTimer = 0;
            this.m_allowWarChallenges = true;
            this.m_warLeague = 0;
            this.m_districtsEnabled = false;
            this.m_capitalScore = 0;
            this.m_familyFriendly = false;
            this.m_tagList = new LogicArrayList<LogicData>();
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public int GetAllianceBadgeInfo()
        {
            return this.m_allianceBadgeInfo;
        }

        public void SetAllianceBadgeInfo(int value)
        {
            this.m_allianceBadgeInfo = value;
        }

        public AllianceType GetAllianceType()
        {
            return this.m_allianceType;
        }

        public void SetAllianceType(AllianceType value)
        {
            this.m_allianceType = value;
        }

        public int GetNumberOfMembers()
        {
            return this.m_numberOfMembers;
        }

        public void SetNumberOfMembers(int value)
        {
            this.m_numberOfMembers = value;
        }

        public int GetScore()
        {
            return this.m_score;
        }

        public void SetScore(int value)
        {
            this.m_score = value;
        }

        public int GetDuelScore()
        {
            return this.m_duelScore;
        }

        public void SetDuelScore(int value)
        {
            this.m_duelScore = value;
        }

        public int GetRequiredScore()
        {
            return this.m_requiredScore;
        }

        public void SetRequiredScore(int value)
        {
            this.m_requiredScore = value;
        }

        public int GetRequiredDuelScore()
        {
            return this.m_requiredDuelScore;
        }

        public void SetRequiredDuelScore(int value)
        {
            this.m_requiredDuelScore = value;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTownHallLevel;
        }

        public void SetRequiredTownHallLevel(int value)
        {
            this.m_requiredTownHallLevel = value;
        }

        public int GetWarWinCount()
        {
            return this.m_warWinCount;
        }

        public void SetWarWinCount(int value)
        {
            this.m_warWinCount = value;
        }

        public int GetWarLostCount()
        {
            return this.m_warLostCount;
        }

        public void SetWarLostCount(int value)
        {
            this.m_warLostCount = value;
        }

        public int GetWarTieCount()
        {
            return this.m_warTieCount;
        }

        public void SetWarTieCount(int value)
        {
            this.m_warTieCount = value;
        }

        public LogicData GetLocaleData() => this.m_localeData;
        public void SetLocaleData(LogicData value) => this.m_localeData = value;

        public LogicData GetChatLanguage()
        {
            return this.m_chatLanguage;
        }

        public void SetChatLanguage(LogicData value)
        {
            this.m_chatLanguage = value;
        }

        public int GetAllianceWarFrequency()
        {
            return this.m_allianceWarFrequency;
        }

        public void SetAllianceWarFrequency(int value)
        {
            this.m_allianceWarFrequency = value;
        }

        public LogicData GetRegion()
        {
            return this.m_region;
        }

        public void SetRegion(LogicData value)
        {
            this.m_region = value;
        }

        public int GetExpPoints()
        {
            return this.m_expPoints;
        }

        public void SetExpPoints(int value)
        {
            this.m_expPoints = value;
        }

        public int GetExpLevel()
        {
            return this.m_expLevel;
        }

        public void SetExpLevel(int value)
        {
            this.m_expLevel = value;
        }

        public int GetWarWinStreak()
        {
            return this.m_warWinStreak;
        }

        public void SetWarWinStreak(int value)
        {
            this.m_warWinStreak = value;
        }

        public bool GetPublishWarLog()
        {
            return this.m_publishWarLog;
        }

        public void SetPublishWarLog(bool value)
        {
            this.m_publishWarLog = value;
        }

        public int GetWarNotAllowedTimer()
        {
            return this.m_warNotAllowedTimer;
        }

        public void SetWarNotAllowedTimer(int value)
        {
            this.m_warNotAllowedTimer = value;
        }

        public bool GetAllowWarChallenges()
        {
            return this.m_allowWarChallenges;
        }

        public void SetAllowWarChallenges(bool value)
        {
            this.m_allowWarChallenges = value;
        }

        public bool GetDistrictsEnabled()
        {
            return this.m_districtsEnabled;
        }

        public void SetDistrictsEnabled(bool value)
        {
            this.m_districtsEnabled = value;
        }

        public int GetCapitalScore()
        {
            return this.m_capitalScore;
        }

        public void SetCapitalScore(int value)
        {
            this.m_capitalScore = value;
        }

        public bool GetFamilyFriendly()
        {
            return this.m_familyFriendly;
        }

        public void SetFamilyFriendly(bool value)
        {
            this.m_familyFriendly = value;
        }

        public LogicArrayList<LogicData> GetTagList()
        {
            return this.m_tagList;
        }

        public void SetTagList(LogicArrayList<LogicData> value)
        {
            this.m_tagList = value;
        }

        public void SetWarLeague(int value) => this.m_warLeague = value;

        public int GetWarLeague() => this.m_warLeague;

        public LogicData GetWarLeagueData()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR_LEAGUE);

            if (this.m_warLeague < 0 || this.m_warLeague >= table.GetItemCount())
            {
                Debugger.Error("Alliance league ranking out of bounds");
            }

            return table.GetItemAt(this.m_warLeague);
        }

        public bool IsDeleted()
        {
            return this.m_numberOfMembers == 0;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_allianceName = jsonObject.GetJSONString("alliance_name").GetStringValue();
            this.m_allianceBadgeInfo = jsonObject.GetJSONNumber("badge_id").GetIntValue();
            this.m_allianceType = (AllianceType) jsonObject.GetJSONNumber("type").GetIntValue();
            this.m_numberOfMembers = jsonObject.GetJSONNumber("member_count").GetIntValue();
            this.m_score = jsonObject.GetJSONNumber("score").GetIntValue();
            this.m_duelScore = jsonObject.GetJSONNumber("duel_score").GetIntValue();
            this.m_requiredScore = jsonObject.GetJSONNumber("required_score").GetIntValue();
            this.m_requiredDuelScore = jsonObject.GetJSONNumber("required_duel_score").GetIntValue();
            this.m_requiredTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "required_town_hall_level", 1, false);
            this.m_warWinCount = jsonObject.GetJSONNumber("win_war_count").GetIntValue();
            this.m_warLostCount = jsonObject.GetJSONNumber("lost_war_count").GetIntValue();
            this.m_warTieCount = jsonObject.GetJSONNumber("draw_war_count").GetIntValue();
            this.m_allianceWarFrequency = jsonObject.GetJSONNumber("war_freq").GetIntValue();
            this.m_expLevel = jsonObject.GetJSONNumber("xp_level").GetIntValue();
            this.m_expPoints = jsonObject.GetJSONNumber("xp_points").GetIntValue();
            this.m_warWinStreak = jsonObject.GetJSONNumber("cons_win_war_count").GetIntValue();
            this.m_publishWarLog = jsonObject.GetJSONBoolean("public_war_log").IsTrue();
            this.m_allowWarChallenges = jsonObject.GetJSONBoolean("amical_war_enabled").IsTrue();
            this.m_warNotAllowedTimer = LogicJSONHelper.GetInt(jsonObject, "war_not_allowed_timer", 0, false);
            this.m_warLeague = LogicJSONHelper.GetInt(jsonObject, "war_league", 0, false);
            this.m_districtsEnabled = LogicJSONHelper.GetBool(jsonObject, "districts_enabled");
            this.m_capitalScore = LogicJSONHelper.GetInt(jsonObject, "capital_score", 0, false);
            this.m_familyFriendly = LogicJSONHelper.GetBool(jsonObject, "family_friendly");

            LogicJSONNumber localeObject = jsonObject.GetJSONNumber("locale");

            if (localeObject != null)
            {
                this.m_localeData = LogicDataTables.GetDataById(localeObject.GetIntValue());
            }

            LogicJSONNumber chatLanguageObject = jsonObject.GetJSONNumber("chat_language");

            if (chatLanguageObject != null)
            {
                this.m_chatLanguage = LogicDataTables.GetDataById(chatLanguageObject.GetIntValue());
            }

            LogicJSONNumber originObject = jsonObject.GetJSONNumber("origin");

            if (originObject != null)
            {
                this.m_region = LogicDataTables.GetDataById(originObject.GetIntValue());
            }

            LogicJSONArray tagArray = jsonObject.GetJSONArray("tags");

            this.m_tagList.Clear();

            if (tagArray != null)
            {
                for (int i = 0; i < tagArray.Size(); i++)
                {
                    LogicData tagData = LogicDataTables.GetDataById(tagArray.GetJSONNumber(i).GetIntValue(), LogicDataType.CLAN_TAG);

                    if (tagData != null)
                    {
                        this.m_tagList.Add(tagData);
                    }
                }
            }
        }

        public void Save(LogicJSONObject jsonObject)
        {
            jsonObject.Put("alliance_name", new LogicJSONString(this.m_allianceName));
            jsonObject.Put("badge_id", new LogicJSONNumber(this.m_allianceBadgeInfo));
            jsonObject.Put("type", new LogicJSONNumber((int) this.m_allianceType));
            jsonObject.Put("member_count", new LogicJSONNumber(this.m_numberOfMembers));
            jsonObject.Put("score", new LogicJSONNumber(this.m_score));
            jsonObject.Put("duel_score", new LogicJSONNumber(this.m_duelScore));
            jsonObject.Put("required_score", new LogicJSONNumber(this.m_requiredScore));
            jsonObject.Put("required_duel_score", new LogicJSONNumber(this.m_requiredDuelScore));
            jsonObject.Put("required_town_hall_level", new LogicJSONNumber(this.m_requiredTownHallLevel));
            jsonObject.Put("win_war_count", new LogicJSONNumber(this.m_warWinCount));
            jsonObject.Put("lost_war_count", new LogicJSONNumber(this.m_warLostCount));
            jsonObject.Put("draw_war_count", new LogicJSONNumber(this.m_warTieCount));
            jsonObject.Put("war_freq", new LogicJSONNumber(this.m_allianceWarFrequency));
            jsonObject.Put("xp_level", new LogicJSONNumber(this.m_expLevel));
            jsonObject.Put("xp_points", new LogicJSONNumber(this.m_expPoints));
            jsonObject.Put("cons_win_war_count", new LogicJSONNumber(this.m_warWinStreak));
            jsonObject.Put("public_war_log", new LogicJSONBoolean(this.m_publishWarLog));
            jsonObject.Put("amical_war_enabled", new LogicJSONBoolean(this.m_allowWarChallenges));
            jsonObject.Put("war_not_allowed_timer", new LogicJSONNumber(this.m_warNotAllowedTimer));
            jsonObject.Put("war_league", new LogicJSONNumber(this.m_warLeague));
            jsonObject.Put("districts_enabled", new LogicJSONBoolean(this.m_districtsEnabled));
            jsonObject.Put("capital_score", new LogicJSONNumber(this.m_capitalScore));
            jsonObject.Put("family_friendly", new LogicJSONBoolean(this.m_familyFriendly));

            if (this.m_localeData != null)
            {
                jsonObject.Put("locale", new LogicJSONNumber(this.m_localeData.GetGlobalID()));
            }

            if (this.m_chatLanguage != null)
            {
                jsonObject.Put("chat_language", new LogicJSONNumber(this.m_chatLanguage.GetGlobalID()));
            }

            if (this.m_region != null)
            {
                jsonObject.Put("origin", new LogicJSONNumber(this.m_region.GetGlobalID()));
            }

            LogicJSONArray tagArray = new LogicJSONArray(this.m_tagList.Size());

            for (int i = 0; i < this.m_tagList.Size(); i++)
            {
                tagArray.Add(new LogicJSONNumber(this.m_tagList[i].GetGlobalID()));
            }

            jsonObject.Put("tags", tagArray);
        }

        public int GetValue44() => this.m_value44;
        public void SetValue44(int value) => this.m_value44 = value;
    }
}
