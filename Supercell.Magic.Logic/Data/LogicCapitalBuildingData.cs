namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;

    public class LogicCapitalBuildingData : LogicBuildingData
    {
        private bool m_playerHouse;
        private LogicCombatItemData m_trainedCombatItem;
        private int[] m_capitalHallLevel;

        public LogicCapitalBuildingData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCapitalBuildingData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_playerHouse = this.GetName().Equals("Player House");
            this.m_capitalHallLevel = new int[this.GetUpgradeLevelCount()];

            for (int i = 0; i < this.m_capitalHallLevel.Length; i++)
            {
                this.m_capitalHallLevel[i] = LogicMath.Max(this.GetClampedIntegerValue("CapitalHallLevel", i), 1) - 1;
            }
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            if (this.GetBuildingClass().IsShopCategoryArmy())
            {
                this.m_trainedCombatItem = null;

                foreach (LogicDataType tableIndex in new[] { LogicDataType.CAPITAL_CHARACTER, LogicDataType.CAPITAL_SPELL })
                {
                    LogicDataTable table = LogicDataTables.GetTable(tableIndex);

                    for (int i = 0; this.m_trainedCombatItem == null && i < table.GetItemCount(); i++)
                    {
                        LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);

                        if (data.GetProductionHouseData() == this)
                        {
                            this.m_trainedCombatItem = data;
                        }
                    }
                }
            }
        }

        public int GetRequiredCapitalHallLevel(int upgLevel)
        {
            return this.m_capitalHallLevel[upgLevel];
        }

        public bool IsPlayerHouse()
        {
            return this.m_playerHouse;
        }

        public LogicCombatItemData GetTrainedCombatItem()
        {
            return this.m_trainedCombatItem;
        }

        public bool GetAmmoClipShowsAmmo() => GetBooleanValue("AmmoClipShowsAmmo", 0);
    }
}
