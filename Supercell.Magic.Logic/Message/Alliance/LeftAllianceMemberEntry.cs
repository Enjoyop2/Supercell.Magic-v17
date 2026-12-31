namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LeftAllianceMemberEntry
    {
        private string m_name;
        private LogicLong m_avatarId;

        public LeftAllianceMemberEntry()
        {
            this.m_name = string.Empty;
        }

        public void Decode(ByteStream stream)
        {
            this.m_name = stream.ReadStringReference(1024);

            this.m_avatarId = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteStringReference(this.m_name);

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
            this.m_name = string.Empty;
            this.m_avatarId = null;
        }
    }
}
