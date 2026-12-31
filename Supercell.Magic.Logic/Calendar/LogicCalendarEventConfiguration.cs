namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Titan.Json;

    internal sealed class LogicCalendarEventConfiguration : LogicCalendarEvent
    {
        private readonly int m_type;
        private readonly string[] m_fields;
        private LogicJSONObject m_config;

        internal LogicCalendarEventConfiguration(int type, params string[] fields)
        {
            this.m_type = type;
            this.m_fields = fields;
        }

        public override int GetCalendarEventType() => this.m_type;

        public override bool HasEventEntry()
        {
            return this.m_type switch
            {
                6 or 10 or 14 or 27 or 35 or 41 or 57 or 60 or 61 or 65 or 66 or 67 or 71 or 73 or 77 or 78 => false,
                _ => base.HasEventEntry()
            };
        }

        public override bool SupportsVisibleTime()
        {
            return this.m_type switch
            {
                25 => false,
                31 => this.GetSCFile() != null && this.GetImageFile() != null,
                _ => base.SupportsVisibleTime()
            };
        }

        public override bool IsNeededForReplay()
        {
            return this.m_type switch
            {
                57 => true,
                58 or 62 => false,
                _ => base.IsNeededForReplay()
            };
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_config = new LogicJSONObject();
            foreach (string field in this.m_fields)
                if (jsonObject.Get(field) is LogicJSONNode node)
                    this.m_config.Put(field, node);
        }

        internal LogicJSONObject GetConfig(string field)
        {
            return this.m_config?.GetJSONObject(field);
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            foreach (string field in this.m_fields)
                if (this.m_config?.Get(field) is LogicJSONNode node)
                    json.Put(field, node);
            return json;
        }
    }
}
