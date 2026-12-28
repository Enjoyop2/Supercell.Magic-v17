namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicDailyLoginManager: the rewards for coming back every day.</summary>
    public class LogicDailyLoginManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicDataSlot> m_dailyRewards = new LogicArrayList<LogicDataSlot>();

        private LogicJSONObject m_loadedObject;

        private int m_activeEventId = -1;
        private int m_activeVariantId = -1;
        private int m_startTime = -1;
        private int m_lastCollectTime = -1;
        private int m_lastCollectedRewardIndex = -1;
        private int m_minHoursToCollect = -1;
        private int m_maxHoursToCollect = -1;
        internal bool m_value64;
        private int m_value68;

        public LogicDailyLoginManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            if (this.m_level.GetState() != 1)
            {
                this.m_loadedObject = jsonObject;
            }

            LogicJSONArray dailyRewardArray = jsonObject.GetJSONArray("dailyRewards");

            for (int i = 0; dailyRewardArray != null && i < dailyRewardArray.Size(); i++)
            {
                LogicJSONObject dailyRewardObject = dailyRewardArray.GetJSONObject(i);
                LogicData reward = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(dailyRewardObject, "reward", 0));

                if (reward != null)
                {
                    this.m_dailyRewards.Add(new LogicDataSlot(reward, LogicJSONHelper.GetInt(dailyRewardObject, "amount", 0)));
                }
            }

            this.m_activeEventId = LogicJSONHelper.GetInt(jsonObject, "activeEventId", -1);
            this.m_activeVariantId = LogicJSONHelper.GetInt(jsonObject, "activeVariantId", -1);
            this.m_startTime = LogicJSONHelper.GetInt(jsonObject, "startTime", -1);
            this.m_lastCollectTime = LogicJSONHelper.GetInt(jsonObject, "lastCollectTime", -1);
            this.m_lastCollectedRewardIndex = LogicJSONHelper.GetInt(jsonObject, "lastCollectedRewardIndex", -1);
            this.m_minHoursToCollect = LogicJSONHelper.GetInt(jsonObject, "minHoursToCollect", -1);
            this.m_maxHoursToCollect = LogicJSONHelper.GetInt(jsonObject, "maxHoursToCollect", -1);
        }

        public LogicJSONObject Save()
        {
            if (this.m_loadedObject != null)
            {
                return this.m_loadedObject;
            }

            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_activeEventId != -1)
            {
                LogicJSONArray dailyRewardArray = new LogicJSONArray(this.m_dailyRewards.Size());

                for (int i = 0; i < this.m_dailyRewards.Size(); i++)
                {
                    LogicJSONObject dailyRewardObject = new LogicJSONObject();
                    LogicJSONHelper.SetLogicData(dailyRewardObject, "reward", this.m_dailyRewards[i].GetData());
                    dailyRewardObject.Put("amount", new LogicJSONNumber(this.m_dailyRewards[i].GetCount()));
                    dailyRewardArray.Add(dailyRewardObject);
                }

                jsonObject.Put("dailyRewards", dailyRewardArray);
                jsonObject.Put("activeEventId", new LogicJSONNumber(this.m_activeEventId));
                jsonObject.Put("activeVariantId", new LogicJSONNumber(this.m_activeVariantId));
                jsonObject.Put("startTime", new LogicJSONNumber(this.m_startTime));
                jsonObject.Put("lastCollectTime", new LogicJSONNumber(this.m_lastCollectTime));
                jsonObject.Put("lastCollectedRewardIndex", new LogicJSONNumber(this.m_lastCollectedRewardIndex));
                jsonObject.Put("minHoursToCollect", new LogicJSONNumber(this.m_minHoursToCollect));
                jsonObject.Put("maxHoursToCollect", new LogicJSONNumber(this.m_maxHoursToCollect));
            }

            return jsonObject;
        }

        /// <summary>Ends the event when all rewards are taken or the player stayed away too long, and looks for a new one.</summary>
        public void LoadingFinished()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            if (this.m_value68 == 0 && this.m_activeEventId != -1 && this.m_startTime != -1)
            {
                if (this.m_lastCollectedRewardIndex + 1 >= this.m_dailyRewards.Size())
                {
                    this.RemoveOngoingEvent(1);
                }
                else
                {
                    int lastTime = this.m_lastCollectTime != -1 ? this.m_lastCollectTime : this.m_startTime;
                    if (lastTime + 3600 * this.m_maxHoursToCollect >= this.m_level.GetGameMode().GetCurrentTime())
                    {
                        this.m_value64 = true;
                        return;
                    }

                    this.RemoveOngoingEvent(2);
                }
            }

            this.StartNewEventFromChronos(false);
        }

        /// <param name="reengagement">Only an event for returning players, or only one for everybody.</param>
        public bool StartNewEventFromChronos(bool reengagement)
        {
            LogicArrayList<LogicCalendarEvent> calendarEvents = this.m_level.GetGameMode().GetCalendar().GetActiveCalendarEvents();
            LogicCalendarEventDailyLogin newEvent = null;

            for (int i = 0, highestPriority = -1; i < calendarEvents.Size(); i++)
            {
                if (calendarEvents[i] is LogicCalendarEventDailyLogin calendarEvent && calendarEvent.IsReengagement() == reengagement &&
                    calendarEvent.GetPriority() > highestPriority)
                {
                    highestPriority = calendarEvent.GetPriority();
                    newEvent = calendarEvent;
                }
            }

            if (newEvent == null)
            {
                this.m_value64 = false;
                return false;
            }

            this.m_dailyRewards.Clear();
            this.m_startTime = this.m_level.GetGameMode().GetCurrentTime();
            this.m_activeEventId = newEvent.GetId();
            this.m_activeVariantId = newEvent.GetVariantId();

            for (int i = 0; i < newEvent.GetDailyRewards().Size(); i++)
            {
                this.m_dailyRewards.Add(newEvent.GetDailyRewards()[i].Clone());
            }

            this.m_lastCollectTime = -1;
            this.m_lastCollectedRewardIndex = -1;
            this.m_minHoursToCollect = newEvent.GetMinHoursToCollect();
            this.m_maxHoursToCollect = newEvent.GetMaxHoursToCollect();
            this.m_value68 = 0;
            this.m_value64 = true;

            return true;
        }

        public void RemoveOngoingEvent(int reason)
        {
            this.m_value68 = reason;
            this.m_value64 = false;
        }

        public void CreateDebugEvent()
        {
            this.RemoveOngoingEvent(0);
            this.m_activeEventId = 0;
            this.m_startTime = this.m_level.GetGameMode().GetCurrentTime();
            this.m_lastCollectTime = -1;
            this.m_lastCollectedRewardIndex = -1;
            this.m_minHoursToCollect = 18;
            this.m_maxHoursToCollect = 168;

            // LogicDailyLoginManager::createDebugEvent appends to the existing rewards.
            LogicBoosterData booster = LogicDataTables.GetMaxArmyBoosterData();
            for (int i = 0; i < 7; i++)
                this.m_dailyRewards.Add(new LogicDataSlot(booster, i == 2 ? 2 : 1));

            this.m_value64 = true;
        }

        public int GetLastCollectedRewardIndex()
        {
            return this.m_lastCollectedRewardIndex;
        }

        public bool CollectReward(int index)
        {
            if (index != this.m_lastCollectedRewardIndex + 1 || index >= this.m_dailyRewards.Size())
            {
                return false;
            }

            int currentTime = this.m_level.GetGameMode().GetCurrentTime();

            if (this.m_lastCollectTime != -1 && this.m_lastCollectTime + 3600 * this.m_minHoursToCollect > currentTime)
            {
                return false;
            }

            // The day counts as collected even when the player cannot take the reward.
            this.m_lastCollectedRewardIndex = index;
            this.m_lastCollectTime = currentTime;

            Reward reward = new Reward(this.m_dailyRewards[index].GetData(), this.m_dailyRewards[index].GetCount(), true, false, 19);

            if (!RewardHelper.CanTakeReward(this.m_level, reward))
            {
                return false;
            }

            RewardHelper.TakeReward(this.m_level, reward, this.m_activeEventId, 0, 10);

            return true;
        }
    }
}
