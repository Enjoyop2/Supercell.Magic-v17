namespace Supercell.Magic.Logic.Calendar
{
    using System;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicSfxOverrideItem : LogicAudioOverrideItem
    {
        private static readonly string[] OVERRIDE_TYPES =
        {
            "NONE",
            "SFX_CONTROLLABLE_HERO_MOVE",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_ENTER",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_BUTTON_TAP",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_RESOURCES_LOCAL_FLY",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_RESOURCES_LOCAL_LAND",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_RESOURCES_REMOTE_FLY",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_UNLOCK_REWARD",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_CLAIM_REWARD",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_UNLOCK_FINAL_REWARD",
            "SFX_CLAN_PROGRESS_EVENT_SCREEN_CLAIM_FINAL_REWARD",
            "SFX_UI_SP_BACKGROUND_LOOP"
        };

        private int m_overrideSfxType;
        private int m_pitch = 100;
        private int m_volume = 100;

        public LogicSfxOverrideItem(LogicCalendarFile file) : base(file)
        {
        }

        public override void Load(LogicJSONObject json)
        {
            base.Load(json);
            string type = json.GetJSONString("overrideSfxType")?.GetStringValue();
            this.m_overrideSfxType = Math.Max(0, Array.IndexOf(OVERRIDE_TYPES, type));
            this.m_pitch = json.GetJSONNumber("pitch")?.GetIntValue() ?? 100;
            this.m_volume = json.GetJSONNumber("volume")?.GetIntValue() ?? 100;
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            json.Put("overrideSfxType", new LogicJSONString(OVERRIDE_TYPES[this.m_overrideSfxType]));
            json.Put("pitch", new LogicJSONNumber(this.m_pitch));
            json.Put("volume", new LogicJSONNumber(this.m_volume));
            return json;
        }
    }
}
