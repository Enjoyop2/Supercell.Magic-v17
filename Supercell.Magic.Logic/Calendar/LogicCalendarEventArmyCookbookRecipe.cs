using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventArmyCookbookRecipe: an army that players can use while the event runs.</summary>
	public class LogicCalendarEventArmyCookbookRecipe : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 51;

		private string s_armyName;
		private string s_armyNameTID;
		private string s_creatorName;
		private string s_armyCode;
		private string s_languageCode;
		private string s_guideUrl;

		private int i_armyType;
		private int i_minRequiredTH;
		private int i_maxRequiredTH;

		private LogicCookbookArmyData m_cookbookData;

		public override void Load(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicCalendarEventArmyCookbookRecipe::parseJson (0x1007A3B3C)
			base.Load(jsonObject);

			s_armyName = LogicJSONHelper.GetString(jsonObject, "armyName", string.Empty, false);
			s_armyNameTID = LogicJSONHelper.GetString(jsonObject, "armyNameTID", string.Empty, false);
			s_creatorName = LogicJSONHelper.GetString(jsonObject, "creatorName", string.Empty, false);
			s_armyCode = LogicJSONHelper.GetString(jsonObject, "armyCode", string.Empty, false);
			i_armyType = LogicCookbookArmyData.StringToArmyType(LogicJSONHelper.GetString(jsonObject, "armyType", string.Empty, false), false);
			i_minRequiredTH = LogicJSONHelper.GetInt(jsonObject, "minRequiredTH", 0);
			i_maxRequiredTH = LogicJSONHelper.GetInt(jsonObject, "maxRequiredTH", 0);
			s_languageCode = LogicJSONHelper.GetString(jsonObject, "languageCode", string.Empty, false);
			s_guideUrl = LogicJSONHelper.GetString(jsonObject, "guideUrl", string.Empty, false);

			m_cookbookData = new LogicCookbookArmyData(s_armyName, s_armyCode, i_armyType);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("armyName", new LogicJSONString(s_armyName));
			jsonObject.Put("armyNameTID", new LogicJSONString(s_armyNameTID));
			jsonObject.Put("creatorName", new LogicJSONString(s_creatorName));
			jsonObject.Put("armyCode", new LogicJSONString(s_armyCode));
			jsonObject.Put("armyType", new LogicJSONString(LogicCookbookArmyData.ArmyTypeToString(i_armyType)));
			jsonObject.Put("minRequiredTH", new LogicJSONNumber(i_minRequiredTH));
			jsonObject.Put("maxRequiredTH", new LogicJSONNumber(i_maxRequiredTH));
			jsonObject.Put("languageCode", new LogicJSONString(s_languageCode));
			jsonObject.Put("guideUrl", new LogicJSONString(s_guideUrl));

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
			return (i_maxRequiredTH == 0 || i_maxRequiredTH > townHallLevel) &&
				   (i_minRequiredTH == 0 || i_minRequiredTH - 1 <= townHallLevel);
		}
	}
}