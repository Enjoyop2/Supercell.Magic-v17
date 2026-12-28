namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicCalendarEventTask: a task with a reward that everyone can finish while the event runs.</summary>
    public class LogicCalendarEventTask : LogicCalendarEvent
    {
        private LogicTaskData m_taskData;
        private LogicTask m_task;
        private LogicData m_rewardBooster;
        private int m_rewardXP;
        private int m_rewardGems;
        private int m_rewardBoosterAmount;

        public override void Destruct()
        {
            base.Destruct();

            this.m_task = null;
            this.m_taskData = null;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_rewardXP = LogicJSONHelper.GetInt(jsonObject, "rewardXP", 0);
            this.m_rewardGems = LogicJSONHelper.GetInt(jsonObject, "rewardGems", 0);
            this.m_rewardBoosterAmount = LogicJSONHelper.GetInt(jsonObject, "rewardBoosterAmount", 0);
            this.m_rewardBooster = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "rewardBooster", 0));
            this.m_taskData = this.ParseTaskData(jsonObject);
            this.m_task = LogicTaskGenerator.CreateTaskFromData(this.m_taskData);
            this.m_task.InstanceId = this.GetId();

            this.DoFieldAssert(this.m_rewardXP >= 0, "rewardXP", "Reward XP cannot be less than 0");
            this.DoFieldAssert(this.m_rewardGems >= 0, "rewardGems", "Reward Gems cannot be less than 0");
            this.DoFieldAssert(this.m_rewardBoosterAmount >= 0, "rewardBoosterAmount", "Reward Booster Amount cannot be less than 0");
            this.DoFieldAssert(this.m_rewardBooster != null || this.m_rewardBoosterAmount == 0, "rewardBoosterAmount",
                               "Reward Booster Amount cannot be more than 0 when there isn't a booster reward");
            this.DoFieldAssert(this.m_rewardBooster == null || this.m_rewardBoosterAmount > 0, "rewardBoosterAmount",
                               "Reward Booster Amount must be more than 0 when there is a booster reward");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_rewardXP >= 1)
            {
                jsonObject.Put("rewardXP", new LogicJSONNumber(this.m_rewardXP));
            }

            if (this.m_rewardGems >= 1)
            {
                jsonObject.Put("rewardGems", new LogicJSONNumber(this.m_rewardGems));
            }

            if (this.m_rewardBooster != null && this.m_rewardBoosterAmount >= 1)
            {
                jsonObject.Put("rewardBoosterAmount", new LogicJSONNumber(this.m_rewardBoosterAmount));
                LogicJSONHelper.SetLogicData(jsonObject, "rewardBooster", this.m_rewardBooster);
            }

            if (this.GetCalendarEventType() != LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE)
            {
                jsonObject.Put("objective", new LogicJSONNumber((int) this.m_taskData.GetObjectiveType()));
                jsonObject.Put("progress", new LogicJSONNumber(this.m_taskData.GetProgressType()));
                jsonObject.Put("goal", new LogicJSONNumber(this.m_taskData.GetQuantity()));

                if (this.m_taskData.GetQuantity2() != 0)
                {
                    jsonObject.Put("numberParam", new LogicJSONNumber(this.m_taskData.GetQuantity2()));
                }

                if (this.m_taskData.GetData1() != 0)
                {
                    jsonObject.Put("dataParam", new LogicJSONString(LogicDataTables.GetDataById(this.m_taskData.GetData1()).GetName()));
                }

                if (this.m_taskData.GetData2() != 0)
                {
                    jsonObject.Put("dataParam2", new LogicJSONString(LogicDataTables.GetDataById(this.m_taskData.GetData2()).GetName()));
                }
            }

            return jsonObject;
        }

        protected virtual LogicTaskData ParseTaskData(LogicJSONObject jsonObject)
        {
            LogicDynamicTaskData taskData = new LogicDynamicTaskData();

            taskData.SetType((LogicTaskObjectiveType) LogicJSONHelper.GetInt(jsonObject, "objective"));
            taskData.SetProgressType(LogicJSONHelper.GetInt(jsonObject, "progress"));
            taskData.SetQuantity(LogicJSONHelper.GetInt(jsonObject, "goal"));
            taskData.SetQuantity2(LogicJSONHelper.GetInt(jsonObject, "numberParam", 0));
            taskData.SetData1(this.GetDataParameter(jsonObject, "dataParam"));
            taskData.SetData2(this.GetDataParameter(jsonObject, "dataParam2"));

            this.DoFieldAssert(taskData.GetObjectiveType() != LogicTaskObjectiveType.GET_NPC_CHALLENGE_STARS, "objective",
                               "Cannot use npc challenge as an objective in normal Task, use NpcChallengeTask instead!");

            return taskData;
        }

        private LogicData GetDataParameter(LogicJSONObject jsonObject, string key)
        {
            string name = LogicJSONHelper.GetString(jsonObject, key, string.Empty, false);

            if (name.Length != 0)
            {
                LogicDataType[] types = LogicTaskData.GetAllAllowedDataParamTypes();

                for (int i = 0; i < types.Length; i++)
                {
                    LogicData data = LogicDataTables.GetTable(types[i]).GetDataByName(name, null);

                    if (data != null)
                    {
                        return data;
                    }
                }

                this.RaiseFieldError(key, name + " is not a valid value");
            }

            return null;
        }

        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
            {
                ((LogicClientAvatar) homeOwnerAvatar).SetTaskEventProgress(this, 0);
            }
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEvent.EVENT_TYPE_TASK;
        }

        public LogicTaskData GetTaskData()
        {
            return this.m_taskData;
        }

        public LogicTask GetTask()
        {
            return this.m_task;
        }

        public int GetRewardXP()
        {
            return this.m_rewardXP;
        }

        public int GetRewardGems()
        {
            return this.m_rewardGems;
        }

        public int GetRewardBoosterAmount()
        {
            return this.m_rewardBoosterAmount;
        }

        public LogicData GetRewardBooster()
        {
            return this.m_rewardBooster;
        }
    }
}
