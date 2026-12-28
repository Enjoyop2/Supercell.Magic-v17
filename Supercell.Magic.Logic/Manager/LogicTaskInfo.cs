namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;

    /// <summary>v17.360.13 LogicTaskInfo: a task, its progress and where the progress is stored.</summary>
    public class LogicTaskInfo
    {
        public const int TYPE_ALLIANCE_GAMES = 0;
        public const int TYPE_CALENDAR_EVENT = 1;
        public const int TYPE_BATTLE_PASS = 2;
        public const int TYPE_UPGRADE_TASK = 3;

        private readonly LogicTask m_task;
        private readonly LogicTaskProgress m_taskProgress;
        private readonly int m_value24;
        private readonly int m_value28;
        private readonly int m_value32;

        public LogicTaskInfo(LogicTask task, LogicTaskProgress taskProgress, int type, int id, int villageType)
        {
            this.m_task = task;
            this.m_taskProgress = taskProgress;
            this.m_value24 = type;
            this.m_value28 = id;
            this.m_value32 = villageType;
        }

        public LogicTask GetTask()
        {
            return this.m_task;
        }

        public LogicTaskProgress GetTaskProgress()
        {
            return this.m_taskProgress;
        }

        /// <summary>One of the TYPE constants.</summary>
        public int GetTaskInfoType()
        {
            return this.m_value24;
        }

        /// <summary>The id of the variable of a battle pass task, or the id of the event.</summary>
        public int GetId()
        {
            return this.m_value28;
        }

        /// <summary>The village that a building upgrade task looks at, or -1 for both.</summary>
        public int GetVillageType()
        {
            return this.m_value32;
        }
    }
}
