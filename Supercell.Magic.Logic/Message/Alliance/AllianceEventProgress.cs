namespace Supercell.Magic.Logic.Message.Alliance
{
    using System.Collections.Generic;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceEventProgress
    {
        private readonly SortedDictionary<long, AllianceEventAvatarContribution> m_contributions;
        private LogicLong m_allianceId;
        private int m_eventId;

        public AllianceEventProgress()
        {
            this.m_contributions = new SortedDictionary<long, AllianceEventAvatarContribution>();
        }

        public void Decode(ByteStream stream)
        {
            this.m_eventId = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                long key = stream.ReadVLong();

                AllianceEventAvatarContribution contribution = new AllianceEventAvatarContribution();
                contribution.Decode(stream);
                this.m_contributions[key] = contribution;
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_eventId);

            if (this.m_allianceId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_allianceId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            this.EncodeCustom(encoder);
        }

        public void EncodeCustom(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_contributions.Count);

            foreach (KeyValuePair<long, AllianceEventAvatarContribution> pair in this.m_contributions)
            {
                encoder.WriteVLong(pair.Key);
                pair.Value.Encode(encoder);
            }
        }

        public void Destruct()
        {
            this.m_allianceId = null;
            this.DestructCustom();
        }

        public void DestructCustom()
        {
            foreach (AllianceEventAvatarContribution contribution in this.m_contributions.Values)
            {
                contribution.Destruct();
            }

            this.m_contributions.Clear();
        }
    }
}
