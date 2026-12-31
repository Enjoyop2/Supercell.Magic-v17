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
        private int m_prestigeEarned;
        private bool m_seasonalDefenseRemoved;
        private bool m_seasonalDefenseRefunded;
        private bool m_seasonalDefenseReset;
        private bool m_seasonalDefenseTutorialFlaggedForReset;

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
            this.AwardPrestige();
        }

        // The v17 tables have no Sparky Stones.
        public void AwardPrestige()
        {
            if (this.m_level.GetState() == 1 && this.m_upgradeCount > this.m_prestigeEarned && LogicDataTables.GetSparkyStoneData() != null)
            {
                this.m_level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, LogicDataTables.GetSparkyStoneData(),
                    LogicDataTables.GetGlobals().GetCraftedDefenseUpgradeReward() * (this.m_upgradeCount - this.m_prestigeEarned));
                this.m_prestigeEarned = this.m_upgradeCount;
            }
        }

        public void LoadingFinished(LogicAvatar avatar, int currentTime)
        {
            this.m_avatar = avatar;

            if (this.m_level.IsLoadedFromSnapshot())
            {
                return;
            }

            if (this.m_eventId != 0)
            {
                this.m_event = this.FindSeasonById(this.m_eventId);

                if (this.m_event != null)
                {
                    this.m_endTime = this.m_event.GetEndTime();
                    this.m_seasonalDefenseData = this.m_event.GetConfig().GetSeason() ??
                                                 LogicDataTables.GetSeasonalDefenseDataByName(this.m_event.GetConfig().GetSeasonName(), null);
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
            if (this.m_avatar != null && this.m_event != null && this.m_level.GetState() == 1)
            {
                if (this.m_seasonalDefenseTutorialFlaggedForReset)
                {
                    this.m_level.GetMissionManager().DebugResetSeasonalDefenseTutorials();
                    this.m_seasonalDefenseTutorialFlaggedForReset = false;
                }

                if (!this.m_event.IsActiveForPlayer(this.GetCurrentTime(), this.m_level.GetTownHallLevel(0)))
                {
                    this.EndSeason();
                    this.m_level.GetGameListener()?.SeasonalDefenseSeasonEnded();
                }
            }
        }

        private int GetCurrentTime()
        {
            return this.m_level.GetGameMode().GetCurrentTime();
        }

        public void DebugResetSeason(bool removePlatform)
        {
            if (this.m_eventId != 0)
            {
                this.EndSeason();
                this.m_level.GetGameListener()?.SeasonalDefenseSeasonEnded();
            }
            if (removePlatform)
                this.RemovePlatform();
        }

        private void EndSeason()
        {
            this.m_seasonalDefenseReset = true;
            LogicArrayList<LogicComponent> components = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

            this.m_event = null;
            this.m_seasonalDefenseData = null;
            this.m_endTime = 0;
            this.m_eventId = 0;

            for (int i = 0; i < components.Size(); i++)
            {
                var component = (LogicSeasonalDefenseComponent) components[i];
                this.m_seasonalDefenseRefunded |= component.IsAnyArchetypeUpgrading();
                component.EndSeason();
            }
        }

        private void ProcessPossibleSeasonStart(bool ignoreState)
        {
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
            return (this.m_level.GetState() == 1 || ignoreState) && calendarEvent.IsActiveForPlayer(this.GetCurrentTime(), this.m_level.GetTownHallLevel(0));
        }

        public void StartSeason(LogicCalendarEventSeasonalDefense calendarEvent)
        {
            LogicSeasonalDefenseData seasonalDefenseData = calendarEvent.GetConfig().GetSeason() ??
                                                           LogicDataTables.GetSeasonalDefenseDataByName(calendarEvent.GetConfig().GetSeasonName(), null);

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

            this.m_seasonalDefenseTutorialFlaggedForReset = true;
        }

        public bool CanHandleIneligibleSeasonStarted(LogicCalendarEventSeasonalDefense calendarEvent, bool ignoreState)
        {
            return (this.m_level.GetState() == 1 || ignoreState) && !calendarEvent.IsActiveForPlayer(this.GetCurrentTime(), this.m_level.GetTownHallLevel(0));
        }

        public void IneligibleSeasonStarted(LogicCalendarEventSeasonalDefense calendarEvent)
        {
            if (this.m_eventId != 0)
            {
                this.EndSeason();
            }

            this.RemovePlatform();
            this.m_ineligibleEventId = calendarEvent.GetId();
        }

        private void RemovePlatform()
        {
            LogicBuildingData platformData = LogicDataTables.GetSeasonalDefenseBuildingData();

            for (int i = this.m_level.GetUnplacedBuildingCountPerData(platformData); i > 0; i--)
            {
                this.m_level.UnplacedBuildingConsumed(platformData, 0);
            }

            LogicArrayList<LogicComponent> components = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);
            int platformCount = components.Size();

            for (int i = platformCount - 1; i >= 0; i--)
            {
                LogicGameObject platform = components[i].GetParent();

                this.m_level.GetGameObjectManagerAt(0).RemoveGameObject(platform);
                this.m_seasonalDefenseRemoved = true;
            }

            if (platformCount > 0)
            {
                this.m_level.RefreshBuildingCounts();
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
            jsonObject.Put("prestigeEarned", new LogicJSONNumber(this.m_prestigeEarned));
            jsonObject.Put("seasonalDefenseRemoved", new LogicJSONBoolean(this.m_seasonalDefenseRemoved));
            jsonObject.Put("seasonalDefenseRefunded", new LogicJSONBoolean(this.m_seasonalDefenseRefunded));
            jsonObject.Put("seasonalDefenseReset", new LogicJSONBoolean(this.m_seasonalDefenseReset));
            jsonObject.Put("m_seasonalDefenseTutorialFlaggedForReset", new LogicJSONBoolean(this.m_seasonalDefenseTutorialFlaggedForReset));

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_seasonalDefenseData = (LogicSeasonalDefenseData) LogicJSONHelper.GetDataFromObject(jsonObject, "season", LogicDataType.SEASONAL_DEFENSE, null);
            this.m_endTime = LogicJSONHelper.GetInt(jsonObject, "endTime", 0);
            this.m_eventId = LogicJSONHelper.GetInt(jsonObject, "eventId", 0);
            this.m_ineligibleEventId = LogicJSONHelper.GetInt(jsonObject, "ineligibleEventID", 0);
            this.m_upgradeCount = LogicJSONHelper.GetInt(jsonObject, "upgradeCount", 0);
            this.m_prestigeEarned = LogicJSONHelper.GetInt(jsonObject, "prestigeEarned", 0);
            this.m_seasonalDefenseRemoved = LogicJSONHelper.GetBool(jsonObject, "seasonalDefenseRemoved");
            this.m_seasonalDefenseRefunded = LogicJSONHelper.GetBool(jsonObject, "seasonalDefenseRefunded");
            this.m_seasonalDefenseReset = LogicJSONHelper.GetBool(jsonObject, "seasonalDefenseReset");
            this.m_seasonalDefenseTutorialFlaggedForReset = LogicJSONHelper.GetBool(jsonObject, "m_seasonalDefenseTutorialFlaggedForReset");

            if (this.m_eventId != 0 && this.m_seasonalDefenseData == null)
            {
                this.m_event = null;
                this.m_endTime = 0;
                this.m_eventId = 0;
            }
        }

        internal bool HasReset() => this.m_seasonalDefenseRemoved;
        internal bool HasResetNotification() => this.m_seasonalDefenseReset;
        internal void DismissReset(bool full)
        {
            if (full)
                this.m_seasonalDefenseRemoved = false;
            this.m_seasonalDefenseRefunded = false;
            this.m_seasonalDefenseReset = false;
        }
    }
}
