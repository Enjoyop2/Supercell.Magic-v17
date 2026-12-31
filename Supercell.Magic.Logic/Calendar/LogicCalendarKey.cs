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

            if (!LogicCalendarKey.IsHexString(key, 64))
            {
                return null;
            }

            string nonce = LogicJSONHelper.GetString(jsonObject, "Nonce", string.Empty, false);

            if (nonce.Length != 0 && !LogicCalendarKey.IsHexString(nonce, 48))
            {
                return null;
            }

            return new LogicCalendarKey
            {
                m_key = key,
                m_nonce = nonce
            };
        }

        public string GetNonce()
        {
            return this.m_nonce;
        }

        private static bool IsHexString(string value, int length)
        {
            if (value.Length != length)
            {
                return false;
            }

            for (int i = 0; i < length; i++)
            {
                char c = value[i];

                if ((c < '0' || c > '9') && (c < 'A' || c > 'F') && (c < 'a' || c > 'f'))
                {
                    return false;
                }
            }

            return true;
        }

        public void Save(LogicJSONObject jsonObject)
        {
            jsonObject.Put("Key", new LogicJSONString(this.m_key));
            jsonObject.Put("Nonce", new LogicJSONString(this.m_nonce));
        }
    }
}
