namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class DonateToAllianceCapitalUpgradeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19060;

        private bool m_weaponUpgrade;
        private int m_upgradeLevel;
        private LogicCapitalDistrictData m_district;
        private int m_globalId;
        private LogicData m_data;

        public DonateToAllianceCapitalUpgradeMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public bool IsWeaponUpgrade() => this.m_weaponUpgrade;

        public void SetWeaponUpgrade(bool value) => this.m_weaponUpgrade = value;

        public int GetUpgradeLevel() => this.m_upgradeLevel;

        public void SetUpgradeLevel(int value) => this.m_upgradeLevel = value;

        public LogicCapitalDistrictData GetDistrict() => this.m_district;

        public void SetDistrict(LogicCapitalDistrictData value) => this.m_district = value;

        public int GetGlobalId() => this.m_globalId;

        public void SetGlobalId(int value) => this.m_globalId = value;

        public LogicData GetData() => this.m_data;

        public void SetData(LogicData value) => this.m_data = value;

        public override void Decode()
        {
            base.Decode();
            this.m_weaponUpgrade = this.m_stream.ReadBoolean();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_upgradeLevel = this.m_stream.ReadVInt();
            this.m_data = ByteStreamHelper.ReadDataReference(this.m_stream);
            this.m_globalId = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_weaponUpgrade);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_district);
            this.m_stream.WriteVInt(this.m_upgradeLevel);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_data);
            this.m_stream.WriteVInt(this.m_globalId);
        }
    }
}
