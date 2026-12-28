namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>A member of the clan took a reaction back.</summary>
    public class ReactionToAllianceStreamEntryRemovedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25040;

        private LogicLong m_streamEntryId;
        private LogicLong m_avatarId;

        public ReactionToAllianceStreamEntryRemovedMessage() : this(0)
        {
            // ReactionToAllianceStreamEntryRemovedMessage.
        }

        public ReactionToAllianceStreamEntryRemovedMessage(short messageVersion) : base(messageVersion)
        {
            // ReactionToAllianceStreamEntryRemovedMessage.
        }

        public override void Decode()
        {
            // v17.360.13 ReactionToAllianceStreamEntryRemovedMessage::decode (0x100CA011C)
            base.Decode();

            this.m_avatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            // v17.360.13 ReactionToAllianceStreamEntryRemovedMessage::encode (0x100CA0098)
            base.Encode();

            this.m_stream.WriteBoolean(this.m_avatarId != null);

            if (this.m_avatarId != null)
            {
                this.m_stream.WriteLong(this.m_avatarId);
            }

            this.m_stream.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                this.m_stream.WriteLong(this.m_streamEntryId);
            }
        }

        public override short GetMessageType()
        {
            return ReactionToAllianceStreamEntryRemovedMessage.MESSAGE_TYPE;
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
    }
}
