using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventHeroLoot: attackers loot the heroes of the defender.</summary>
	public class LogicCalendarEventHeroLoot : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 50;

		private LogicData m_lootableResource;

		private int i_lootScale;
		private int i_minTownHallLevel;

		private bool b_lootOnKill;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_lootScale = LogicJSONHelper.GetInt(jsonObject, "lootScale", 0);
			b_lootOnKill = LogicJSONHelper.GetBool(jsonObject, "lootOnKill");
			m_lootableResource = LogicJSONHelper.GetLogicData(jsonObject, "lootableResource", null);
			i_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;

			DoFieldAssert(i_lootScale > 0, "lootScale", "Loot scale must be more than zero.");
			DoFieldAssert(m_lootableResource != null, "lootableResource", "Loot resource must be set.");
			DoFieldAssert(i_minTownHallLevel >= 0, "minTownHallLevel", "Minimum Town Hall level must be at least 1.");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("lootScale", new LogicJSONNumber(i_lootScale));
			jsonObject.Put("lootOnKill", new LogicJSONBoolean(b_lootOnKill));
			LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "lootableResource", m_lootableResource);
			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(i_minTownHallLevel + 1));

			return jsonObject;
		}

		public override bool IsNeededForReplay()
		{
			return true;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventHeroLoot.EVENT_TYPE;
		}
	}
}