using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicRewardBox: a chest that the player got and did not open yet.</summary>
	public class LogicRewardBox
	{
		private int m_initialRarity;
		private LogicRandomRewardBoxData m_box;
		private int m_calendarEventId;
		private int m_calendarEventVariantId;
		private int m_coi;
		private int m_source;

		public LogicRewardBox()
		{
		}

		public LogicRewardBox(LogicRandomRewardBoxData box, int initialRarity, int calendarEventId, int calendarEventVariantId, int coi, int source)
		{
			m_box = box;
			m_initialRarity = initialRarity;
			m_calendarEventId = calendarEventId;
			m_calendarEventVariantId = calendarEventVariantId;
			m_coi = coi;
			m_source = source;
		}

		public LogicRandomRewardBoxData GetBox()
		{
			return m_box;
		}

		public int GetInitialRarity()
		{
			return m_initialRarity;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
			m_box = (LogicRandomRewardBoxData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_box", 0), LogicDataType.RANDOM_REWARD_BOX);
			m_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
			m_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
			m_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
			m_source = LogicJSONHelper.GetInt(jsonObject, "m_source", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m_initialRarity", new LogicJSONNumber(m_initialRarity));

			if (m_box != null)
			{
				jsonObject.Put("m_box", new LogicJSONNumber(m_box.GetGlobalID()));
			}

			jsonObject.Put("ceid", new LogicJSONNumber(m_calendarEventId));
			jsonObject.Put("cevid", new LogicJSONNumber(m_calendarEventVariantId));
			jsonObject.Put("coi", new LogicJSONNumber(m_coi));
			jsonObject.Put("m_source", new LogicJSONNumber(m_source));

			return jsonObject;
		}
	}
}