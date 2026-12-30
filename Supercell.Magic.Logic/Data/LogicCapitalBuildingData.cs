using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A building of the Clan Capital.</summary>
	public class LogicCapitalBuildingData : LogicBuildingData
	{
		private bool b_value1416; // the house of a member
		private LogicCombatItemData m_value1424; // the troop or the spell that this building trains
		private int[] ai_capitalHallLevel;

		public LogicCapitalBuildingData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalBuildingData.
		}

		/// <summary>v17.360.13 LogicCapitalBuildingData::createReferences (0x1009E2D94).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();

			b_value1416 = GetName().Equals("Player House");
			ai_capitalHallLevel = new int[GetUpgradeLevelCount()];

			for (int i = 0; i < ai_capitalHallLevel.Length; i++)
			{
				ai_capitalHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("CapitalHallLevel", i), 1) - 1;
			}
		}

		/// <summary>v17.360.13 LogicCapitalBuildingData::createReferences2 (0x1009E2E64).</summary>
		public override void CreateReferences2()
		{
			base.CreateReferences2();

			if (GetBuildingClass().IsShopCategoryArmy())
			{
				m_value1424 = null;

				foreach (LogicDataType tableIndex in new[] { LogicDataType.CAPITAL_CHARACTER, LogicDataType.CAPITAL_SPELL })
				{
					LogicDataTable table = LogicDataTables.GetTable(tableIndex);

					for (int i = 0; m_value1424 == null && i < table.GetItemCount(); i++)
					{
						LogicCombatItemData data = (LogicCombatItemData)table.GetItemAt(i);

						if (data.GetProductionHouseData() == this)
						{
							m_value1424 = data;
						}
					}
				}
			}
		}

		/// <summary>v17.360.13 LogicCapitalBuildingData::getRequiredCapitalHallLevel (0x1009E2F08).</summary>
		public int GetRequiredCapitalHallLevel(int upgLevel)
		{
			return ai_capitalHallLevel[upgLevel];
		}

		/// <summary>v17.360.13 0x1009E2F14.</summary>
		public bool GetValue1416()
		{
			return b_value1416;
		}

		/// <summary>v17.360.13 0x1009E2F1C.</summary>
		public LogicCombatItemData GetValue1424()
		{
			return m_value1424;
		}
	}
}