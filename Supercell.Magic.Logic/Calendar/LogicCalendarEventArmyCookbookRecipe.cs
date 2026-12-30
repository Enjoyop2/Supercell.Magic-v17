using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventArmyCookbookRecipe: an army that players can use while the event runs.</summary>
	public class LogicCalendarEventArmyCookbookRecipe : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 51;

		private string m_armyName;
		private string m_armyNameTID;
		private string m_creatorName;
		private string m_armyCode;
		private string m_languageCode;
		private string m_guideUrl;

		private int m_armyType;
		private int m_minRequiredTH;
		private int m_maxRequiredTH;

		private LogicCookbookArmyData m_cookbookData;

		public override void Load(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicCalendarEventArmyCookbookRecipe::parseJson (0x1007A3B3C)
			base.Load(jsonObject);

			m_armyName = LogicJSONHelper.GetString(jsonObject, "armyName", string.Empty, false);
			m_armyNameTID = LogicJSONHelper.GetString(jsonObject, "armyNameTID", string.Empty, false);
			m_creatorName = LogicJSONHelper.GetString(jsonObject, "creatorName", string.Empty, false);
			m_armyCode = LogicJSONHelper.GetString(jsonObject, "armyCode", string.Empty, false);
			m_armyType = LogicCookbookArmyData.StringToArmyType(LogicJSONHelper.GetString(jsonObject, "armyType", string.Empty, false), false);
			m_minRequiredTH = LogicJSONHelper.GetInt(jsonObject, "minRequiredTH", 0);
			m_maxRequiredTH = LogicJSONHelper.GetInt(jsonObject, "maxRequiredTH", 0);
			m_languageCode = LogicJSONHelper.GetString(jsonObject, "languageCode", string.Empty, false);
			m_guideUrl = LogicJSONHelper.GetString(jsonObject, "guideUrl", string.Empty, false);

			m_cookbookData = new LogicCookbookArmyData(m_armyName, m_armyCode, m_armyType);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("armyName", new LogicJSONString(m_armyName));
			jsonObject.Put("armyNameTID", new LogicJSONString(m_armyNameTID));
			jsonObject.Put("creatorName", new LogicJSONString(m_creatorName));
			jsonObject.Put("armyCode", new LogicJSONString(m_armyCode));
			jsonObject.Put("armyType", new LogicJSONString(LogicCookbookArmyData.ArmyTypeToString(m_armyType)));
			jsonObject.Put("minRequiredTH", new LogicJSONNumber(m_minRequiredTH));
			jsonObject.Put("maxRequiredTH", new LogicJSONNumber(m_maxRequiredTH));
			jsonObject.Put("languageCode", new LogicJSONString(m_languageCode));
			jsonObject.Put("guideUrl", new LogicJSONString(m_guideUrl));

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventArmyCookbookRecipe.EVENT_TYPE;
		}

		public LogicCookbookArmyData GetCookbookData()
		{
			return m_cookbookData;
		}

		/// <summary>The town hall levels of the event start at 1. The last one is not included.</summary>
		public bool IsAvailableForTownHallLevel(int townHallLevel)
		{
			// v17.360.13 LogicCalendarEventArmyCookbookRecipe::isAvailableForTownHallLevel (0x1007A37E4)
			return (m_maxRequiredTH == 0 || m_maxRequiredTH > townHallLevel) &&
				   (m_minRequiredTH == 0 || m_minRequiredTH - 1 <= townHallLevel);
		}
	}
}