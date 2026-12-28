namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class BuilderBaseChallengeDoneStreamEntry : StreamEntry
    {
        private int m_attackState;
        private int m_stars;
        private int m_destructionPercentage;
        private string m_name2;
        private LogicLong m_replayId;
        private int m_replayShardId;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private string m_value136;

        public BuilderBaseChallengeDoneStreamEntry()
        {
            this.m_name2 = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_attackState = stream.ReadInt();
            this.m_stars = stream.ReadInt();
            this.m_destructionPercentage = stream.ReadInt();
            this.m_name2 = stream.ReadStringReference(900000);

            if (stream.ReadBoolean())
            {
                this.m_replayId = stream.ReadLong();
                this.m_replayShardId = stream.ReadInt();
                this.m_majorVersion = stream.ReadInt();
                this.m_minorVersion = stream.ReadInt();
                this.m_contentVersion = stream.ReadInt();
            }

            this.m_value136 = stream.ReadString(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_attackState);
            encoder.WriteInt(this.m_stars);
            encoder.WriteInt(this.m_destructionPercentage);
            encoder.WriteStringReference(this.m_name2);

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

            encoder.WriteString(this.m_value136);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_attackState = 0;
            this.m_stars = 0;
            this.m_destructionPercentage = 0;
            this.m_name2 = string.Empty;
            this.m_replayId = null;
            this.m_replayShardId = 0;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_value136 = null;
        }

        public int GetAttackState()
        {
            return this.m_attackState;
        }

        public void SetAttackState(int value)
        {
            this.m_attackState = value;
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

        public string GetName2()
        {
            return this.m_name2;
        }

        public void SetName2(string value)
        {
            this.m_name2 = value;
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

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.BUILDER_BASE_CHALLENGE_DONE;
        }
    }
}