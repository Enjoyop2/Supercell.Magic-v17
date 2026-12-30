using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarKey
	{
		private string s_key;
		private string s_nonce;

		public static LogicCalendarKey Create(LogicJSONObject jsonObject)
		{
			string key = LogicJSONHelper.GetString(jsonObject, "Key", string.Empty, false);

			if (key.Length == 0)
			{
				return null;
			}

			return new LogicCalendarKey
			{
				s_key = key,
				s_nonce = LogicJSONHelper.GetString(jsonObject, "Nonce", string.Empty, false)
			};
		}

		public void Save(LogicJSONObject jsonObject)
		{
			jsonObject.Put("Key", new LogicJSONString(s_key));
			jsonObject.Put("Nonce", new LogicJSONString(s_nonce));
		}
	}
}