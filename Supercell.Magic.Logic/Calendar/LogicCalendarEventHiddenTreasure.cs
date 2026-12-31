namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventHiddenTreasure : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 43;

        private int m_realTreasurePerAttack;
        private int m_fakeTreasurePerAttack;
        private int m_treasurePerRefresh;
        private int m_treasureRefreshTimeMinutes;
        private int m_initialTreasureCount;
        private int m_minTownHallLevel;
        private LogicData m_treasurePool;
        private LogicData m_eventTheme;

        private readonly LogicArrayList<LogicData> m_lootableBuildingClasses = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicData> m_lootableBuildingTypes = new LogicArrayList<LogicData>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_realTreasurePerAttack = jsonObject.GetJSONNumber("realTreasurePerAttack")?.GetIntValue() ?? 0;
            this.m_fakeTreasurePerAttack = jsonObject.GetJSONNumber("fakeTreasurePerAttack")?.GetIntValue() ?? 0;
            this.m_treasurePerRefresh = jsonObject.GetJSONNumber("treasurePerRefresh")?.GetIntValue() ?? 0;
            this.m_treasureRefreshTimeMinutes = jsonObject.GetJSONNumber("treasureRefreshTimeMinutes")?.GetIntValue() ?? 0;
            this.m_initialTreasureCount = jsonObject.GetJSONNumber("initialTreasureCount")?.GetIntValue() ?? 0;
            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;

            this.m_eventTheme = LogicDataTables.GetDataByName(LogicJSONHelper.GetString(jsonObject, "eventTheme", "TreasureHunt", false), (int) LogicDataType.EVENT_THEME, null);
            this.m_treasurePool = LogicJSONHelper.GetLogicData(jsonObject, "treasurePool", LogicDataTables.GetRandomRewardPoolByName("CommonPool", null));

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
            jsonObject.Put("initialTreasureCount", new LogicJSONNumber(this.m_initialTreasureCount));
            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));

            if (this.m_eventTheme != null)
            {
                jsonObject.Put("eventTheme", new LogicJSONString(this.m_eventTheme.GetName()));
            }

            if (this.m_treasurePool != null)
            {
                jsonObject.Put("treasurePool", new LogicJSONString(this.m_treasurePool.GetGlobalID().ToString()));
            }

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

        public int GetInitialTreasureCount()
        {
            return this.m_initialTreasureCount;
        }

        public LogicArrayList<LogicData> GetLootableBuildingClasses()
        {
            return this.m_lootableBuildingClasses;
        }

        public LogicArrayList<LogicData> GetLootableBuildingTypes()
        {
            return this.m_lootableBuildingTypes;
        }

        public LogicData GetTreasurePool()
        {
            return this.m_treasurePool;
        }
    }
}
