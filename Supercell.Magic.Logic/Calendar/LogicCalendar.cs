namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Offer;

    public class LogicCalendar
    {
        private LogicLevel m_level;

        private int m_activeTimestamp;
        private int m_eventSeenTime;
        internal bool m_enableAllData;

        private readonly LogicCalendarEventFastForwardHelper m_fastForwardHelper;
        private readonly LogicArrayList<int> m_startedEvents;
        private readonly LogicArrayList<LogicCalendarEvent> m_calendarEvents;
        private LogicArrayList<LogicCalendarEvent> m_activeCalendarEvents;

        public LogicCalendar()
        {
            this.m_activeTimestamp = -1;
            this.m_startedEvents = new LogicArrayList<int>();
            this.m_calendarEvents = new LogicArrayList<LogicCalendarEvent>();
            this.m_activeCalendarEvents = new LogicArrayList<LogicCalendarEvent>();
            this.m_fastForwardHelper = new LogicCalendarEventFastForwardHelper(this);
        }

        // Later active events take precedence.
        public LogicWorkerConf GetWorkerConf()
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                var worker = this.m_activeCalendarEvents[i].GetWorkerConf();
                if (worker != null)
                    return worker;
            }
            return null;
        }

        public LogicGameObjectSign GetGameObjectSign(LogicGameObjectData data)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                var sign = this.m_activeCalendarEvents[i].GetGameObjectSign(data);
                if (sign != null)
                    return sign;
            }
            return null;
        }

        public LogicLevel GetLevel()
        {
            return this.m_level;
        }

        public void SetLevel(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Destruct()
        {
            this.m_level = null;
            this.m_fastForwardHelper.Destruct();
            this.DestructCalendarEvents();

            if (this.m_activeCalendarEvents != null)
            {
                this.m_activeCalendarEvents.Destruct();
                this.m_activeCalendarEvents = null;
            }
        }

        public void DestructCalendarEvents()
        {
            if (this.m_calendarEvents != null)
            {
                while (this.m_calendarEvents.Size() > 0)
                {
                    this.m_calendarEvents[0].Destruct();
                    this.m_calendarEvents.Remove(0);
                }
            }
        }

        public void GetChecksum(ChecksumHelper checksum)
        {
            checksum.StartObject("LogicCalendar");
            checksum.StartArray("m_pActiveCalendarEvents");

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = this.m_activeCalendarEvents[i];

                checksum.StartObject("LogicCalendarEvent");
                checksum.WriteValue("id", calendarEvent.GetId());
                checksum.WriteValue("version", calendarEvent.GetVersion());
                checksum.EndObject();
            }

            checksum.EndArray();
            checksum.WriteValue("m_activeTimestamp", this.m_activeTimestamp);
            checksum.EndObject();
        }

        public void Load(string json, int activeTimestamp)
        {
            this.DestructCalendarEvents();
            this.m_activeCalendarEvents.Clear();
            this.ParseEventsJson(json);
            this.Update(activeTimestamp, null, null);
        }

        public void UpdateEvents(string json)
        {
            // Managers still own the previous events.
            this.m_calendarEvents.Clear();
            this.m_activeCalendarEvents.Clear();
            this.ParseEventsJson(json);
            this.m_activeCalendarEvents = this.GetActiveCalendarEvents(this.m_activeTimestamp, this.m_activeTimestamp);

            if (this.m_level != null && this.m_level.GetHomeOwnerAvatar() != null)
            {
                this.RefreshStoredActiveEvents(this.m_level.GetHomeOwnerAvatar(), this.m_level);
            }
        }

        private void ParseEventsJson(string json)
        {
            Debugger.DoAssert(json != null, "Event json NULL");

            if (json.Length > 0)
            {
                LogicJSONObject jsonObject = (LogicJSONObject) LogicJSONParser.Parse(json);

                if (jsonObject == null)
                {
                    Debugger.Error("Events json malformed!");
                    return;
                }

                LogicJSONArray eventArray = jsonObject.GetJSONArray("events");

                for (int i = 0; eventArray != null && i < eventArray.Size(); i++)
                {
                    LogicJSONObject calendarObject = eventArray.GetJSONObject(i);

                    if (calendarObject == null)
                    {
                        Debugger.Error("Events json malformed!");
                    }

                    LogicCalendarEvent calendarEvent = LogicCalendarEventFactory.LoadFromJSON(calendarObject, null);

                    if (calendarEvent != null)
                    {
                        this.m_calendarEvents.Add(calendarEvent);
                    }
                }
            }
        }

        public LogicJSONObject Save()
        {
            Debugger.DoAssert(this.m_calendarEvents != null, "Cannot create events, array is NULL.");

            return LogicCalendar.CreateJsonObject(this.m_calendarEvents);
        }

        public static LogicJSONObject CreateJsonObject(LogicArrayList<LogicCalendarEvent> events)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            LogicJSONArray eventArray = new LogicJSONArray(events.Size());
            for (int i = 0; i < events.Size(); i++)
            {
                eventArray.Add(events[i].Save());
            }

            jsonObject.Put("events", eventArray);

            return jsonObject;
        }

        public void LoadProgress(LogicJSONObject jsonObject)
        {
            this.m_startedEvents.Clear();

            LogicJSONArray eventArray = jsonObject.GetJSONArray("events");

            if (eventArray != null)
            {
                for (int i = 0; i < eventArray.Size(); i++)
                {
                    this.m_startedEvents.Add(eventArray.GetJSONNumber(i).GetIntValue());
                }
            }

            LogicJSONNumber endSessionNumber = jsonObject.GetJSONNumber("es");

            if (endSessionNumber != null)
            {
                this.m_eventSeenTime = endSessionNumber.GetIntValue();
            }
        }

        public void SaveProgress(LogicJSONObject jsonObject)
        {
            if (this.m_startedEvents.Size() > 0)
            {
                LogicJSONArray eventArray = new LogicJSONArray();

                for (int i = 0; i < this.m_startedEvents.Size(); i++)
                {
                    eventArray.Add(new LogicJSONNumber(this.m_startedEvents[i]));
                }

                jsonObject.Put("events", eventArray);
            }

            jsonObject.Put("es", new LogicJSONNumber(this.m_eventSeenTime));
        }

        public int GetLastSeenTime()
        {
            return this.m_eventSeenTime;
        }

        public void SetLastSeenTime(int timestamp)
        {
            this.m_eventSeenTime = timestamp;
        }

        public void Update(int activeTimestamp, LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            Debugger.DoAssert(activeTimestamp != -1, "You must set a valid time for calendar.");

            if (this.m_activeTimestamp != activeTimestamp)
            {
                this.m_activeTimestamp = activeTimestamp;

                if (this.HasNewActiveCalendarEvents(this.m_activeCalendarEvents, activeTimestamp))
                {
                    this.m_activeCalendarEvents = this.GetActiveCalendarEvents(activeTimestamp, activeTimestamp);

                    if (homeOwnerAvatar != null && level != null)
                    {
                        this.RefreshStoredActiveEvents(homeOwnerAvatar, level);
                    }
                }
            }
        }

        public void RemoveCalendarEvent(int id)
        {
            LogicCalendarEvent calendarEvent = this.GetCalendarEventById(id);

            if (calendarEvent != null)
            {
                this.m_calendarEvents.Remove(this.m_calendarEvents.IndexOf(calendarEvent));
                this.m_activeCalendarEvents = this.GetActiveCalendarEvents(this.m_activeTimestamp, this.m_activeTimestamp);

                if (this.m_level != null && this.m_level.GetHomeOwnerAvatar() != null)
                {
                    this.RefreshStoredActiveEvents(this.m_level.GetHomeOwnerAvatar(), this.m_level);
                }
            }
        }

        public void LoadingFinished(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            this.RefreshStoredActiveEvents(homeOwnerAvatar, level);
        }

        private void RefreshStoredActiveEvents(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar is LogicClientAvatar owner)
            {
                var crafting = this.GetFirstActiveCalendarEventOfType(LogicCalendarEventCrafting.EVENT_TYPE) as LogicCalendarEventCrafting;
                level.SetCraftingManager(crafting?.CreateManager(owner));
            }

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = this.m_activeCalendarEvents[i];

                if (this.m_startedEvents.IndexOf(calendarEvent.GetId()) == -1)
                {
                    calendarEvent.EventStarted(homeOwnerAvatar, level);
                    level.GetGameListener()?.CalendarEventStarted(calendarEvent);
                }

                calendarEvent.EventRefreshed(homeOwnerAvatar, level);
            }

            this.m_startedEvents.Clear();

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                this.m_startedEvents.Add(this.m_activeCalendarEvents[i].GetId());
            }
        }

        public LogicCalendarEventFastForwardHelper GetFastForwardHelper()
        {
            return this.m_fastForwardHelper;
        }

        public LogicArrayList<LogicCalendarEvent> GetCalendarEvents()
        {
            return this.m_calendarEvents;
        }

        public LogicArrayList<LogicCalendarEvent> GetActiveCalendarEvents()
        {
            return this.m_activeCalendarEvents;
        }

        public LogicArrayList<LogicCalendarEvent> GetActiveCalendarEvents(int minTimestamp, int maxTimestamp)
        {
            LogicArrayList<LogicCalendarEvent> activeCalendarEvents = new LogicArrayList<LogicCalendarEvent>();

            for (int i = 0; i < this.m_calendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = this.m_calendarEvents[i];

                if (calendarEvent.GetStartTime() <= maxTimestamp && calendarEvent.GetEndTime() > minTimestamp)
                {
                    activeCalendarEvents.Add(calendarEvent);
                }
            }

            return activeCalendarEvents;
        }

        public LogicArrayList<LogicCalendarEvent> GetActiveCalendarEventsForReplay()
        {
            LogicArrayList<LogicCalendarEvent> events = new LogicArrayList<LogicCalendarEvent>();

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = this.m_activeCalendarEvents[i];

                if (calendarEvent.IsNeededForReplay() &&
                    (calendarEvent.GetCalendarEventType() != LogicCalendarEventSpecialBuilding.EVENT_TYPE || this.m_level.GetAllowSpecialBuildings()))
                {
                    events.Add(calendarEvent);
                }
            }

            return events;
        }

        public LogicCalendarEventTaskNpcChallenge GetNpcChallengeByConsumable(LogicConsumableData data)
        {
            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                if (this.m_activeCalendarEvents[i] is LogicCalendarEventTaskNpcChallenge calendarEvent && calendarEvent.GetRequiredConsumable() == data)
                {
                    return calendarEvent;
                }
            }

            return null;
        }

        public LogicCalendarEvent GetCalendarEventById(int id)
        {
            for (int i = 0; i < this.m_calendarEvents.Size(); i++)
            {
                if (this.m_calendarEvents[i].GetId() == id)
                {
                    return this.m_calendarEvents[i];
                }
            }

            return null;
        }

        public LogicCalendarEventGenericTest GetActiveTestForKey(string key)
        {
            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
                if (this.m_activeCalendarEvents[i] is LogicCalendarEventGenericTest test && test.GetKey() == key)
                    return test;

            return null;
        }

        public LogicCalendarEvent GetFirstActiveCalendarEventOfType(int type)
        {
            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                if (this.m_activeCalendarEvents[i].GetCalendarEventType() == type)
                {
                    return this.m_activeCalendarEvents[i];
                }
            }

            return null;
        }

        public LogicArrayList<LogicSpecialObstacleSpawnData> GetSpecialObstacles(int villageType)
        {
            LogicArrayList<LogicSpecialObstacleSpawnData> spawnDatas = null;

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                if (this.m_activeCalendarEvents[i] is LogicCalendarEventSpecialObstacle specialObstacleEvent && specialObstacleEvent.GetObstacles().Size() > 0)
                {
                    LogicArrayList<LogicSpecialObstacleSpawnData> obstacles = specialObstacleEvent.GetObstacles();

                    spawnDatas ??= new LogicArrayList<LogicSpecialObstacleSpawnData>();

                    for (int j = 0; j < obstacles.Size(); j++)
                    {
                        int obstacleVillageType = obstacles[j].GetObstacle().GetVillageType();

                        if (obstacleVillageType == villageType || obstacleVillageType == -1)
                        {
                            spawnDatas.Add(obstacles[j]);
                        }
                    }
                }
            }

            return spawnDatas;
        }

        public LogicCalendarEvent GetFirstVisibleCalendarEventOfType(int type)
        {
            int timestamp = this.m_level.GetGameMode().GetCurrentTime();

            for (int i = 0; i < this.m_calendarEvents.Size(); i++)
            {
                if (this.m_calendarEvents[i].GetCalendarEventType() == type && this.m_calendarEvents[i].IsVisible(timestamp, false))
                {
                    return this.m_calendarEvents[i];
                }
            }

            return null;
        }

        public bool GetActiveCalendarEventsOfType(int type, LogicArrayList<LogicCalendarEvent> events)
        {
            bool found = false;

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                if (this.m_activeCalendarEvents[i].GetCalendarEventType() == type)
                {
                    events.Add(this.m_activeCalendarEvents[i]);
                    found = true;
                }
            }

            return found;
        }

        // Includes the last second, unlike GetActiveCalendarEvents.
        private bool HasNewActiveCalendarEvents(LogicArrayList<LogicCalendarEvent> currentActiveCalendarEvents, int timestamp)
        {
            int activeCount = 0;

            for (int i = 0; i < this.m_calendarEvents.Size(); i++)
            {
                if (this.m_calendarEvents[i].IsActive(timestamp))
                {
                    if (activeCount < currentActiveCalendarEvents.Size() && !this.m_calendarEvents[i].IsEqual(currentActiveCalendarEvents[activeCount]))
                    {
                        return true;
                    }

                    ++activeCount;
                }
            }

            return activeCount != currentActiveCalendarEvents.Size();
        }

        public LogicCalendarUseTroop GetUseTroopEvents(LogicCombatItemData data)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                LogicArrayList<LogicCalendarUseTroop> arrayList = this.m_activeCalendarEvents[i].GetUseTroops();

                for (int j = 0; j < arrayList.Size(); j++)
                {
                    if (arrayList[j].GetData() == data)
                    {
                        return arrayList[j];
                    }
                }
            }

            return null;
        }

        public LogicSpawnUnitFromBuildingConf GetSpawnUnitFromBuildingConf(LogicBuilding building)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                LogicCalendarEvent calendarEvent = this.m_activeCalendarEvents[i];

                if (calendarEvent.GetCalendarEventType() != LogicCalendarEventSpecialBuilding.EVENT_TYPE || this.m_level.GetAllowSpecialBuildings())
                {
                    LogicSpawnUnitFromBuildingConf spawnUnitFromBuildingConf = calendarEvent.GetSpawnUnitFromBuildingConf(building);

                    if (spawnUnitFromBuildingConf != null)
                    {
                        return spawnUnitFromBuildingConf;
                    }
                }
            }

            return null;
        }

        public int GetBuildingBoostCost(LogicBuildingData data, int upgLevel)
        {
            int buildingBoostCost = data.GetBoostCost(upgLevel);

            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                int cost = this.m_activeCalendarEvents[i].GetBuildingBoostCost(data, upgLevel);

                if (cost <= buildingBoostCost)
                {
                    buildingBoostCost = cost;
                }
            }

            return buildingBoostCost;
        }

        public LogicDiscountConf GetGameObjectDiscountConf(LogicGameObjectData data, int upgLevel)
        {
            return this.GetLeadingGameObjectDiscountEvent()?.GetGameObjectDiscountConfig(data, upgLevel);
        }

        public LogicForgeDiscountConf GetForgeDiscountConf(int tier)
        {
            return this.GetLeadingGameObjectDiscountEvent()?.GetForgeDiscountConf(tier);
        }

        // Only one discount event counts at a time.
        private LogicCalendarEventGameObjectDiscount GetLeadingGameObjectDiscountEvent()
        {
            LogicCalendarEventGameObjectDiscount leading = null;

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                if (this.m_activeCalendarEvents[i].GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_GAME_OBJECT_DISCOUNT)
                {
                    LogicCalendarEventGameObjectDiscount calendarEvent = (LogicCalendarEventGameObjectDiscount) this.m_activeCalendarEvents[i];

                    if (leading == null || calendarEvent.GetDiscountPriority() > leading.GetDiscountPriority() ||
                        calendarEvent.GetDiscountPriority() == leading.GetDiscountPriority() && calendarEvent.GetId() > leading.GetId())
                    {
                        leading = calendarEvent;
                    }
                }
            }

            return leading;
        }

        public int GetUnitProductionBoostCost()
        {
            int unitProductionBoostCost = LogicDataTables.GetGlobals().GetNewTrainingBoostBarracksCost();

            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                LogicCalendarEvent calendarEvent = this.m_activeCalendarEvents[i];

                if (calendarEvent.GetNewTrainingBoostBarracksCost() <= unitProductionBoostCost)
                {
                    unitProductionBoostCost = calendarEvent.GetNewTrainingBoostBarracksCost();
                }
            }

            return unitProductionBoostCost;
        }

        public int GetSpellProductionBoostCost()
        {
            int spellProductionBoostCost = LogicDataTables.GetGlobals().GetNewTrainingBoostLaboratoryCost();

            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                LogicCalendarEvent calendarEvent = this.m_activeCalendarEvents[i];

                if (calendarEvent.GetNewTrainingBoostSpellCost() <= spellProductionBoostCost)
                {
                    spellProductionBoostCost = calendarEvent.GetNewTrainingBoostSpellCost();
                }
            }

            return spellProductionBoostCost;
        }

        public int GetTrainingTime(LogicCombatItemData data, int upgradeLevel)
        {
            int normalTrainingTime = data.GetTrainingTime(upgradeLevel, this.m_level);
            int trainingTime = normalTrainingTime;

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                trainingTime = LogicMath.Min(trainingTime, this.m_activeCalendarEvents[i].GetTrainingTime(data, normalTrainingTime));
            }

            return trainingTime;
        }

        public int GetHeroHealTimePercent()
        {
            int percent = 100 - this.m_level.GetPlayerAvatar().GetTroopTrainingBoostPct();

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                percent = LogicMath.Min(percent, this.m_activeCalendarEvents[i].GetHeroHealTimePercent());
            }

            return percent;
        }

        public int GetLabResearchTimeDiscount()
        {
            int discount = 0;

            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                discount = LogicGamePlayUtil.CompoundDiscount(discount, this.m_activeCalendarEvents[i].GetLabResearchTimeDiscount());
            }

            return discount;
        }

        public int GetBuilderUpgradeTimeDiscount()
        {
            int discount = 0;

            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                discount = LogicGamePlayUtil.CompoundDiscount(discount, this.m_activeCalendarEvents[i].GetBuilderUpgradeTimeDiscount());
            }

            return discount;
        }

        public int GetBuildingCost(LogicBuildingData data, int upgLevel)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                int cost = this.m_activeCalendarEvents[i].GetBuildingCost(data, this.m_level);

                if (cost >= 1)
                {
                    return cost;
                }
            }

            return data.GetBuildCost(upgLevel, this.m_level);
        }

        public LogicResourceData GetBuildingResource(LogicBuildingData data, int upgLevel)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                LogicResourceData resourceData = this.m_activeCalendarEvents[i].GetBuildingResource(data, this.m_level);

                if (resourceData != null)
                {
                    return resourceData;
                }
            }

            return data.GetBuildResource(upgLevel);
        }

        public int GetStarBonusMultiplier(LogicClientAvatar avatar)
        {
            int multiplier = LogicMath.Max(1, avatar.GetStarBonusMultiplier());

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                multiplier = LogicMath.Max(multiplier, this.m_activeCalendarEvents[i].GetStarBonusMultiplier());
            }

            return multiplier;
        }

        public int GetBuilderBaseStarBonusMultiplier()
        {
            int multiplier = 1;

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                multiplier = LogicMath.Max(multiplier, this.m_activeCalendarEvents[i].GetBuilderBaseStarBonusMultiplier());
            }

            return multiplier;
        }

        public bool IsCombatItemLockedByCalendarEvent(LogicCombatItemData data, LogicLevel level)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                if (this.m_activeCalendarEvents[i].IsCombatItemLockedByCalendarEvent(data, level))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsFreeSuperLicenceGrantedForCombatItem(LogicCombatItemData data, LogicLevel level)
        {
            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                if (this.m_activeCalendarEvents[i].IsFreeSuperLicenceGrantedForCombatItem(data, level))
                {
                    return true;
                }
            }

            return false;
        }

        public int GetFreeSuperLicenceGrantedForCombatItemEndTime(LogicCombatItemData data, LogicLevel level)
        {
            int endTime = 0;

            for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
            {
                endTime = LogicMath.Max(endTime, this.m_activeCalendarEvents[i].GetFreeSuperLicenceGrantedForCombatItemEndTime(data, level));
            }

            return endTime;
        }

        public void GetBonusMultiplayerTroops(LogicArrayList<LogicCalendarBonusMultiplayerTroop> troops, int townHallLevel)
        {
            troops.Clear();

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                LogicArrayList<LogicCalendarBonusMultiplayerTroop> eventTroops = this.m_activeCalendarEvents[i].GetBonusMultiplayerTroops();

                for (int j = 0; j < eventTroops.Size(); j++)
                {
                    if (eventTroops[j].GetMinTownHallLevel() <= townHallLevel && eventTroops[j].GetMaxTownHallLevel() >= townHallLevel)
                    {
                        troops.Add(eventTroops[j]);
                    }
                }
            }
        }

        public bool IsFreeVillageBackground(LogicVillageBackgroundData data)
        {
            if (data.IsFreeBackground())
            {
                return true;
            }

            for (int i = 0; i < this.m_activeCalendarEvents.Size(); i++)
            {
                if (this.m_activeCalendarEvents[i] is LogicCalendarEventVillageBackground calendarEvent && calendarEvent.GetVillageBackground() == data)
                {
                    return calendarEvent.IsFree();
                }
            }

            return false;
        }

        public bool IsProductionEnabled(LogicCombatItemData data)
        {
            if (this.IsEnabled(data))
            {
                return data.IsProductionEnabled();
            }

            return false;
        }

        public bool IsEnabled(LogicData data, LogicClientAvatar avatar = null)
        {
            if (data.IsEnableByCalendar() && !this.m_enableAllData)
            {
                for (int i = this.m_activeCalendarEvents.Size() - 1; i >= 0; i--)
                {
                    if (this.m_activeCalendarEvents[i].IsEnabled(data, avatar, this.m_level))
                    {
                        return true;
                    }
                }

                return false;
            }

            return true;
        }

        public static int GetDuelLootLimitCooldownInMinutes(LogicCalendar instance, LogicConfiguration configuration)
        {
            if (instance == null)
            {
                Debugger.Warning("LogicCalender is NULL for getDuelLootLimitCooldownInMinutes call");

                if (configuration != null)
                {
                    return configuration.GetDuelLootLimitCooldownInMinutes();
                }

                return 1320;
            }

            int cost = -1;

            for (int i = 0; i < instance.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = instance.m_activeCalendarEvents[i];

                if (calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT)
                {
                    LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent) calendarEvent;

                    if (cost == -1 || duelLootLimitCalendarEvent.GetDuelLootLimitCooldownInMinutes() <= cost)
                    {
                        cost = duelLootLimitCalendarEvent.GetDuelLootLimitCooldownInMinutes();
                    }
                }
            }

            if (cost == -1)
            {
                if (configuration != null)
                {
                    return configuration.GetDuelLootLimitCooldownInMinutes();
                }

                return 1320;
            }

            return cost;
        }

        public static int GetDuelBonusMaxDiamondCostPercent(LogicCalendar instance, LogicConfiguration configuration)
        {
            if (instance == null)
            {
                Debugger.Warning("LogicCalender is NULL for getDuelBonusMaxDiamondCostPercent call");

                if (configuration != null)
                {
                    return configuration.GetDuelBonusMaxDiamondCostPercent();
                }

                return 100;
            }

            int percent = -1;

            for (int i = 0; i < instance.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = instance.m_activeCalendarEvents[i];

                if (calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT)
                {
                    LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent) calendarEvent;

                    if (percent == -1 || duelLootLimitCalendarEvent.GetDuelBonusMaxDiamondCostPercent() <= percent)
                    {
                        percent = duelLootLimitCalendarEvent.GetDuelBonusMaxDiamondCostPercent();
                    }
                }
            }

            if (percent == -1)
            {
                if (configuration != null)
                {
                    return configuration.GetDuelBonusMaxDiamondCostPercent();
                }

                return 100;
            }

            return percent;
        }

        public static int GetDuelBonusPercentWin(LogicCalendar instance, LogicConfiguration configuration)
        {
            if (instance == null)
            {
                Debugger.Warning("LogicCalender is NULL for getDuelBonusPercentWin call");

                if (configuration != null)
                {
                    return configuration.GetDuelBonusPercentWin();
                }

                return 100;
            }

            int percent = -1;

            for (int i = 0; i < instance.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = instance.m_activeCalendarEvents[i];

                if (calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT)
                {
                    LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent) calendarEvent;

                    if (percent == -1 || duelLootLimitCalendarEvent.GetDuelBonusPercentWin() <= percent)
                    {
                        percent = duelLootLimitCalendarEvent.GetDuelBonusPercentWin();
                    }
                }
            }

            if (percent == -1)
            {
                if (configuration != null)
                {
                    return configuration.GetDuelBonusPercentWin();
                }

                return 100;
            }

            return percent;
        }

        public static int GetDuelBonusPercentDraw(LogicCalendar instance, LogicConfiguration configuration)
        {
            if (instance == null)
            {
                Debugger.Warning("LogicCalender is NULL for getDuelBonusPercentDraw call");

                if (configuration != null)
                {
                    return configuration.GetDuelBonusPercentDraw();
                }

                return 100;
            }

            int percent = -1;

            for (int i = 0; i < instance.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = instance.m_activeCalendarEvents[i];

                if (calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT)
                {
                    LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent) calendarEvent;

                    if (percent == -1 || duelLootLimitCalendarEvent.GetDuelBonusPercentDraw() <= percent)
                    {
                        percent = duelLootLimitCalendarEvent.GetDuelBonusPercentDraw();
                    }
                }
            }

            if (percent == -1)
            {
                if (configuration != null)
                {
                    return configuration.GetDuelBonusPercentDraw();
                }

                return 100;
            }

            return percent;
        }

        public static int GetDuelBonusPercentLose(LogicCalendar instance, LogicConfiguration configuration)
        {
            if (instance == null)
            {
                Debugger.Warning("LogicCalender is NULL for getDuelBonusPercentLose call");

                if (configuration != null)
                {
                    return configuration.GetDuelBonusPercentLose();
                }

                return 100;
            }

            int percent = -1;

            for (int i = 0; i < instance.m_activeCalendarEvents.Size(); i++)
            {
                LogicCalendarEvent calendarEvent = instance.m_activeCalendarEvents[i];

                if (calendarEvent.GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT)
                {
                    LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent) calendarEvent;

                    if (percent == -1 || duelLootLimitCalendarEvent.GetDuelBonusPercentLose() <= percent)
                    {
                        percent = duelLootLimitCalendarEvent.GetDuelBonusPercentLose();
                    }
                }
            }

            if (percent == -1)
            {
                if (configuration != null)
                {
                    return configuration.GetDuelBonusPercentLose();
                }

                return 100;
            }

            return percent;
        }

        public static void InitPrizeShopItemDeliverables(LogicLevel level, LogicClientAvatar avatar)
        {
            LogicArrayList<LogicPrizeShopItem> items = LogicPrizeShopItem.GetAllItems(level);

            for (int i = 0; items != null && i < items.Size(); i++)
            {
                items[i].InitDeliverable(avatar);
            }
        }
    }
}