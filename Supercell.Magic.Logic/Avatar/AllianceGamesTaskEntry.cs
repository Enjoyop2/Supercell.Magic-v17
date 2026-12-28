namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 AllianceGamesTaskEntry: a task of the clan games and the member who works on it.</summary>
    public class AllianceGamesTaskEntry
    {
        private LogicTask m_task;
        private LogicLong m_ownerAvatarId;

        private int m_startTime;
        private int m_expirationTime;
        private int m_progress;

        public void Encode(ChecksumEncoder encoder)
        {
            this.m_task.Encode(encoder);
            encoder.WriteBoolean(this.m_ownerAvatarId != null);

            if (this.m_ownerAvatarId != null)
            {
                this.m_ownerAvatarId.Encode(encoder);
                encoder.WriteInt(this.m_expirationTime);
                encoder.WriteVInt(this.m_progress);
                encoder.WriteInt(this.m_startTime);
            }
        }

        public void Decode(ByteStream stream)
        {
            this.m_task = new LogicTask();
            this.m_task.Decode(stream);
            this.m_ownerAvatarId = null;

            if (stream.ReadBoolean())
            {
                this.m_ownerAvatarId = new LogicLong();
                this.m_ownerAvatarId.Decode(stream);
                this.m_expirationTime = stream.ReadInt();
                this.m_progress = stream.ReadVInt();
                this.m_startTime = stream.ReadInt();
            }
        }

        public LogicTask GetTask()
        {
            return this.m_task;
        }

        public void SetTask(LogicTask task)
        {
            this.m_task = task;
        }

        public LogicLong GetOwnerAvatarId()
        {
            return this.m_ownerAvatarId;
        }

        public void SetOwnerAvatarId(LogicLong ownerAvatarId)
        {
            this.m_ownerAvatarId = ownerAvatarId;
        }

        public int GetExpirationTime()
        {
            return this.m_expirationTime;
        }

        public void SetExpirationTime(int expirationTime)
        {
            this.m_expirationTime = expirationTime;
        }

        public int GetProgress()
        {
            return this.m_progress;
        }

        public void SetProgress(int progress)
        {
            this.m_progress = progress;
        }

        public int GetStartTime()
        {
            return this.m_startTime;
        }

        public void SetStartTime(int startTime)
        {
            this.m_startTime = startTime;
        }

        public bool IsReserved()
        {
            return this.m_ownerAvatarId != null;
        }
    }
}
