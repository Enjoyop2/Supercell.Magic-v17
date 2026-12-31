namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarEventEnableArmyCookbookRecipe : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 52;

        private string m_cookbookRecipe;
        private LogicCookbookArmyData m_cookbookData;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_cookbookRecipe = LogicJSONHelper.GetString(jsonObject, "cookbookRecipe", string.Empty, false);
            this.m_cookbookData = LogicDataTables.GetCookbookArmyByName(this.m_cookbookRecipe, null);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("cookbookRecipe", new LogicJSONString(this.m_cookbookRecipe));
            return jsonObject;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventEnableArmyCookbookRecipe.EVENT_TYPE;
        }

        public LogicCookbookArmyData GetCookbookData()
        {
            return this.m_cookbookData;
        }
    }
}
