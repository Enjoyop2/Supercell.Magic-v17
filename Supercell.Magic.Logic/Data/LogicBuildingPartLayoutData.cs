namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicBuildingPartLayoutData (building_parts_layout): the slots that a customized house has.</summary>
    public class LogicBuildingPartLayoutData : LogicData
    {
        private readonly LogicArrayList<string> m_partSlots = new LogicArrayList<string>();
        private readonly LogicArrayList<LogicBuildingPartData> m_defaultParts = new LogicArrayList<LogicBuildingPartData>();

        public LogicBuildingPartLayoutData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicBuildingPartLayoutData.
        }

        /// <summary>v17.360.13 LogicBuildingPartLayoutData::createReferences (0x1009DAF54).</summary>
        public override void CreateReferences()
        {
            base.CreateReferences();

            for (int i = 0, count = this.GetArraySize("PartSlots"); i < count; i++)
            {
                this.m_partSlots.Add(this.GetValue("PartSlots", i));
            }

            for (int i = 0, count = this.GetArraySize("DefaultPart"); i < count; i++)
            {
                this.m_defaultParts.Add(LogicDataTables.GetBuildingPartByName(this.GetValue("DefaultPart", i), this));
            }
        }

        public int GetSlotCount()
        {
            return this.m_partSlots.Size();
        }

        public int GetIndexForSlot(string slot)
        {
            for (int i = 0; i < this.m_partSlots.Size(); i++)
            {
                if (this.m_partSlots[i] == slot)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>The part of a slot for which the player chose none.</summary>
        public LogicBuildingPartData GetDefaultPart(int slotIndex)
        {
            return this.m_defaultParts[slotIndex];
        }
    }
}
