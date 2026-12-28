namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventWarLeague : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 8;

        private int m_signupDuration;
        private int m_bracketSize;
        private int m_warDuration;
        private int m_warAttacks;
        private readonly LogicArrayList<int> m_warSizes = new LogicArrayList<int>();

        public override int GetCalendarEventType() => EVENT_TYPE;

        // LogicCalendarEventWarLeague::parseJson (0x1007eda14). The client's validation level is non-strict.
        public override void Load(LogicJSONObject json)
        {
            base.Load(json);
            this.m_signupDuration = LogicJSONHelper.GetInt(json, "signupDuration");
            this.m_bracketSize = LogicJSONHelper.GetInt(json, "bracketSize");
            this.m_warDuration = LogicJSONHelper.GetInt(json, "warDuration");
            this.m_warAttacks = LogicJSONHelper.GetInt(json, "warAttacks");
            LogicJSONHelper.CopyIntArray(json.GetJSONArray("warSizes"), this.m_warSizes);
            this.DoFieldAssert(this.m_warSizes.Size() > 0, "warSizes", "War sizes cannot be empty");
            this.DoFieldAssert(this.m_bracketSize is >= 2 and <= 8, "bracketSize", "Bracket size must be between 2 + 8");
            this.DoFieldAssert(this.m_bracketSize % 2 == 0, "bracketSize", "Bracket size cannot be odd");
            this.DoFieldAssert(this.m_signupDuration >= 60, "signupDuration", "Signup Duration needs to be longer.");
            this.DoFieldAssert(this.GetEndTime() - this.GetStartTime() >= this.m_signupDuration + this.m_bracketSize * (this.m_warDuration / 2),
                               "endTime", "End Time not long enough given Signup Duration + (BracketSize x War Duration)");

            int win = LogicJSONHelper.GetInt(json, "warWinLootMultiplier", this.GetAllianceWarWinLootMultiplier());
            int draw = LogicJSONHelper.GetInt(json, "warDrawLootMultiplier", this.GetAllianceWarDrawLootMultiplier());
            int loss = LogicJSONHelper.GetInt(json, "warLoseLootMultiplier", this.GetAllianceWarLooseLootMultiplier());
            this.DoFieldAssert(win is >= 1 and <= 10, "warWinLootMultiplier", "War league win loot multiplier must be between 1 and 10.");
            this.DoFieldAssert(draw > 0 && draw <= win, "warDrawLootMultiplier", "War league draw loot multiplier must be between 1 and win multiplier.");
            this.DoFieldAssert(loss > 0 && loss <= draw, "warLoseLootMultiplier", "War league draw loot multiplier must be between 1 and draw multiplier.");
            this.SetAllianceWarWinLootMultiplier(win);
            this.SetAllianceWarDrawLootMultiplier(draw);
            this.SetAllianceWarLooseLootMultiplier(loss);

            win = LogicJSONHelper.GetInt(json, "warWinLootMultiplierOre", this.GetAllianceWarWinOreMultiplier());
            draw = LogicJSONHelper.GetInt(json, "warDrawLootMultiplierOre", this.GetAllianceWarDrawOreMultiplier());
            loss = LogicJSONHelper.GetInt(json, "warLoseLootMultiplierOre", this.GetAllianceWarLooseOreMultiplier());
            this.DoFieldAssert(win is >= 1 and <= 10, "warWinLootMultiplierOre", "War league win ore multiplier must be between 1 and 10.");
            this.DoFieldAssert(draw > 0 && draw <= win, "warDrawLootMultiplierOre", "War league draw ore multiplier must be between 1 and win multiplier.");
            this.DoFieldAssert(loss > 0 && loss <= draw, "warLoseLootMultiplierOre", "War league draw ore multiplier must be between 1 and draw multiplier.");
            this.SetAllianceWarWinOreMultiplier(win);
            this.SetAllianceWarDrawOreMultiplier(draw);
            this.SetAllianceWarLooseOreMultiplier(loss);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject json = base.Save();
            json.Put("signupDuration", new LogicJSONNumber(this.m_signupDuration));
            json.Put("bracketSize", new LogicJSONNumber(this.m_bracketSize));
            json.Put("warSizes", LogicJSONHelper.CreateJSONArray(this.m_warSizes));
            json.Put("warDuration", new LogicJSONNumber(this.m_warDuration));
            json.Put("warAttacks", new LogicJSONNumber(this.m_warAttacks));
            json.Put("warWinLootMultiplier", new LogicJSONNumber(this.GetAllianceWarWinLootMultiplier()));
            json.Put("warDrawLootMultiplier", new LogicJSONNumber(this.GetAllianceWarDrawLootMultiplier()));
            json.Put("warLoseLootMultiplier", new LogicJSONNumber(this.GetAllianceWarLooseLootMultiplier()));
            json.Put("warWinLootMultiplierOre", new LogicJSONNumber(this.GetAllianceWarWinOreMultiplier()));
            json.Put("warDrawLootMultiplierOre", new LogicJSONNumber(this.GetAllianceWarDrawOreMultiplier()));
            json.Put("warLoseLootMultiplierOre", new LogicJSONNumber(this.GetAllianceWarLooseOreMultiplier()));
            return json;
        }

        public LogicArrayList<int> GetWarSizes(LogicWarLeagueData league)
        {
            LogicArrayList<int> sizes = new LogicArrayList<int>();
            for (int i = 0; i < this.m_warSizes.Size(); i++)
            {
                sizes.Add(this.m_warSizes[i]);
                if (league?.GetAllowFirstWarSizeOnly() == true)
                    break;
            }
            return sizes;
        }

        public bool IsSignupPossible(int timestamp)
        {
            return this.GetStartTime() <= timestamp && timestamp <= this.GetStartTime() + this.m_signupDuration;
        }

        public static LogicCalendarEventWarLeague GetFirstActiveWarLeagueEvent(LogicCalendar calendar)
        {
            return (LogicCalendarEventWarLeague) calendar?.GetFirstActiveCalendarEventOfType(EVENT_TYPE);
        }
    }
}
