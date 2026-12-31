namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class AllianceMemberEntry
    {
        private LogicLong m_avatarId;
        private string m_name;
        private LogicAvatarAllianceRole m_role;
        private int m_expLevel;
        private int m_leagueType;
        private int m_value76;
        private int m_score;
        private int m_duelScore;
        private int m_donations;
        private int m_donationsReceived;
        private int m_order;
        private int m_previousOrder;
        private int m_duelOrder;
        private int m_previousDuelOrder;
        private int m_townHallLevel;
        private int m_memberAgeInSeconds;
        private int m_warCooldownSecondsLeft;
        private int m_warLeagueCooldownSecondsLeft;
        private int m_warPreference;
        private int m_value144;
        private int m_capitalReputation;
        private int m_capitalReputationLevel;
        private int m_value184;
        private LogicLong m_homeId;
        private int m_friendlyWarCooldownSecondsLeft;
        private long m_lastSeen;

        public AllianceMemberEntry()
        {
            this.m_value184 = -1;
        }

        public void Decode(ByteStream stream)
        {
            this.m_avatarId = stream.ReadLong();
            this.m_name = stream.ReadString(900000);
            this.m_role = (LogicAvatarAllianceRole) stream.ReadInt();
            this.m_expLevel = stream.ReadInt();
            this.m_leagueType = stream.ReadInt();
            this.m_value76 = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_duelScore = stream.ReadInt();
            this.m_donations = stream.ReadInt();
            this.m_donationsReceived = stream.ReadInt();
            this.m_order = stream.ReadInt();
            this.m_previousOrder = stream.ReadInt();
            this.m_duelOrder = stream.ReadInt();
            this.m_previousDuelOrder = stream.ReadInt();
            this.m_townHallLevel = stream.ReadInt();
            this.m_memberAgeInSeconds = stream.ReadInt();
            this.m_warCooldownSecondsLeft = stream.ReadInt();
            this.m_warLeagueCooldownSecondsLeft = stream.ReadInt();
            this.m_warPreference = stream.ReadInt();
            this.m_value144 = stream.ReadInt();
            this.m_capitalReputation = stream.ReadInt();
            this.m_capitalReputationLevel = stream.ReadInt();
            this.m_value184 = stream.ReadInt();

            this.m_homeId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_friendlyWarCooldownSecondsLeft = stream.ReadInt();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteLong(this.m_avatarId);
            stream.WriteString(this.m_name);
            stream.WriteInt((int) this.m_role);
            stream.WriteInt(this.m_expLevel);
            stream.WriteInt(this.m_leagueType);
            stream.WriteInt(this.m_value76);
            stream.WriteInt(this.m_score);
            stream.WriteInt(this.m_duelScore);
            stream.WriteInt(this.m_donations);
            stream.WriteInt(this.m_donationsReceived);
            stream.WriteInt(this.m_order);
            stream.WriteInt(this.m_previousOrder);
            stream.WriteInt(this.m_duelOrder);
            stream.WriteInt(this.m_previousDuelOrder);
            stream.WriteInt(this.m_townHallLevel);
            stream.WriteInt(this.m_memberAgeInSeconds);
            stream.WriteInt(this.m_warCooldownSecondsLeft);
            stream.WriteInt(this.m_warLeagueCooldownSecondsLeft);
            stream.WriteInt(this.m_warPreference);
            stream.WriteInt(this.m_value144);
            stream.WriteInt(this.m_capitalReputation);
            stream.WriteInt(this.m_capitalReputationLevel);
            stream.WriteInt(this.m_value184);

            if (this.m_homeId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_homeId);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            stream.WriteInt(this.m_friendlyWarCooldownSecondsLeft);
        }

        public void Destruct()
        {
            this.m_value76 = 0;
            this.m_avatarId = null;
            this.m_name = null;
            this.m_role = 0;
            this.m_expLevel = 0;
            this.m_leagueType = 0;
            this.m_score = 0;
            this.m_duelScore = 0;
            this.m_donations = 0;
            this.m_donationsReceived = 0;
            this.m_order = 0;
            this.m_previousOrder = 0;
            this.m_duelOrder = 0;
            this.m_previousDuelOrder = 0;
            this.m_townHallLevel = 0;
            this.m_memberAgeInSeconds = 0;
            this.m_warCooldownSecondsLeft = 0;
            this.m_warLeagueCooldownSecondsLeft = 0;
            this.m_warPreference = 0;
            this.m_value144 = 0;
            this.m_capitalReputation = 0;
            this.m_capitalReputationLevel = 0;
            this.m_value184 = -1;
            this.m_homeId = null;
            this.m_friendlyWarCooldownSecondsLeft = 0;
            this.m_lastSeen = 0;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public string GetName()
        {
            return this.m_name;
        }

        public void SetName(string value)
        {
            this.m_name = value;
        }

        public LogicAvatarAllianceRole GetRole()
        {
            return this.m_role;
        }

        public void SetRole(LogicAvatarAllianceRole value)
        {
            this.m_role = value;
        }

        public int GetExpLevel()
        {
            return this.m_expLevel;
        }

        public void SetExpLevel(int value)
        {
            this.m_expLevel = value;
        }

        public int GetLeagueType()
        {
            return this.m_leagueType;
        }

        public void SetLeagueType(int value)
        {
            this.m_leagueType = value;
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

        public int GetDonations()
        {
            return this.m_donations;
        }

        public void SetDonations(int value)
        {
            this.m_donations = value;
        }

        public int GetDonationsReceived()
        {
            return this.m_donationsReceived;
        }

        public void SetDonationsReceived(int value)
        {
            this.m_donationsReceived = value;
        }

        public int GetOrder()
        {
            return this.m_order;
        }

        public void SetOrder(int value)
        {
            this.m_order = value;
        }

        public int GetPreviousOrder()
        {
            return this.m_previousOrder;
        }

        public void SetPreviousOrder(int value)
        {
            this.m_previousOrder = value;
        }

        public int GetDuelOrder()
        {
            return this.m_duelOrder;
        }

        public void SetDuelOrder(int value)
        {
            this.m_duelOrder = value;
        }

        public int GetPreviousDuelOrder()
        {
            return this.m_previousDuelOrder;
        }

        public void SetPreviousDuelOrder(int value)
        {
            this.m_previousDuelOrder = value;
        }

        public int GetTownHallLevel()
        {
            return this.m_townHallLevel;
        }

        public void SetTownHallLevel(int value)
        {
            this.m_townHallLevel = value;
        }

        public int GetMemberAgeInSeconds()
        {
            return this.m_memberAgeInSeconds;
        }

        public void SetMemberAgeInSeconds(int value)
        {
            this.m_memberAgeInSeconds = value;
        }

        public int GetWarCooldownSecondsLeft()
        {
            return this.m_warCooldownSecondsLeft;
        }

        public void SetWarCooldownSecondsLeft(int value)
        {
            this.m_warCooldownSecondsLeft = value;
        }

        public int GetWarLeagueCooldownSecondsLeft()
        {
            return this.m_warLeagueCooldownSecondsLeft;
        }

        public void SetWarLeagueCooldownSecondsLeft(int value)
        {
            this.m_warLeagueCooldownSecondsLeft = value;
        }

        public int GetWarPreference()
        {
            return this.m_warPreference;
        }

        public void SetWarPreference(int value)
        {
            this.m_warPreference = value;
        }

        public int GetCapitalReputation()
        {
            return this.m_capitalReputation;
        }

        public void SetCapitalReputation(int value)
        {
            this.m_capitalReputation = value;
        }

        public int GetCapitalReputationLevel()
        {
            return this.m_capitalReputationLevel;
        }

        public void SetCapitalReputationLevel(int value)
        {
            this.m_capitalReputationLevel = value;
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public int GetFriendlyWarCooldownSecondsLeft()
        {
            return this.m_friendlyWarCooldownSecondsLeft;
        }

        public void SetFriendlyWarCooldownSecondsLeft(int value)
        {
            this.m_friendlyWarCooldownSecondsLeft = value;
        }

        public long GetLastSeen()
        {
            return this.m_lastSeen;
        }

        public void SetLastSeen(long value)
        {
            this.m_lastSeen = value;
        }

        public LogicLeagueData GetLeagueTypeData()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE);

            if (this.m_leagueType < 0 || this.m_leagueType >= table.GetItemCount())
            {
                Debugger.Error("Player league ranking out of bounds");
            }

            return (LogicLeagueData) table.GetItemAt(this.m_leagueType);
        }

        public bool IsNewMember()
        {
            return this.m_memberAgeInSeconds < 259200;
        }

        public bool HasWarCooldown()
        {
            return this.m_warCooldownSecondsLeft > 0;
        }

        public bool HasFriendlyWarCooldown()
        {
            return this.m_friendlyWarCooldownSecondsLeft > 0;
        }

        public bool HasWarLeagueCooldown()
        {
            return this.m_warLeagueCooldownSecondsLeft > 0;
        }

        public bool HasLowerRoleThan(LogicAvatarAllianceRole role)
        {
            return AllianceMemberEntry.HasLowerRole(this.m_role, role);
        }

        public static bool HasLowerRole(LogicAvatarAllianceRole role1, LogicAvatarAllianceRole role2)
        {
            switch (role2)
            {
                case LogicAvatarAllianceRole.LEADER:
                    return role1 != LogicAvatarAllianceRole.LEADER;
                case LogicAvatarAllianceRole.ELDER:
                    return role1 == LogicAvatarAllianceRole.MEMBER;
                case LogicAvatarAllianceRole.CO_LEADER:
                    return role1 != LogicAvatarAllianceRole.LEADER &&
                           role1 != LogicAvatarAllianceRole.CO_LEADER;
                default:
                    return false;
            }
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONNumber avatarIdHighObject = jsonObject.GetJSONNumber("avatar_id_high");
            LogicJSONNumber avatarIdLowObject = jsonObject.GetJSONNumber("avatar_id_low");

            if (avatarIdHighObject != null && avatarIdLowObject != null)
            {
                this.m_avatarId = new LogicLong(avatarIdHighObject.GetIntValue(), avatarIdLowObject.GetIntValue());
            }

            LogicJSONNumber homeIdHighObject = jsonObject.GetJSONNumber("home_id_high");
            LogicJSONNumber homeIdLowObject = jsonObject.GetJSONNumber("home_id_low");

            if (homeIdHighObject != null && homeIdLowObject != null)
            {
                this.m_homeId = new LogicLong(homeIdHighObject.GetIntValue(), homeIdLowObject.GetIntValue());
            }

            this.m_name = LogicJSONHelper.GetString(jsonObject, "name");
            this.m_role = (LogicAvatarAllianceRole) LogicJSONHelper.GetInt(jsonObject, "alliance_role");
            this.m_expLevel = LogicJSONHelper.GetInt(jsonObject, "xp_level");
            this.m_leagueType = LogicJSONHelper.GetInt(jsonObject, "league_type");
            this.m_score = LogicJSONHelper.GetInt(jsonObject, "score");
            this.m_duelScore = LogicJSONHelper.GetInt(jsonObject, "duel_score");
            this.m_donations = LogicJSONHelper.GetInt(jsonObject, "donations");
            this.m_donationsReceived = LogicJSONHelper.GetInt(jsonObject, "received_donations");
            this.m_order = LogicJSONHelper.GetInt(jsonObject, "order");
            this.m_previousOrder = LogicJSONHelper.GetInt(jsonObject, "prev_order");
            this.m_duelOrder = LogicJSONHelper.GetInt(jsonObject, "order_v2");
            this.m_previousDuelOrder = LogicJSONHelper.GetInt(jsonObject, "prev_order_v2");
            this.m_warCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "war_cooldown");
            this.m_warPreference = LogicJSONHelper.GetInt(jsonObject, "war_preference");
            this.m_townHallLevel = LogicJSONHelper.GetInt(jsonObject, "town_hall_level", 0, false);
            this.m_warLeagueCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "war_league_cooldown", 0, false);
            this.m_friendlyWarCooldownSecondsLeft = LogicJSONHelper.GetInt(jsonObject, "friendly_war_cooldown", 0, false);
            this.m_capitalReputation = LogicJSONHelper.GetInt(jsonObject, "capital_reputation", 0, false);
            this.m_capitalReputationLevel = LogicJSONHelper.GetInt(jsonObject, "capital_reputation_level", 0, false);
            this.m_lastSeen = jsonObject.GetJSONNumber("last_seen")?.GetLongValue() ?? 0;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("avatar_id_high", new LogicJSONNumber(this.m_avatarId.GetHigherInt()));
            jsonObject.Put("avatar_id_low", new LogicJSONNumber(this.m_avatarId.GetLowerInt()));

            if (this.m_homeId != null)
            {
                jsonObject.Put("home_id_high", new LogicJSONNumber(this.m_homeId.GetHigherInt()));
                jsonObject.Put("home_id_low", new LogicJSONNumber(this.m_homeId.GetLowerInt()));
            }

            jsonObject.Put("name", new LogicJSONString(this.m_name));
            jsonObject.Put("alliance_role", new LogicJSONNumber((int) this.m_role));
            jsonObject.Put("xp_level", new LogicJSONNumber(this.m_expLevel));
            jsonObject.Put("league_type", new LogicJSONNumber(this.m_leagueType));
            jsonObject.Put("score", new LogicJSONNumber(this.m_score));
            jsonObject.Put("duel_score", new LogicJSONNumber(this.m_duelScore));
            jsonObject.Put("donations", new LogicJSONNumber(this.m_donations));
            jsonObject.Put("received_donations", new LogicJSONNumber(this.m_donationsReceived));
            jsonObject.Put("order", new LogicJSONNumber(this.m_order));
            jsonObject.Put("prev_order", new LogicJSONNumber(this.m_previousOrder));
            jsonObject.Put("order_v2", new LogicJSONNumber(this.m_duelOrder));
            jsonObject.Put("prev_order_v2", new LogicJSONNumber(this.m_previousDuelOrder));
            jsonObject.Put("war_cooldown", new LogicJSONNumber(this.m_warCooldownSecondsLeft));
            jsonObject.Put("war_preference", new LogicJSONNumber(this.m_warPreference));
            jsonObject.Put("town_hall_level", new LogicJSONNumber(this.m_townHallLevel));
            jsonObject.Put("war_league_cooldown", new LogicJSONNumber(this.m_warLeagueCooldownSecondsLeft));
            jsonObject.Put("friendly_war_cooldown", new LogicJSONNumber(this.m_friendlyWarCooldownSecondsLeft));
            jsonObject.Put("capital_reputation", new LogicJSONNumber(this.m_capitalReputation));
            jsonObject.Put("capital_reputation_level", new LogicJSONNumber(this.m_capitalReputationLevel));
            LogicJSONHelper.SetLong(jsonObject, "last_seen", this.m_lastSeen);

            return jsonObject;
        }

        public int GetValue76() => this.m_value76;
        public void SetValue76(int value) => this.m_value76 = value;
    }
}
