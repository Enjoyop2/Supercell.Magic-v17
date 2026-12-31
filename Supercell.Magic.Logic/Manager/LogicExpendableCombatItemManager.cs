namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicExpendableCombatItemManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicExpendableRefreshCursor> m_refreshCursors = new();
        private readonly LogicArrayList<LogicExpendableCombatItem> m_entries = new();

        public LogicExpendableCombatItemManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public LogicArrayList<LogicExpendableRefreshCursor> GetRefreshCursors() => this.m_refreshCursors;
        public LogicArrayList<LogicExpendableCombatItem> GetEntries() => this.m_entries;

        // Group only matching expiry times and match masks.
        public int Add(LogicExpendableCombatItemData data, int count, int expiresAt, int mask, int source, int value)
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null || data == null || count < 1 ||
                mask < 1 || mask > 65535 || expiresAt <= this.m_level.GetGameMode().GetCurrentTime())
                return 0;

            int index = 0;
            while (index < this.m_entries.Size() && this.m_entries[index].GetExpiresAt() <= expiresAt)
            {
                var entry = this.m_entries[index++];
                if (entry.GetExpendableGlobalId() != data.GetGlobalID() || entry.GetExpiresAt() != expiresAt || entry.GetMatchTypeMask() != mask)
                    continue;
                count = LogicMath.Min(count, int.MaxValue - entry.GetCount());
                if (count == 0)
                    return 0;
                entry.SetCount(entry.GetCount() + count);
                this.Notify(entry, source, count, value);
                this.m_level.GetPlayerAvatar()?.SetExpendableItems(this);
                return count;
            }

            if (this.m_entries.Size() >= 256)
                return 0;
            var added = new LogicExpendableCombatItem(data.GetGlobalID(), count, expiresAt, mask);
            this.m_entries.Add(index, added);
            this.Notify(added, source, count, value);
            this.m_level.GetPlayerAvatar()?.SetExpendableItems(this);
            return count;
        }

        public bool CanAdd(LogicExpendableCombatItemData data, int count, int expiresAt, int mask)
        {
            if (data == null || count < 1 || mask < 1 || mask > 65535 || expiresAt <= this.m_level.GetGameMode().GetCurrentTime())
                return false;

            for (int i = 0; i < this.m_entries.Size(); i++)
            {
                var entry = this.m_entries[i];
                if (entry.GetExpendableGlobalId() == data.GetGlobalID() && entry.GetExpiresAt() == expiresAt && entry.GetMatchTypeMask() == mask)
                    return count <= int.MaxValue - entry.GetCount();
            }

            return this.m_entries.Size() < 256;
        }

        private void Notify(LogicExpendableCombatItem item, int source, int delta, int value)
        {
            int total = 0;
            for (int i = 0; i < this.m_entries.Size(); i++)
            {
                var entry = this.m_entries[i];
                if (entry.GetExpendableGlobalId() == item.GetExpendableGlobalId())
                    total += LogicMath.Min(int.MaxValue - total, entry.GetCount());
            }
            this.m_level.GetPlayerAvatar()?.GetChangeListener()?.ExpendableCombatItemCountChanged(item.GetData(), source, delta, total,
                item.GetExpiresAt(), item.GetMatchTypeMask(), value);
        }

        public void LoadingFinished()
        {
            if (this.m_level.GetState() == 2)
            {
                (this.m_level.GetVisitorAvatar() as LogicClientAvatar)?.RemovePendingExpendableItems();
            }
            else if (this.m_level.GetState() == 1 && this.m_level.GetCapitalDistrict() == null)
            {
                this.Refresh(this.m_level.GetGameMode().GetCurrentTime(), true);
                this.m_level.GetPlayerAvatar()?.SetExpendableItems(this);
            }
        }

        // Spend the earliest expiry first.
        public void DrainPending()
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return;
            var player = this.m_level.GetPlayerAvatar();
            if (player == null)
                return;
            var pending = player.GetPendingExpendableConsumptions();
            int size = pending.Size();
            for (int n = 0; n < size; n++)
            {
                var request = pending[0];
                int remaining = request.GetCount();
                int matchType = request.GetLevel();
                for (int i = 0; i < this.m_entries.Size() && remaining > 0; i++)
                {
                    var entry = this.m_entries[i];
                    if (entry.GetData() != request.GetData() || !entry.IsAllowed(matchType))
                        continue;
                    int used = LogicMath.Min(remaining, entry.GetCount());
                    entry.SetCount(entry.GetCount() - used);
                    remaining -= used;
                    if (entry.GetCount() == 0)
                        this.m_entries.Remove(i--);
                    this.Notify(entry, 4, -used, matchType);
                }
                player.CommodityCountChangeHelper(matchType, request.GetData(), -request.GetCount());
            }
            player.SetExpendableItems(this);
        }

        public void Expire(int now)
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return;
            if (this.m_entries.Size() == 0 || this.m_entries[0].GetExpiresAt() > now)
                return;
            while (this.m_entries.Size() > 0 && this.m_entries[0].GetExpiresAt() <= now)
            {
                var entry = this.m_entries[0];
                this.m_entries.Remove(0);
                this.Notify(entry, 5, -entry.GetCount(), 0);
            }
            this.m_level.GetPlayerAvatar()?.SetExpendableItems(this);
        }

        public void ExpireAll()
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return;
            int now = this.m_level.GetGameMode().GetCurrentTime();
            for (int i = 0; i < this.m_entries.Size(); i++)
                this.m_entries[i].SetExpiresAt(now);
            this.Expire(now);
        }

        public void Clear()
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return;
            for (int i = this.m_entries.Size() - 1; i >= 0; i--)
            {
                var entry = this.m_entries[i];
                this.m_entries.Remove(i);
                this.Notify(entry, 6, -entry.GetCount(), 0);
            }
            this.m_refreshCursors.Clear();
            this.m_level.GetPlayerAvatar()?.SetExpendableItems(this);
        }

        public void Load(LogicJSONObject json)
        {
            this.m_entries.Clear();
            this.m_refreshCursors.Clear();
            var cursors = json.GetJSONArray("m_refreshCursors");
            for (int i = 0; i < (cursors?.Size() ?? 0) && this.m_refreshCursors.Size() < 512; i++)
            {
                if (cursors.GetJSONObject(i) is not LogicJSONObject row)
                    continue;
                var cursor = new LogicExpendableRefreshCursor(row);
                int other = 0;
                while (other < this.m_refreshCursors.Size() && (this.m_refreshCursors[other].GetEventId() != cursor.GetEventId() ||
                       this.m_refreshCursors[other].GetExpendableGlobalId() != cursor.GetExpendableGlobalId()))
                    other++;
                if (other == this.m_refreshCursors.Size())
                    this.m_refreshCursors.Add(cursor);
            }
            LogicJSONArray entries = json.GetJSONArray("m_entries");
            for (int i = 0; i < (entries?.Size() ?? 0); i++)
            {
                if (entries.GetJSONObject(i) is not LogicJSONObject row)
                    continue;
                // The checksum counts items without a row too.
                var entry = LogicExpendableCombatItem.Load(row);
                if (entry.GetCount() == 0)
                    continue;
                int index = this.m_entries.Size();
                while (index > 0 && this.m_entries[index - 1].GetExpiresAt() > entry.GetExpiresAt())
                    --index;
                this.m_entries.Add(index, entry);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject json = new LogicJSONObject();
            LogicJSONArray entries = new LogicJSONArray();
            for (int i = 0; i < this.m_entries.Size(); i++)
                entries.Add(this.m_entries[i].Save());
            var cursors = new LogicJSONArray(this.m_refreshCursors.Size());
            for (int i = 0; i < this.m_refreshCursors.Size(); i++)
                cursors.Add(this.m_refreshCursors[i].Save());
            if (cursors.Size() > 0)
                json.Put("m_refreshCursors", cursors);
            if (entries.Size() > 0)
                json.Put("m_entries", entries);
            return json;
        }

        public void GetChecksum(Helper.ChecksumHelper checksum)
        {
            checksum.StartArray("entries");
            for (int i = 0; i < this.m_entries.Size(); i++)
            {
                var entry = this.m_entries[i];
                checksum.StartObject("");
                checksum.WriteValue("id", entry.GetExpendableGlobalId());
                checksum.WriteValue("n", entry.GetCount());
                checksum.WriteValue("exp", entry.GetExpiresAt());
                checksum.WriteValue("mask", entry.GetMatchTypeMask());
                checksum.EndObject();
            }
            checksum.EndArray();
            checksum.StartArray("cursors");
            for (int i = 0; i < this.m_refreshCursors.Size(); i++)
            {
                var cursor = this.m_refreshCursors[i];
                checksum.StartObject("");
                checksum.WriteValue("event", cursor.GetEventId());
                checksum.WriteValue("row", cursor.GetExpendableGlobalId());
                checksum.WriteValue("last", cursor.GetLastApplied());
                checksum.WriteValue("end", cursor.GetEventEnd());
                checksum.EndObject();
            }
            checksum.EndArray();
        }

        internal int ClaimGrant(Calendar.LogicCalendarEvent entry, LogicExpendableCombatItemData data, int amount)
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return -1;
            int now = this.m_level.GetGameMode().GetCurrentTime();
            if (now < entry.GetStartTime() || now >= entry.GetEndTime())
                return -3;
            for (int i = 0; i < this.m_refreshCursors.Size(); i++)
                if (this.m_refreshCursors[i].GetEventId() == entry.GetId() && this.m_refreshCursors[i].GetExpendableGlobalId() == data.GetGlobalID())
                    return -5;
            int mask = GetDefaultMask();
            if (amount < 1 || mask == 0 || this.m_refreshCursors.Size() >= 512)
                return -6;
            this.m_refreshCursors.Add(CreateCursor(entry, data, now));
            int added = this.Add(data, amount, entry.GetEndTime(), mask, 7, entry.GetId());
            if (added <= 0)
                this.m_refreshCursors.Remove(this.m_refreshCursors.Size() - 1);
            return LogicMath.Max(0, added);
        }

        internal static int GetDefaultMask()
        {
            var allowed = LogicDataTables.GetGlobalByName("EXPENDABLE_DEFAULT_MATCH_TYPES", null);
            int mask = 0;
            for (int i = 0; i < allowed.GetNumberArraySize(); i++)
                if ((uint) allowed.GetNumberArray(i) < 16)
                    mask |= 1 << allowed.GetNumberArray(i);
            return mask;
        }

        private static LogicExpendableRefreshCursor CreateCursor(Calendar.LogicCalendarEvent entry, LogicExpendableCombatItemData data, int now)
        {
            var row = new LogicJSONObject();
            row.Put("m_eventId", new LogicJSONNumber(entry.GetId()));
            row.Put("m_expendableGlobalId", new LogicJSONNumber(data.GetGlobalID()));
            row.Put("m_lastApplied", new LogicJSONNumber(now));
            row.Put("m_eventEnd", new LogicJSONNumber(entry.GetEndTime()));
            return new LogicExpendableRefreshCursor(row);
        }

        internal void Tick(int now)
        {
            if (this.m_level.GetState() != 1 || this.m_level.GetCapitalDistrict() != null)
                return;
            this.Refresh(now, false);
        }

        private void Refresh(int now, bool loading)
        {
            this.Expire(now);
            var events = this.m_level.GetCalendar()?.GetActiveCalendarEvents();
            for (int i = 0; i < (events?.Size() ?? 0); i++)
                if (now >= events[i].GetStartTime() && now < events[i].GetEndTime())
                    events[i].RefreshExpendables(this, now, loading);
            for (int i = this.m_refreshCursors.Size() - 1; i >= 0; i--)
                if (this.m_refreshCursors[i].GetEventEnd() <= now)
                    this.m_refreshCursors.Remove(i);
        }

        internal void RefreshGrant(Calendar.LogicCalendarEvent entry, LogicExpendableCombatItemData data, int amount, int minutes, bool auto, int now, bool loading)
        {
            int start = entry.GetStartTime();
            int end = entry.GetEndTime();
            int interval = 60 * System.Math.Clamp(minutes, 1, 5256000);
            if (amount < 1 || start < 0)
                return;
            int index = 0;
            while (index < this.m_refreshCursors.Size() && (this.m_refreshCursors[index].GetEventId() != entry.GetId() ||
                   this.m_refreshCursors[index].GetExpendableGlobalId() != data.GetGlobalID()))
                index++;
            long next = start;
            if (index == this.m_refreshCursors.Size())
            {
                if (!auto || index >= 512)
                    return;
            }
            else
            {
                var cursor = this.m_refreshCursors[index];
                int last = cursor.GetLastApplied();
                if (last >= start)
                    next += (1L + ((long) last - start) / interval) * interval;
                if (next > now)
                {
                    if (loading || cursor.GetEventEnd() != end)
                        this.m_refreshCursors[index] = CreateCursor(entry, data, loading ? now : last);
                    return;
                }
            }
            int mask = GetDefaultMask();
            if (mask == 0)
                return;
            var updated = CreateCursor(entry, data, now);
            if (index == this.m_refreshCursors.Size())
                this.m_refreshCursors.Add(updated);
            else
                this.m_refreshCursors[index] = updated;
            for (; next <= now && (next == start || next + interval <= end); next += interval)
                if (this.Add(data, amount, end, mask, next == start ? 0 : 1, entry.GetId()) < 1)
                    break;
        }
    }
}
