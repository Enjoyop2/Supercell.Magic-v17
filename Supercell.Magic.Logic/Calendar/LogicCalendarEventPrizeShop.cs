namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCalendarEventPrizeShop: what the player can buy for league medals.</summary>
    public class LogicCalendarEventPrizeShop : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 11;

        private readonly LogicArrayList<LogicPrizeShopItem> m_items = new LogicArrayList<LogicPrizeShopItem>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicJSONArray itemArray = jsonObject.GetJSONArray("items");

            for (int i = 0; itemArray != null && i < itemArray.Size(); i++)
            {
                LogicPrizeShopItem item = new LogicPrizeShopItem();

                item.ParseJson(itemArray.GetJSONObject(i));
                this.m_items.Add(item);
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            LogicJSONArray itemArray = new LogicJSONArray(this.m_items.Size());

            for (int i = 0; i < this.m_items.Size(); i++)
            {
                itemArray.Add(this.m_items[i].CreateJson());
            }

            jsonObject.Put("items", itemArray);
            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventPrizeShop.EVENT_TYPE;
        }

        public LogicArrayList<LogicPrizeShopItem> GetItems()
        {
            return this.m_items;
        }
    }
}
