namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventTaskNpcChallenge: win the stars of a map that comes with the event.</summary>
    public class LogicCalendarEventTaskNpcChallenge : LogicCalendarEventTask
    {
        private LogicCalendarInlineFile m_challengeData;
        private LogicCalendarInlineFile m_levelJSON;
        private LogicNpcData m_eventSlot;
        private int m_villageType;

        public override void Destruct()
        {
            base.Destruct();

            this.m_challengeData = null;
            this.m_levelJSON = null;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicJSONObject challengeDataObject = jsonObject.GetJSONObject("challengeData");

            if (challengeDataObject != null)
            {
                this.m_challengeData = new LogicCalendarInlineFile(challengeDataObject);
            }

            LogicJSONObject levelObject = jsonObject.GetJSONObject("levelJSON");

            if (levelObject != null)
            {
                this.m_levelJSON = new LogicCalendarInlineFile(levelObject);
            }

            this.m_villageType = LogicJSONHelper.GetInt(jsonObject, "villageType", 0);
            this.m_eventSlot = (LogicNpcData) LogicJSONHelper.GetDataFromObject(jsonObject, "eventSlot", LogicDataType.NPC, null);

            if (this.m_eventSlot == null)
            {
                this.RaiseFieldError("eventSlot", "Missing event slot");
            }
            else if (this.m_eventSlot.GetNpcType() != 4)
            {
                this.RaiseFieldError("eventSlot", "Invalid event slot: " + this.m_eventSlot.GetName());
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_challengeData != null)
            {
                jsonObject.Put("challengeData", this.m_challengeData.Save());
            }

            if (this.m_levelJSON != null)
            {
                jsonObject.Put("levelJSON", this.m_levelJSON.Save());
            }

            if (this.m_villageType != 0)
            {
                jsonObject.Put("villageType", new LogicJSONNumber(this.m_villageType));
            }

            if (this.m_eventSlot != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "eventSlot", this.m_eventSlot);
            }

            return jsonObject;
        }

        protected override LogicTaskData ParseTaskData(LogicJSONObject jsonObject)
        {
            LogicDynamicTaskData taskData = new LogicDynamicTaskData();

            taskData.SetType(LogicTaskObjectiveType.GET_NPC_CHALLENGE_STARS);
            taskData.SetProgressType(2);
            taskData.SetQuantity(3);

            return taskData;
        }

        /// <summary>A new challenge clears the map of its slot. The last letter of the map is the number of the slot.</summary>
        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && this.m_eventSlot != null)
            {
                string name = this.m_eventSlot.GetName();
                int slot = LogicStringUtil.ConvertToInt(name.Substring(name.Length - 1)) - 1;

                if (level.GetLastEventIdStore().GetLastNpcChallengeEventId(slot) != this.GetId())
                {
                    ((LogicClientAvatar) homeOwnerAvatar).ResetNpcTaskData(this.m_eventSlot);
                    level.GetLastEventIdStore().SetLastNpcChallengeEventId(slot, this.GetId());
                }
            }
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEvent.EVENT_TYPE_TASK_NPC_CHALLENGE;
        }

        public LogicNpcData GetEventSlot()
        {
            return this.m_eventSlot;
        }

        public LogicCalendarInlineFile GetChallengeData()
        {
            return this.m_challengeData;
        }

        public LogicCalendarInlineFile GetLevelJSON()
        {
            return this.m_levelJSON;
        }

        public int GetVillageType()
        {
            return this.m_villageType;
        }
    }
}
