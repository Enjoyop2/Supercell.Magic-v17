namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicVariableData : LogicData
    {
        private static LogicArrayList<LogicVariableData> m_allPassPerkData;
        private static LogicArrayList<LogicVariableData> m_allSeasonalPassTaskData;
        private static LogicArrayList<LogicVariableData> m_allProgressTrackEventPerkData;
        private static LogicArrayList<LogicVariableData> m_allStreakEventPerkData;

        private int m_defaultValue;
        private bool m_allowSnapshotUpdate;

        public LogicVariableData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicVariableData.
        }

        public bool GetAllowSnapshotUpdate() => this.m_allowSnapshotUpdate;

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_defaultValue = this.GetIntegerValue("DefaultValue", 0);
            this.m_allowSnapshotUpdate = this.GetBooleanValue("AllowSnapshotUpdate", 0);

            LogicVariableData.m_allPassPerkData = null;
            LogicVariableData.m_allSeasonalPassTaskData = null;
            LogicVariableData.m_allProgressTrackEventPerkData = null;
            LogicVariableData.m_allStreakEventPerkData = null;
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            if (LogicVariableData.m_allPassPerkData == null)
            {
                LogicVariableData.m_allPassPerkData = this.GetVariables(34, 37, 39, 40, 74, 122, 123, 124, 125, 160, 167, 171);
                LogicVariableData.m_allProgressTrackEventPerkData = this.GetVariables(127, 128, 129);
                LogicVariableData.m_allStreakEventPerkData = this.GetVariables(131, 132, 133, 134);
                LogicVariableData.m_allSeasonalPassTaskData = this.GetVariables(
                    44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73,
                    75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94,
                    102, 103, 104, 105, 106, 107, 108, 109, 110, 111);
            }
        }

        private LogicArrayList<LogicVariableData> GetVariables(params int[] ids)
        {
            LogicArrayList<LogicVariableData> variables = new LogicArrayList<LogicVariableData>(ids.Length);

            for (int i = 0; i < ids.Length && ids[i] < this.m_table.GetItemCount(); i++)
            {
                variables.Add((LogicVariableData) this.m_table.GetItemAt(ids[i]));
            }

            return variables;
        }

        public static LogicArrayList<LogicVariableData> GetAllPassPerkData()
        {
            return LogicVariableData.m_allPassPerkData;
        }

        public static LogicArrayList<LogicVariableData> GetAllSeasonalPassTaskData()
        {
            return LogicVariableData.m_allSeasonalPassTaskData;
        }

        public static LogicArrayList<LogicVariableData> GetAllProgressTrackEventPerkData()
        {
            return LogicVariableData.m_allProgressTrackEventPerkData;
        }

        public static LogicArrayList<LogicVariableData> GetAllStreakEventPerkData()
        {
            return LogicVariableData.m_allStreakEventPerkData;
        }

        public int GetId()
        {
            return this.GetInstanceID();
        }

        public int GetMaxValue()
        {
            switch (this.GetId())
            {
                case 34:
                case 37:
                case 74:
                    return 50;
                case 39:
                case 122:
                    return 350000;
                case 40:
                    return 99;
                case 123:
                case 167:
                    return 1;
                case 124:
                    return 2;
                case 125:
                    return 4;
                case 127:
                case 128:
                case 129:
                case 160:
                    return 100;
                case 171:
                    return 5;
                default:
                    Debugger.Error("Not a variable with a defined max value");
                    return 0;
            }
        }

        public int GetDefaultValue()
        {
            return this.m_defaultValue;
        }
    }
}
