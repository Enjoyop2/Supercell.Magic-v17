using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarInlineFile: a file whose text is part of the calendar.</summary>
	public class LogicCalendarInlineFile
	{
		private readonly string m_content;

		public LogicCalendarInlineFile(LogicJSONObject jsonObject)
		{
			m_content = LogicJSONHelper.GetString(jsonObject, "Content");
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();
			jsonObject.Put("Content", new LogicJSONString(m_content));
			return jsonObject;
		}

		public string GetContent()
		{
			return m_content;
		}
	}
}