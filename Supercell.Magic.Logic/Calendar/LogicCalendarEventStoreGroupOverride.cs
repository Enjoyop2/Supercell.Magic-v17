namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventStoreGroupOverride : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 53;

        private readonly LogicArrayList<LogicDataSlot> m_regionPriceGroupEntries = new();

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_regionPriceGroupEntries.Clear();
            var entries = jsonObject.GetJSONArray("regionPriceGroupEntries");
            for (int i = 0; entries != null && i < entries.Size(); i++)
            {
                if (entries.Get(i) is not LogicJSONObject entry || LogicJSONHelper.GetLogicData(entry, "region") is not LogicRegionData region)
                    continue;

                int priceGroup = LogicJSONHelper.GetInt(entry, "priceGroup", 0);
                this.DoFieldAssert(LogicDataTables.IsValidPricePoint(priceGroup), "regionPriceGroupEntries",
                                   $"Invalid price point {priceGroup}, for region {region.GetName()}");
                this.m_regionPriceGroupEntries.Add(new LogicDataSlot(region, priceGroup));
            }

            this.DoFieldAssert(this.m_regionPriceGroupEntries.Size() > 0, "regionPriceGroupEntries", "No entries!");
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            if (this.m_regionPriceGroupEntries.Size() > 0)
            {
                var entries = new LogicJSONArray(this.m_regionPriceGroupEntries.Size());
                for (int i = 0; i < this.m_regionPriceGroupEntries.Size(); i++)
                {
                    var slot = this.m_regionPriceGroupEntries[i];
                    var entry = new LogicJSONObject();
                    entry.Put("region", new LogicJSONString(slot.GetData().GetGlobalID().ToString()));
                    entry.Put("priceGroup", new LogicJSONNumber(slot.GetCount()));
                    entries.Add(entry);
                }
                json.Put("regionPriceGroupEntries", entries);
            }
            return json;
        }

        // Use the first entry for duplicate regions.
        public bool HasStoreGroupOverrideForRegion(LogicRegionData region)
        {
            return region != null && LogicDataSlot.GetDataIndex(this.m_regionPriceGroupEntries, region) >= 0;
        }

        public int GetStoreGroupForRegion(LogicRegionData region)
        {
            if (region == null)
                return 0;
            int index = LogicDataSlot.GetDataIndex(this.m_regionPriceGroupEntries, region);
            return index >= 0 ? this.m_regionPriceGroupEntries[index].GetCount() : region.GetStoreGroup();
        }

        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar() && level.GetLastEventIdStore().GetLastEventId(EVENT_TYPE) != this.GetId())
                level.GetLastEventIdStore().SetLastEventId(EVENT_TYPE, this.GetId());
        }
    }
}
