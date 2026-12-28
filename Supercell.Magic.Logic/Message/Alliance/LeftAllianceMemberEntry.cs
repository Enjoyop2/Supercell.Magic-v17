namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class LeftAllianceMemberEntry
    {
        private string m_value8;
        private LogicLong m_value0;

        public LeftAllianceMemberEntry()
        {
            this.m_value8 = string.Empty;
        }

        public void Decode(ByteStream stream)
        {
            this.m_value8 = stream.ReadStringReference(1024);

            if (stream.ReadBoolean())
            {
                this.m_value0 = stream.ReadLong();
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteStringReference(this.m_value8);

            if (this.m_value0 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value0);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public void Destruct()
        {
            this.m_value8 = string.Empty;
            this.m_value0 = null;
        }
    }
}
