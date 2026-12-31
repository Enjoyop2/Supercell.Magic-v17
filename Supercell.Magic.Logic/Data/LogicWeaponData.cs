namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;

    public class LogicWeaponData : LogicGameObjectData
    {
        private int m_upgradeLevelCount;
        private bool m_copyOwnerUpgradeLevel;

        private int m_highlightEffectRed;
        private int m_highlightEffectGreen;
        private int m_highlightEffectBlue;
        private string m_swf;
        private LogicWeaponComponentData[] m_componentData;
        private string m_shortTID;
        private LogicData[] m_previewScenario;

        public LogicWeaponData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicWeaponData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_upgradeLevelCount = this.m_row.GetBiggestArraySize();
            this.m_swf = this.GetValue("SWF", 0);
            this.m_highlightEffectRed = this.GetIntegerValue("HighlightEffectRed", 0);
            this.m_highlightEffectGreen = this.GetIntegerValue("HighlightEffectGreen", 0);
            this.m_highlightEffectBlue = this.GetIntegerValue("HighlightEffectBlue", 0);
            this.m_copyOwnerUpgradeLevel = this.GetBooleanValue("CopyOwnerUpgradeLevel", 0);
            this.m_componentData = new LogicWeaponComponentData[this.m_upgradeLevelCount];

            for (int i = 0; i < this.m_upgradeLevelCount; i++)
            {
                this.m_componentData[i] = new LogicWeaponComponentData();
                this.m_componentData[i].CreateReferences(this.m_row, this, i);
            }

            this.m_shortTID = this.GetValue("ShortTID", 0);
            this.m_previewScenario = new LogicData[this.m_upgradeLevelCount];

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

                this.m_previewScenario[i] = scenario;
            }
        }

        public int GetUpgradeLevelCount()
        {
            return this.m_upgradeLevelCount;
        }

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

        public bool GetOnlyHealDamagedTargets() => GetBooleanValue("OnlyHealDamagedTargets", 0);
        public bool GetUseHealthToHeal() => GetBooleanValue("UseHealthToHeal", 0);
        public int GetUseHealthToHealPercentModifier() => GetIntegerValue("UseHealthToHealPercentModifier", 0);
    }
}
