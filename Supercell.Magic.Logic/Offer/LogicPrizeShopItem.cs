namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicPrizeShopItem: something that the player can buy for league medals.</summary>
    public class LogicPrizeShopItem
    {
        private LogicDeliverable m_deliverable;
        private LogicData m_minLeague;
        private int m_cost;
        private int m_cooldownHours;

        /// <returns>null while the shop is closed</returns>
        public static LogicArrayList<LogicPrizeShopItem> GetAllItems(LogicLevel level)
        {
            // v17.360.13 LogicPrizeShopItem::getAllItems (0x10080331C)
            return ((LogicCalendarEventPrizeShop) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventPrizeShop.EVENT_TYPE))?.GetItems();
        }

        /// <summary>Fixes what depends on the player, such as an amount that grows with the town hall.</summary>
        public void InitDeliverable(LogicClientAvatar avatar)
        {
            this.m_deliverable = this.m_deliverable?.CloneFinal(avatar);
        }

        public LogicDeliverable GetDeliverable()
        {
            return this.m_deliverable;
        }

        public int GetCost()
        {
            return this.m_cost;
        }

        public int GetCooldownHours()
        {
            return this.m_cooldownHours;
        }

        public void ParseJson(LogicJSONObject jsonObject)
        {
            // v17.360.13 LogicPrizeShopItem::parseJson (0x1008034E0)
            LogicJSONObject deliverableObject = jsonObject.GetJSONObject("deliverable");

            this.m_deliverable = deliverableObject != null ? LogicJSONHelper.GetLogicDeliverable(deliverableObject) : null;
            this.m_cost = LogicJSONHelper.GetInt(jsonObject, "cost", 0);
            this.m_minLeague = LogicJSONHelper.GetLogicData(jsonObject, "minLeague", null);
            this.m_cooldownHours = LogicJSONHelper.GetInt(jsonObject, "cooldownHours", 0);
        }

        public LogicJSONObject CreateJson()
        {
            // v17.360.13 LogicPrizeShopItem::createJson (0x1008033F8)
            LogicJSONObject jsonObject = new LogicJSONObject(2);
            LogicJSONObject deliverableObject = new LogicJSONObject();

            this.m_deliverable.WriteToJSON(deliverableObject);
            jsonObject.Put("deliverable", deliverableObject);
            jsonObject.Put("cost", new LogicJSONNumber(this.m_cost));

            if (this.m_minLeague != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "minLeague", this.m_minLeague);
            }

            if (this.m_cooldownHours >= 1)
            {
                jsonObject.Put("cooldownHours", new LogicJSONNumber(this.m_cooldownHours));
            }

            return jsonObject;
        }
    }
}
