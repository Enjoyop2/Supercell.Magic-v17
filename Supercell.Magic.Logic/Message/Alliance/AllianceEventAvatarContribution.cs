namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceEventAvatarContribution
    {
        private string m_avatarName;
        private LogicLong m_avatarId;
        private long m_contribution;

        public void Decode(ByteStream stream)
        {
            this.m_contribution = stream.ReadVLong();
            this.m_avatarName = stream.ReadString(2048);
            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVLong(this.m_contribution);
            encoder.WriteString(this.m_avatarName);
            encoder.WriteBoolean(this.m_avatarId != null);
            if (this.m_avatarId != null)
                encoder.WriteLong(this.m_avatarId);
        }

        public void Destruct()
        {
            this.m_avatarName = null;
            this.m_avatarId = null;
            this.m_contribution = 0;
        }
    }
}
