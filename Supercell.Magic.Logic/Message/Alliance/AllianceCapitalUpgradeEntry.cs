namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 AllianceCapitalUpgradeEntry: an upgrade in the Clan Capital that members pay for together.</summary>
    public class AllianceCapitalUpgradeEntry
    {
        private LogicCapitalDistrictData m_value8;
        private LogicData m_value24;
        private int m_value16;
        private int m_value36;
        private int m_value40;
        private int m_value44;
        private bool m_value32;

        public AllianceCapitalUpgradeEntry()
        {
            // AllianceCapitalUpgradeEntry.
        }

        public AllianceCapitalUpgradeEntry(LogicGameObject gameObject, bool value32, int value36, int value40, int value44)
        {
            this.m_value8 = gameObject.GetLevel().GetValue1296();
            this.m_value16 = gameObject.GetGlobalID();
            this.m_value24 = gameObject.GetData();
            this.m_value32 = value32;
            this.m_value36 = value36;
            this.m_value40 = value40;
            this.m_value44 = value44;
        }

        /// <summary>The district of the object.</summary>
        public LogicCapitalDistrictData GetValue8()
        {
            return this.m_value8;
        }

        /// <summary>The global id of the object.</summary>
        public int GetValue16()
        {
            return this.m_value16;
        }

        /// <summary>The data of the object.</summary>
        public LogicData GetValue24()
        {
            return this.m_value24;
        }

        /// <summary>The weapon of the building is upgraded and not the building.</summary>
        public bool IsValue32()
        {
            return this.m_value32;
        }

        /// <summary>The level of the object before the upgrade.</summary>
        public int GetValue36()
        {
            return this.m_value36;
        }

        /// <summary>What the clan has paid so far.</summary>
        public int GetValue40()
        {
            return this.m_value40;
        }

        public void SetValue40(int value)
        {
            this.m_value40 = value;
        }

        /// <summary>What the clan has to pay in total.</summary>
        public int GetTargetResources()
        {
            // v17.360.13 AllianceCapitalUpgradeEntry::getTargetResources (0x100C16290)
            if (this.m_value24 != null)
            {
                switch (this.m_value24.GetDataType())
                {
                    case LogicDataType.CAPITAL_BUILDING:
                    {
                        LogicBuildingData buildingData = (LogicBuildingData) this.m_value24;
                        int buildCost = buildingData.GetBuildCost(LogicMath.Min(this.m_value36 + 1, buildingData.GetUpgradeLevelCount() - 1), null);

                        return this.m_value8 != null && buildingData.IsWall() ? buildCost * this.m_value8.GetWallCostMultiplier() : buildCost;
                    }
                    case LogicDataType.CAPITAL_TRAP:
                        return ((LogicTrapData) this.m_value24).GetBuildCost(this.m_value36 + 1, null);
                    case LogicDataType.CAPITAL_RUIN:
                        return ((LogicCompoundBuildingData) this.m_value24).GetRepairCost();
                }
            }

            return this.m_value44;
        }

        public AllianceCapitalUpgradeEntry Clone()
        {
            return new AllianceCapitalUpgradeEntry
            {
                m_value8 = this.m_value8,
                m_value16 = this.m_value16,
                m_value24 = this.m_value24,
                m_value32 = this.m_value32,
                m_value36 = this.m_value36,
                m_value40 = this.m_value40,
                m_value44 = this.m_value44
            };
        }

        public void Decode(ByteStream stream)
        {
            // v17.360.13 AllianceCapitalUpgradeEntry::decode (0x100C16588)
            this.m_value16 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
            this.m_value32 = stream.ReadBoolean();
            this.m_value40 = stream.ReadVInt();
            this.m_value44 = stream.ReadVInt();
            this.m_value8 = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value24 = ByteStreamHelper.ReadDataReference(stream);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            // v17.360.13 AllianceCapitalUpgradeEntry::encode (0x100C164F0)
            encoder.WriteVInt(this.m_value16);
            encoder.WriteVInt(this.m_value36);
            encoder.WriteBoolean(this.m_value32);
            encoder.WriteVInt(this.m_value40);
            encoder.WriteVInt(this.m_value44);
            ByteStreamHelper.WriteDataReference(encoder, this.m_value8);
            ByteStreamHelper.WriteDataReference(encoder, this.m_value24);
        }
    }
}
