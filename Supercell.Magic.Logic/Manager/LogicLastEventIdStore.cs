namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicLastEventIdStore
    {
        private readonly LogicArrayList<int> m_lastNpcChallengeEventIds = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_lastTaskEventIds = new LogicArrayList<int>();
        private readonly Dictionary<int, int> m_eventIds = new Dictionary<int, int>();

        public int GetLastEventId(int eventType)
        {
            return this.m_eventIds.TryGetValue(eventType, out int eventId) ? eventId : -1;
        }

        public void SetLastEventId(int eventType, int eventId)
        {
            this.m_eventIds[eventType] = eventId;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("lastNpcChallengeEventIds"), this.m_lastNpcChallengeEventIds, 0);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("lastTaskEventIds"), this.m_lastTaskEventIds, 0);
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("eventIds"), this.m_eventIds);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_lastNpcChallengeEventIds.Size() > 0)
            {
                jsonObject.Put("lastNpcChallengeEventIds", LogicJSONHelper.CreateJSONArray(this.m_lastNpcChallengeEventIds));
            }

            if (this.m_lastTaskEventIds.Size() > 0)
            {
                jsonObject.Put("lastTaskEventIds", LogicJSONHelper.CreateJSONArray(this.m_lastTaskEventIds));
            }

            if (this.m_eventIds.Count > 0)
            {
                jsonObject.Put("eventIds", LogicJSONHelper.CreateJSONFromMap(this.m_eventIds));
            }

            return jsonObject;
        }

        public int GetLastNpcChallengeEventId(int slot)
        {
            return slot < this.m_lastNpcChallengeEventIds.Size() ? this.m_lastNpcChallengeEventIds[slot] : -1;
        }

        public void SetLastNpcChallengeEventId(int slot, int eventId)
        {
            while (this.m_lastNpcChallengeEventIds.Size() <= slot)
            {
                this.m_lastNpcChallengeEventIds.Add(-1);
            }

            this.m_lastNpcChallengeEventIds[slot] = eventId;
        }

        public int GetLastTaskEventId(int slot)
        {
            return slot < this.m_lastTaskEventIds.Size() ? this.m_lastTaskEventIds[slot] : -1;
        }

        public void SetLastTaskEventId(int slot, int eventId)
        {
            while (this.m_lastTaskEventIds.Size() <= slot)
            {
                this.m_lastTaskEventIds.Add(-1);
            }

            this.m_lastTaskEventIds[slot] = eventId;
        }
    }
}
