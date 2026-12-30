using System.Collections.Generic;

using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicLastEventIdStore: the last event of each kind that the home met.</summary>
	public class LogicLastEventIdStore
	{
		private readonly LogicArrayList<int> m_lastNpcChallengeEventIds = new LogicArrayList<int>();
		private readonly Dictionary<int, int> m_eventIds = new Dictionary<int, int>();

		/// <returns>-1 when the home met no event of this kind yet.</returns>
		public int GetLastEventId(int eventType)
		{
			return m_eventIds.TryGetValue(eventType, out int eventId) ? eventId : -1;
		}

		public void SetLastEventId(int eventType, int eventId)
		{
			m_eventIds[eventType] = eventId;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("lastNpcChallengeEventIds"), m_lastNpcChallengeEventIds, 0);
			LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("eventIds"), m_eventIds);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (m_lastNpcChallengeEventIds.Size() > 0)
			{
				jsonObject.Put("lastNpcChallengeEventIds", LogicJSONHelper.CreateJSONArray(m_lastNpcChallengeEventIds));
			}

			if (m_eventIds.Count > 0)
			{
				jsonObject.Put("eventIds", LogicJSONHelper.CreateJSONFromMap(m_eventIds));
			}

			return jsonObject;
		}

		/// <returns>-1 when the slot had no challenge yet.</returns>
		public int GetLastNpcChallengeEventId(int slot)
		{
			return slot < m_lastNpcChallengeEventIds.Size() ? m_lastNpcChallengeEventIds[slot] : -1;
		}

		public void SetLastNpcChallengeEventId(int slot, int eventId)
		{
			while (m_lastNpcChallengeEventIds.Size() <= slot)
			{
				m_lastNpcChallengeEventIds.Add(-1);
			}

			m_lastNpcChallengeEventIds[slot] = eventId;
		}
	}
}