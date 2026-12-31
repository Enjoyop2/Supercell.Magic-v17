namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicEnableVillageBackgroundPurchaseEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 22;

        private LogicVillageBackgroundData m_background;
        private int m_price;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_background = LogicJSONHelper.GetDataFromObject(jsonObject, "background", LogicDataType.VILLAGE_BACKGROUND, null) as LogicVillageBackgroundData;
            this.DoFieldAssert(this.m_background != null, "background", "Background must be set");
            this.m_price = LogicJSONHelper.GetInt(jsonObject, "price", 0);
            this.DoFieldAssert(this.m_price > 0, "price", "Price must be greater than 0");

            if (this.m_background != null)
            {
                this.DoFieldAssert(this.m_background.IsPlayerBackground(), "background", "Cannot sell NPC backgrounds");
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            LogicJSONHelper.SetLogicData(jsonObject, "background", this.m_background);
            jsonObject.Put("price", new LogicJSONNumber(this.m_price));
            return jsonObject;
        }

        public override bool HasEventEntry()
        {
            return false;
        }

        public override bool SupportsVisibleTime()
        {
            return false;
        }

        public override bool IsNeededForReplay()
        {
            return false;
        }

        public override int GetCalendarEventType()
        {
            return LogicEnableVillageBackgroundPurchaseEvent.EVENT_TYPE;
        }

        public LogicVillageBackgroundData GetBackground()
        {
            return this.m_background;
        }

        public int GetPrice()
        {
            return this.m_price;
        }
    }
}
