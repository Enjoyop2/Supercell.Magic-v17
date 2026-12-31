namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    public sealed class CapitalRaidDistrictEntry
    {
        private int m_state;
        private int m_destructionPercentage;
        private int m_stars;
        private string m_attackerName = string.Empty;
        private LogicCapitalDistrictData m_district;
        private int m_districtHallLevel;
        private int m_attackCount;

        public int GetState() => this.m_state;

        public void SetState(int value) => this.m_state = value;

        public int GetDestructionPercentage() => this.m_destructionPercentage;

        public void SetDestructionPercentage(int value) => this.m_destructionPercentage = value;

        public int GetStars() => this.m_stars;

        public void SetStars(int value) => this.m_stars = value;

        public string GetAttackerName() => this.m_attackerName;

        public void SetAttackerName(string value) => this.m_attackerName = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public int GetDistrictHallLevel() => this.m_districtHallLevel;

        public void SetDistrictHallLevel(int value) => this.m_districtHallLevel = value;

        public int GetAttackCount() => this.m_attackCount;

        public void SetAttackCount(int value) => this.m_attackCount = value;

        public void Decode(ByteStream stream)
        {
            this.m_districtHallLevel = stream.ReadVInt();
            this.m_attackCount = stream.ReadVInt();
            this.m_state = stream.ReadVInt();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_destructionPercentage = stream.ReadVInt();
            this.m_attackerName = stream.ReadStringReference(900000);
            this.m_stars = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_districtHallLevel);
            encoder.WriteVInt(this.m_attackCount);
            encoder.WriteVInt(this.m_state);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteVInt(this.m_destructionPercentage);
            encoder.WriteStringReference(this.m_attackerName);
            encoder.WriteVInt(this.m_stars);
        }
    }
}
