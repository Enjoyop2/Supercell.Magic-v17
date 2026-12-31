namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public abstract class LogicDeliveryEntry
    {
        private long m_id;
        private LogicLong m_avatarId;
        private int m_source;

        protected LogicDeliveryEntry(int source = 0)
        {
            this.m_source = source;
        }

        public virtual void Destruct()
        {
            this.m_avatarId = null;
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_source);
            encoder.WriteLongLong(this.m_id);
            encoder.WriteBoolean(this.m_avatarId != null);

            if (this.m_avatarId != null)
            {
                encoder.WriteLong(this.m_avatarId);
            }
        }

        public virtual void Decode(ByteStream stream)
        {
            this.m_source = stream.ReadVInt();
            this.m_id = stream.ReadLongLong();
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public abstract int GetDeliveryEntryType();

        public abstract bool Deliver(LogicLevel level, LogicDeliveryResult result);

        public long GetId()
        {
            return this.m_id;
        }

        public void SetId(long value)
        {
            this.m_id = value;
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
