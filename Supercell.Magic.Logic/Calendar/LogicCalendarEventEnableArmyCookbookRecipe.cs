using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventEnableArmyCookbookRecipe: players can use one hidden army of cookbook_armies.</summary>
	public class LogicCalendarEventEnableArmyCookbookRecipe : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 52;

		private string s_cookbookRecipe;
		private LogicCookbookArmyData m_cookbookData;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			s_cookbookRecipe = LogicJSONHelper.GetString(jsonObject, "cookbookRecipe", string.Empty, false);
			m_cookbookData = LogicDataTables.GetCookbookArmyByName(s_cookbookRecipe, null);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			jsonObject.Put("cookbookRecipe", new LogicJSONString(s_cookbookRecipe));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventEnableArmyCookbookRecipe.EVENT_TYPE;
		}

		public LogicCookbookArmyData GetCookbookData()
		{
			return m_cookbookData;
		}
	}
}