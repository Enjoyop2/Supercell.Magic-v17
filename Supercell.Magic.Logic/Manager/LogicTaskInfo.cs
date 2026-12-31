namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;

    public class LogicTaskInfo
    {
        public const int TYPE_ALLIANCE_GAMES = 0;
        public const int TYPE_CALENDAR_EVENT = 1;
        public const int TYPE_BATTLE_PASS = 2;
        public const int TYPE_UPGRADE_TASK = 3;
        public const int TYPE_HERO_PROGRESSION = 4;

        private readonly LogicTask m_task;
        private readonly LogicTaskProgress m_taskProgress;
        private readonly int m_type;
        private readonly int m_id;
        private readonly int m_villageType;

        public LogicTaskInfo(LogicTask task, LogicTaskProgress taskProgress, int type, int id, int villageType)
        {
            this.m_task = task;
            this.m_taskProgress = taskProgress;
            this.m_type = type;
            this.m_id = id;
            this.m_villageType = villageType;
        }

        public LogicTask GetTask()
        {
            return this.m_task;
        }

        public LogicTaskProgress GetTaskProgress()
        {
            return this.m_taskProgress;
        }

        public int GetTaskInfoType()
        {
            return this.m_type;
        }

        public int GetId()
        {
            return this.m_id;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }
    }
}
