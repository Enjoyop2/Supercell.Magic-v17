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

		private int m_lootScale;
		private int m_minTownHallLevel;

		private bool m_lootOnKill;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_lootScale = LogicJSONHelper.GetInt(jsonObject, "lootScale", 0);
			m_lootOnKill = LogicJSONHelper.GetBool(jsonObject, "lootOnKill");
			m_lootableResource = LogicJSONHelper.GetLogicData(jsonObject, "lootableResource", null);
			m_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;

			DoFieldAssert(m_lootScale > 0, "lootScale", "Loot scale must be more than zero.");
			DoFieldAssert(m_lootableResource != null, "lootableResource", "Loot resource must be set.");
			DoFieldAssert(m_minTownHallLevel >= 0, "minTownHallLevel", "Minimum Town Hall level must be at least 1.");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("lootScale", new LogicJSONNumber(m_lootScale));
			jsonObject.Put("lootOnKill", new LogicJSONBoolean(m_lootOnKill));
			LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "lootableResource", m_lootableResource);
			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(m_minTownHallLevel + 1));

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