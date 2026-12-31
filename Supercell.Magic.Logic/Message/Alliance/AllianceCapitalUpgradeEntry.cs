namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceCapitalUpgradeEntry
    {
        private LogicCapitalDistrictData m_district;
        private LogicData m_data;
        private int m_globalId;
        private int m_upgradeLevel;
        private int m_paidResources;
        private int m_totalCost;
        private bool m_weaponUpgrade;

        public AllianceCapitalUpgradeEntry()
        {
            // AllianceCapitalUpgradeEntry.
        }

        public AllianceCapitalUpgradeEntry(LogicGameObject gameObject, bool value32, int value36, int value40, int value44)
        {
            this.m_district = gameObject.GetLevel().GetCapitalDistrict();
            this.m_globalId = gameObject.GetGlobalID();
            this.m_data = gameObject.GetData();
            this.m_weaponUpgrade = value32;
            this.m_upgradeLevel = value36;
            this.m_paidResources = value40;
            this.m_totalCost = value44;
        }

        public LogicCapitalDistrictData GetDistrict()
        {
            return this.m_district;
        }

        public int GetGlobalId()
        {
            return this.m_globalId;
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public bool IsWeaponUpgrade()
        {
            return this.m_weaponUpgrade;
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgradeLevel;
        }

        public int GetPaidResources()
        {
            return this.m_paidResources;
        }

        public void SetPaidResources(int value)
        {
            this.m_paidResources = value;
        }

        public int GetTargetResources()
        {
            if (this.m_data != null)
            {
                switch (this.m_data.GetDataType())
                {
                    case LogicDataType.CAPITAL_BUILDING:
                    {
                        LogicBuildingData buildingData = (LogicBuildingData) this.m_data;
                        int buildCost = buildingData.GetBuildCost(LogicMath.Min(this.m_upgradeLevel + 1, buildingData.GetUpgradeLevelCount() - 1), null);

                        return this.m_district != null && buildingData.IsWall() ? buildCost * this.m_district.GetWallCostMultiplier() : buildCost;
                    }
                    case LogicDataType.CAPITAL_TRAP:
                        return ((LogicTrapData) this.m_data).GetBuildCost(this.m_upgradeLevel + 1, null);
                    case LogicDataType.CAPITAL_RUIN:
                        return ((LogicCompoundBuildingData) this.m_data).GetRepairCost();
                }
            }

            return this.m_totalCost;
        }

        public AllianceCapitalUpgradeEntry Clone()
        {
            return new AllianceCapitalUpgradeEntry
            {
                m_district = this.m_district,
                m_globalId = this.m_globalId,
                m_data = this.m_data,
                m_weaponUpgrade = this.m_weaponUpgrade,
                m_upgradeLevel = this.m_upgradeLevel,
                m_paidResources = this.m_paidResources,
                m_totalCost = this.m_totalCost
            };
        }

        public void Decode(ByteStream stream)
        {
            this.m_upgradeLevel = stream.ReadVInt();
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
            this.m_totalCost = stream.ReadVInt();
            this.m_district = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_paidResources = stream.ReadVInt();
            this.m_globalId = stream.ReadVInt();
            this.m_weaponUpgrade = stream.ReadBoolean();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_upgradeLevel);
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_totalCost);
            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteVInt(this.m_paidResources);
            encoder.WriteVInt(this.m_globalId);
            encoder.WriteBoolean(this.m_weaponUpgrade);
        }
    }
}
