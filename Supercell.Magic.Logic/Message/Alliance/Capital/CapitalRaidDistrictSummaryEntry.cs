namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    public sealed class CapitalRaidDistrictSummaryEntry
    {
        private int m_value16;
        private int m_destructionPercentage;
        private int m_totalLooted;
        private int m_value8;
        private LogicCapitalDistrictData m_district;
        private int m_attackCount;

        public int GetValue16() => this.m_value16;

        public void SetValue16(int value) => this.m_value16 = value;

        public int GetDestructionPercentage() => this.m_destructionPercentage;

        public void SetDestructionPercentage(int value) => this.m_destructionPercentage = value;

        public int GetTotalLooted() => this.m_totalLooted;

        public void SetTotalLooted(int value) => this.m_totalLooted = value;

        public int GetValue8() => this.m_value8;

        public void SetValue8(int value) => this.m_value8 = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public int GetAttackCount() => this.m_attackCount;

        public void SetAttackCount(int value) => this.m_attackCount = value;

        public void Decode(ByteStream stream)
        {
            this.m_value16 = stream.ReadVInt();
            this.m_destructionPercentage = stream.ReadVInt();
            this.m_attackCount = stream.ReadVInt();
            this.m_totalLooted = stream.ReadVInt();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value8 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value16);
            encoder.WriteVInt(this.m_destructionPercentage);
            encoder.WriteVInt(this.m_attackCount);
            encoder.WriteVInt(this.m_totalLooted);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteVInt(this.m_value8);
        }
    }
}
