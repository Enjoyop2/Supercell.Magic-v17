namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class DuelReplayStreamEntry : StreamEntry
    {
        private int m_stars;
        private int m_destructionPercentage;
        private int m_starsEnemy;
        private int m_destructionPercentageEnemy;
        private int m_timeLeftSecs;
        private int m_timeLeftSecsEnemy;
        private int m_value136;
        private string m_enemyName;
        private string m_playerAllianceName;
        private int m_playerAllianceBadge;
        private int m_playerAllianceExpLevel;
        private string m_enemyAllianceName;
        private int m_enemyAllianceBadge;
        private int m_enemyAllianceExpLevel;
        private LogicLong m_enemyAllianceId;
        private LogicLong m_replayId;
        private int m_replayShardId;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private LogicLong m_replayIdEnemy;
        private int m_replayShardIdEnemy;
        private int m_majorVersionEnemy;
        private int m_minorVersionEnemy;
        private int m_contentVersionEnemy;
        private LogicLong m_homeIdEnemy;
        private LogicLong m_avatarIdEnemy;

        public DuelReplayStreamEntry()
        {
            this.m_value136 = -1;
            this.m_enemyName = string.Empty;
            this.m_playerAllianceName = string.Empty;
            this.m_playerAllianceExpLevel = -1;
            this.m_enemyAllianceName = string.Empty;
            this.m_enemyAllianceExpLevel = -1;
            this.m_enemyAllianceId = new LogicLong();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_stars = stream.ReadInt();
            this.m_destructionPercentage = stream.ReadInt();
            this.m_starsEnemy = stream.ReadInt();
            this.m_destructionPercentageEnemy = stream.ReadInt();
            this.m_timeLeftSecs = stream.ReadInt();
            this.m_timeLeftSecsEnemy = stream.ReadInt();
            this.m_value136 = stream.ReadInt();
            this.m_enemyName = stream.ReadStringReference(900000);

            if (stream.ReadBoolean())
            {
                this.m_playerAllianceName = stream.ReadStringReference(900000);
                this.m_playerAllianceBadge = stream.ReadInt();
                this.m_playerAllianceExpLevel = stream.ReadInt();
            }

            if (stream.ReadBoolean())
            {
                this.m_enemyAllianceName = stream.ReadStringReference(900000);
                this.m_enemyAllianceBadge = stream.ReadInt();
                this.m_enemyAllianceExpLevel = stream.ReadInt();
                this.m_enemyAllianceId = stream.ReadLong();
            }

            if (stream.ReadBoolean())
            {
                this.m_replayId = stream.ReadLong();
                this.m_replayShardId = stream.ReadInt();
                this.m_majorVersion = stream.ReadInt();
                this.m_minorVersion = stream.ReadInt();
                this.m_contentVersion = stream.ReadInt();
            }

            if (stream.ReadBoolean())
            {
                this.m_replayIdEnemy = stream.ReadLong();
                this.m_replayShardIdEnemy = stream.ReadInt();
                this.m_majorVersionEnemy = stream.ReadInt();
                this.m_minorVersionEnemy = stream.ReadInt();
                this.m_contentVersionEnemy = stream.ReadInt();

                if (stream.ReadBoolean())
                {
                    this.m_homeIdEnemy = stream.ReadLong();
                }

                if (stream.ReadBoolean())
                {
                    this.m_avatarIdEnemy = stream.ReadLong();
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_stars);
            encoder.WriteInt(this.m_destructionPercentage);
            encoder.WriteInt(this.m_starsEnemy);
            encoder.WriteInt(this.m_destructionPercentageEnemy);
            encoder.WriteInt(this.m_timeLeftSecs);
            encoder.WriteInt(this.m_timeLeftSecsEnemy);
            encoder.WriteInt(this.m_value136);
            encoder.WriteStringReference(this.m_enemyName);

            if (this.m_playerAllianceName.Length != 0)
            {
                encoder.WriteBoolean(true);
                encoder.WriteStringReference(this.m_playerAllianceName);
                encoder.WriteInt(this.m_playerAllianceBadge);
                encoder.WriteInt(this.m_playerAllianceExpLevel);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_enemyAllianceName.Length != 0)
            {
                encoder.WriteBoolean(true);
                encoder.WriteStringReference(this.m_enemyAllianceName);
                encoder.WriteInt(this.m_enemyAllianceBadge);
                encoder.WriteInt(this.m_enemyAllianceExpLevel);
                encoder.WriteLong(this.m_enemyAllianceId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_replayId);
                encoder.WriteInt(this.m_replayShardId);
                encoder.WriteInt(this.m_majorVersion);
                encoder.WriteInt(this.m_minorVersion);
                encoder.WriteInt(this.m_contentVersion);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_replayIdEnemy != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_replayIdEnemy);
                encoder.WriteInt(this.m_replayShardIdEnemy);
                encoder.WriteInt(this.m_majorVersionEnemy);
                encoder.WriteInt(this.m_minorVersionEnemy);
                encoder.WriteInt(this.m_contentVersionEnemy);

                if (this.m_homeIdEnemy != null)
                {
                    encoder.WriteBoolean(true);
                    encoder.WriteLong(this.m_homeIdEnemy);
                }
                else
                {
                    encoder.WriteBoolean(false);
                }

                if (this.m_avatarIdEnemy != null)
                {
                    encoder.WriteBoolean(true);
                    encoder.WriteLong(this.m_avatarIdEnemy);
                }
                else
                {
                    encoder.WriteBoolean(false);
                }
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_stars = 0;
            this.m_destructionPercentage = 0;
            this.m_starsEnemy = 0;
            this.m_destructionPercentageEnemy = 0;
            this.m_timeLeftSecs = 0;
            this.m_timeLeftSecsEnemy = 0;
            this.m_value136 = -1;
            this.m_enemyName = string.Empty;
            this.m_playerAllianceName = string.Empty;
            this.m_playerAllianceBadge = 0;
            this.m_playerAllianceExpLevel = -1;
            this.m_enemyAllianceName = string.Empty;
            this.m_enemyAllianceBadge = 0;
            this.m_enemyAllianceExpLevel = -1;
            this.m_enemyAllianceId = new LogicLong();
            this.m_replayId = null;
            this.m_replayShardId = 0;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_replayIdEnemy = null;
            this.m_replayShardIdEnemy = 0;
            this.m_majorVersionEnemy = 0;
            this.m_minorVersionEnemy = 0;
            this.m_contentVersionEnemy = 0;
            this.m_homeIdEnemy = null;
            this.m_avatarIdEnemy = null;
        }

        public int GetStars()
        {
            return this.m_stars;
        }

        public void SetStars(int value)
        {
            this.m_stars = value;
        }

        public int GetDestructionPercentage()
        {
            return this.m_destructionPercentage;
        }

        public void SetDestructionPercentage(int value)
        {
            this.m_destructionPercentage = value;
        }

        public int GetStarsEnemy()
        {
            return this.m_starsEnemy;
        }

        public void SetStarsEnemy(int value)
        {
            this.m_starsEnemy = value;
        }

        public int GetDestructionPercentageEnemy()
        {
            return this.m_destructionPercentageEnemy;
        }

        public void SetDestructionPercentageEnemy(int value)
        {
            this.m_destructionPercentageEnemy = value;
        }

        public int GetTimeLeftSecs()
        {
            return this.m_timeLeftSecs;
        }

        public void SetTimeLeftSecs(int value)
        {
            this.m_timeLeftSecs = value;
        }

        public int GetTimeLeftSecsEnemy()
        {
            return this.m_timeLeftSecsEnemy;
        }

        public void SetTimeLeftSecsEnemy(int value)
        {
            this.m_timeLeftSecsEnemy = value;
        }

        public int GetValue136()
        {
            return this.m_value136;
        }

        public void SetValue136(int value)
        {
            this.m_value136 = value;
        }

        public string GetEnemyName()
        {
            return this.m_enemyName;
        }

        public void SetEnemyName(string value)
        {
            this.m_enemyName = value;
        }

        public string GetPlayerAllianceName()
        {
            return this.m_playerAllianceName;
        }

        public void SetPlayerAllianceName(string value)
        {
            this.m_playerAllianceName = value;
        }

        public int GetPlayerAllianceBadge()
        {
            return this.m_playerAllianceBadge;
        }

        public void SetPlayerAllianceBadge(int value)
        {
            this.m_playerAllianceBadge = value;
        }

        public int GetPlayerAllianceExpLevel()
        {
            return this.m_playerAllianceExpLevel;
        }

        public void SetPlayerAllianceExpLevel(int value)
        {
            this.m_playerAllianceExpLevel = value;
        }

        public string GetEnemyAllianceName()
        {
            return this.m_enemyAllianceName;
        }

        public void SetEnemyAllianceName(string value)
        {
            this.m_enemyAllianceName = value;
        }

        public int GetEnemyAllianceBadge()
        {
            return this.m_enemyAllianceBadge;
        }

        public void SetEnemyAllianceBadge(int value)
        {
            this.m_enemyAllianceBadge = value;
        }

        public int GetEnemyAllianceExpLevel()
        {
            return this.m_enemyAllianceExpLevel;
        }

        public void SetEnemyAllianceExpLevel(int value)
        {
            this.m_enemyAllianceExpLevel = value;
        }

        public LogicLong GetEnemyAllianceId()
        {
            return this.m_enemyAllianceId;
        }

        public void SetEnemyAllianceId(LogicLong value)
        {
            this.m_enemyAllianceId = value;
        }

        public LogicLong GetReplayId()
        {
            return this.m_replayId;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public int GetReplayShardId()
        {
            return this.m_replayShardId;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public int GetMajorVersion()
        {
            return this.m_majorVersion;
        }

        public void SetMajorVersion(int value)
        {
            this.m_majorVersion = value;
        }

        public int GetMinorVersion()
        {
            return this.m_minorVersion;
        }

        public void SetMinorVersion(int value)
        {
            this.m_minorVersion = value;
        }

        public int GetContentVersion()
        {
            return this.m_contentVersion;
        }

        public void SetContentVersion(int value)
        {
            this.m_contentVersion = value;
        }

        public LogicLong GetReplayIdEnemy()
        {
            return this.m_replayIdEnemy;
        }

        public void SetReplayIdEnemy(LogicLong value)
        {
            this.m_replayIdEnemy = value;
        }

        public int GetReplayShardIdEnemy()
        {
            return this.m_replayShardIdEnemy;
        }

        public void SetReplayShardIdEnemy(int value)
        {
            this.m_replayShardIdEnemy = value;
        }

        public int GetMajorVersionEnemy()
        {
            return this.m_majorVersionEnemy;
        }

        public void SetMajorVersionEnemy(int value)
        {
            this.m_majorVersionEnemy = value;
        }

        public int GetMinorVersionEnemy()
        {
            return this.m_minorVersionEnemy;
        }

        public void SetMinorVersionEnemy(int value)
        {
            this.m_minorVersionEnemy = value;
        }

        public int GetContentVersionEnemy()
        {
            return this.m_contentVersionEnemy;
        }

        public void SetContentVersionEnemy(int value)
        {
            this.m_contentVersionEnemy = value;
        }

        public LogicLong GetHomeIdEnemy()
        {
            return this.m_homeIdEnemy;
        }

        public void SetHomeIdEnemy(LogicLong value)
        {
            this.m_homeIdEnemy = value;
        }

        public LogicLong GetAvatarIdEnemy()
        {
            return this.m_avatarIdEnemy;
        }

        public void SetAvatarIdEnemy(LogicLong value)
        {
            this.m_avatarIdEnemy = value;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.DUEL_REPLAY;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("DuelReplayStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_stars = jsonObject.GetJSONNumber("attacker_stars").GetIntValue();
            this.m_destructionPercentage = jsonObject.GetJSONNumber("attacker_destruction_percentage").GetIntValue();
            this.m_starsEnemy = jsonObject.GetJSONNumber("opponent_stars").GetIntValue();
            this.m_destructionPercentageEnemy = jsonObject.GetJSONNumber("opponent_destruction_percentage").GetIntValue();
            this.m_enemyName = jsonObject.GetJSONString("opponent_name").GetStringValue();
            this.m_timeLeftSecs = LogicJSONHelper.GetInt(jsonObject, "attacker_time_left_secs", 0, false);
            this.m_timeLeftSecsEnemy = LogicJSONHelper.GetInt(jsonObject, "opponent_time_left_secs", 0, false);
            this.m_value136 = LogicJSONHelper.GetInt(jsonObject, "value136", -1, false);

            LogicJSONObject attackerAllianceObject = jsonObject.GetJSONObject("attacker_alliance");

            if (attackerAllianceObject != null)
            {
                this.m_playerAllianceName = attackerAllianceObject.GetJSONString("name").GetStringValue();
                this.m_playerAllianceExpLevel = attackerAllianceObject.GetJSONNumber("level").GetIntValue();
                this.m_playerAllianceBadge = attackerAllianceObject.GetJSONNumber("badge_id").GetIntValue();
            }

            LogicJSONObject opponentAllianceObject = jsonObject.GetJSONObject("opponent_alliance");

            if (opponentAllianceObject != null)
            {
                this.m_enemyAllianceId = new LogicLong(opponentAllianceObject.GetJSONNumber("id_hi").GetIntValue(), opponentAllianceObject.GetJSONNumber("id_lo").GetIntValue());
                this.m_enemyAllianceName = opponentAllianceObject.GetJSONString("name").GetStringValue();
                this.m_enemyAllianceExpLevel = opponentAllianceObject.GetJSONNumber("level").GetIntValue();
                this.m_enemyAllianceBadge = opponentAllianceObject.GetJSONNumber("badge_id").GetIntValue();
            }

            LogicJSONNumber attackerReplayIdHighNumber = jsonObject.GetJSONNumber("attacker_replay_id_hi");

            if (attackerReplayIdHighNumber != null)
            {
                this.m_replayId = new LogicLong(attackerReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("attacker_replay_id_lo").GetIntValue());
                this.m_replayShardId = jsonObject.GetJSONNumber("attacker_replay_shard_id").GetIntValue();
                this.m_majorVersion = jsonObject.GetJSONNumber("attacker_replay_major_v").GetIntValue();
                this.m_minorVersion = jsonObject.GetJSONNumber("attacker_replay_build_v").GetIntValue();
                this.m_contentVersion = jsonObject.GetJSONNumber("attacker_replay_content_v").GetIntValue();
            }

            LogicJSONNumber opponentReplayIdHighNumber = jsonObject.GetJSONNumber("opponent_replay_id_hi");

            if (opponentReplayIdHighNumber != null)
            {
                this.m_replayIdEnemy = new LogicLong(opponentReplayIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_replay_id_lo").GetIntValue());
                this.m_replayShardIdEnemy = jsonObject.GetJSONNumber("opponent_replay_shard_id").GetIntValue();
                this.m_majorVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_major_v").GetIntValue();
                this.m_minorVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_build_v").GetIntValue();
                this.m_contentVersionEnemy = jsonObject.GetJSONNumber("opponent_replay_content_v").GetIntValue();

                LogicJSONNumber opponentHomeIdHighNumber = jsonObject.GetJSONNumber("opponent_home_id_high");

                if (opponentHomeIdHighNumber != null)
                {
                    this.m_homeIdEnemy = new LogicLong(opponentHomeIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_home_id_low").GetIntValue());
                }

                LogicJSONNumber opponentAvatarIdHighNumber = jsonObject.GetJSONNumber("opponent_avatar_id_high");

                if (opponentAvatarIdHighNumber != null)
                {
                    this.m_avatarIdEnemy = new LogicLong(opponentAvatarIdHighNumber.GetIntValue(), jsonObject.GetJSONNumber("opponent_avatar_id_low").GetIntValue());
                }
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("attacker_stars", new LogicJSONNumber(this.m_stars));
            jsonObject.Put("attacker_destruction_percentage", new LogicJSONNumber(this.m_destructionPercentage));
            jsonObject.Put("opponent_stars", new LogicJSONNumber(this.m_starsEnemy));
            jsonObject.Put("opponent_destruction_percentage", new LogicJSONNumber(this.m_destructionPercentageEnemy));
            jsonObject.Put("opponent_name", new LogicJSONString(this.m_enemyName));
            jsonObject.Put("attacker_time_left_secs", new LogicJSONNumber(this.m_timeLeftSecs));
            jsonObject.Put("opponent_time_left_secs", new LogicJSONNumber(this.m_timeLeftSecsEnemy));
            jsonObject.Put("value136", new LogicJSONNumber(this.m_value136));

            if (this.m_playerAllianceName != null)
            {
                LogicJSONObject obj = new LogicJSONObject(3);

                obj.Put("name", new LogicJSONString(this.m_playerAllianceName));
                obj.Put("level", new LogicJSONNumber(this.m_playerAllianceExpLevel));
                obj.Put("badge_id", new LogicJSONNumber(this.m_playerAllianceBadge));

                jsonObject.Put("attacker_alliance", obj);
            }

            if (this.m_enemyAllianceId != null)
            {
                LogicJSONObject obj = new LogicJSONObject(5);

                obj.Put("id_hi", new LogicJSONNumber(this.m_enemyAllianceId.GetHigherInt()));
                obj.Put("id_lo", new LogicJSONNumber(this.m_enemyAllianceId.GetLowerInt()));
                obj.Put("name", new LogicJSONString(this.m_enemyAllianceName));
                obj.Put("level", new LogicJSONNumber(this.m_enemyAllianceExpLevel));
                obj.Put("badge_id", new LogicJSONNumber(this.m_enemyAllianceBadge));

                jsonObject.Put("opponent_alliance", obj);
            }

            if (this.m_replayId != null)
            {
                jsonObject.Put("attacker_replay_id_hi", new LogicJSONNumber(this.m_replayId.GetHigherInt()));
                jsonObject.Put("attacker_replay_id_lo", new LogicJSONNumber(this.m_replayId.GetLowerInt()));
                jsonObject.Put("attacker_replay_shard_id", new LogicJSONNumber(this.m_replayShardId));
                jsonObject.Put("attacker_replay_major_v", new LogicJSONNumber(this.m_majorVersion));
                jsonObject.Put("attacker_replay_build_v", new LogicJSONNumber(this.m_minorVersion));
                jsonObject.Put("attacker_replay_content_v", new LogicJSONNumber(this.m_contentVersion));
            }

            if (this.m_replayIdEnemy != null)
            {
                jsonObject.Put("opponent_replay_id_hi", new LogicJSONNumber(this.m_replayIdEnemy.GetHigherInt()));
                jsonObject.Put("opponent_replay_id_lo", new LogicJSONNumber(this.m_replayIdEnemy.GetLowerInt()));
                jsonObject.Put("opponent_replay_shard_id", new LogicJSONNumber(this.m_replayShardIdEnemy));
                jsonObject.Put("opponent_replay_major_v", new LogicJSONNumber(this.m_majorVersionEnemy));
                jsonObject.Put("opponent_replay_build_v", new LogicJSONNumber(this.m_minorVersionEnemy));
                jsonObject.Put("opponent_replay_content_v", new LogicJSONNumber(this.m_contentVersionEnemy));

                if (this.m_homeIdEnemy != null)
                {
                    jsonObject.Put("opponent_home_id_high", new LogicJSONNumber(this.m_homeIdEnemy.GetHigherInt()));
                    jsonObject.Put("opponent_home_id_low", new LogicJSONNumber(this.m_homeIdEnemy.GetLowerInt()));
                }

                if (this.m_avatarIdEnemy != null)
                {
                    jsonObject.Put("opponent_avatar_id_high", new LogicJSONNumber(this.m_avatarIdEnemy.GetHigherInt()));
                    jsonObject.Put("opponent_avatar_id_low", new LogicJSONNumber(this.m_avatarIdEnemy.GetLowerInt()));
                }
            }
        }
    }
}