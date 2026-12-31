namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Battle;

    public sealed class GoOwnAllianceDistrictMessage : BaseBattleRequestMessage
    {
        public const int MESSAGE_TYPE = 18785;

        private bool m_editMode;
        private LogicCapitalDistrictData m_district;

        public GoOwnAllianceDistrictMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool IsEditMode() => this.m_editMode;

        public void SetEditMode(bool value) => this.m_editMode = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public override void Decode()
        {
            base.Decode();
            this.m_editMode = this.m_stream.ReadBoolean();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_editMode);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
        }
    }
}
