namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicVillageBackgroundData (village_backgrounds): a scenery.</summary>
    public class LogicVillageBackgroundData : LogicData
    {
        public const int HOME_TYPE_HOME = 0;
        public const int HOME_TYPE_WAR = 1;
        public const int HOME_TYPE_BUILDER_BASE = 2;
        public const int HOME_TYPE_NPC = 3;
        public const int HOME_TYPE_CAPITAL = 4;

        private bool m_enableByCalendar;
        private bool m_defaultBackground;
        private bool m_freeBackground;
        private int m_homeType;
        private int m_requiredTownHallLevel;
        private int m_purchasePrice;

        public LogicVillageBackgroundData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicVillageBackgroundData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_enableByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);
            this.m_defaultBackground = this.GetBooleanValue("DefaultBackground", 0);
            this.m_freeBackground = this.m_defaultBackground || this.GetBooleanValue("FreeBackground", 0);
            this.m_requiredTownHallLevel = this.GetIntegerValue("RequiredTHLevel", 0) - 1;
            this.m_purchasePrice = this.GetIntegerValue("PurchasePrice", 0);

            if (!this.m_enableByCalendar)
            {
                this.m_homeType = LogicVillageBackgroundData.ToHomeType(this.GetValue("HomeType", 0));
            }
        }

        private static int ToHomeType(string value)
        {
            switch (value)
            {
                case "HOME":
                    return LogicVillageBackgroundData.HOME_TYPE_HOME;
                case "WAR":
                    return LogicVillageBackgroundData.HOME_TYPE_WAR;
                case "BB":
                    return LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;
                case "NPC":
                    return LogicVillageBackgroundData.HOME_TYPE_NPC;
                case "CAPITAL":
                    return LogicVillageBackgroundData.HOME_TYPE_CAPITAL;
                default:
                    Debugger.Error(string.Format("unknown home type ({0})", value));
                    return LogicVillageBackgroundData.HOME_TYPE_HOME;
            }
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enableByCalendar;
        }

        public bool IsDefaultBackground()
        {
            return this.m_defaultBackground;
        }

        public bool IsFreeBackground()
        {
            return this.m_freeBackground;
        }

        public int GetHomeType()
        {
            return this.m_homeType;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTownHallLevel;
        }

        public bool IsPlayerBackground()
        {
            return this.m_homeType < LogicVillageBackgroundData.HOME_TYPE_NPC;
        }

        /// <summary>The price of the offer of the calendar, or the price that the scenery always has. 0 when it is not for sale.</summary>
        public int GetDiamondPurchasePrice(LogicCalendar calendar)
        {
            if (!this.IsPlayerBackground())
            {
                return 0;
            }

            LogicArrayList<LogicCalendarEvent> events = calendar.GetActiveCalendarEvents();

            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicEnableVillageBackgroundPurchaseEvent purchaseEvent && purchaseEvent.GetBackground() == this)
                {
                    return purchaseEvent.GetPrice();
                }
            }

            return this.m_purchasePrice;
        }
    }
}
