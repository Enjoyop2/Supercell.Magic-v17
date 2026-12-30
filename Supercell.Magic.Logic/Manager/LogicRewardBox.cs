using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicRewardBox: a chest that the player got and did not open yet.</summary>
	public class LogicRewardBox
	{
		private int i_initialRarity;
		private LogicRandomRewardBoxData m_box;
		private int i_calendarEventId;
		private int i_calendarEventVariantId;
		private int i_coi;
		private int i_source;

		public LogicRewardBox()
		{
		}

		public LogicRewardBox(LogicRandomRewardBoxData box, int initialRarity, int calendarEventId, int calendarEventVariantId, int coi, int source)
		{
			m_box = box;
			i_initialRarity = initialRarity;
			i_calendarEventId = calendarEventId;
			i_calendarEventVariantId = calendarEventVariantId;
			i_coi = coi;
			i_source = source;
		}

		public LogicRandomRewardBoxData GetBox()
		{
			return m_box;
		}

		public int GetInitialRarity()
		{
			return i_initialRarity;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
			m_box = (LogicRandomRewardBoxData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_box", 0), LogicDataType.RANDOM_REWARD_BOX);
			i_calendarEventId = LogicJSONHelper.GetInt(jsonObject, "ceid", 0);
			i_calendarEventVariantId = LogicJSONHelper.GetInt(jsonObject, "cevid", 0);
			i_coi = LogicJSONHelper.GetInt(jsonObject, "coi", 0);
			i_source = LogicJSONHelper.GetInt(jsonObject, "m_source", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m_initialRarity", new LogicJSONNumber(i_initialRarity));

			if (m_box != null)
			{
				jsonObject.Put("m_box", new LogicJSONNumber(m_box.GetGlobalID()));
			}

			jsonObject.Put("ceid", new LogicJSONNumber(i_calendarEventId));
			jsonObject.Put("cevid", new LogicJSONNumber(i_calendarEventVariantId));
			jsonObject.Put("coi", new LogicJSONNumber(i_coi));
			jsonObject.Put("m_source", new LogicJSONNumber(i_source));

			return jsonObject;
		}
	}
}