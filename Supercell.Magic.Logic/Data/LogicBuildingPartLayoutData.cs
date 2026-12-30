using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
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

			for (int i = 0, count = GetArraySize("PartSlots"); i < count; i++)
			{
				m_partSlots.Add(GetValue("PartSlots", i));
			}

			for (int i = 0, count = GetArraySize("DefaultPart"); i < count; i++)
			{
				m_defaultParts.Add(LogicDataTables.GetBuildingPartByName(GetValue("DefaultPart", i), this));
			}
		}

		public int GetSlotCount()
		{
			return m_partSlots.Size();
		}

		public int GetIndexForSlot(string slot)
		{
			for (int i = 0; i < m_partSlots.Size(); i++)
			{
				if (m_partSlots[i] == slot)
				{
					return i;
				}
			}

			return -1;
		}

		/// <summary>The part of a slot for which the player chose none.</summary>
		public LogicBuildingPartData GetDefaultPart(int slotIndex)
		{
			return m_defaultParts[slotIndex];
		}
	}
}