namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicAudioOverrideItem
    {
        private readonly LogicCalendarFile m_overrideSoundFile;
        private string m_overrideFileName = string.Empty;

        public LogicAudioOverrideItem(LogicCalendarFile file)
        {
            this.m_overrideSoundFile = file;
        }

        public LogicCalendarFile GetOverrideSoundFile() => this.m_overrideSoundFile;

        public virtual void Load(LogicJSONObject json)
        {
            this.m_overrideFileName = LogicJSONHelper.GetString(json, "overrideFileName", string.Empty, false);
        }

        public virtual LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            json.Put("overrideFileName", new LogicJSONString(this.m_overrideFileName));
            return json;
        }
    }
}
