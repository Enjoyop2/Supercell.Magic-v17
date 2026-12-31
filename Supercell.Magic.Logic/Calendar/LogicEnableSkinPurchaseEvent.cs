namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicEnableSkinPurchaseEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 21;

        private LogicSkinData m_skin;
        private int m_price;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_skin = LogicJSONHelper.GetDataFromObject(jsonObject, "skin", LogicDataType.SKIN, null) as LogicSkinData;
            this.DoFieldAssert(this.m_skin != null, "skin", "Skin must be set");
            this.DoFieldAssert(this.m_skin != null && !this.m_skin.IsDefaultSkin(), "skin", "Skin must not be a default skin");
            this.m_price = LogicJSONHelper.GetInt(jsonObject, "price", 0);
            this.DoFieldAssert(this.m_price > 0, "price", "Price must be greater than 0");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            LogicJSONHelper.SetLogicData(jsonObject, "skin", this.m_skin);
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
            return LogicEnableSkinPurchaseEvent.EVENT_TYPE;
        }

        public LogicSkinData GetSkin()
        {
            return this.m_skin;
        }

        public int GetPrice()
        {
            return this.m_price;
        }

        public static LogicEnableSkinPurchaseEvent FindEventForSkin(LogicCalendar calendar, LogicSkinData data)
        {
            LogicArrayList<LogicCalendarEvent> events = calendar.GetActiveCalendarEvents();

            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicEnableSkinPurchaseEvent purchaseEvent && purchaseEvent.m_skin == data)
                {
                    return purchaseEvent;
                }
            }

            return null;
        }
    }
}
