using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicWarData : LogicData
	{
		private int i_teamSize;
		private int i_preparationMinutes;
		private int i_warMinutes;

		private bool b_disableProduction;
		private bool b_allowArrangedWar;

		public LogicWarData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicWarData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_teamSize = GetIntegerValue("TeamSize", 0);
			i_preparationMinutes = GetIntegerValue("PreparationMinutes", 0);
			i_warMinutes = GetIntegerValue("WarMinutes", 0);
			b_disableProduction = GetBooleanValue("DisableProduction", 0);
			b_allowArrangedWar = GetBooleanValue("AllowArrangedWar", 0);
		}

		public int GetTeamSize()
		{
			return i_teamSize;
		}

		public int GetPreparationMinutes()
		{
			return i_preparationMinutes;
		}

		public int GetWarMinutes()
		{
			return i_warMinutes;
		}

		public bool IsDisableProduction()
		{
			return b_disableProduction;
		}

		public bool IsAllowArrangedWar()
		{
			return b_allowArrangedWar;
		}

		public static bool IsValidWarSize(int size, bool allSizes, bool arrangedWar)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicWarData data = (LogicWarData)table.GetItemAt(i);

				if ((allSizes || (arrangedWar ? data.b_allowArrangedWar : !data.b_disableProduction)) && data.i_teamSize == size)
				{
					return true;
				}
			}

			return false;
		}

		public static int GetValidWarSizeHigher(int size, bool allSizes)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);
			int validSize = 0;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicWarData data = (LogicWarData)table.GetItemAt(i);

				if (allSizes || !data.b_disableProduction)
				{
					validSize = data.i_teamSize;

					if (validSize > size)
					{
						break;
					}
				}
			}

			return validSize;
		}

		public static int GetValidWarSizeLower(int size, bool allSizes, bool arrangedWar, int maxSize)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);
			int validSize = 0;

			for (int i = table.GetItemCount() - 1; i >= 0; i--)
			{
				LogicWarData data = (LogicWarData)table.GetItemAt(i);

				if ((allSizes || (arrangedWar ? data.b_allowArrangedWar : !data.b_disableProduction)) && (maxSize <= 0 || data.i_teamSize <= maxSize))
				{
					validSize = data.i_teamSize;

					if (validSize < size)
					{
						break;
					}
				}
			}

			return validSize;
		}

		public static int GetValidWarSizeMin(bool allSizes, bool arrangedWar)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicWarData data = (LogicWarData)table.GetItemAt(i);

				if (allSizes || (arrangedWar ? data.b_allowArrangedWar : !data.b_disableProduction))
				{
					return data.i_teamSize;
				}
			}

			return 0;
		}

		public static int GetValidWarSizeMax(bool allSizes, int maxSize)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);
			int validSize = 0;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicWarData data = (LogicWarData)table.GetItemAt(i);

				if ((allSizes || !data.b_disableProduction) && (maxSize < 1 || data.i_teamSize <= maxSize))
				{
					validSize = data.i_teamSize;
				}
			}

			return validSize;
		}
	}
}