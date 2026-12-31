namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Titan.Math;

    public sealed class VisitAllianceDistrictMessage : BaseBattleRequestMessage
    {
        public const int MESSAGE_TYPE = 19725;

        private LogicCapitalDistrictData m_district;
        private LogicLong m_allianceId;

        public VisitAllianceDistrictMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public LogicLong GetAllianceId() => this.m_allianceId;

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_allianceId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
            this.m_stream.WriteBoolean(this.m_allianceId != null);
            if (this.m_allianceId != null)
                this.m_stream.WriteLong(this.m_allianceId);
        }
    }
}
