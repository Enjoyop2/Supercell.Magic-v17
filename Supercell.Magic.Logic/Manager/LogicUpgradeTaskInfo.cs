namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicUpgradeTaskInfo: the upgrade tasks of one building and their progress.</summary>
    public class LogicUpgradeTaskInfo
    {
        private readonly LogicGameObject m_gameObject;
        private readonly LogicArrayList<LogicTaskInfo> m_tasks;

        public LogicUpgradeTaskInfo(LogicGameObject gameObject, LogicUpgradeTaskDataTable table)
        {
            this.m_gameObject = gameObject;
            this.m_tasks = new LogicArrayList<LogicTaskInfo>(table.GetItemCount());

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicTask task = LogicTaskGenerator.CreateTaskFromData(table.GetTaskData(i));
                LogicTaskProgress taskProgress = new LogicTaskProgress();

                taskProgress.InitWithTask(task);
                taskProgress.SetExpirationTime(0x7FFFFFFF);

                this.m_tasks.Add(new LogicTaskInfo(task, taskProgress, LogicTaskInfo.TYPE_UPGRADE_TASK, i, gameObject.GetVillageType()));
            }
        }

        public LogicGameObject GetGameObject()
        {
            return this.m_gameObject;
        }

        public LogicArrayList<LogicTaskInfo> GetTasks()
        {
            return this.m_tasks;
        }

        /// <summary>A finished task does not count while one before it is open.</summary>
        public int GetConsecutiveCompletedTaskCount()
        {
            int count = 0;

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                LogicTask task = this.m_tasks[i].GetTask();

                if (!task.GetTaskData().IsDisabled())
                {
                    if (!this.m_tasks[i].GetTaskProgress().IsTaskComplete(task))
                    {
                        break;
                    }

                    count += 1;
                }
            }

            return count;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray progressArray = jsonObject.GetJSONArray("p");

            for (int i = 0; progressArray != null && i < LogicMath.Min(progressArray.Size(), this.m_tasks.Size()); i++)
            {
                this.m_tasks[i].GetTaskProgress().SetProgress(LogicMath.Min(progressArray.GetJSONNumber(i).GetIntValue(), this.m_tasks[i].GetTask().Quantity));
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            LogicJSONArray progressArray = new LogicJSONArray();

            for (int i = 0; i < this.m_tasks.Size(); i++)
            {
                progressArray.Add(new LogicJSONNumber(this.m_tasks[i].GetTaskProgress().GetProgress()));
            }

            jsonObject.Put("g", new LogicJSONNumber(this.m_gameObject.GetGlobalID()));
            jsonObject.Put("p", progressArray);

            return jsonObject;
        }
    }
}
