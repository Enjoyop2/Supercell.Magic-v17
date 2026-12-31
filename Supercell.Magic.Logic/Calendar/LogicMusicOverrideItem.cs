namespace Supercell.Magic.Logic.Calendar
{
    using System;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicMusicOverrideItem : LogicAudioOverrideItem
    {
        private static readonly string[] OVERRIDE_TYPES =
        {
            "NONE",
            "MUSIC_COMBAT",
            "MUSIC_COMBAT_ALT",
            "MUSIC_COMBAT_PREPARATION",
            "MUSIC_COMBAT_END_WIN",
            "MUSIC_COMBAT_END_LOSE",
            "MUSIC_BB_COMBAT",
            "MUSIC_BB_COMBAT_STAGE_2",
            "MUSIC_BB_COMBAT_PREPARATION",
            "MUSIC_BB_COMBAT_PREPARATION_STAGE_2",
            "MUSIC_BB_COMBAT_INTRO",
            "MUSIC_BB_COMBAT_END_WIN",
            "MUSIC_BB_COMBAT_END_LOSE",
            "MUSIC_WAR_MAP",
            "MUSIC_CAPITAL",
            "MUSIC_CAPITAL_RAID",
            "MUSIC_CAPITAL_RAID_PREPARATION",
            "MUSIC_NPC_CHALLENGE_COMBAT",
            "MUSIC_NPC_CHALLENGE_COMBAT_PREPARATION",
            "MUSIC_NPC_CHALLENGE_COMBAT_END_WIN",
            "MUSIC_NPC_CHALLENGE_COMBAT_END_LOSE",
            "MUSIC_CLAN_PROGRESS_EVENT_SCREEN",
            "MUSIC_VILLAGE_HOME",
            "MUSIC_VILLAGE_BB",
            "MUSIC_COUNT"
        };

        private int m_overrideMusicType;

        public LogicMusicOverrideItem(LogicCalendarFile file) : base(file)
        {
        }

        public override void Load(LogicJSONObject json)
        {
            base.Load(json);
            string type = json.GetJSONString("overrideMusicType")?.GetStringValue();
            this.m_overrideMusicType = Math.Max(0, Array.IndexOf(OVERRIDE_TYPES, type));
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            json.Put("overrideMusicType", new LogicJSONString(OVERRIDE_TYPES[this.m_overrideMusicType]));
            return json;
        }
    }
}
