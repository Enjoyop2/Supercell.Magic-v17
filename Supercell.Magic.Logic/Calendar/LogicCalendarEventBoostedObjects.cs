namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    internal sealed class LogicCalendarEventBoostedObjects : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 64;

        private readonly LogicArrayList<LogicData> m_boostedObjects = new();

        public override int GetCalendarEventType() => EVENT_TYPE;
        public override bool IsNeededForReplay() => true;
        public LogicArrayList<LogicData> GetBoostedObjects() => this.m_boostedObjects;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_boostedObjects.Clear();
            var objects = jsonObject.GetJSONArray("boostedObjects");

            for (int i = 0; objects != null && i < objects.Size(); i++)
                this.m_boostedObjects.Add(LogicJSONHelper.GetDataFromArray(objects, i));
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            if (this.m_boostedObjects.Size() > 0)
            {
                var objects = new LogicJSONArray(this.m_boostedObjects.Size());
                for (int i = 0; i < this.m_boostedObjects.Size(); i++)
                    LogicJSONHelper.AddDataToArray(objects, this.m_boostedObjects[i]);
                json.Put("boostedObjects", objects);
            }

            return json;
        }
    }
}
