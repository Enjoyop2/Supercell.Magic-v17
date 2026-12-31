namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventBattleOptions : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 76;
        private LogicJSONArray m_triggers;
        private int m_timeoutSeconds;
        private bool m_useStarTriggers;
        private int m_newToSeeingPauseLengthSeconds;
        private int m_menuConsideredNewCount;
        private int m_pauseDurationForEndOfBattleTrigger;
        private readonly LogicArrayList<int> m_allowedMatchTypes = new LogicArrayList<int>();

        public override bool HasEventEntry() => this.GetSCFile() != null;

        public override int GetCalendarEventType() => EVENT_TYPE;

        public override bool IsNeededForReplay() => true;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_timeoutSeconds = jsonObject.GetJSONNumber("timeoutSeconds")?.GetIntValue() ?? 5;
            this.m_useStarTriggers = LogicJSONHelper.GetBool(jsonObject, "useStarTriggers");
            this.m_newToSeeingPauseLengthSeconds = jsonObject.GetJSONNumber("newToSeeingPauseLengthSeconds")?.GetIntValue() ?? 0;
            this.m_menuConsideredNewCount = jsonObject.GetJSONNumber("menuConsideredNewCount")?.GetIntValue() ?? 0;
            this.m_pauseDurationForEndOfBattleTrigger = jsonObject.GetJSONNumber("pauseDurationForEndOfBattleTrigger")?.GetIntValue() ?? 0;
            this.m_triggers = jsonObject.GetJSONArray("triggers");
            this.m_allowedMatchTypes.Clear();
            var matchTypes = jsonObject.GetJSONArray("allowedMatchTypes");
            for (int i = 0; i < (matchTypes?.Size() ?? 0); i++)
                this.m_allowedMatchTypes.Add(matchTypes.Get(i) is LogicJSONString text
                    ? LogicStringUtil.ConvertToInt(text.GetStringValue())
                    : matchTypes.GetJSONNumber(i)?.GetIntValue() ?? 0);
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            json.Put("timeoutSeconds", new LogicJSONNumber(this.m_timeoutSeconds));
            json.Put("useStarTriggers", new LogicJSONBoolean(this.m_useStarTriggers));
            json.Put("newToSeeingPauseLengthSeconds", new LogicJSONNumber(this.m_newToSeeingPauseLengthSeconds));
            json.Put("menuConsideredNewCount", new LogicJSONNumber(this.m_menuConsideredNewCount));
            json.Put("pauseDurationForEndOfBattleTrigger", new LogicJSONNumber(this.m_pauseDurationForEndOfBattleTrigger));
            if (this.m_triggers != null)
                json.Put("triggers", this.m_triggers);
            var matchTypes = new LogicJSONArray(this.m_allowedMatchTypes.Size());
            for (int i = 0; i < this.m_allowedMatchTypes.Size(); i++)
                matchTypes.Add(new LogicJSONString(this.m_allowedMatchTypes[i].ToString()));
            json.Put("allowedMatchTypes", matchTypes);
            return json;
        }

        public bool IsUseStarTriggers() => this.m_useStarTriggers;

        public bool IsMatchTypeAllowed(int matchType) => this.m_allowedMatchTypes.IndexOf(matchType) != -1;

        public int GetDestructionTriggerCount() => this.m_useStarTriggers ? 0 : this.m_triggers?.Size() ?? 0;

        public int GetDestructionPercentage(int index)
        {
            var trigger = this.m_triggers?.GetJSONObject(index);
            return trigger != null ? LogicJSONHelper.GetInt(trigger, "destructionPercentage", 0) : 0;
        }

        // A player who made few choices so far gets more time.
        public int GetPauseDuration(int choices, bool endOfBattle)
        {
            int seconds = this.m_timeoutSeconds;
            if (endOfBattle && this.m_pauseDurationForEndOfBattleTrigger > 0)
                seconds = this.m_pauseDurationForEndOfBattleTrigger;
            else if (this.m_newToSeeingPauseLengthSeconds >= 1 && choices < this.m_menuConsideredNewCount)
                seconds = this.m_newToSeeingPauseLengthSeconds;
            return 1000 * LogicMath.Clamp(seconds, 1, 600);
        }

        public LogicJSONArray GetSlots(int pull)
        {
            int count = this.m_triggers?.Size() ?? 0;
            if (count == 0 || pull < 1)
                return null;
            return this.m_triggers.GetJSONObject(System.Math.Min(pull, count) - 1)?.GetJSONArray("slots");
        }
    }
}
