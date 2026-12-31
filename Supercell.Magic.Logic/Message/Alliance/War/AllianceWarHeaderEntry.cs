namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceWarHeaderEntry
    {
        private LogicLong m_allianceId;
        private string m_allianceName;
        private int m_allianceBadgeInfo;
        private int m_allianceExpLevel;
        private int m_value32;
        private long m_value40;

        public AllianceWarHeaderEntry()
        {
            this.m_allianceName = string.Empty;
        }

        public void Decode(ByteStream stream)
        {
            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadStringReference(900000);
            this.m_allianceBadgeInfo = stream.ReadInt();
            this.m_allianceExpLevel = stream.ReadInt();
            this.m_value32 = stream.ReadInt();
            this.m_value40 = stream.ReadLongLong();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteLong(this.m_allianceId);
            stream.WriteStringReference(this.m_allianceName);
            stream.WriteInt(this.m_allianceBadgeInfo);
            stream.WriteInt(this.m_allianceExpLevel);
            stream.WriteInt(this.m_value32);
            stream.WriteLongLong(this.m_value40);
        }

        public void Destruct()
        {
            this.m_allianceId = null;
            this.m_allianceName = string.Empty;
            this.m_allianceBadgeInfo = 0;
            this.m_allianceExpLevel = 0;
            this.m_value32 = 0;
            this.m_value40 = 0;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public int GetAllianceBadgeInfo()
        {
            return this.m_allianceBadgeInfo;
        }

        public void SetAllianceBadgeInfo(int value)
        {
            this.m_allianceBadgeInfo = value;
        }

        public int GetAllianceExpLevel()
        {
            return this.m_allianceExpLevel;
        }

        public void SetAllianceExpLevel(int value)
        {
            this.m_allianceExpLevel = value;
        }
    }
}