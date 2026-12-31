namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class FriendlyChallengeDoneAvatarStreamEntry : AvatarStreamEntry
    {
        private LogicLong m_value48;
        private string m_battleLogJSON;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private int m_replayShardId;
        private LogicLong m_replayId;

        public FriendlyChallengeDoneAvatarStreamEntry()
        {
            this.m_replayShardId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value48 = stream.ReadLong();
            this.m_battleLogJSON = stream.ReadString(900000);
            this.m_majorVersion = stream.ReadVInt();
            this.m_minorVersion = stream.ReadVInt();
            this.m_contentVersion = stream.ReadVInt();

            this.m_replayId = null;
            if (stream.ReadBoolean())
            {
                this.m_replayShardId = stream.ReadVInt();
                this.m_replayId = stream.ReadLong();
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_value48);
            encoder.WriteString(this.m_battleLogJSON);
            encoder.WriteVInt(this.m_majorVersion);
            encoder.WriteVInt(this.m_minorVersion);
            encoder.WriteVInt(this.m_contentVersion);

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteVInt(this.m_replayShardId);
                encoder.WriteLong(this.m_replayId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value48 = null;
            this.m_battleLogJSON = null;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_replayShardId = -1;
            this.m_replayId = null;
        }

        public string GetBattleLogJSON()
        {
            return this.m_battleLogJSON;
        }

        public int GetMajorVersion()
        {
            return this.m_majorVersion;
        }

        public int GetMinorVersion()
        {
            return this.m_minorVersion;
        }

        public int GetContentVersion()
        {
            return this.m_contentVersion;
        }

        public int GetReplayShardId()
        {
            return this.m_replayShardId;
        }

        public LogicLong GetReplayId()
        {
            return this.m_replayId;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.FRIENDLY_CHALLENGE_DONE;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
        }
    }
}
