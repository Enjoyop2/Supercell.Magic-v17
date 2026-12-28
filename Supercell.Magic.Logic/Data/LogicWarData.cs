namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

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

            this.m_teamSize = this.GetIntegerValue("TeamSize", 0);
            this.m_preparationMinutes = this.GetIntegerValue("PreparationMinutes", 0);
            this.m_warMinutes = this.GetIntegerValue("WarMinutes", 0);
            this.m_disableProduction = this.GetBooleanValue("DisableProduction", 0);
            this.m_allowArrangedWar = this.GetBooleanValue("AllowArrangedWar", 0);
        }

        public int GetTeamSize()
        {
            return this.m_teamSize;
        }

        public int GetPreparationMinutes()
        {
            return this.m_preparationMinutes;
        }

        public int GetWarMinutes()
        {
            return this.m_warMinutes;
        }

        public bool IsDisableProduction()
        {
            return this.m_disableProduction;
        }

        public bool IsAllowArrangedWar()
        {
            return this.m_allowArrangedWar;
        }

        public static bool IsValidWarSize(int size, bool allSizes, bool arrangedWar)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.WAR);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicWarData data = (LogicWarData) table.GetItemAt(i);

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
                LogicWarData data = (LogicWarData) table.GetItemAt(i);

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
                LogicWarData data = (LogicWarData) table.GetItemAt(i);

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
                LogicWarData data = (LogicWarData) table.GetItemAt(i);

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
                LogicWarData data = (LogicWarData) table.GetItemAt(i);

                if ((allSizes || !data.m_disableProduction) && (maxSize < 1 || data.m_teamSize <= maxSize))
                {
                    validSize = data.m_teamSize;
                }
            }

            return validSize;
        }
    }
}