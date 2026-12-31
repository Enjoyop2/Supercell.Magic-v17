namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicLastSeenManager
    {
        private const int SEEN_TYPE_COUNT = 14;

        private readonly LogicArrayList<int> m_lastSeen = new LogicArrayList<int>();
        private readonly SortedDictionary<int, int> m_eventShopSeen = new SortedDictionary<int, int>();
        private readonly LogicArrayList<LogicData> m_cosmeticItemsSeen = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_leagueShopSeen = new LogicArrayList<LogicData>();

        public int GetLastSeen(int seenType)
        {
            return (uint) seenType < LogicLastSeenManager.SEEN_TYPE_COUNT && seenType < this.m_lastSeen.Size() ? this.m_lastSeen[seenType] : 0;
        }

        public bool SetLastSeen(int seenType, int value)
        {
            if ((uint) seenType >= LogicLastSeenManager.SEEN_TYPE_COUNT)
            {
                return false;
            }

            while (this.m_lastSeen.Size() <= seenType)
            {
                this.m_lastSeen.Add(0);
            }

            this.m_lastSeen[seenType] = value;
            return true;
        }

        public bool IsLeagueMedalShopItemSeen(LogicData data)
        {
            return data.GetDataType() != LogicDataType.CHARACTER_ITEM || this.m_leagueShopSeen.IndexOf(data) != -1;
        }

        public void SetLeagueMedalShopItemSeen(LogicData data, bool seen)
        {
            if (data.GetDataType() != LogicDataType.CHARACTER_ITEM)
            {
                return;
            }

            int index = this.m_leagueShopSeen.IndexOf(data);

            if (seen && index == -1)
            {
                this.m_leagueShopSeen.Add(data);
            }
            else if (!seen && index != -1)
            {
                this.m_leagueShopSeen.Remove(index);
            }
        }

        public int GetEventShopSeen(int eventId)
        {
            return this.m_eventShopSeen.TryGetValue(eventId, out int value) ? value : 0;
        }

        public void SetEventShopSeen(int eventId, int value)
        {
            this.m_eventShopSeen[eventId] = value;
        }

        public void RemoveUnknownEventShops(LogicCalendar calendar)
        {
            foreach (int eventId in new List<int>(this.m_eventShopSeen.Keys))
            {
                if (calendar.GetCalendarEventById(eventId) == null)
                {
                    this.m_eventShopSeen.Remove(eventId);
                }
            }
        }

        public bool IsCosmeticShopItemSeen(LogicData data)
        {
            return data == null || data.GetDataType() != LogicDataType.SKIN && data.GetDataType() != LogicDataType.VILLAGE_BACKGROUND ||
                   this.m_cosmeticItemsSeen.IndexOf(data) >= 0;
        }

        public void SetCosmeticShopItemSeen(LogicData data, bool seen)
        {
            if (data == null || data.GetDataType() != LogicDataType.SKIN && data.GetDataType() != LogicDataType.VILLAGE_BACKGROUND)
                return;

            int index = this.m_cosmeticItemsSeen.IndexOf(data);
            if (seen && index == -1)
                this.m_cosmeticItemsSeen.Add(data);
            else if (!seen && index >= 0)
                this.m_cosmeticItemsSeen.Remove(index);
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("lastSeen"), this.m_lastSeen, 0);

            this.m_leagueShopSeen.Clear();
            LogicJSONArray leagueShopSeenArray = jsonObject.GetJSONArray("leagueShopSeen");

            for (int i = 0; leagueShopSeenArray != null && i < leagueShopSeenArray.Size(); i++)
            {
                this.m_leagueShopSeen.Add(LogicDataTables.GetDataById((leagueShopSeenArray.Get(i) as LogicJSONNumber)?.GetIntValue() ?? 0));
            }

            this.m_cosmeticItemsSeen.Clear();
            LogicJSONArray cosmetics = jsonObject.GetJSONArray("cosmeticItemsSeen");
            for (int i = 0; cosmetics != null && i < cosmetics.Size(); i++)
                this.m_cosmeticItemsSeen.Add(LogicDataTables.GetDataById((cosmetics.Get(i) as LogicJSONNumber)?.GetIntValue() ?? 0));

            this.m_eventShopSeen.Clear();
            LogicJSONArray events = jsonObject.GetJSONArray("esLastSeen");
            for (int i = 0; events != null && i + 1 < events.Size(); i += 2)
                this.SetEventShopSeen((events.Get(i) as LogicJSONNumber)?.GetIntValue() ?? -1, (events.Get(i + 1) as LogicJSONNumber)?.GetIntValue() ?? -1);
        }

        // Save event pairs in ascending key order.
        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_lastSeen.Size() > 0)
            {
                jsonObject.Put("lastSeen", LogicJSONHelper.CreateJSONArray(this.m_lastSeen));
            }

            if (this.m_leagueShopSeen.Size() > 0)
            {
                jsonObject.Put("leagueShopSeen", LogicJSONHelper.CreateJSONArray(this.m_leagueShopSeen));
            }

            if (this.m_cosmeticItemsSeen.Size() > 0)
                jsonObject.Put("cosmeticItemsSeen", LogicJSONHelper.CreateJSONArray(this.m_cosmeticItemsSeen));

            if (this.m_eventShopSeen.Count > 0)
            {
                LogicJSONArray events = new LogicJSONArray(2 * this.m_eventShopSeen.Count);
                foreach (var pair in this.m_eventShopSeen)
                {
                    events.Add(new LogicJSONNumber(pair.Key));
                    events.Add(new LogicJSONNumber(pair.Value));
                }
                jsonObject.Put("esLastSeen", events);
            }

            return jsonObject;
        }
    }
}
