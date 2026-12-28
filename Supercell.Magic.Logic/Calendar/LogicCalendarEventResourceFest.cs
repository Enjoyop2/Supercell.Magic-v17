namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventResourceFest: mines and collectors make more for the time of the event.</summary>
    public class LogicCalendarEventResourceFest : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 54;

        private int m_minTownHallLevel;

        private readonly LogicArrayList<LogicResourceFestBuildingEntry> m_resourceGeneratorBuildingTypes = new LogicArrayList<LogicResourceFestBuildingEntry>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 0);
            this.m_resourceGeneratorBuildingTypes.Clear();

            LogicJSONArray jsonArray = jsonObject.GetJSONArray("resourceGeneratorBuildingTypes");

            for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
            {
                LogicJSONObject entryObject = jsonArray.GetJSONObject(i);

                if (entryObject != null)
                {
                    this.m_resourceGeneratorBuildingTypes.Add(new LogicResourceFestBuildingEntry(LogicJSONHelper.GetLogicData(entryObject, "building"),
                                                                                                 LogicJSONHelper.GetInt(entryObject, "modifier", 0)));
                }
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel));

            if (this.m_resourceGeneratorBuildingTypes.Size() > 0)
            {
                LogicJSONArray jsonArray = new LogicJSONArray(this.m_resourceGeneratorBuildingTypes.Size());

                for (int i = 0; i < this.m_resourceGeneratorBuildingTypes.Size(); i++)
                {
                    LogicResourceFestBuildingEntry entry = this.m_resourceGeneratorBuildingTypes[i];
                    LogicJSONObject entryObject = new LogicJSONObject();

                    entryObject.Put("building", new LogicJSONString(entry.GetBuilding().GetGlobalID().ToString()));
                    entryObject.Put("modifier", new LogicJSONNumber(entry.GetModifier()));
                    jsonArray.Add(entryObject);
                }

                jsonObject.Put("resourceGeneratorBuildingTypes", jsonArray);
            }

            return jsonObject;
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventResourceFest.EVENT_TYPE;
        }

        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
            {
                LogicLastEventIdStore lastEventIdStore = level.GetLastEventIdStore();

                if (lastEventIdStore.GetLastEventId(this.GetCalendarEventType()) != this.GetId())
                {
                    lastEventIdStore.SetLastEventId(this.GetCalendarEventType(), this.GetId());
                }
            }
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel + 1 && this.GetStartTime() <= timestamp && this.GetEndTime() >= timestamp;
        }

        public LogicArrayList<LogicResourceFestBuildingEntry> GetResourceGeneratorBuildingTypes()
        {
            return this.m_resourceGeneratorBuildingTypes;
        }

        public int GetBonusModifierForBuilding(LogicBuildingData data)
        {
            for (int i = 0; i < this.m_resourceGeneratorBuildingTypes.Size(); i++)
            {
                if (this.m_resourceGeneratorBuildingTypes[i].GetBuilding() == data)
                {
                    return this.m_resourceGeneratorBuildingTypes[i].GetModifier();
                }
            }

            return 0;
        }
    }
}
