namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;

    public class LogicBuildingPartData : LogicData
    {
        private int m_capitalRepLevelUnlock;
        private int m_slotIndex = -1;
        private string m_layoutSlot;
        private LogicBuildingPartLayoutData m_layout;

        public LogicBuildingPartData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicBuildingPartData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_layout = LogicDataTables.GetBuildingPartLayoutByName(this.GetValue("Layout", 0), this);
            this.m_layoutSlot = this.GetValue("LayoutSlot", 0);
            this.m_capitalRepLevelUnlock = this.GetIntegerValue("CapitalRepLevelUnlock", 0) - 1;
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            this.m_slotIndex = this.m_layout.GetIndexForSlot(this.m_layoutSlot);

            if (this.m_slotIndex < 0)
            {
                Debugger.Warning("Invalid slot index for slot " + this.m_layoutSlot);
            }
        }

        public int GetSlotIndex()
        {
            return this.m_slotIndex;
        }

        public int GetCapitalRepLevelUnlock()
        {
            return this.m_capitalRepLevelUnlock;
        }

        public LogicBuildingPartLayoutData GetLayout()
        {
            return this.m_layout;
        }
    }
}
