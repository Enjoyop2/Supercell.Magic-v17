namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceEventAvatarContribution
    {
        private string m_value24;
        private LogicLong m_value8;
        private long m_value16;

        public void Decode(ByteStream stream)
        {
            this.m_value24 = stream.ReadString(2048);

            if (stream.ReadBoolean())
            {
                this.m_value8 = stream.ReadLong();
            }

            this.m_value16 = stream.ReadVLong();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteString(this.m_value24);

            if (this.m_value8 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value8);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVLong(this.m_value16);
        }

        public void Destruct()
        {
            this.m_value24 = null;
            this.m_value8 = null;
            this.m_value16 = 0;
        }
    }
}
