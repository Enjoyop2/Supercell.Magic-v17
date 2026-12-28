namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>
    ///     v17.360.13 LogicSeasonalDefenseManager: the season that the home is in. A season comes with an event of the calendar. A
    ///     player with a town hall that is too low for it loses the platform instead.
    /// </summary>
    public class LogicSeasonalDefenseManager
    {
        private readonly LogicLevel m_level;

        private LogicAvatar m_avatar;
        private LogicCalendarEventSeasonalDefense m_event;
        private LogicSeasonalDefenseData m_seasonalDefenseData;

        private int m_endTime;
        private int m_eventId;
        private int m_ineligibleEventId;
        private int m_upgradeCount;

        public LogicSeasonalDefenseManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public int GetEventId()
        {
            return this.m_eventId;
        }

        public LogicSeasonalDefenseData GetSeasonalDefenseData()
        {
            return this.m_seasonalDefenseData;
        }

        public int GetUpgradeCount()
        {
            return this.m_upgradeCount;
        }

        public void UpgradeComplete()
        {
            this.m_upgradeCount += 1;
        }

        public void LoadingFinished(LogicAvatar avatar, int currentTime)
        {
            // v17.360.13 LogicSeasonalDefenseManager::loadingFinished (0x100E29AD0)
            this.m_avatar = avatar;

            if (this.m_level.GetValue920())
            {
                return;
            }

            if (this.m_eventId != 0)
            {
                this.m_event = this.FindSeasonById(this.m_eventId);

                if (this.m_event != null)
                {
                    this.m_endTime = this.m_event.GetEndTime();
                    this.m_seasonalDefenseData = LogicDataTables.GetSeasonalDefenseDataByName(this.m_event.GetConfig().GetSeasonName(), null);
                }

                if (this.m_endTime < currentTime)
                {
                    this.EndSeason();
                }
            }

            this.ProcessPossibleSeasonStart(true);
        }

        public void Tick()
        {
            // v17.360.13 LogicSeasonalDefenseManager::tick (0x100E29478)
            if (this.m_avatar != null && this.m_event != null && this.m_level.GetState() == 1 && !this.m_event.IsActiveForPlayer(this.GetCurrentTime(), this.m_level.GetTownHallLevel(0)))
            {
                this.EndSeason();
            }
        }

        private int GetCurrentTime()
        {
            return this.m_level.GetGameMode().GetCurrentTime();
        }

        private void EndSeason()
        {
            LogicArrayList<LogicComponent> components = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

            this.m_event = null;
            this.m_seasonalDefenseData = null;
            this.m_endTime = 0;
            this.m_eventId = 0;

            for (int i = 0; i < components.Size(); i++)
            {
                ((LogicSeasonalDefenseComponent) components[i]).EndSeason();
            }
        }

        /// <summary>Takes over the event of today when the home does not know it yet. A running game gets a command for it.</summary>
        private void ProcessPossibleSeasonStart(bool ignoreState)
        {
            // v17.360.13 LogicSeasonalDefenseManager::processPossibleSeasonStart (0x100E29554)
            LogicCalendarEventSeasonalDefense calendarEvent =
                (LogicCalendarEventSeasonalDefense) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventSeasonalDefense.EVENT_TYPE);

            if (this.m_avatar == null || calendarEvent == null)
            {
                return;
            }

            if (calendarEvent.IsActiveForPlayer(this.GetCurrentTime(), this.m_level.GetTownHallLevel(0)))
            {
                if (calendarEvent.GetId() != this.m_eventId && this.CanStartSeason(calendarEvent, ignoreState))
                {
                    this.StartSeason(calendarEvent);
                }
            }
            else if (calendarEvent.GetId() != this.m_ineligibleEventId && this.CanHandleIneligibleSeasonStarted(calendarEvent, ignoreState))
            {
                this.IneligibleSeasonStarted(calendarEvent);
            }
        }

        public LogicCalendarEventSeasonalDefense FindSeasonById(int id)
        {
            return this.m_level.GetCalendar().GetCalendarEventById(id) as LogicCalendarEventSeasonalDefense;
        }

        public bool CanStartSeason(LogicCalendarEventSeasonalDefense calendarEvent, bool ignoreState)
        {
            return (this.m_level.GetState() == 1 || ignoreState) && calendarEvent.IsActiveForPlayer(this.GetCurrentTime(), this.m_avatar.GetTownHallLevel());
        }

        public void StartSeason(LogicCalendarEventSeasonalDefense calendarEvent)
        {
            // v17.360.13 LogicSeasonalDefenseManager::startSeason (0x100E29864)
            LogicSeasonalDefenseData seasonalDefenseData = LogicDataTables.GetSeasonalDefenseDataByName(calendarEvent.GetConfig().GetSeasonName(), null);

            if (seasonalDefenseData == null)
            {
                return;
            }

            if (this.m_eventId != 0)
            {
                this.EndSeason();
            }

            this.m_event = calendarEvent;
            this.m_seasonalDefenseData = seasonalDefenseData;
            this.m_endTime = calendarEvent.GetEndTime();
            this.m_eventId = calendarEvent.GetId();

            if (this.m_ineligibleEventId == this.m_eventId)
            {
                this.m_ineligibleEventId = 0;
            }

            LogicArrayList<LogicComponent> components = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

            for (int i = 0; i < components.Size(); i++)
            {
                ((LogicSeasonalDefenseComponent) components[i]).StartSeason(seasonalDefenseData);
            }
        }

        public bool CanHandleIneligibleSeasonStarted(LogicCalendarEventSeasonalDefense calendarEvent, bool ignoreState)
        {
            return (this.m_level.GetState() == 1 || ignoreState) && !calendarEvent.IsActiveForPlayer(this.GetCurrentTime(), this.m_avatar.GetTownHallLevel());
        }

        /// <summary>A season began that the town hall of the player is too low for.</summary>
        public void IneligibleSeasonStarted(LogicCalendarEventSeasonalDefense calendarEvent)
        {
            // v17.360.13 LogicSeasonalDefenseManager::ineligibleSeasonStarted (0x100E299F4)
            if (this.m_eventId != 0)
            {
                this.EndSeason();
            }

            this.RemovePlatform();
            this.m_ineligibleEventId = calendarEvent.GetId();
        }

        private void RemovePlatform()
        {
            // v17.360.13 LogicSeasonalDefenseManager::removePlatform (0x100E29C48)
            LogicBuildingData platformData = LogicDataTables.GetSeasonalDefenseBuildingData();

            for (int i = this.m_level.GetUnplacedBuildingCountPerData(platformData); i > 0; i--)
            {
                this.m_level.UnplacedBuildingConsumed(platformData, 0);
            }

            LogicArrayList<LogicComponent> components = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

            for (int i = components.Size() - 1; i >= 0; i--)
            {
                LogicGameObject platform = components[i].GetParent();

                this.m_level.GetGameObjectManagerAt(0).RemoveGameObject(platform);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_seasonalDefenseData != null)
            {
                jsonObject.Put("season", new LogicJSONNumber(this.m_seasonalDefenseData.GetGlobalID()));
            }

            jsonObject.Put("endTime", new LogicJSONNumber(this.m_endTime));
            jsonObject.Put("eventId", new LogicJSONNumber(this.m_eventId));
            jsonObject.Put("ineligibleEventID", new LogicJSONNumber(this.m_ineligibleEventId));
            jsonObject.Put("upgradeCount", new LogicJSONNumber(this.m_upgradeCount));

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_seasonalDefenseData = (LogicSeasonalDefenseData) LogicJSONHelper.GetDataFromObject(jsonObject, "season", LogicDataType.SEASONAL_DEFENSE, null);
            this.m_endTime = LogicJSONHelper.GetInt(jsonObject, "endTime", 0);
            this.m_eventId = LogicJSONHelper.GetInt(jsonObject, "eventId", 0);
            this.m_ineligibleEventId = LogicJSONHelper.GetInt(jsonObject, "ineligibleEventID", 0);
            this.m_upgradeCount = LogicJSONHelper.GetInt(jsonObject, "upgradeCount", 0);
        }
    }
}
