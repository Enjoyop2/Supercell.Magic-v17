using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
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
			m_level = level;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			if (m_level.GetState() != 1)
			{
				m_loadedObject = jsonObject;
			}

			LogicJSONArray dailyRewardArray = jsonObject.GetJSONArray("dailyRewards");

			for (int i = 0; dailyRewardArray != null && i < dailyRewardArray.Size(); i++)
			{
				LogicJSONObject dailyRewardObject = dailyRewardArray.GetJSONObject(i);
				LogicData reward = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(dailyRewardObject, "reward", 0));

				if (reward != null)
				{
					m_dailyRewards.Add(new LogicDataSlot(reward, LogicJSONHelper.GetInt(dailyRewardObject, "amount", 0)));
				}
			}

			m_activeEventId = LogicJSONHelper.GetInt(jsonObject, "activeEventId", -1);
			m_activeVariantId = LogicJSONHelper.GetInt(jsonObject, "activeVariantId", -1);
			m_startTime = LogicJSONHelper.GetInt(jsonObject, "startTime", -1);
			m_lastCollectTime = LogicJSONHelper.GetInt(jsonObject, "lastCollectTime", -1);
			m_lastCollectedRewardIndex = LogicJSONHelper.GetInt(jsonObject, "lastCollectedRewardIndex", -1);
			m_minHoursToCollect = LogicJSONHelper.GetInt(jsonObject, "minHoursToCollect", -1);
			m_maxHoursToCollect = LogicJSONHelper.GetInt(jsonObject, "maxHoursToCollect", -1);
		}

		public LogicJSONObject Save()
		{
			if (m_loadedObject != null)
			{
				return m_loadedObject;
			}

			LogicJSONObject jsonObject = new LogicJSONObject();

			if (m_activeEventId != -1)
			{
				LogicJSONArray dailyRewardArray = new LogicJSONArray(m_dailyRewards.Size());

				for (int i = 0; i < m_dailyRewards.Size(); i++)
				{
					LogicJSONObject dailyRewardObject = new LogicJSONObject();
					LogicJSONHelper.SetLogicData(dailyRewardObject, "reward", m_dailyRewards[i].GetData());
					dailyRewardObject.Put("amount", new LogicJSONNumber(m_dailyRewards[i].GetCount()));
					dailyRewardArray.Add(dailyRewardObject);
				}

				jsonObject.Put("dailyRewards", dailyRewardArray);
				jsonObject.Put("activeEventId", new LogicJSONNumber(m_activeEventId));
				jsonObject.Put("activeVariantId", new LogicJSONNumber(m_activeVariantId));
				jsonObject.Put("startTime", new LogicJSONNumber(m_startTime));
				jsonObject.Put("lastCollectTime", new LogicJSONNumber(m_lastCollectTime));
				jsonObject.Put("lastCollectedRewardIndex", new LogicJSONNumber(m_lastCollectedRewardIndex));
				jsonObject.Put("minHoursToCollect", new LogicJSONNumber(m_minHoursToCollect));
				jsonObject.Put("maxHoursToCollect", new LogicJSONNumber(m_maxHoursToCollect));
			}

			return jsonObject;
		}

		/// <summary>Ends the event when all rewards are taken or the player stayed away too long, and looks for a new one.</summary>
		public void LoadingFinished()
		{
			if (m_level.GetState() != 1)
			{
				return;
			}

			if (m_value68 == 0 && m_activeEventId != -1 && m_startTime != -1)
			{
				if (m_lastCollectedRewardIndex + 1 >= m_dailyRewards.Size())
				{
					RemoveOngoingEvent(1);
				}
				else
				{
					int lastTime = m_lastCollectTime != -1 ? m_lastCollectTime : m_startTime;
					if (lastTime + 3600 * m_maxHoursToCollect >= m_level.GetGameMode().GetCurrentTime())
					{
						m_value64 = true;
						return;
					}

					RemoveOngoingEvent(2);
				}
			}

			StartNewEventFromChronos(false);
		}

		/// <param name="reengagement">Only an event for returning players, or only one for everybody.</param>
		public bool StartNewEventFromChronos(bool reengagement)
		{
			LogicArrayList<LogicCalendarEvent> calendarEvents = m_level.GetGameMode().GetCalendar().GetActiveCalendarEvents();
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
				m_value64 = false;
				return false;
			}

			m_dailyRewards.Clear();
			m_startTime = m_level.GetGameMode().GetCurrentTime();
			m_activeEventId = newEvent.GetId();
			m_activeVariantId = newEvent.GetVariantId();

			for (int i = 0; i < newEvent.GetDailyRewards().Size(); i++)
			{
				m_dailyRewards.Add(newEvent.GetDailyRewards()[i].Clone());
			}

			m_lastCollectTime = -1;
			m_lastCollectedRewardIndex = -1;
			m_minHoursToCollect = newEvent.GetMinHoursToCollect();
			m_maxHoursToCollect = newEvent.GetMaxHoursToCollect();
			m_value68 = 0;
			m_value64 = true;

			return true;
		}

		public void RemoveOngoingEvent(int reason)
		{
			m_value68 = reason;
			m_value64 = false;
		}

		public void CreateDebugEvent()
		{
			RemoveOngoingEvent(0);
			m_activeEventId = 0;
			m_startTime = m_level.GetGameMode().GetCurrentTime();
			m_lastCollectTime = -1;
			m_lastCollectedRewardIndex = -1;
			m_minHoursToCollect = 18;
			m_maxHoursToCollect = 168;

			// LogicDailyLoginManager::createDebugEvent appends to the existing rewards.
			LogicBoosterData booster = LogicDataTables.GetMaxArmyBoosterData();
			for (int i = 0; i < 7; i++)
				m_dailyRewards.Add(new LogicDataSlot(booster, i == 2 ? 2 : 1));

			m_value64 = true;
		}

		public int GetLastCollectedRewardIndex()
		{
			return m_lastCollectedRewardIndex;
		}

		public bool CollectReward(int index)
		{
			if (index != m_lastCollectedRewardIndex + 1 || index >= m_dailyRewards.Size())
			{
				return false;
			}

			int currentTime = m_level.GetGameMode().GetCurrentTime();

			if (m_lastCollectTime != -1 && m_lastCollectTime + 3600 * m_minHoursToCollect > currentTime)
			{
				return false;
			}

			// The day counts as collected even when the player cannot take the reward.
			m_lastCollectedRewardIndex = index;
			m_lastCollectTime = currentTime;

			Reward reward = new Reward(m_dailyRewards[index].GetData(), m_dailyRewards[index].GetCount(), true, false, 19);

			if (!RewardHelper.CanTakeReward(m_level, reward))
			{
				return false;
			}

			RewardHelper.TakeReward(m_level, reward, m_activeEventId, 0, 10);

			return true;
		}
	}
}