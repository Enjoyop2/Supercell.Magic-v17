namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceStreamEntryReaction
    {
        private int m_reactionType;
        private LogicLong m_avatarId;

        public void Decode(ByteStream stream)
        {
            this.m_reactionType = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_avatarId = stream.ReadLong();
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_reactionType);

            if (this.m_avatarId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_avatarId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public void Destruct()
        {
            this.m_reactionType = 0;
            this.m_avatarId = null;
        }

        public int GetReactionType()
        {
            return this.m_reactionType;
        }

        public void SetReactionType(int value)
        {
            this.m_reactionType = value;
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
