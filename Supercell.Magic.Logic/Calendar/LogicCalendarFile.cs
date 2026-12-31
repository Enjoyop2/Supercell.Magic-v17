namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarFile
    {
        private readonly string m_path;
        private readonly string m_checksumSha1;
        private readonly LogicCalendarKey m_key;

        public LogicCalendarFile(LogicJSONObject jsonObject)
        {
            this.m_path = LogicJSONHelper.GetString(jsonObject, "Path");
            this.m_checksumSha1 = LogicJSONHelper.GetString(jsonObject, "ChecksumSha1", string.Empty, false);
            this.m_key = LogicCalendarKey.Create(jsonObject);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("Path", new LogicJSONString(this.m_path));
            jsonObject.Put("ChecksumSha1", new LogicJSONString(this.m_checksumSha1));

            if (this.m_key != null)
            {
                this.m_key.Save(jsonObject);
            }

            return jsonObject;
        }

        public LogicCalendarKey GetKey()
        {
            return this.m_key;
        }

        public string GetPath()
        {
            return this.m_path;
        }
    }
}
