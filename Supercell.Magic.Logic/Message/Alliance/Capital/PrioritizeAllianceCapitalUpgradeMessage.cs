namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class PrioritizeAllianceCapitalUpgradeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14080;

        private int m_globalId;
        private int m_action;
        private LogicCapitalDistrictData m_district;

        public PrioritizeAllianceCapitalUpgradeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public int GetGlobalId() => this.m_globalId;

        public void SetGlobalId(int value) => this.m_globalId = value;

        public int GetAction() => this.m_action;

        public void SetAction(int value) => this.m_action = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public override void Decode()
        {
            base.Decode();
            this.m_globalId = this.m_stream.ReadVInt();
            this.m_action = this.m_stream.ReadVInt();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_globalId);
            this.m_stream.WriteVInt(this.m_action);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
        }
    }
}
