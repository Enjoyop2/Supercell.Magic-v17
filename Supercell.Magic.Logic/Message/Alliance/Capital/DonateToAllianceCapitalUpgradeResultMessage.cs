namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class DonateToAllianceCapitalUpgradeResultMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21804;

        private int m_donatedResources;
        private LogicCapitalDistrictData m_district;
        private int m_result;
        private int m_globalId;
        private LogicData m_data;

        public DonateToAllianceCapitalUpgradeResultMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public int GetDonatedResources() => this.m_donatedResources;

        public void SetDonatedResources(int value) => this.m_donatedResources = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public int GetResult() => this.m_result;

        public void SetResult(int value) => this.m_result = value;

        public int GetGlobalId() => this.m_globalId;

        public void SetGlobalId(int value) => this.m_globalId = value;

        public LogicData GetData() => this.m_data;

        public void SetData(LogicData value) => this.m_data = value;

        public override void Decode()
        {
            base.Decode();
            this.m_data = ByteStreamHelper.ReadDataReference(this.m_stream);
            this.m_result = this.m_stream.ReadVInt();
            this.m_globalId = this.m_stream.ReadVInt();
            this.m_donatedResources = this.m_stream.ReadVInt();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_data);
            this.m_stream.WriteVInt(this.m_result);
            this.m_stream.WriteVInt(this.m_globalId);
            this.m_stream.WriteVInt(this.m_donatedResources);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
        }
    }
}
