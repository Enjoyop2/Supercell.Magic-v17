namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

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
                LogicJSONObject itemObject = itemArray.GetJSONObject(i);

                if (itemObject != null)
                {
                    LogicPrizeShopItem item = new LogicPrizeShopItem();

                    item.ParseJson(itemObject);

                    // The purchase command counts only the items that have a deliverable.
                    if (item.GetDeliverable() != null)
                    {
                        this.m_items.Add(item);
                    }
                }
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

        public override bool SupportsVisibleTime()
        {
            return false;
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
