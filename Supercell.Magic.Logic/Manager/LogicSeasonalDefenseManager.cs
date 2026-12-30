using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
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

		private int i_endTime;
		private int i_eventId;
		private int i_ineligibleEventId;
		private int i_upgradeCount;

		public LogicSeasonalDefenseManager(LogicLevel level)
		{
			m_level = level;
		}

		public int GetEventId()
		{
			return i_eventId;
		}

		public LogicSeasonalDefenseData GetSeasonalDefenseData()
		{
			return m_seasonalDefenseData;
		}

		public int GetUpgradeCount()
		{
			return i_upgradeCount;
		}

		public void UpgradeComplete()
		{
			i_upgradeCount += 1;
		}

		public void LoadingFinished(LogicAvatar avatar, int currentTime)
		{
			// v17.360.13 LogicSeasonalDefenseManager::loadingFinished (0x100E29AD0)
			m_avatar = avatar;

			if (m_level.GetValue920())
			{
				return;
			}

			if (i_eventId != 0)
			{
				m_event = FindSeasonById(i_eventId);

				if (m_event != null)
				{
					i_endTime = m_event.GetEndTime();
					m_seasonalDefenseData = LogicDataTables.GetSeasonalDefenseDataByName(m_event.GetConfig().GetSeasonName(), null);
				}

				if (i_endTime < currentTime)
				{
					EndSeason();
				}
			}

			ProcessPossibleSeasonStart(true);
		}

		public void Tick()
		{
			// v17.360.13 LogicSeasonalDefenseManager::tick (0x100E29478)
			if (m_avatar != null && m_event != null && m_level.GetState() == 1 && !m_event.IsActiveForPlayer(GetCurrentTime(), m_level.GetTownHallLevel(0)))
			{
				EndSeason();
			}
		}

		private int GetCurrentTime()
		{
			return m_level.GetGameMode().GetCurrentTime();
		}

		private void EndSeason()
		{
			LogicArrayList<LogicComponent> components = m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

			m_event = null;
			m_seasonalDefenseData = null;
			i_endTime = 0;
			i_eventId = 0;

			for (int i = 0; i < components.Size(); i++)
			{
				((LogicSeasonalDefenseComponent)components[i]).EndSeason();
			}
		}

		/// <summary>Takes over the event of today when the home does not know it yet. A running game gets a command for it.</summary>
		private void ProcessPossibleSeasonStart(bool ignoreState)
		{
			// v17.360.13 LogicSeasonalDefenseManager::processPossibleSeasonStart (0x100E29554)
			LogicCalendarEventSeasonalDefense calendarEvent =
				(LogicCalendarEventSeasonalDefense)m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventSeasonalDefense.EVENT_TYPE);

			if (m_avatar == null || calendarEvent == null)
			{
				return;
			}

			if (calendarEvent.IsActiveForPlayer(GetCurrentTime(), m_level.GetTownHallLevel(0)))
			{
				if (calendarEvent.GetId() != i_eventId && CanStartSeason(calendarEvent, ignoreState))
				{
					StartSeason(calendarEvent);
				}
			}
			else if (calendarEvent.GetId() != i_ineligibleEventId && CanHandleIneligibleSeasonStarted(calendarEvent, ignoreState))
			{
				IneligibleSeasonStarted(calendarEvent);
			}
		}

		public LogicCalendarEventSeasonalDefense FindSeasonById(int id)
		{
			return m_level.GetCalendar().GetCalendarEventById(id) as LogicCalendarEventSeasonalDefense;
		}

		public bool CanStartSeason(LogicCalendarEventSeasonalDefense calendarEvent, bool ignoreState)
		{
			return (m_level.GetState() == 1 || ignoreState) && calendarEvent.IsActiveForPlayer(GetCurrentTime(), m_avatar.GetTownHallLevel());
		}

		public void StartSeason(LogicCalendarEventSeasonalDefense calendarEvent)
		{
			// v17.360.13 LogicSeasonalDefenseManager::startSeason (0x100E29864)
			LogicSeasonalDefenseData seasonalDefenseData = LogicDataTables.GetSeasonalDefenseDataByName(calendarEvent.GetConfig().GetSeasonName(), null);

			if (seasonalDefenseData == null)
			{
				return;
			}

			if (i_eventId != 0)
			{
				EndSeason();
			}

			m_event = calendarEvent;
			m_seasonalDefenseData = seasonalDefenseData;
			i_endTime = calendarEvent.GetEndTime();
			i_eventId = calendarEvent.GetId();

			if (i_ineligibleEventId == i_eventId)
			{
				i_ineligibleEventId = 0;
			}

			LogicArrayList<LogicComponent> components = m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

			for (int i = 0; i < components.Size(); i++)
			{
				((LogicSeasonalDefenseComponent)components[i]).StartSeason(seasonalDefenseData);
			}
		}

		public bool CanHandleIneligibleSeasonStarted(LogicCalendarEventSeasonalDefense calendarEvent, bool ignoreState)
		{
			return (m_level.GetState() == 1 || ignoreState) && !calendarEvent.IsActiveForPlayer(GetCurrentTime(), m_avatar.GetTownHallLevel());
		}

		/// <summary>A season began that the town hall of the player is too low for.</summary>
		public void IneligibleSeasonStarted(LogicCalendarEventSeasonalDefense calendarEvent)
		{
			// v17.360.13 LogicSeasonalDefenseManager::ineligibleSeasonStarted (0x100E299F4)
			if (i_eventId != 0)
			{
				EndSeason();
			}

			RemovePlatform();
			i_ineligibleEventId = calendarEvent.GetId();
		}

		private void RemovePlatform()
		{
			// v17.360.13 LogicSeasonalDefenseManager::removePlatform (0x100E29C48)
			LogicBuildingData platformData = LogicDataTables.GetSeasonalDefenseBuildingData();

			for (int i = m_level.GetUnplacedBuildingCountPerData(platformData); i > 0; i--)
			{
				m_level.UnplacedBuildingConsumed(platformData, 0);
			}

			LogicArrayList<LogicComponent> components = m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);

			for (int i = components.Size() - 1; i >= 0; i--)
			{
				LogicGameObject platform = components[i].GetParent();

				m_level.GetGameObjectManagerAt(0).RemoveGameObject(platform);
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (m_seasonalDefenseData != null)
			{
				jsonObject.Put("season", new LogicJSONNumber(m_seasonalDefenseData.GetGlobalID()));
			}

			jsonObject.Put("endTime", new LogicJSONNumber(i_endTime));
			jsonObject.Put("eventId", new LogicJSONNumber(i_eventId));
			jsonObject.Put("ineligibleEventID", new LogicJSONNumber(i_ineligibleEventId));
			jsonObject.Put("upgradeCount", new LogicJSONNumber(i_upgradeCount));

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_seasonalDefenseData = (LogicSeasonalDefenseData)LogicJSONHelper.GetDataFromObject(jsonObject, "season", LogicDataType.SEASONAL_DEFENSE, null);
			i_endTime = LogicJSONHelper.GetInt(jsonObject, "endTime", 0);
			i_eventId = LogicJSONHelper.GetInt(jsonObject, "eventId", 0);
			i_ineligibleEventId = LogicJSONHelper.GetInt(jsonObject, "ineligibleEventID", 0);
			i_upgradeCount = LogicJSONHelper.GetInt(jsonObject, "upgradeCount", 0);
		}
	}
}