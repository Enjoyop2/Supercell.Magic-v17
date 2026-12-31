namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventAudioOverride : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 46;

        private readonly LogicArrayList<LogicMusicOverrideItem> m_musicOverrides = new();
        private readonly LogicArrayList<LogicSfxOverrideItem> m_sfxOverrides = new();

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.LoadCustom(jsonObject);
        }

        private void LoadCustom(LogicJSONObject json)
        {
            var music = json.GetJSONArray("music_overrides");
            for (int i = 0; music != null && i < music.Size(); i++)
            {
                if (music.Get(i) is not LogicJSONObject entry)
                    continue;
                var item = new LogicMusicOverrideItem(this.ParseFile(entry, "overrideSoundFile", "ogg", null));
                item.Load(entry);
                this.m_musicOverrides.Add(item);
            }

            var sfx = json.GetJSONArray("sfx_overrides");
            for (int i = 0; sfx != null && i < sfx.Size(); i++)
            {
                if (sfx.Get(i) is not LogicJSONObject entry)
                    continue;
                var item = new LogicSfxOverrideItem(this.ParseFile(entry, "overrideSoundFile", "ogg", null));
                item.Load(entry);
                this.m_sfxOverrides.Add(item);
            }
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            this.SaveCustom(json);
            return json;
        }

        // Write both arrays even when empty.
        private void SaveCustom(LogicJSONObject json)
        {
            var music = new LogicJSONArray(this.m_musicOverrides.Size());
            json.Put("music_overrides", music);
            for (int i = 0; i < this.m_musicOverrides.Size(); i++)
            {
                var item = this.m_musicOverrides[i];
                var entry = item.Save();
                SaveFile(entry, "overrideSoundFile", item.GetOverrideSoundFile());
                music.Add(entry);
            }

            var sfx = new LogicJSONArray(this.m_sfxOverrides.Size());
            json.Put("sfx_overrides", sfx);
            for (int i = 0; i < this.m_sfxOverrides.Size(); i++)
            {
                var item = this.m_sfxOverrides[i];
                var entry = item.Save();
                SaveFile(entry, "overrideSoundFile", item.GetOverrideSoundFile());
                sfx.Add(entry);
            }
        }
    }
}
