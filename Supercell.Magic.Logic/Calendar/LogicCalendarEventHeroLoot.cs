namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventHeroLoot : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 50;

        private LogicData m_lootableResource;

        private int m_lootScale;
        private int m_minTownHallLevel;

        private bool m_lootOnKill;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_lootScale = LogicJSONHelper.GetInt(jsonObject, "lootScale", 0);
            this.m_lootOnKill = LogicJSONHelper.GetBool(jsonObject, "lootOnKill");
            this.m_lootableResource = LogicJSONHelper.GetLogicData(jsonObject, "lootableResource", null);
            this.m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;

            this.DoFieldAssert(this.m_lootScale > 0, "lootScale", "Loot scale must be more than zero.");
            this.DoFieldAssert(this.m_lootableResource != null, "lootableResource", "Loot resource must be set.");
            this.DoFieldAssert(this.m_minTownHallLevel >= 0, "minTownHallLevel", "Minimum Town Hall level must be at least 1.");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            jsonObject.Put("lootScale", new LogicJSONNumber(this.m_lootScale));
            jsonObject.Put("lootOnKill", new LogicJSONBoolean(this.m_lootOnKill));
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "lootableResource", this.m_lootableResource);
            jsonObject.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHallLevel + 1));

            return jsonObject;
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.m_minTownHallLevel <= townHallLevel && this.GetStartTime() <= timestamp && this.GetEndTime() >= timestamp;
        }

        public LogicData GetLootableResource()
        {
            return this.m_lootableResource;
        }

        public int GetLootScale()
        {
            return this.m_lootScale;
        }

        public bool IsLootOnKill()
        {
            return this.m_lootOnKill;
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventHeroLoot.EVENT_TYPE;
        }
    }
}
