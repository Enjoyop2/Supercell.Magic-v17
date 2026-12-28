namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>A member of the clan reacted to a message of the chat.</summary>
    public class ReactionToAllianceStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20873;

        private LogicLong m_streamEntryId;
        private LogicLong m_avatarId;
        private int m_reactionType;

        public ReactionToAllianceStreamEntryMessage() : this(0)
        {
            // ReactionToAllianceStreamEntryMessage.
        }

        public ReactionToAllianceStreamEntryMessage(short messageVersion) : base(messageVersion)
        {
            // ReactionToAllianceStreamEntryMessage.
        }

        public override void Decode()
        {
            // v17.360.13 ReactionToAllianceStreamEntryMessage::decode (0x100C9F0E4)
            base.Decode();

            this.m_reactionType = this.m_stream.ReadVInt();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            // v17.360.13 ReactionToAllianceStreamEntryMessage::encode (0x100C9F04C)
            base.Encode();

            this.m_stream.WriteVInt(this.m_reactionType);

            this.m_stream.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                this.m_stream.WriteLong(this.m_streamEntryId);
            }

            this.m_stream.WriteBoolean(this.m_avatarId != null);

            if (this.m_avatarId != null)
            {
                this.m_stream.WriteLong(this.m_avatarId);
            }
        }

        public override short GetMessageType()
        {
            return ReactionToAllianceStreamEntryMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntryId = null;
            this.m_avatarId = null;
        }

        public LogicLong GetStreamEntryId()
        {
            return this.m_streamEntryId;
        }

        public void SetStreamEntryId(LogicLong value)
        {
            this.m_streamEntryId = value;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public int GetReactionType()
        {
            return this.m_reactionType;
        }

        public void SetReactionType(int value)
        {
            this.m_reactionType = value;
        }
    }
}
