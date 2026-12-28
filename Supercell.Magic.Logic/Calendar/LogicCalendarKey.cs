namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    public class LogicCalendarKey
    {
        private string m_key;
        private string m_nonce;

        public static LogicCalendarKey Create(LogicJSONObject jsonObject)
        {
            string key = LogicJSONHelper.GetString(jsonObject, "Key", string.Empty, false);

            if (key.Length == 0)
            {
                return null;
            }

            return new LogicCalendarKey
            {
                m_key = key,
                m_nonce = LogicJSONHelper.GetString(jsonObject, "Nonce", string.Empty, false)
            };
        }

        public void Save(LogicJSONObject jsonObject)
        {
            jsonObject.Put("Key", new LogicJSONString(this.m_key));
            jsonObject.Put("Nonce", new LogicJSONString(this.m_nonce));
        }
    }
}
