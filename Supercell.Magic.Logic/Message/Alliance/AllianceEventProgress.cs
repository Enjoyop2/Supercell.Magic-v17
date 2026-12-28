namespace Supercell.Magic.Logic.Message.Alliance
{
    using System.Collections.Generic;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceEventProgress
    {
        private readonly SortedDictionary<long, AllianceEventAvatarContribution> m_value8;
        private LogicLong m_value48;
        private int m_value56;

        public AllianceEventProgress()
        {
            this.m_value8 = new SortedDictionary<long, AllianceEventAvatarContribution>();
        }

        public void Decode(ByteStream stream)
        {
            this.m_value56 = stream.ReadVInt();
            this.m_value48 = stream.ReadBoolean() ? stream.ReadLong() : null;

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                long key = stream.ReadVLong();

                AllianceEventAvatarContribution contribution = new AllianceEventAvatarContribution();
                contribution.Decode(stream);
                this.m_value8[key] = contribution;
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value56);

            if (this.m_value48 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value48);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            this.EncodeCustom(encoder);
        }

        public void EncodeCustom(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value8.Count);

            foreach (KeyValuePair<long, AllianceEventAvatarContribution> pair in this.m_value8)
            {
                encoder.WriteVLong(pair.Key);
                pair.Value.Encode(encoder);
            }
        }

        public void Destruct()
        {
            this.m_value48 = null;
            this.DestructCustom();
        }

        public void DestructCustom()
        {
            foreach (AllianceEventAvatarContribution contribution in this.m_value8.Values)
            {
                contribution.Destruct();
            }

            this.m_value8.Clear();
        }
    }
}
