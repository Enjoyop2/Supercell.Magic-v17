namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class CapitalRaidAllianceEntry
    {
        private int m_allianceBadgeInfo;
        private LogicLong m_allianceId;
        private int m_allianceExpLevel;
        private string m_allianceName = string.Empty;

        public int GetAllianceBadgeInfo() => this.m_allianceBadgeInfo;

        public void SetAllianceBadgeInfo(int value) => this.m_allianceBadgeInfo = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public int GetAllianceExpLevel() => this.m_allianceExpLevel;

        public void SetAllianceExpLevel(int value) => this.m_allianceExpLevel = value;

        public string GetAllianceName() => this.m_allianceName;

        public void SetAllianceName(string value) => this.m_allianceName = value;

        public void Decode(ByteStream stream)
        {
            this.m_allianceBadgeInfo = stream.ReadVInt();
            this.m_allianceId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_allianceExpLevel = stream.ReadVInt();
            this.m_allianceName = stream.ReadStringReference(900000);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_allianceBadgeInfo);
            encoder.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                encoder.WriteLong(this.m_allianceId);
            encoder.WriteVInt(this.m_allianceExpLevel);
            encoder.WriteStringReference(this.m_allianceName);
        }
    }
}
