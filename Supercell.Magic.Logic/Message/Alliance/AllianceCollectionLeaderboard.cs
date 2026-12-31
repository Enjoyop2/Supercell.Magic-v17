namespace Supercell.Magic.Logic.Message.Alliance
{
    using System.Collections.Generic;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceCollectionLeaderboard
    {
        private readonly SortedDictionary<long, AllianceCollectionLeaderboardEntry> m_entries;
        private LogicLong m_allianceId;
        private int m_seasonId;

        public AllianceCollectionLeaderboard()
        {
            this.m_entries = new SortedDictionary<long, AllianceCollectionLeaderboardEntry>();
        }

        public void Decode(ByteStream stream)
        {
            this.m_seasonId = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                long key = stream.ReadVLong();

                AllianceCollectionLeaderboardEntry entry = new AllianceCollectionLeaderboardEntry();
                entry.Decode(stream);
                this.m_entries[key] = entry;
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_seasonId);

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
            encoder.WriteVInt(this.m_entries.Count);

            foreach (KeyValuePair<long, AllianceCollectionLeaderboardEntry> pair in this.m_entries)
            {
                encoder.WriteVLong(pair.Key);
                pair.Value.Encode(encoder);
            }
        }

    }
}
