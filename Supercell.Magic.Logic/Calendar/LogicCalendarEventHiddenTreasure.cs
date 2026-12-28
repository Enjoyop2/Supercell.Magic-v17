namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventHiddenTreasure: enemy buildings hide treasure boxes for the time of the event.</summary>
    public class LogicCalendarEventHiddenTreasure : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 43;

        private int m_realTreasurePerAttack;
        private int m_fakeTreasurePerAttack;
        private int m_treasurePerRefresh;
        private int m_treasureRefreshTimeMinutes;
        private int m_minTownHallLevel;

        private readonly LogicArrayList<LogicData> m_lootableBuildingClasses = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_lootableBuildingTypes = new LogicArrayList<LogicData>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_realTreasurePerAttack = LogicJSONHelper.GetInt(jsonObject, "realTreasurePerAttack", 0);
            this.m_fakeTreasurePerAttack = LogicJSONHelper.GetInt(jsonObject, "fakeTreasurePerAttack", 0);
            this.m_treasurePerRefresh = LogicJSONHelper.GetInt(jsonObject, "treasurePerRefresh", 0);
            this.m_treasureRefreshTimeMinutes = LogicJSONHelper.GetInt(jsonObject, "treasureRefreshTimeMinutes", 0);
            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;

            LogicCalendarEventHiddenTreasure.LoadDataArray(jsonObject.GetJSONArray("lootableBuildingClasses"), this.m_lootableBuildingClasses);
            LogicCalendarEventHiddenTreasure.LoadDataArray(jsonObject.GetJSONArray("lootableBuildingTypes"), this.m_lootableBuildingTypes);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("realTreasurePerAttack", new LogicJSONNumber(this.m_realTreasurePerAttack));
            jsonObject.Put("fakeTreasurePerAttack", new LogicJSONNumber(this.m_fakeTreasurePerAttack));
            jsonObject.Put("treasurePerRefresh", new LogicJSONNumber(this.m_treasurePerRefresh));
            jsonObject.Put("treasureRefreshTimeMinutes", new LogicJSONNumber(this.m_treasureRefreshTimeMinutes));
            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));

            LogicCalendarEventHiddenTreasure.SaveDataArray(jsonObject, "lootableBuildingClasses", this.m_lootableBuildingClasses);
            LogicCalendarEventHiddenTreasure.SaveDataArray(jsonObject, "lootableBuildingTypes", this.m_lootableBuildingTypes);

            return jsonObject;
        }

        private static void LoadDataArray(LogicJSONArray jsonArray, LogicArrayList<LogicData> values)
        {
            values.Clear();

            for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
            {
                values.Add(LogicJSONHelper.GetDataFromArray(jsonArray, i));
            }
        }

        private static void SaveDataArray(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> values)
        {
            if (values.Size() > 0)
            {
                LogicJSONArray jsonArray = new LogicJSONArray(values.Size());

                for (int i = 0; i < values.Size(); i++)
                {
                    LogicJSONHelper.AddDataToArray(jsonArray, values[i]);
                }

                jsonObject.Put(key, jsonArray);
            }
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventHiddenTreasure.EVENT_TYPE;
        }

        /// <summary>A new event starts with no treasure found.</summary>
        public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
            {
                LogicLastEventIdStore lastEventIdStore = level.GetLastEventIdStore();

                if (lastEventIdStore.GetLastEventId(this.GetCalendarEventType()) != this.GetId())
                {
                    lastEventIdStore.SetLastEventId(this.GetCalendarEventType(), this.GetId());
                    homeOwnerAvatar.SetVariableByName("HiddenTreasureRemaining", 0);
                }
            }
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel && this.GetStartTime() <= timestamp && this.GetEndTime() >= timestamp;
        }

        public int GetRealTreasurePerAttack()
        {
            return this.m_realTreasurePerAttack;
        }

        public int GetFakeTreasurePerAttack()
        {
            return this.m_fakeTreasurePerAttack;
        }

        public int GetTreasurePerRefresh()
        {
            return this.m_treasurePerRefresh;
        }

        public int GetTreasureRefreshTimeMinutes()
        {
            return this.m_treasureRefreshTimeMinutes;
        }
    }
}
