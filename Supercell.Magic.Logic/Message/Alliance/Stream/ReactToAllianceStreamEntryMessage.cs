namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>The player taps a reaction to a message of the clan chat.</summary>
    public class ReactToAllianceStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13904;

        private LogicLong m_streamEntryId;
        private int m_reactionType;

        public ReactToAllianceStreamEntryMessage() : this(0)
        {
            // ReactToAllianceStreamEntryMessage.
        }

        public ReactToAllianceStreamEntryMessage(short messageVersion) : base(messageVersion)
        {
            // ReactToAllianceStreamEntryMessage.
        }

        public override void Decode()
        {
            // v17.360.13 ReactToAllianceStreamEntryMessage::decode (0x100C9E09C)
            base.Decode();

            this.m_reactionType = this.m_stream.ReadVInt();
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            // v17.360.13 ReactToAllianceStreamEntryMessage::encode (0x100C9E030)
            base.Encode();

            this.m_stream.WriteVInt(this.m_reactionType);

            this.m_stream.WriteBoolean(this.m_streamEntryId != null);

            if (this.m_streamEntryId != null)
            {
                this.m_stream.WriteLong(this.m_streamEntryId);
            }
        }

        public override short GetMessageType()
        {
            return ReactToAllianceStreamEntryMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntryId = null;
        }

        public void SetStreamEntryId(LogicLong value)
        {
            this.m_streamEntryId = value;
        }

        public void SetReactionType(int value)
        {
            this.m_reactionType = value;
        }
    }
}
