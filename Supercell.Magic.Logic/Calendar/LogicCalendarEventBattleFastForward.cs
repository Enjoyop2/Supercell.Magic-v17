namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicCalendarEventBattleFastForward : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 72;
        private int m_maxSpeed = 4;
        private int m_minSeconds = 120;
        private int m_capitalMinSeconds = 60;
        private int m_builderBaseMinSeconds = 60;
        private bool m_requireNoActions = true;
        private bool m_enabledInHomeVillage = true;
        private bool m_enabledInBuilderBase = true;
        private bool m_enabledInClanCapital = true;

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public int GetMaxSpeed() => this.m_maxSpeed;
        public int GetMinSeconds() => this.m_minSeconds;
        public int GetCapitalMinSeconds() => this.m_capitalMinSeconds;
        public int GetBuilderBaseMinSeconds() => this.m_builderBaseMinSeconds;
        public bool GetRequireNoActions() => this.m_requireNoActions;
        public bool GetEnabledInHomeVillage() => this.m_enabledInHomeVillage;
        public bool GetEnabledInBuilderBase() => this.m_enabledInBuilderBase;
        public bool GetEnabledInClanCapital() => this.m_enabledInClanCapital;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_maxSpeed = jsonObject.GetJSONNumber("maxSpeed")?.GetIntValue() ?? 4;
            this.m_minSeconds = jsonObject.GetJSONNumber("minSeconds")?.GetIntValue() ?? 120;
            this.m_capitalMinSeconds = jsonObject.GetJSONNumber("capitalMinSeconds")?.GetIntValue() ?? 60;
            this.m_builderBaseMinSeconds = jsonObject.GetJSONNumber("builderBaseMinSeconds")?.GetIntValue() ?? 60;
            this.m_requireNoActions = LogicJSONHelper.GetBool(jsonObject, "requireNoActions", true);
            this.m_enabledInHomeVillage = LogicJSONHelper.GetBool(jsonObject, "enabledInHomeVillage", true);
            this.m_enabledInBuilderBase = LogicJSONHelper.GetBool(jsonObject, "enabledInBuilderBase", true);
            this.m_enabledInClanCapital = LogicJSONHelper.GetBool(jsonObject, "enabledInClanCapital", true);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject json = base.Save();
            json.Put("maxSpeed", new LogicJSONNumber(this.m_maxSpeed));
            json.Put("minSeconds", new LogicJSONNumber(this.m_minSeconds));
            json.Put("capitalMinSeconds", new LogicJSONNumber(this.m_capitalMinSeconds));
            json.Put("builderBaseMinSeconds", new LogicJSONNumber(this.m_builderBaseMinSeconds));
            json.Put("requireNoActions", new LogicJSONBoolean(this.m_requireNoActions));
            json.Put("enabledInHomeVillage", new LogicJSONBoolean(this.m_enabledInHomeVillage));
            json.Put("enabledInBuilderBase", new LogicJSONBoolean(this.m_enabledInBuilderBase));
            json.Put("enabledInClanCapital", new LogicJSONBoolean(this.m_enabledInClanCapital));
            return json;
        }
    }
}
