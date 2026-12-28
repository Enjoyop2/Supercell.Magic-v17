namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Events that ended while the player was away still count for the part of the time they were active.</summary>
    public class LogicCalendarEventFastForwardHelper
    {
        private readonly LogicCalendar m_calendar;
        private readonly LogicArrayList<LogicCalendarEvent> m_events;
        private int m_fastForwardSeconds;

        public LogicCalendarEventFastForwardHelper(LogicCalendar calendar)
        {
            this.m_calendar = calendar;
            this.m_events = new LogicArrayList<LogicCalendarEvent>();
        }

        public void Destruct()
        {
            this.m_events.Clear();
            this.m_fastForwardSeconds = 0;
        }

        public void Save(LogicJSONObject jsonObject, int timestamp)
        {
            LogicArrayList<LogicCalendarEvent> activeEvents = this.m_calendar.GetActiveCalendarEvents();
            LogicJSONArray eventArray = new LogicJSONArray();

            for (int i = 0; i < activeEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = activeEvents[i];
                LogicArrayList<LogicDataSlot> trainingTimes = calendarEvent.GetCombatItemTrainingTimePercents();
                int secondsUntilEnd = calendarEvent.GetSecondsUntilEnd(timestamp);

                if (trainingTimes.Size() <= 0 && calendarEvent.GetTroopTrainingTimePercent() == 100 && calendarEvent.GetSpellBrewingTimePercent() == 100 &&
                    calendarEvent.GetHeroHealTimePercent() == 100 || secondsUntilEnd < 1)
                {
                    continue;
                }

                LogicJSONObject eventObject = new LogicJSONObject();

                eventObject.Put("id", new LogicJSONNumber(calendarEvent.GetId()));
                eventObject.Put("et", new LogicJSONNumber(secondsUntilEnd));

                if (trainingTimes.Size() > 0)
                {
                    LogicJSONArray trainingTimeArray = new LogicJSONArray();

                    for (int j = 0; j < trainingTimes.Size(); j++)
                    {
                        if (trainingTimes[j].GetData() != null)
                        {
                            LogicJSONArray slotArray = new LogicJSONArray();
                            slotArray.Add(new LogicJSONNumber(trainingTimes[j].GetData().GetGlobalID()));
                            slotArray.Add(new LogicJSONNumber(trainingTimes[j].GetCount()));
                            trainingTimeArray.Add(slotArray);
                        }
                    }

                    eventObject.Put("tt", trainingTimeArray);
                }

                LogicCalendarEventFastForwardHelper.SavePercent(eventObject, "tttp", calendarEvent.GetTroopTrainingTimePercent());
                LogicCalendarEventFastForwardHelper.SavePercent(eventObject, "sbtp", calendarEvent.GetSpellBrewingTimePercent());
                LogicCalendarEventFastForwardHelper.SavePercent(eventObject, "hhtp", calendarEvent.GetHeroHealTimePercent());
                eventArray.Add(eventObject);
            }

            if (eventArray.Size() > 0)
            {
                jsonObject.Put("eventFF", eventArray);
            }
        }

        private static void SavePercent(LogicJSONObject jsonObject, string key, int percent)
        {
            if (percent != 100)
            {
                jsonObject.Put(key, new LogicJSONNumber(percent));
            }
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_events.Clear();

            LogicJSONArray eventArray = jsonObject.GetJSONArray("eventFF");

            if (eventArray == null)
            {
                return;
            }

            for (int i = 0; i < eventArray.Size(); i++)
            {
                LogicJSONObject eventObject = eventArray.GetJSONObject(i);
                LogicJSONNumber idNumber = eventObject?.GetJSONNumber("id");
                LogicJSONNumber endTimeNumber = eventObject?.GetJSONNumber("et");

                if (idNumber == null || endTimeNumber == null || this.IsActive(idNumber.GetIntValue()))
                {
                    continue;
                }

                LogicCalendarEvent calendarEvent = new LogicCalendarEvent();

                calendarEvent.SetId(idNumber.GetIntValue());
                calendarEvent.SetEndTime(endTimeNumber.GetIntValue());
                calendarEvent.SetTroopTrainingTimePercent(LogicCalendarEventFastForwardHelper.LoadPercent(eventObject, "tttp"));
                calendarEvent.SetSpellBrewingTimePercent(LogicCalendarEventFastForwardHelper.LoadPercent(eventObject, "sbtp"));
                calendarEvent.SetHeroHealTimePercent(LogicCalendarEventFastForwardHelper.LoadPercent(eventObject, "hhtp"));

                LogicJSONArray trainingTimeArray = eventObject.GetJSONArray("tt");

                for (int j = 0; trainingTimeArray != null && j < trainingTimeArray.Size(); j++)
                {
                    LogicJSONArray slotArray = trainingTimeArray.GetJSONArray(j);
                    LogicData data = LogicDataTables.GetDataById(slotArray.GetJSONNumber(0)?.GetIntValue() ?? 0);
                    LogicJSONNumber percentNumber = slotArray.GetJSONNumber(1);

                    if (data != null && percentNumber != null)
                    {
                        calendarEvent.AddCombatItemTrainingTimePercent(data, percentNumber.GetIntValue());
                    }
                }

                this.m_events.Add(calendarEvent);
            }
        }

        private static int LoadPercent(LogicJSONObject jsonObject, string key)
        {
            LogicJSONNumber percentNumber = jsonObject.GetJSONNumber(key);
            return percentNumber != null ? percentNumber.GetIntValue() : 100;
        }

        private bool IsActive(int eventId)
        {
            LogicArrayList<LogicCalendarEvent> activeEvents = this.m_calendar.GetActiveCalendarEvents();

            for (int i = 0; i < activeEvents.Size(); i++)
            {
                if (activeEvents[i].GetId() == eventId)
                {
                    return true;
                }
            }

            return false;
        }

        public void ResetFastForwardSeconds()
        {
            this.m_fastForwardSeconds = 0;
        }

        public void FastForwardTime(int secs)
        {
            this.m_fastForwardSeconds += secs;
        }

        /// <summary>Seconds until the next of these events ends, or -1.</summary>
        public int GetMaxFastForwardTime()
        {
            int maxTime = -1;

            for (int i = 0; i < this.m_events.Size(); i++)
            {
                int secs = this.m_events[i].GetEndTime() - this.m_fastForwardSeconds;

                if (secs > 0)
                {
                    maxTime = maxTime < 0 ? secs : LogicMath.Min(maxTime, secs);
                }
            }

            return maxTime;
        }

        public int GetTrainingTime(LogicCombatItemData data, int upgradeLevel)
        {
            int normalTrainingTime = data.GetTrainingTime(upgradeLevel, this.m_calendar.GetLevel());
            int trainingTime = this.m_calendar.GetTrainingTime(data, upgradeLevel);

            for (int i = 0; i < this.m_events.Size(); i++)
            {
                if (this.m_events[i].GetEndTime() > this.m_fastForwardSeconds)
                {
                    trainingTime = LogicMath.Min(trainingTime, this.m_events[i].GetTrainingTime(data, normalTrainingTime));
                }
            }

            return trainingTime;
        }

        public int GetHeroHealTimePercent()
        {
            int percent = this.m_calendar.GetHeroHealTimePercent();

            for (int i = 0; i < this.m_events.Size(); i++)
            {
                if (this.m_events[i].GetEndTime() > this.m_fastForwardSeconds)
                {
                    percent = LogicMath.Min(percent, this.m_events[i].GetHeroHealTimePercent());
                }
            }

            return percent;
        }
    }
}
