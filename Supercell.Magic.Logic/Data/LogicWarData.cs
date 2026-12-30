using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicWarData : LogicData
	{
		private int m_teamSize;
		private int m_preparationMinutes;
		private int m_warMinutes;

		private bool m_disableProduction;
		private bool m_allowArrangedWar;

		public LogicWarData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicWarData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_teamSize = GetIntegerValue("TeamSize", 0);
			m_preparationMinutes = GetIntegerValue("PreparationMinutes", 0);
			m_warMinutes = GetIntegerValue("WarMinutes", 0);
			m_disableProduction = GetBooleanValue("DisableProduction", 0);
			m_allowArrangedWar = GetBooleanValue("AllowArrangedWar", 0);
		}

		public int GetTeamSize()
		{
			return m_teamSize;
		}

		public int GetPreparationMinutes()
		{
			return m_preparationMinutes;
		}

		public int GetWarMinutes()
		{
			return m_warMinutes;
		}

		public bool IsDisableProduction()
		{
			return m_disableProduction;
		}

		public bool IsAllowArrangedWar()
		{
			return m_allowArrangedWar;
		}

		public static bool IsValidWarSize(int size, bool allSizes, bool arrangedWar)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicWarData data = (LogicWarData)table.GetItemAt(i);

				if ((allSizes || (arrangedWar ? data.m_allowArrangedWar : !data.m_disableProduction)) && data.m_teamSize == size)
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

				if (allSizes || !data.m_disableProduction)
				{
					validSize = data.m_teamSize;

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

				if ((allSizes || (arrangedWar ? data.m_allowArrangedWar : !data.m_disableProduction)) && (maxSize <= 0 || data.m_teamSize <= maxSize))
				{
					validSize = data.m_teamSize;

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

				if (allSizes || (arrangedWar ? data.m_allowArrangedWar : !data.m_disableProduction))
				{
					return data.m_teamSize;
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

				if ((allSizes || !data.m_disableProduction) && (maxSize < 1 || data.m_teamSize <= maxSize))
				{
					validSize = data.m_teamSize;
				}
			}

			return validSize;
		}
	}
}