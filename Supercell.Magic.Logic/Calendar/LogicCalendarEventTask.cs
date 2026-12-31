namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventTask : LogicCalendarEvent
    {
        private LogicTaskData m_taskData;
        private LogicTask m_task;
        private LogicData m_rewardBooster;
        private int m_rewardXP;
        private int m_rewardGems;
        private int m_rewardBoosterAmount;
        private LogicData m_rewardData;
        private int m_rewardQuantity;
        private bool m_inboxTask;
        private int m_slot;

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
            this.m_rewardData = LogicJSONHelper.GetLogicData(jsonObject, "rewardData", null);
            this.m_rewardQuantity = LogicJSONHelper.GetInt(jsonObject, "rewardQuantity", 0);
            this.m_inboxTask = LogicJSONHelper.GetBool(jsonObject, "inboxTask");
            this.m_slot = LogicJSONHelper.GetInt(jsonObject, "slot", 1);
            this.m_taskData = this.ParseTaskData(jsonObject);
            this.m_task = LogicTaskGenerator.CreateTaskFromData(this.m_taskData);
            this.m_task.SetInstanceId(this.GetId());

            this.DoFieldAssert(this.m_slot > 0 && this.m_slot <= 30, "slot", "Task event slot is out of range");
            this.DoFieldAssert(this.m_rewardXP >= 0, "rewardXP", "Reward XP cannot be less than 0");
            this.DoFieldAssert(this.m_rewardGems >= 0, "rewardGems", "Reward Gems cannot be less than 0");
            this.DoFieldAssert(this.m_rewardBoosterAmount >= 0, "rewardBoosterAmount", "Reward Booster Amount cannot be less than 0");
            this.DoFieldAssert(this.m_rewardBooster != null || this.m_rewardBoosterAmount == 0, "rewardBoosterAmount",
                               "Reward Booster Amount cannot be more than 0 when there isn't a booster reward");
            this.DoFieldAssert(this.m_rewardBooster == null || this.m_rewardBoosterAmount > 0, "rewardBoosterAmount",
                               "Reward Booster Amount must be more than 0 when there is a booster reward");
            this.DoFieldAssert(this.m_rewardQuantity >= 0, "rewardQuantity", "Reward Quantity cannot be less than 0");
            this.DoFieldAssert(this.m_rewardData != null || this.m_rewardQuantity == 0, "rewardQuantity",
                               "Reward Quantity cannot be more than 0 when there isn't a reward data");
            this.DoFieldAssert(this.m_rewardData == null || this.m_rewardQuantity > 0, "rewardQuantity",
                               "Reward Quantity must be more than 0 when there is a reward data");
            this.DoFieldAssert(this.m_rewardData == null || this.m_rewardBooster == null, "rewardData", "Cannot specify both rewardData and rewardBooster");

            if (this.m_inboxTask)
            {
                this.DoFieldAssert(this.m_rewardXP == 0, "rewardXP", "Inbox tasks cannot have XP rewards");
                this.DoFieldAssert(this.m_rewardGems == 0, "rewardGems", "Inbox tasks cannot have gem rewards");
                this.DoFieldAssert(this.m_rewardBoosterAmount == 0, "rewardBoosterAmount", "Inbox tasks cannot have booster rewards");
                this.DoFieldAssert(this.m_rewardData == null, "rewardData", "Inbox tasks cannot have flexible rewards");
            }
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

            if (this.m_rewardData != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "rewardData", this.m_rewardData);
                jsonObject.Put("rewardQuantity", new LogicJSONNumber(this.m_rewardQuantity));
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

            if (this.m_inboxTask)
            {
                jsonObject.Put("inboxTask", new LogicJSONBoolean(true));
            }

            jsonObject.Put("slot", new LogicJSONNumber(this.m_slot));

            return jsonObject;
        }

        protected virtual LogicTaskData ParseTaskData(LogicJSONObject jsonObject)
        {
            LogicDynamicTaskData taskData = new LogicDynamicTaskData();

            taskData.SetType((LogicTaskObjectiveType) LogicJSONHelper.GetInt(jsonObject, "objective"));
            taskData.SetProgressType(LogicJSONHelper.GetInt(jsonObject, "progress"));
            taskData.SetQuantity(LogicJSONHelper.GetInt(jsonObject, "goal", this.m_inboxTask ? int.MaxValue : 0));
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
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && level.GetLastEventIdStore().GetLastTaskEventId(this.m_slot) != this.GetId())
            {
                ((LogicClientAvatar) homeOwnerAvatar).SetTaskEventProgress(this, 0);
                level.GetLastEventIdStore().SetLastTaskEventId(this.m_slot, this.GetId());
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

        public LogicData GetRewardData()
        {
            return this.m_rewardData;
        }

        public int GetRewardQuantity()
        {
            return this.m_rewardQuantity;
        }

        public bool IsInboxTask()
        {
            return this.m_inboxTask;
        }

        public int GetSlot()
        {
            return this.m_slot;
        }

        // TaskEventProgress1 to TaskEventProgress30 are not next to each other in the table.
        public int GetProgressVariableId()
        {
            if (this.m_slot < 1 || this.m_slot > 30)
            {
                return 28;
            }

            return this.m_slot <= 3 ? 27 + this.m_slot : 171 + this.m_slot;
        }
    }
}
