namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicPrizeShopItem
    {
        private LogicDeliverable m_deliverable;
        private LogicData m_minLeague;
        private int m_cost;
        private int m_cooldownHours;

        public static LogicArrayList<LogicPrizeShopItem> GetAllItems(LogicLevel level)
        {
            return ((LogicCalendarEventPrizeShop) level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventPrizeShop.EVENT_TYPE))?.GetItems();
        }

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
            LogicJSONObject deliverableObject = jsonObject.GetJSONObject("deliverable");

            this.m_deliverable = deliverableObject != null ? LogicJSONHelper.GetLogicDeliverable(deliverableObject) : null;
            this.m_cost = LogicJSONHelper.GetInt(jsonObject, "cost", 0);
            this.m_minLeague = LogicJSONHelper.GetLogicData(jsonObject, "minLeague", null);
            this.m_cooldownHours = LogicJSONHelper.GetInt(jsonObject, "cooldownHours", 0);
        }

        public LogicJSONObject CreateJson()
        {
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
