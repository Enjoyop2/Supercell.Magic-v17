namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class RemoveAvatarStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16580;

        private LogicLong m_streamEntryId;
        private AvatarStreamEntryType m_streamEntryType;

        public RemoveAvatarStreamEntryMessage() : this(0)
        {
            // RemoveAvatarStreamEntryMessage.
        }

        public RemoveAvatarStreamEntryMessage(short messageVersion) : base(messageVersion)
        {
            this.m_streamEntryType = AvatarStreamEntryType.ALLIANCE_INVITATION;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_streamEntryId = this.m_stream.ReadLong();
            this.m_streamEntryType = (AvatarStreamEntryType) this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_streamEntryId);
            this.m_stream.WriteInt((int) this.m_streamEntryType);
        }

        public override short GetMessageType()
        {
            return RemoveAvatarStreamEntryMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntryId = null;
            this.m_streamEntryType = AvatarStreamEntryType.ALLIANCE_INVITATION;
        }

        public LogicLong GetStreamEntryId()
        {
            return this.m_streamEntryId;
        }

        public void SetStreamEntryId(LogicLong value)
        {
            this.m_streamEntryId = value;
        }

        public AvatarStreamEntryType GetStreamEntryType()
        {
            return this.m_streamEntryType;
        }

        public void SetStreamEntryType(AvatarStreamEntryType value)
        {
            this.m_streamEntryType = value;
        }
    }
}