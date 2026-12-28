namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicUpgradeTaskManager: the upgrade tasks of the buildings that have some.</summary>
    public class LogicUpgradeTaskManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicUpgradeTaskInfo> m_infos = new LogicArrayList<LogicUpgradeTaskInfo>();
        private readonly LogicArrayList<LogicUpgradeTaskInfo> m_value16 = new LogicArrayList<LogicUpgradeTaskInfo>();
        private bool m_value40 = true;

        public LogicUpgradeTaskManager(LogicLevel level)
        {
            this.m_level = level;
        }

        /// <summary>The first tick measures the tasks of the loaded home.</summary>
        public void Tick()
        {
            if (this.m_value40 && this.m_level.GetState() == 1 && this.m_level.GetHomeOwnerAvatar() != null)
            {
                for (int i = 0; i < this.m_infos.Size(); i++)
                {
                    this.RefreshProgressImpl(this.m_infos[i]);
                }

                this.m_value40 = false;
            }
        }

        /// <summary>Measures the tasks of one building, or of all buildings when there is none given.</summary>
        public void RefreshProgress(LogicGameObject gameObject)
        {
            for (int i = 0; i < this.m_infos.Size(); i++)
            {
                if (gameObject == null || this.m_infos[i].GetGameObject() == gameObject)
                {
                    this.RefreshProgressImpl(this.m_infos[i]);
                }
            }
        }

        /// <summary>Unlike the actions of the player, this can also lower the progress.</summary>
        private void RefreshProgressImpl(LogicUpgradeTaskInfo info)
        {
            LogicArrayList<LogicTaskInfo> tasks = info.GetTasks();

            for (int i = 0; i < tasks.Size(); i++)
            {
                if (!tasks[i].GetTask().GetTaskData().IsTrackingIncremental())
                {
                    tasks[i].GetTaskProgress().SetProgress(LogicMath.Min(this.m_level.GetTaskManager().CheckTaskProgress(tasks[i]), tasks[i].GetTask().Quantity));
                }
            }
        }

        public LogicArrayList<LogicUpgradeTaskInfo> GetTaskInfos()
        {
            return this.m_infos;
        }

        public LogicUpgradeTaskInfo GetTaskInfo(LogicGameObject gameObject)
        {
            for (int i = 0; i < this.m_infos.Size(); i++)
            {
                if (this.m_infos[i].GetGameObject() == gameObject)
                {
                    return this.m_infos[i];
                }
            }

            return null;
        }

        public void AddTasks(LogicGameObject gameObject, LogicUpgradeTaskDataTable table)
        {
            this.m_infos.Add(new LogicUpgradeTaskInfo(gameObject, table));
        }

        public void RemoveTasks(LogicGameObject gameObject)
        {
            for (int i = 0; i < this.m_infos.Size(); i++)
            {
                if (this.m_infos[i].GetGameObject() == gameObject)
                {
                    this.m_infos.Remove(i);
                    break;
                }
            }
        }

        public void Load(LogicJSONObject root)
        {
            LogicJSONArray taskArray = root.GetJSONArray("tasks");

            for (int i = 0; taskArray != null && i < taskArray.Size(); i++)
            {
                LogicJSONObject jsonObject = taskArray.GetJSONObject(i);

                for (int j = 0; j < this.m_infos.Size(); j++)
                {
                    if (this.m_infos[j].GetGameObject().GetGlobalID() == LogicJSONHelper.GetInt(jsonObject, "g", 0))
                    {
                        this.m_infos[j].Load(jsonObject);
                        break;
                    }
                }
            }
        }

        public void Save(LogicJSONObject root)
        {
            if (this.m_infos.Size() > 0)
            {
                LogicJSONArray taskArray = new LogicJSONArray();

                for (int i = 0; i < this.m_infos.Size(); i++)
                {
                    taskArray.Add(this.m_infos[i].Save());
                }

                root.Put("tasks", taskArray);
            }
        }

        public void DebugCompleteAllTasks()
        {
            for (int i = 0; i < this.m_infos.Size(); i++)
            {
                LogicUpgradeTaskInfo info = this.m_infos[i];
                LogicArrayList<LogicTaskInfo> tasks = info.GetTasks();
                for (int j = 0; j < tasks.Size(); j++)
                {
                    LogicTaskInfo task = tasks[j];
                    task.GetTaskProgress().SetProgress(task.GetTask().Quantity);
                    if (task.GetTaskProgress().IsTaskComplete(task.GetTask()))
                    {
                        this.m_level.GetGameListener()?.Slot1608(info, task);
                        if (this.m_value16.IndexOf(info) == -1)
                            this.m_value16.Add(info);
                    }
                }
            }
        }
    }
}
