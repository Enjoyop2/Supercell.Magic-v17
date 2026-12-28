namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;

    /// <summary>v17.360.13 LogicWeaponData (weapons).</summary>
    public class LogicWeaponData : LogicGameObjectData
    {
        private int m_upgradeLevelCount;
        private bool m_copyOwnerUpgradeLevel;

        private int m_value148;
        private int m_value152;
        private int m_value156;
        private string m_value160;
        private LogicWeaponComponentData[] m_componentData;
        private string m_value192;
        private LogicData[] m_value208;

        public LogicWeaponData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicWeaponData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            // LogicWeaponData::createReferences (0x100AA5C3C).
            this.m_upgradeLevelCount = this.m_row.GetBiggestArraySize();
            this.m_value160 = this.GetValue("SWF", 0);
            this.m_value148 = this.GetIntegerValue("HighlightEffectRed", 0);
            this.m_value152 = this.GetIntegerValue("HighlightEffectGreen", 0);
            this.m_value156 = this.GetIntegerValue("HighlightEffectBlue", 0);
            this.m_copyOwnerUpgradeLevel = this.GetBooleanValue("CopyOwnerUpgradeLevel", 0);
            this.m_componentData = new LogicWeaponComponentData[this.m_upgradeLevelCount];

            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                this.m_componentData[i] = new LogicWeaponComponentData();
                this.m_componentData[i].CreateReferences(this.m_row, this, i);
            }

            this.m_value192 = this.GetValue("ShortTID", 0);
            this.m_value208 = new LogicData[this.m_upgradeLevelCount];

            int scenarioCount = this.GetArraySize("PreviewScenario");
            LogicData scenario = null;

            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                if (i < scenarioCount)
                {
                    string name = this.GetValue("PreviewScenario", i);

                    if (name.Length > 0)
                    {
                        scenario = LogicDataTables.GetPreviewScenarioByName(name, this);
                    }
                }

                this.m_value208[i] = scenario;
            }
        }

        public int GetUpgradeLevelCount()
        {
            return this.m_upgradeLevelCount;
        }

        /// <summary>A weapon that takes the level of its building has no upgrade of its own.</summary>
        public bool CopyOwnerUpgradeLevel()
        {
            return this.m_copyOwnerUpgradeLevel;
        }

        public LogicWeaponComponentData GetComponentData(int upgLevel)
        {
            return this.m_componentData[upgLevel];
        }

        public LogicBoosterData GetStartUpgradeBooster()
        {
            return LogicGamePlayUtil.GetUpgradeBoosterData(this);
        }

        public int GetStartUpgradeBoosterCost()
        {
            return 1;
        }
    }
}
