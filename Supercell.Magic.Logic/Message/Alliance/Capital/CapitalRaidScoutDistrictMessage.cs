namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Battle;

    public sealed class CapitalRaidScoutDistrictMessage : BaseBattleRequestMessage
    {
        public const int MESSAGE_TYPE = 12748;

        private LogicCapitalDistrictData m_district;

        public CapitalRaidScoutDistrictMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 63;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public override void Decode()
        {
            base.Decode();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
        }
    }
}
