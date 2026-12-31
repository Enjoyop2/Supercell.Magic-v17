namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    public class CapitalLoadingContext
    {
        private AllianceCapitalInfo m_capitalInfo;
        private AllianceCapitalHouseInfo m_capitalHouseInfo;
        private LogicCapitalDistrictData m_district;

        public void SetCapitalHouseInfo(AllianceCapitalHouseInfo value) => this.m_capitalHouseInfo = value;

        public void Decode(ByteStream stream)
        {
            this.m_capitalHouseInfo = stream.ReadBoolean() ? new AllianceCapitalHouseInfo() : null;
            this.m_capitalHouseInfo?.Decode(stream);
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_capitalInfo = stream.ReadBoolean() ? new AllianceCapitalInfo() : null;
            this.m_capitalInfo?.Decode(stream);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_capitalHouseInfo != null);
            this.m_capitalHouseInfo?.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteBoolean(this.m_capitalInfo != null);
            this.m_capitalInfo?.Encode(encoder);
        }

        public void Destruct()
        {
            this.m_capitalInfo = null;
            this.m_capitalHouseInfo = null;
            this.m_district = null;
        }

        public AllianceCapitalInfo RemoveCapitalInfo()
        {
            AllianceCapitalInfo tmp = this.m_capitalInfo;
            this.m_capitalInfo = null;
            return tmp;
        }

        public void SetCapitalInfo(AllianceCapitalInfo value)
        {
            this.m_capitalInfo = value;
        }

        public AllianceCapitalHouseInfo RemoveCapitalHouseInfo()
        {
            AllianceCapitalHouseInfo tmp = this.m_capitalHouseInfo;
            this.m_capitalHouseInfo = null;
            return tmp;
        }

        public CapitalLoadingContext()
        {
            // CapitalLoadingContext.
        }

        public CapitalLoadingContext(LogicCapitalDistrictData districtData, AllianceCapitalInfo capitalInfo)
        {
            this.m_district = districtData;
            this.m_capitalInfo = capitalInfo.Clone();
        }

        public CapitalLoadingContext Clone()
        {
            return new CapitalLoadingContext
            {
                m_district = this.m_district,
                m_capitalInfo = this.m_capitalInfo?.Clone()
            };
        }

        public AllianceCapitalInfo GetCapitalInfo()
        {
            return this.m_capitalInfo;
        }

        public LogicCapitalDistrictData GetDistrict()
        {
            return this.m_district;
        }
    }
}
