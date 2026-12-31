namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventGemDonation : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 9;

        private const string TYPE_ID_FIXED = "1";
        private const string TYPE_ID_RELATIVE = "2";

        private const int COST_TYPE_FIXED = 1;
        private const int COST_TYPE_RELATIVE = 2;

        private const int PASS_PERK_GEM_DONATION_COST = 40;

        private int m_donateCostType;
        private int m_fixedCostForDonate;
        private int m_pctCostForDonate;

        public LogicCalendarEventGemDonation()
        {
            this.m_fixedCostForDonate = 1;
            this.m_pctCostForDonate = 100;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            string donateCostType = LogicJSONHelper.GetString(jsonObject, "donateCostType");

            this.DoAssert(donateCostType.Length != 0, "Gem donation cost type has to be either Fixed cost or Relative cost.");

            switch (donateCostType)
            {
                case LogicCalendarEventGemDonation.TYPE_ID_FIXED:
                    this.m_donateCostType = LogicCalendarEventGemDonation.COST_TYPE_FIXED;
                    this.m_fixedCostForDonate = LogicJSONHelper.GetInt(jsonObject, "fixedCostForDonate");
                    break;
                case LogicCalendarEventGemDonation.TYPE_ID_RELATIVE:
                    this.m_donateCostType = LogicCalendarEventGemDonation.COST_TYPE_RELATIVE;
                    this.m_pctCostForDonate = LogicJSONHelper.GetInt(jsonObject, "pctCostForDonate");
                    break;
                default:
                    this.DoAssert(false, "Gem donation cost type " + donateCostType + " of wrong type.");
                    break;
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            switch (this.m_donateCostType)
            {
                case LogicCalendarEventGemDonation.COST_TYPE_FIXED:
                    this.DoAssert(this.m_fixedCostForDonate > 0, "Gem donate fixed cost has to larger than 0");
                    jsonObject.Put("donateCostType", new LogicJSONString(LogicCalendarEventGemDonation.TYPE_ID_FIXED));
                    jsonObject.Put("fixedCostForDonate", new LogicJSONNumber(this.m_fixedCostForDonate));
                    break;
                case LogicCalendarEventGemDonation.COST_TYPE_RELATIVE:
                    this.DoAssert(this.m_pctCostForDonate > 0, "Gem donate relative pct cost has to larger than 0");
                    jsonObject.Put("donateCostType", new LogicJSONString(LogicCalendarEventGemDonation.TYPE_ID_RELATIVE));
                    jsonObject.Put("pctCostForDonate", new LogicJSONNumber(this.m_pctCostForDonate));
                    break;
                default:
                    this.DoAssert(false, "Gem donate has to be either Fixed cost or Relative cost.");
                    break;
            }

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventGemDonation.EVENT_TYPE;
        }

        public static LogicCalendarEventGemDonation GetActiveEvent(LogicCalendar calendar)
        {
            LogicArrayList<LogicCalendarEvent> activeCalendarEvents = calendar.GetActiveCalendarEvents();
            LogicCalendarEventGemDonation activeEvent = null;
            int lowestCost = -1;

            for (int i = 0; i < activeCalendarEvents.Size(); i++)
            {
                if (activeCalendarEvents[i].GetCalendarEventType() == LogicCalendarEventGemDonation.EVENT_TYPE)
                {
                    LogicCalendarEventGemDonation calendarEvent = (LogicCalendarEventGemDonation) activeCalendarEvents[i];
                    int cost = calendarEvent.GetCost(10000);

                    if (cost >= 1 && (lowestCost < 1 || cost < lowestCost))
                    {
                        lowestCost = cost;
                        activeEvent = calendarEvent;
                    }
                }
            }

            return activeEvent;
        }

        public static int GetDonateCost(LogicLevel level, LogicCombatItemData data)
        {
            int cost = LogicGamePlayUtil.CalcPerkReduction(data.GetDonateCost(), LogicCalendarEventGemDonation.PASS_PERK_GEM_DONATION_COST, level);
            LogicCalendarEventGemDonation activeEvent = LogicCalendarEventGemDonation.GetActiveEvent(level.GetCalendar());

            return activeEvent != null ? LogicMath.Min(activeEvent.GetCost(cost), cost) : cost;
        }

        private int GetCost(int cost)
        {
            switch (this.m_donateCostType)
            {
                case LogicCalendarEventGemDonation.COST_TYPE_FIXED:
                    return this.m_fixedCostForDonate;
                case LogicCalendarEventGemDonation.COST_TYPE_RELATIVE:
                    return LogicMath.Max((int) ((long) this.m_pctCostForDonate * cost / 100L), 1);
                default:
                    return cost;
            }
        }
    }
}
