namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceStreamEntryWarSignup
    {
        private bool m_participating;
        private LogicLong m_avatarId;

        public void Decode(ByteStream stream)
        {
            this.m_participating = stream.ReadBoolean();

            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_participating);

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
            this.m_participating = false;
            this.m_avatarId = null;
        }

        public bool IsParticipating()
        {
            return this.m_participating;
        }

        public void SetParticipating(bool value)
        {
            this.m_participating = value;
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
