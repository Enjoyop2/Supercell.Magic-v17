using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Offer;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendar
	{
		private LogicLevel m_level;

		private int m_activeTimestamp;
		private int m_eventSeenTime;
		internal bool m_value89;

		private readonly LogicCalendarEventFastForwardHelper m_fastForwardHelper;
		private readonly LogicArrayList<int> m_startedEvents;
		private readonly LogicArrayList<LogicCalendarEvent> m_calendarEvents;
		private LogicArrayList<LogicCalendarEvent> m_activeCalendarEvents;

		public LogicCalendar()
		{
			m_activeTimestamp = -1;
			m_startedEvents = new LogicArrayList<int>();
			m_calendarEvents = new LogicArrayList<LogicCalendarEvent>();
			m_activeCalendarEvents = new LogicArrayList<LogicCalendarEvent>();
			m_fastForwardHelper = new LogicCalendarEventFastForwardHelper(this);
		}

		public LogicLevel GetLevel()
		{
			return m_level;
		}

		public void SetLevel(LogicLevel level)
		{
			m_level = level;
		}

		public void Destruct()
		{
			m_level = null;
			m_fastForwardHelper.Destruct();
			DestructCalendarEvents();

			if (m_activeCalendarEvents != null)
			{
				m_activeCalendarEvents.Destruct();
				m_activeCalendarEvents = null;
			}
		}

		public void DestructCalendarEvents()
		{
			if (m_calendarEvents != null)
			{
				while (m_calendarEvents.Size() > 0)
				{
					m_calendarEvents[0].Destruct();
					m_calendarEvents.Remove(0);
				}
			}
		}

		public void GetChecksum(ChecksumHelper checksum)
		{
			checksum.StartObject("LogicCalendar");
			checksum.StartArray("m_pActiveCalendarEvents");

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				LogicCalendarEvent calendarEvent = m_activeCalendarEvents[i];

				checksum.StartObject("LogicCalendarEvent");
				checksum.WriteValue("id", calendarEvent.GetId());
				checksum.WriteValue("version", calendarEvent.GetVersion());
				checksum.EndObject();
			}

			checksum.EndArray();
			checksum.WriteValue("m_activeTimestamp", m_activeTimestamp);
			checksum.EndObject();
		}

		public void Load(string json, int activeTimestamp)
		{
			DestructCalendarEvents();
			m_activeCalendarEvents.Clear();
			ParseEventsJson(json);
			Update(activeTimestamp, null, null);
		}

		/// <summary>Replaces the calendar of a running home. Events that go on are known by their id.</summary>
		public void UpdateEvents(string json)
		{
			// The managers still hold the events that started before, so these are not destructed.
			m_calendarEvents.Clear();
			m_activeCalendarEvents.Clear();
			ParseEventsJson(json);
			m_activeCalendarEvents = GetActiveCalendarEvents(m_activeTimestamp, m_activeTimestamp);

			if (m_level != null && m_level.GetHomeOwnerAvatar() != null)
			{
				RefreshStoredActiveEvents(m_level.GetHomeOwnerAvatar(), m_level);
			}
		}

		private void ParseEventsJson(string json)
		{
			Debugger.DoAssert(json != null, "Event json NULL");

			if (json.Length > 0)
			{
				LogicJSONObject jsonObject = (LogicJSONObject)LogicJSONParser.Parse(json);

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
						m_calendarEvents.Add(calendarEvent);
					}
				}
			}
		}

		public LogicJSONObject Save()
		{
			Debugger.DoAssert(m_calendarEvents != null, "Cannot create events, array is NULL.");

			return LogicCalendar.CreateJsonObject(m_calendarEvents);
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
			m_startedEvents.Clear();

			LogicJSONArray eventArray = jsonObject.GetJSONArray("events");

			if (eventArray != null)
			{
				for (int i = 0; i < eventArray.Size(); i++)
				{
					m_startedEvents.Add(eventArray.GetJSONNumber(i).GetIntValue());
				}
			}

			LogicJSONNumber endSessionNumber = jsonObject.GetJSONNumber("es");

			if (endSessionNumber != null)
			{
				m_eventSeenTime = endSessionNumber.GetIntValue();
			}
		}

		public void SaveProgress(LogicJSONObject jsonObject)
		{
			if (m_startedEvents.Size() > 0)
			{
				LogicJSONArray eventArray = new LogicJSONArray();

				for (int i = 0; i < m_startedEvents.Size(); i++)
				{
					eventArray.Add(new LogicJSONNumber(m_startedEvents[i]));
				}

				jsonObject.Put("events", eventArray);
			}

			jsonObject.Put("es", new LogicJSONNumber(m_eventSeenTime));
		}

		public int GetLastSeenTime()
		{
			return m_eventSeenTime;
		}

		public void SetLastSeenTime(int timestamp)
		{
			m_eventSeenTime = timestamp;
		}

		public void Update(int activeTimestamp, LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			Debugger.DoAssert(activeTimestamp != -1, "You must set a valid time for calendar.");

			if (m_activeTimestamp != activeTimestamp)
			{
				m_activeTimestamp = activeTimestamp;

				if (HasNewActiveCalendarEvents(m_activeCalendarEvents, activeTimestamp))
				{
					m_activeCalendarEvents = GetActiveCalendarEvents(activeTimestamp, activeTimestamp);

					if (homeOwnerAvatar != null && level != null)
					{
						RefreshStoredActiveEvents(homeOwnerAvatar, level);
					}
				}
			}
		}

		public void LoadingFinished(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			RefreshStoredActiveEvents(homeOwnerAvatar, level);
		}

		/// <summary>Tells the events that became active since the home was saved, or since the last look, that they started.</summary>
		private void RefreshStoredActiveEvents(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				LogicCalendarEvent calendarEvent = m_activeCalendarEvents[i];

				if (m_startedEvents.IndexOf(calendarEvent.GetId()) == -1)
				{
					calendarEvent.EventStarted(homeOwnerAvatar, level);
				}

				calendarEvent.EventRefreshed(homeOwnerAvatar, level);
			}

			m_startedEvents.Clear();

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				m_startedEvents.Add(m_activeCalendarEvents[i].GetId());
			}
		}

		public LogicCalendarEventFastForwardHelper GetFastForwardHelper()
		{
			return m_fastForwardHelper;
		}

		public LogicArrayList<LogicCalendarEvent> GetCalendarEvents()
		{
			return m_calendarEvents;
		}

		public LogicArrayList<LogicCalendarEvent> GetActiveCalendarEvents()
		{
			return m_activeCalendarEvents;
		}

		public LogicArrayList<LogicCalendarEvent> GetActiveCalendarEvents(int minTimestamp, int maxTimestamp)
		{
			LogicArrayList<LogicCalendarEvent> activeCalendarEvents = new LogicArrayList<LogicCalendarEvent>();

			for (int i = 0; i < m_calendarEvents.Size(); i++)
			{
				LogicCalendarEvent calendarEvent = m_calendarEvents[i];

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

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				LogicCalendarEvent calendarEvent = m_activeCalendarEvents[i];

				if (calendarEvent.IsNeededForReplay() &&
					(calendarEvent.GetCalendarEventType() != LogicCalendarEventSpecialBuilding.EVENT_TYPE || m_level.GetAllowSpecialBuildings()))
				{
					events.Add(calendarEvent);
				}
			}

			return events;
		}

		public LogicCalendarEvent GetCalendarEventById(int id)
		{
			for (int i = 0; i < m_calendarEvents.Size(); i++)
			{
				if (m_calendarEvents[i].GetId() == id)
				{
					return m_calendarEvents[i];
				}
			}

			return null;
		}

		public LogicCalendarEventGenericTest GetActiveTestForKey(string key)
		{
			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
				if (m_activeCalendarEvents[i] is LogicCalendarEventGenericTest test && test.GetKey() == key)
					return test;

			return null;
		}

		public LogicCalendarEvent GetFirstActiveCalendarEventOfType(int type)
		{
			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				if (m_activeCalendarEvents[i].GetCalendarEventType() == type)
				{
					return m_activeCalendarEvents[i];
				}
			}

			return null;
		}

		public LogicCalendarEvent GetFirstVisibleCalendarEventOfType(int type)
		{
			int timestamp = m_level.GetGameMode().GetCurrentTime();

			for (int i = 0; i < m_calendarEvents.Size(); i++)
			{
				if (m_calendarEvents[i].GetCalendarEventType() == type && m_calendarEvents[i].IsVisible(timestamp, false))
				{
					return m_calendarEvents[i];
				}
			}

			return null;
		}

		public bool GetActiveCalendarEventsOfType(int type, LogicArrayList<LogicCalendarEvent> events)
		{
			bool found = false;

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				if (m_activeCalendarEvents[i].GetCalendarEventType() == type)
				{
					events.Add(m_activeCalendarEvents[i]);
					found = true;
				}
			}

			return found;
		}

		/// <summary>An event in its last second still counts here, but no longer in <see cref="GetActiveCalendarEvents(int, int)" />.</summary>
		private bool HasNewActiveCalendarEvents(LogicArrayList<LogicCalendarEvent> currentActiveCalendarEvents, int timestamp)
		{
			int activeCount = 0;

			for (int i = 0; i < m_calendarEvents.Size(); i++)
			{
				if (m_calendarEvents[i].IsActive(timestamp))
				{
					if (activeCount < currentActiveCalendarEvents.Size() && !m_calendarEvents[i].IsEqual(currentActiveCalendarEvents[activeCount]))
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
			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				LogicArrayList<LogicCalendarUseTroop> arrayList = m_activeCalendarEvents[i].GetUseTroops();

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
			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				LogicCalendarEvent calendarEvent = m_activeCalendarEvents[i];

				if (calendarEvent.GetCalendarEventType() != LogicCalendarEventSpecialBuilding.EVENT_TYPE || m_level.GetAllowSpecialBuildings())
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

			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				int cost = m_activeCalendarEvents[i].GetBuildingBoostCost(data, upgLevel);

				if (cost <= buildingBoostCost)
				{
					buildingBoostCost = cost;
				}
			}

			return buildingBoostCost;
		}

		/// <summary>The first active discount for this level of an object, or null.</summary>
		public LogicDiscountConf GetGameObjectDiscountConf(LogicGameObjectData data, int upgLevel)
		{
			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				if (m_activeCalendarEvents[i].GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_GAME_OBJECT_DISCOUNT)
				{
					LogicDiscountConf discount = ((LogicCalendarEventGameObjectDiscount)m_activeCalendarEvents[i]).GetGameObjectDiscountConfig(data, upgLevel);

					if (discount != null)
					{
						return discount;
					}
				}
			}

			return null;
		}

		/// <summary>The first active discount for this tier of the forge, or null.</summary>
		public LogicForgeDiscountConf GetForgeDiscountConf(int tier)
		{
			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				if (m_activeCalendarEvents[i].GetCalendarEventType() == LogicCalendarEvent.EVENT_TYPE_GAME_OBJECT_DISCOUNT)
				{
					LogicForgeDiscountConf discount = ((LogicCalendarEventGameObjectDiscount)m_activeCalendarEvents[i]).GetForgeDiscountConf(tier);

					if (discount != null)
					{
						return discount;
					}
				}
			}

			return null;
		}

		public int GetUnitProductionBoostCost()
		{
			int unitProductionBoostCost = LogicDataTables.GetGlobals().GetNewTrainingBoostBarracksCost();

			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				LogicCalendarEvent calendarEvent = m_activeCalendarEvents[i];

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

			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				LogicCalendarEvent calendarEvent = m_activeCalendarEvents[i];

				if (calendarEvent.GetNewTrainingBoostSpellCost() <= spellProductionBoostCost)
				{
					spellProductionBoostCost = calendarEvent.GetNewTrainingBoostSpellCost();
				}
			}

			return spellProductionBoostCost;
		}

		public int GetTrainingTime(LogicCombatItemData data, int upgradeLevel)
		{
			int normalTrainingTime = data.GetTrainingTime(upgradeLevel, m_level);
			int trainingTime = normalTrainingTime;

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				trainingTime = LogicMath.Min(trainingTime, m_activeCalendarEvents[i].GetTrainingTime(data, normalTrainingTime));
			}

			return trainingTime;
		}

		public int GetHeroHealTimePercent()
		{
			int percent = 100 - m_level.GetPlayerAvatar().GetTroopTrainingBoostPct();

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				percent = LogicMath.Min(percent, m_activeCalendarEvents[i].GetHeroHealTimePercent());
			}

			return percent;
		}

		public int GetLabResearchTimeDiscount()
		{
			int discount = 0;

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				discount += m_activeCalendarEvents[i].GetLabResearchTimeDiscount();
			}

			return discount;
		}

		public int GetBuilderUpgradeTimeDiscount()
		{
			int discount = 0;

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				discount += m_activeCalendarEvents[i].GetBuilderUpgradeTimeDiscount();
			}

			return discount;
		}

		public int GetBuildingCost(LogicBuildingData data, int upgLevel)
		{
			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				int cost = m_activeCalendarEvents[i].GetBuildingCost(data, m_level);

				if (cost >= 1)
				{
					return cost;
				}
			}

			return data.GetBuildCost(upgLevel, m_level);
		}

		public LogicResourceData GetBuildingResource(LogicBuildingData data, int upgLevel)
		{
			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				LogicResourceData resourceData = m_activeCalendarEvents[i].GetBuildingResource(data, m_level);

				if (resourceData != null)
				{
					return resourceData;
				}
			}

			return data.GetBuildResource(upgLevel);
		}

		/// <summary>The highest multiplier of the events and of the boost of the player.</summary>
		public int GetStarBonusMultiplier(LogicClientAvatar avatar)
		{
			// v17.360.13 LogicCalendar::getStarBonusMultiplier (0x100797654)
			int multiplier = LogicMath.Max(1, avatar.GetStarBonusMultiplier());

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				multiplier = LogicMath.Max(multiplier, m_activeCalendarEvents[i].GetStarBonusMultiplier());
			}

			return multiplier;
		}

		public int GetBuilderBaseStarBonusMultiplier()
		{
			int multiplier = 1;

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				multiplier = LogicMath.Max(multiplier, m_activeCalendarEvents[i].GetBuilderBaseStarBonusMultiplier());
			}

			return multiplier;
		}

		public bool IsCombatItemLockedByCalendarEvent(LogicCombatItemData data, LogicLevel level)
		{
			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				if (m_activeCalendarEvents[i].IsCombatItemLockedByCalendarEvent(data, level))
				{
					return true;
				}
			}

			return false;
		}

		public bool IsFreeSuperLicenceGrantedForCombatItem(LogicCombatItemData data, LogicLevel level)
		{
			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				if (m_activeCalendarEvents[i].IsFreeSuperLicenceGrantedForCombatItem(data, level))
				{
					return true;
				}
			}

			return false;
		}

		public int GetFreeSuperLicenceGrantedForCombatItemEndTime(LogicCombatItemData data, LogicLevel level)
		{
			int endTime = 0;

			for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
			{
				endTime = LogicMath.Max(endTime, m_activeCalendarEvents[i].GetFreeSuperLicenceGrantedForCombatItemEndTime(data, level));
			}

			return endTime;
		}

		public void GetBonusMultiplayerTroops(LogicArrayList<LogicCalendarBonusMultiplayerTroop> troops, int townHallLevel)
		{
			troops.Clear();

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				LogicArrayList<LogicCalendarBonusMultiplayerTroop> eventTroops = m_activeCalendarEvents[i].GetBonusMultiplayerTroops();

				for (int j = 0; j < eventTroops.Size(); j++)
				{
					if (eventTroops[j].GetMinTownHallLevel() <= townHallLevel && eventTroops[j].GetMaxTownHallLevel() >= townHallLevel)
					{
						troops.Add(eventTroops[j]);
					}
				}
			}
		}

		/// <summary>Whether players can use a scenery that they do not own, always or for the time of an event.</summary>
		public bool IsFreeVillageBackground(LogicVillageBackgroundData data)
		{
			// v17.360.13 LogicCalendar::isFreeVillageBackground (0x100798DE8)
			if (data.IsFreeBackground())
			{
				return true;
			}

			for (int i = 0; i < m_activeCalendarEvents.Size(); i++)
			{
				if (m_activeCalendarEvents[i] is LogicCalendarEventVillageBackground calendarEvent && calendarEvent.GetVillageBackground() == data)
				{
					return calendarEvent.IsFree();
				}
			}

			return false;
		}

		public bool IsProductionEnabled(LogicCombatItemData data)
		{
			if (IsEnabled(data))
			{
				return data.IsProductionEnabled();
			}

			return false;
		}

		public bool IsEnabled(LogicData data, LogicClientAvatar avatar = null)
		{
			// v17.360.13 LogicCalendar::isDataEnabled (0x100796E30). Debug action 160 enables all calendar data.
			if (data.IsEnableByCalendar() && !m_value89)
			{
				for (int i = m_activeCalendarEvents.Size() - 1; i >= 0; i--)
				{
					if (m_activeCalendarEvents[i].IsEnabled(data, avatar, m_level))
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
					LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent)calendarEvent;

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
					LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent)calendarEvent;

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
					LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent)calendarEvent;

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
					LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent)calendarEvent;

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
					LogicDuelLootLimitCalendarEvent duelLootLimitCalendarEvent = (LogicDuelLootLimitCalendarEvent)calendarEvent;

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
			// v17.360.13 LogicCalendar::initPrizeShopItemDeliverables
			LogicArrayList<LogicPrizeShopItem> items = LogicPrizeShopItem.GetAllItems(level);

			for (int i = 0; items != null && i < items.Size(); i++)
			{
				items[i].InitDeliverable(avatar);
			}
		}
	}
}