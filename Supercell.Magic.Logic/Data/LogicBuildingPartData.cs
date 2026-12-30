using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicBuildingPartData (building_parts): one part of a customized house.</summary>
	public class LogicBuildingPartData : LogicData
	{
		private int i_capitalRepLevelUnlock;
		private int m_slotIndex = -1;
		private string s_layoutSlot;
		private LogicBuildingPartLayoutData m_layout;

		public LogicBuildingPartData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBuildingPartData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_layout = LogicDataTables.GetBuildingPartLayoutByName(GetValue("Layout", 0), this);
			s_layoutSlot = GetValue("LayoutSlot", 0);
			i_capitalRepLevelUnlock = GetIntegerValue("CapitalRepLevelUnlock", 0) - 1;
		}

		/// <summary>v17.360.13 LogicBuildingPartData::createReferences2 (0x1009D9EA4).</summary>
		public override void CreateReferences2()
		{
			base.CreateReferences2();

			m_slotIndex = m_layout.GetIndexForSlot(s_layoutSlot);

			if (m_slotIndex < 0)
			{
				Debugger.Warning("Invalid slot index for slot " + s_layoutSlot);
			}
		}

		/// <summary>The slot of the layout that this part fills.</summary>
		public int GetSlotIndex()
		{
			return m_slotIndex;
		}

		/// <summary>The capital reputation level that unlocks this part, or -1 when the player gets it another way.</summary>
		public int GetCapitalRepLevelUnlock()
		{
			return i_capitalRepLevelUnlock;
		}

		public LogicBuildingPartLayoutData GetLayout()
		{
			return m_layout;
		}
	}
}