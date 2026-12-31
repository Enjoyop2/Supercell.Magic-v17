namespace Supercell.Magic.Logic.Message.Alliance.War.Event
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public abstract class WarStreamEntry
    {
        public const int WAR_STREAM_ENTRY_TYPE_BATTLE_REPORT = 1;

        private LogicLong m_id;
        private int m_timeUntilWarEndSeconds;

        public virtual void Decode(ByteStream stream)
        {
            this.m_id = stream.ReadLong();
            this.m_timeUntilWarEndSeconds = stream.ReadInt();
        }

        public virtual void Encode(ByteStream stream)
        {
            stream.WriteLong(this.m_id);
            stream.WriteInt(this.m_timeUntilWarEndSeconds);
        }

        public virtual void Destruct()
        {
            this.m_id = null;
            this.m_timeUntilWarEndSeconds = 0;
        }

        public LogicLong GetId()
        {
            return this.m_id;
        }

        public void SetId(LogicLong value)
        {
            this.m_id = value;
        }

        public int GetTimeUntilWarEndSeconds()
        {
            return this.m_timeUntilWarEndSeconds;
        }

        public void SetTimeUntilWarEndSeconds(int value)
        {
            this.m_timeUntilWarEndSeconds = value;
        }

        public abstract int GetWarStreamEntryType();
    }
}