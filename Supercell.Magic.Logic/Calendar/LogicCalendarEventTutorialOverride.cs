namespace Supercell.Magic.Logic.Calendar
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventTutorialOverride : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 39;

        private readonly LogicArrayList<LogicData> m_missions = new();
        private readonly SortedDictionary<string, string> m_tutorialCharacter = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, string> m_characterResources = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, string> m_tutorialText = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, string> m_buttonText = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, string> m_tutorialMusic = new(StringComparer.Ordinal);
        private readonly SortedDictionary<string, string> m_tutorialSound = new(StringComparer.Ordinal);

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.LoadCustom(jsonObject);
        }

        private void LoadCustom(LogicJSONObject json)
        {
            var missions = json.GetJSONArray("Missions");
            for (int i = 0; missions != null && i < missions.Size(); i++)
                this.m_missions.Add(LogicJSONHelper.GetDataFromArray(missions, i));

            var actors = json.GetJSONArray("TutorialCharacter");
            for (int i = 0; actors != null && i < actors.Size(); i++)
                if (actors.Get(i) is LogicJSONObject actor)
                    this.ParseMovieClipOverride(actor);

            ParseStringValueOverride(json.GetJSONArray("TutorialText"), this.m_tutorialText, false);
            ParseStringValueOverride(json.GetJSONArray("ButtonText"), this.m_buttonText, false);
            ParseStringValueOverride(json.GetJSONArray("TutorialMusic"), this.m_tutorialMusic, true);
            ParseStringValueOverride(json.GetJSONArray("TutorialSound"), this.m_tutorialSound, true);
        }

        private void ParseMovieClipOverride(LogicJSONObject actor)
        {
            var export = actor.GetJSONObject("exportName");
            if (export == null)
                return;

            string value = LogicJSONHelper.GetString(export, "value", string.Empty, false);
            string replacement = LogicJSONHelper.GetString(export, "override", string.Empty, false);
            string resource = LogicJSONHelper.GetString(actor, "resource", string.Empty, false);
            this.m_tutorialCharacter.TryAdd(value, replacement);
            this.m_characterResources.TryAdd(replacement, resource.ToLowerInvariant());
        }

        private static void ParseStringValueOverride(LogicJSONArray entries, SortedDictionary<string, string> values, bool lowercase)
        {
            for (int i = 0; entries != null && i < entries.Size(); i++)
            {
                if (entries.Get(i) is not LogicJSONObject entry)
                    continue;
                string value = LogicJSONHelper.GetString(entry, "value", string.Empty, false);
                string replacement = LogicJSONHelper.GetString(entry, "override", string.Empty, false);
                if (lowercase)
                {
                    value = value.ToLowerInvariant();
                    replacement = replacement.ToLowerInvariant();
                }
                values.TryAdd(value, replacement);
            }
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            this.SaveCustom(json);
            return json;
        }

        // Always write all six arrays.
        private void SaveCustom(LogicJSONObject json)
        {
            var missions = new LogicJSONArray(this.m_missions.Size());
            for (int i = 0; i < this.m_missions.Size(); i++)
                LogicJSONHelper.AddDataToArray(missions, this.m_missions[i]);
            json.Put("Missions", missions);

            var actors = new LogicJSONArray(this.m_tutorialCharacter.Count);
            foreach (var pair in this.m_tutorialCharacter)
            {
                var actor = new LogicJSONObject();
                var export = new LogicJSONObject();
                export.Put("value", new LogicJSONString(pair.Key));
                export.Put("override", new LogicJSONString(pair.Value));
                actor.Put("exportName", export);
                actor.Put("resource", new LogicJSONString(this.m_characterResources[pair.Value]));
                actors.Add(actor);
            }
            json.Put("TutorialCharacter", actors);
            json.Put("TutorialText", CreateStringValueOverrideJson(this.m_tutorialText));
            json.Put("ButtonText", CreateStringValueOverrideJson(this.m_buttonText));
            json.Put("TutorialMusic", CreateStringValueOverrideJson(this.m_tutorialMusic));
            json.Put("TutorialSound", CreateStringValueOverrideJson(this.m_tutorialSound));
        }

        private static LogicJSONArray CreateStringValueOverrideJson(SortedDictionary<string, string> values)
        {
            var entries = new LogicJSONArray(values.Count);
            foreach (var pair in values)
            {
                var entry = new LogicJSONObject();
                entry.Put("value", new LogicJSONString(pair.Key));
                entry.Put("override", new LogicJSONString(pair.Value));
                entries.Add(entry);
            }
            return entries;
        }
    }
}
