namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceStreamEntryWarSignup
    {
        private bool m_value8;
        private LogicLong m_avatarId;

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadBoolean();

            if (stream.ReadBoolean())
            {
                this.m_avatarId = stream.ReadLong();
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_value8);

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
            this.m_value8 = false;
            this.m_avatarId = null;
        }

        public bool GetValue8()
        {
            return this.m_value8;
        }

        public void SetValue8(bool value)
        {
            this.m_value8 = value;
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
