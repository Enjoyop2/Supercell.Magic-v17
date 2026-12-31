namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class BattleReportWarStreamEntry : WarStreamEntry
    {
        private LogicLong m_attackerAllianceId;
        private LogicLong m_attackerAvatarId;
        private LogicLong m_defenderAllianceId;
        private LogicLong m_defenderAvatarId;
        private string m_attackerName;
        private string m_defenderName;
        private int m_stars;
        private int m_newStars;
        private int m_destructionPercentage;
        private int m_duration;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private int m_replayShardId;
        private LogicLong m_replayId;
        private int m_value132;
        private int m_value136;

        public BattleReportWarStreamEntry()
        {
            this.m_attackerName = string.Empty;
            this.m_defenderName = string.Empty;
            this.m_replayShardId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_attackerAllianceId = stream.ReadLong();
            this.m_attackerAvatarId = stream.ReadLong();
            this.m_defenderAllianceId = stream.ReadLong();
            this.m_defenderAvatarId = stream.ReadLong();
            this.m_attackerName = stream.ReadString(900000) ?? string.Empty;
            this.m_defenderName = stream.ReadString(900000) ?? string.Empty;
            this.m_stars = stream.ReadInt();
            this.m_newStars = stream.ReadInt();
            this.m_destructionPercentage = stream.ReadInt();
            this.m_duration = stream.ReadInt();
            this.m_majorVersion = stream.ReadInt();
            this.m_minorVersion = stream.ReadInt();
            this.m_contentVersion = stream.ReadInt();

            this.m_replayId = null;

            if (stream.ReadBoolean())
            {
                this.m_replayShardId = stream.ReadInt();
                this.m_replayId = stream.ReadLong();
            }

            this.m_value132 = stream.ReadInt();
            this.m_value136 = stream.ReadInt();
        }

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);

            stream.WriteLong(this.m_attackerAllianceId);
            stream.WriteLong(this.m_attackerAvatarId);
            stream.WriteLong(this.m_defenderAllianceId);
            stream.WriteLong(this.m_defenderAvatarId);
            stream.WriteString(this.m_attackerName);
            stream.WriteString(this.m_defenderName);
            stream.WriteInt(this.m_stars);
            stream.WriteInt(this.m_newStars);
            stream.WriteInt(this.m_destructionPercentage);
            stream.WriteInt(this.m_duration);
            stream.WriteInt(this.m_majorVersion);
            stream.WriteInt(this.m_minorVersion);
            stream.WriteInt(this.m_contentVersion);

            if (this.m_replayId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteInt(this.m_replayShardId);
                stream.WriteLong(this.m_replayId);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            stream.WriteInt(this.m_value132);
            stream.WriteInt(this.m_value136);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_attackerAllianceId = null;
            this.m_attackerAvatarId = null;
            this.m_defenderAllianceId = null;
            this.m_defenderAvatarId = null;
            this.m_attackerName = string.Empty;
            this.m_defenderName = string.Empty;
            this.m_stars = 0;
            this.m_newStars = 0;
            this.m_destructionPercentage = 0;
            this.m_duration = 0;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_replayShardId = -1;
            this.m_replayId = null;
            this.m_value132 = 0;
            this.m_value136 = 0;
        }

        public LogicLong GetAttackerAllianceId()
        {
            return this.m_attackerAllianceId;
        }

        public void SetAttackerAllianceId(LogicLong value)
        {
            this.m_attackerAllianceId = value;
        }

        public LogicLong GetAttackerAvatarId()
        {
            return this.m_attackerAvatarId;
        }

        public void SetAttackerAvatarId(LogicLong value)
        {
            this.m_attackerAvatarId = value;
        }

        public LogicLong GetDefenderAllianceId()
        {
            return this.m_defenderAllianceId;
        }

        public void SetDefenderAllianceId(LogicLong value)
        {
            this.m_defenderAllianceId = value;
        }

        public LogicLong GetDefenderAvatarId()
        {
            return this.m_defenderAvatarId;
        }

        public void SetDefenderAvatarId(LogicLong value)
        {
            this.m_defenderAvatarId = value;
        }

        public void SetAttackerName(string value) => this.m_attackerName = value;

        public string GetDefenderName()
        {
            return this.m_defenderName;
        }

        public void SetDefenderName(string value)
        {
            this.m_defenderName = value;
        }

        public int GetStars()
        {
            return this.m_stars;
        }

        public void SetStars(int value)
        {
            this.m_stars = value;
        }

        public int GetNewStars()
        {
            return this.m_newStars;
        }

        public void SetNewStars(int value)
        {
            this.m_newStars = value;
        }

        public int GetDestructionPercentage()
        {
            return this.m_destructionPercentage;
        }

        public void SetDestructionPercentage(int value)
        {
            this.m_destructionPercentage = value;
        }

        public int GetDuration()
        {
            return this.m_duration;
        }

        public void SetDuration(int value)
        {
            this.m_duration = value;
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

        public int GetReplayShardId()
        {
            return this.m_replayShardId;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public LogicLong GetReplayId()
        {
            return this.m_replayId;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public void SetValue132(int value) => this.m_value132 = value;

        public void SetValue136(int value) => this.m_value136 = value;

        public override int GetWarStreamEntryType()
        {
            return WarStreamEntry.WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT;
        }
    }
}