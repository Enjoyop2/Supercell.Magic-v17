namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicData
    {
        internal const string GlobalIdColumn = "GlobalID";
        protected readonly int m_globalId;
        
        protected short m_tidIndex;
        protected short m_infoTidIndex;
        protected short m_iconExportNameIndex;
        protected short m_iconSWFIndex;

        private bool m_deprecated;
        private readonly LogicArrayList<int> m_statBars = new LogicArrayList<int>();

        protected CSVRow m_row;
        protected readonly LogicDataTable m_table;

        public LogicData(CSVRow row, LogicDataTable table)
        {
            this.m_row = row;
            this.m_table = table;
            if (table != null)
            {
                int column = row?.GetColumnIndexByName(GlobalIdColumn) ?? -1;
                this.m_globalId = column >= 0
                    ? row.GetIntegerValueAt(column, 0)
                    : GlobalID.CreateGlobalID((int) table.GetTableIndex() + 1, table.GetItemCount());
            }
            
            this.m_tidIndex = -1;
            this.m_infoTidIndex = -1;
            this.m_iconSWFIndex = -1;
            this.m_iconExportNameIndex = -1;
        }
        
        public virtual void CreateReferences()
        {
            this.m_iconSWFIndex = (short) this.m_row.GetColumnIndexByName("IconSWF");
            this.m_iconExportNameIndex = (short) this.m_row.GetColumnIndexByName("IconExportName");
            this.m_tidIndex = (short) this.m_row.GetColumnIndexByName("TID");
            this.m_infoTidIndex = (short) this.m_row.GetColumnIndexByName("InfoTID");
            this.m_deprecated = this.GetBooleanValue("Deprecated", 0);
        }

        public void ParseStatBars()
        {
            int column = this.m_row.GetColumnIndexByName("StatBars");
            this.m_statBars.Clear();

            if (column >= 0)
            {
                this.ParseStatBars(this.m_row.GetValueAt(column, 0), this.m_statBars);
            }
        }

        public void ParseStatBars(string statBars, LogicArrayList<int> result)
        {
            result.Clear();

            if (statBars.Length > 0)
            {
                foreach (string name in statBars.Split(';', System.StringSplitOptions.RemoveEmptyEntries))
                {
                    int stat = LogicGameObjectStats.StringToStatType(name, false);

                    if (stat >= 0)
                    {
                        result.Add(stat);
                    }
                }
            }
        }

        public virtual void CreateReferences2()
        {
        }

        public void SetCSVRow(CSVRow row)
        {
            this.m_row = row;
        }

        public int GetArraySize(string column)
        {
            return this.m_row.GetArraySize(column);
        }

        public LogicDataType GetDataType()
        {
            return this.m_table != null ? this.m_table.GetTableIndex() : (LogicDataType) (-1);
        }

        public virtual bool IsCapitalObject()
        {
            switch (this.GetDataType())
            {
                case LogicDataType.CAPITAL_RUIN:
                case LogicDataType.CAPITAL_BUILDING:
                case LogicDataType.CAPITAL_DECO:
                case LogicDataType.CAPITAL_OBSTACLE:
                case LogicDataType.CAPITAL_TRAP:
                case LogicDataType.CAPITAL_VILLAGE_OBJECT:
                case LogicDataType.CAPITAL_CHARACTER:
                case LogicDataType.CAPITAL_SPELL:
                case LogicDataType.CAPITAL_PROJECTILE:
                case LogicDataType.CAPITAL_SQUAD:
                case LogicDataType.CAPITAL_MISSION:
                    return true;
                default:
                    return false;
            }
        }

        public int GetGlobalID()
        {
            return this.m_globalId;
        }

        public int GetInstanceID()
        {
            return GlobalID.GetInstanceID(this.m_globalId);
        }

        protected bool HasColumn(string name)
        {
            return this.m_row.GetColumnIndexByName(name) >= 0;
        }

        public int GetColumnIndex(string name)
        {
            int columnIndex = this.m_row.GetColumnIndexByName(name);

            if (columnIndex == -1)
            {
                Debugger.Warning(string.Format("Unable to find column {0} from {1} ({2})", name, this.m_row.GetName(), this.m_table.GetTableName()));
            }

            return this.m_row.GetColumnIndexByName(name);
        }

        public string GetDebuggerName()
        {
            return this.m_row.GetName() + " (" + this.m_table.GetTableName() + ")";
        }

        public bool GetBooleanValue(string columnName, int index)
        {
            return this.m_row.GetBooleanValue(columnName, index);
        }

        public bool GetClampedBooleanValue(string columnName, int index)
        {
            return this.m_row.GetClampedBooleanValue(columnName, index);
        }

        public int GetIntegerValue(string columnName, int index)
        {
            return this.m_row.GetIntegerValue(columnName, index);
        }

        public int GetClampedIntegerValue(string columnName, int index)
        {
            return this.m_row.GetClampedIntegerValue(columnName, index);
        }

        public string GetValue(string columnName, int index)
        {
            return this.m_row.GetValue(columnName, index);
        }

        public string GetClampedValue(string columnName, int index)
        {
            return this.m_row.GetClampedValue(columnName, index);
        }

        public string GetName()
        {
            return this.m_row.GetName();
        }

        public virtual string GetTID()
        {
            if (this.m_tidIndex == -1)
                return string.Empty;
            return this.m_row.GetValueAt(this.m_tidIndex, 0);
        }

        public string GetInfoTID()
        {
            if (this.m_infoTidIndex == -1)
                return string.Empty;
            return this.m_row.GetValueAt(this.m_infoTidIndex, 0);
        }

        public string GetIconExportName()
        {
            if (this.m_iconExportNameIndex == -1)
                return string.Empty;
            return this.m_row.GetValueAt(this.m_iconExportNameIndex, 0);
        }
        
        public bool IsDeprecated()
        {
            return this.m_deprecated;
        }

        public virtual bool IsEnableByCalendar()
        {
            return false;
        }

    }
}
