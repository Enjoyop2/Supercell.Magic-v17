namespace Supercell.Magic.Logic.Calendar
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicCalendarEventGenericTest : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 37;

        private string m_key;
        private readonly Dictionary<string, string> m_configStringList = new();
        private readonly Dictionary<string, int> m_configIntList = new();
        private readonly Dictionary<string, bool> m_configBooleanList = new();

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public string GetKey() => this.m_key;
        public bool HasBooleanConfigProperty(string key) => this.m_configBooleanList.ContainsKey(key);
        public bool HasIntConfigProperty(string key) => this.m_configIntList.ContainsKey(key);
        public int GetIntConfigProperty(string key) => this.m_configIntList.GetValueOrDefault(key);

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_key = LogicJSONHelper.GetString(jsonObject, "key");

            LogicJSONArray integers = jsonObject.GetJSONArray("configIntList");
            for (int i = 0; integers != null && i < integers.Size(); i++)
            {
                LogicJSONObject entry = integers.GetJSONObject(i);
                this.m_configIntList[LogicJSONHelper.GetString(entry, "key")] = LogicJSONHelper.GetInt(entry, "value");
            }

            LogicJSONArray strings = jsonObject.GetJSONArray("configStringList");
            for (int i = 0; strings != null && i < strings.Size(); i++)
            {
                LogicJSONObject entry = strings.GetJSONObject(i);
                this.m_configStringList[LogicJSONHelper.GetString(entry, "key")] = LogicJSONHelper.GetString(entry, "value");
            }

            LogicJSONArray flags = jsonObject.GetJSONArray("configBooleanList");
            for (int i = 0; flags != null && i < flags.Size(); i++)
            {
                LogicJSONObject entry = flags.GetJSONObject(i);
                this.m_configBooleanList[LogicJSONHelper.GetString(entry, "key")] = LogicJSONHelper.GetBool(entry, "value");
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("key", new LogicJSONString(this.m_key));
            LogicJSONArray integers = new LogicJSONArray();
            foreach (var pair in this.m_configIntList)
            {
                LogicJSONObject entry = new LogicJSONObject();
                entry.Put("key", new LogicJSONString(pair.Key));
                entry.Put("value", new LogicJSONNumber(pair.Value));
                integers.Add(entry);
            }
            jsonObject.Put("configIntList", integers);

            LogicJSONArray strings = new LogicJSONArray();
            foreach (var pair in this.m_configStringList)
            {
                LogicJSONObject entry = new LogicJSONObject();
                entry.Put("key", new LogicJSONString(pair.Key));
                entry.Put("value", new LogicJSONString(pair.Value));
                strings.Add(entry);
            }
            jsonObject.Put("configStringList", strings);

            LogicJSONArray flags = new LogicJSONArray();
            foreach (var pair in this.m_configBooleanList)
            {
                LogicJSONObject entry = new LogicJSONObject();
                entry.Put("key", new LogicJSONString(pair.Key));
                entry.Put("value", new LogicJSONBoolean(pair.Value));
                flags.Add(entry);
            }
            jsonObject.Put("configBooleanList", flags);
            return jsonObject;
        }
    }
}
