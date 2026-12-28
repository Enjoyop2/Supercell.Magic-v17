namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    public class CapitalLoadingContext
    {
        private AllianceCapitalInfo m_capitalInfo;
        private AllianceCapitalHouseInfo m_capitalHouseInfo;
        private LogicCapitalDistrictData m_value0;

        public void SetCapitalHouseInfo(AllianceCapitalHouseInfo value) => this.m_capitalHouseInfo = value;

        public void Decode(ByteStream stream)
        {
            if (stream.ReadBoolean())
            {
                this.m_capitalInfo = new AllianceCapitalInfo();
                this.m_capitalInfo.Decode(stream);
            }

            if (stream.ReadBoolean())
            {
                this.m_capitalHouseInfo = new AllianceCapitalHouseInfo();
                this.m_capitalHouseInfo.Decode(stream);
            }

            this.m_value0 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            if (this.m_capitalInfo != null)
            {
                encoder.WriteBoolean(true);
                this.m_capitalInfo.Encode(encoder);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_capitalHouseInfo != null)
            {
                encoder.WriteBoolean(true);
                this.m_capitalHouseInfo.Encode(encoder);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_value0);
        }

        public void Destruct()
        {
            this.m_capitalInfo = null;
            this.m_capitalHouseInfo = null;
            this.m_value0 = null;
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
            this.m_value0 = districtData;
            this.m_capitalInfo = capitalInfo.Clone();
        }

        public CapitalLoadingContext Clone()
        {
            return new CapitalLoadingContext
            {
                m_value0 = this.m_value0,
                m_capitalInfo = this.m_capitalInfo?.Clone()
            };
        }

        public AllianceCapitalInfo GetCapitalInfo()
        {
            return this.m_capitalInfo;
        }

        /// <summary>The district that the level shows.</summary>
        public LogicCapitalDistrictData GetValue0()
        {
            return this.m_value0;
        }
    }
}
