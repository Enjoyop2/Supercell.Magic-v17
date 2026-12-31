namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class FriendEntry
    {
        private LogicLong m_avatarId;
        private LogicLong m_homeId;
        private LogicLong m_value16;
        private string m_name;
        private string m_facebookId;
        private string m_gamecenterId;
        private string m_value48;
        private string m_supercellId;
        private int m_protectionDurationSeconds;
        private int m_expLevel;
        private int m_leagueType;
        private int m_value80;
        private int m_score;
        private int m_duelScore;
        private int m_friendState;
        private int m_value96;
        private LogicLong m_allianceId;
        private int m_allianceBadgeId;
        private string m_allianceName;
        private int m_allianceRole;
        private int m_allianceLevel;
        private LogicLong m_liveReplayId;
        private int m_value144;

        public FriendEntry()
        {
            this.m_friendState = -1;
            this.m_allianceBadgeId = -1;
        }

        public void Decode(ByteStream stream)
        {
            this.m_avatarId = stream.ReadLong();

            this.m_homeId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value16 = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_name = stream.ReadString(900000);
            this.m_facebookId = stream.ReadString(900000);
            this.m_gamecenterId = stream.ReadString(900000);
            this.m_value48 = stream.ReadString(900000);
            this.m_supercellId = stream.ReadString(900000);
            this.m_protectionDurationSeconds = stream.ReadInt();
            this.m_expLevel = stream.ReadInt();
            this.m_leagueType = stream.ReadInt();
            this.m_value80 = stream.ReadInt();
            this.m_score = stream.ReadInt();
            this.m_duelScore = stream.ReadInt();
            this.m_friendState = stream.ReadInt();
            this.m_value96 = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_allianceId = stream.ReadLong();
                this.m_allianceBadgeId = stream.ReadInt();
                this.m_allianceName = stream.ReadString(900000);
                this.m_allianceRole = stream.ReadInt();
                this.m_allianceLevel = stream.ReadInt();
            }

            if (stream.ReadBoolean())
            {
                this.m_liveReplayId = stream.ReadLong();
                this.m_value144 = stream.ReadInt();
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_avatarId);

            if (this.m_homeId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_homeId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteBoolean(this.m_value16 != null);
            if (this.m_value16 != null)
                encoder.WriteLong(this.m_value16);
            encoder.WriteString(this.m_name);
            encoder.WriteString(null);
            encoder.WriteString(this.m_gamecenterId);
            encoder.WriteString(this.m_value48);
            encoder.WriteString(this.m_supercellId);
            encoder.WriteInt(this.m_protectionDurationSeconds);
            encoder.WriteInt(this.m_expLevel);
            encoder.WriteInt(this.m_leagueType);
            encoder.WriteInt(this.m_value80);
            encoder.WriteInt(this.m_score);
            encoder.WriteInt(this.m_duelScore);
            encoder.WriteInt(this.m_friendState);
            encoder.WriteInt(this.m_value96);

            if (this.m_allianceId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_allianceId);
                encoder.WriteInt(this.m_allianceBadgeId);
                encoder.WriteString(this.m_allianceName);
                encoder.WriteInt(this.m_allianceRole);
                encoder.WriteInt(this.m_allianceLevel);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_liveReplayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_liveReplayId);
                encoder.WriteInt(this.m_value144);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public void Destruct()
        {
            this.m_value80 = 0;
            this.m_value16 = null;
            this.m_avatarId = null;
            this.m_homeId = null;
            this.m_name = null;
            this.m_facebookId = null;
            this.m_gamecenterId = null;
            this.m_value48 = null;
            this.m_supercellId = null;
            this.m_protectionDurationSeconds = 0;
            this.m_expLevel = 0;
            this.m_leagueType = 0;
            this.m_score = 0;
            this.m_duelScore = 0;
            this.m_friendState = -1;
            this.m_value96 = 0;
            this.m_allianceId = null;
            this.m_allianceBadgeId = -1;
            this.m_allianceName = null;
            this.m_allianceRole = 0;
            this.m_allianceLevel = 0;
            this.m_liveReplayId = null;
            this.m_value144 = 0;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public string GetName()
        {
            return this.m_name;
        }

        public void SetName(string value)
        {
            this.m_name = value;
        }

        public string GetFacebookId()
        {
            return this.m_facebookId;
        }

        public string GetGamecenterId()
        {
            return this.m_gamecenterId;
        }

        public void SetGamecenterId(string value)
        {
            this.m_gamecenterId = value;
        }

        public string GetSupercellId()
        {
            return this.m_supercellId;
        }

        public void SetSupercellId(string value)
        {
            this.m_supercellId = value;
        }

        public int GetProtectionDurationSeconds()
        {
            return this.m_protectionDurationSeconds;
        }

        public void SetProtectionDurationSeconds(int value)
        {
            this.m_protectionDurationSeconds = value;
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

        public int GetFriendState()
        {
            return this.m_friendState;
        }

        public void SetFriendState(int value)
        {
            this.m_friendState = value;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public int GetAllianceBadgeId()
        {
            return this.m_allianceBadgeId;
        }

        public void SetAllianceBadgeId(int value)
        {
            this.m_allianceBadgeId = value;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public int GetAllianceRole()
        {
            return this.m_allianceRole;
        }

        public void SetAllianceRole(int value)
        {
            this.m_allianceRole = value;
        }

        public int GetAllianceLevel()
        {
            return this.m_allianceLevel;
        }

        public void SetAllianceLevel(int value)
        {
            this.m_allianceLevel = value;
        }

        public LogicLong GetLiveReplayId()
        {
            return this.m_liveReplayId;
        }

        public void SetLiveReplayId(LogicLong value)
        {
            this.m_liveReplayId = value;
        }

        public LogicLong GetValue16() => this.m_value16;
        public void SetValue16(LogicLong value) => this.m_value16 = value;

        public int GetValue80() => this.m_value80;
        public void SetValue80(int value) => this.m_value80 = value;
    }
}
