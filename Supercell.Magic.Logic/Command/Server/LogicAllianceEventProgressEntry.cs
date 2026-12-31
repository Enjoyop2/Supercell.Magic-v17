namespace Supercell.Magic.Logic.Command.Server
{
    using System.Collections.Generic;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    internal sealed class LogicAllianceEventProgressEntry
    {
        private readonly SortedDictionary<long, LogicAllianceEventContribution> m_contributions = new SortedDictionary<long, LogicAllianceEventContribution>();
        private LogicLong m_allianceId;
        private int m_eventId;

        public int GetEventId() => this.m_eventId;
        public LogicLong GetAllianceId() => this.m_allianceId;
        public IEnumerable<LogicAllianceEventContribution> GetContributions() => this.m_contributions.Values;

        public void Decode(ByteStream stream)
        {
            this.m_eventId = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_contributions.Clear();

            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                long key = stream.ReadVLong();
                LogicAllianceEventContribution contribution = new LogicAllianceEventContribution();
                contribution.Decode(stream);
                this.m_contributions[key] = contribution;
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_eventId);
            encoder.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                encoder.WriteLong(this.m_allianceId);

            encoder.WriteVInt(this.m_contributions.Count);
            foreach (KeyValuePair<long, LogicAllianceEventContribution> entry in this.m_contributions)
            {
                encoder.WriteVLong(entry.Key);
                entry.Value.Encode(encoder);
            }
        }
    }
}
