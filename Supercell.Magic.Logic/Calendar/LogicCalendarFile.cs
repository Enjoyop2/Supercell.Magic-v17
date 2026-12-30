using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarFile
	{
		private readonly string m_path;
		private readonly string m_checksumSha1;
		private readonly LogicCalendarKey m_key;

		public LogicCalendarFile(LogicJSONObject jsonObject)
		{
			m_path = LogicJSONHelper.GetString(jsonObject, "Path");
			m_checksumSha1 = LogicJSONHelper.GetString(jsonObject, "ChecksumSha1", string.Empty, false);
			m_key = LogicCalendarKey.Create(jsonObject);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("Path", new LogicJSONString(m_path));
			jsonObject.Put("ChecksumSha1", new LogicJSONString(m_checksumSha1));

			if (m_key != null)
			{
				m_key.Save(jsonObject);
			}

			return jsonObject;
		}

		public string GetPath()
		{
			return m_path;
		}
	}
}