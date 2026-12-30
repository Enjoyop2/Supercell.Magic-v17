using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventCapitalRaid: the raid weekend, when clans attack the Capitals of other clans.</summary>
	public class LogicCalendarEventCapitalRaid : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 28;

		private const int MAX_ATTACK_COUNT = 128;

		private int i_attackCount;

		public override void Load(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicCalendarEventCapitalRaid::parseJson (0x1007A8868)
			base.Load(jsonObject);

			i_attackCount = LogicJSONHelper.GetInt(jsonObject, "attackCount");

			DoFieldAssert(GetVisibleTime() != 0, "visibleTime", "Visible time must be set to get the raid countdown");
			DoFieldAssert(i_attackCount > 0, "attackCount", "Attack count must be more than zero");
			DoFieldAssert(i_attackCount < LogicCalendarEventCapitalRaid.MAX_ATTACK_COUNT, "attackCount",
							   string.Format("Attack count must be less than {0}", LogicCalendarEventCapitalRaid.MAX_ATTACK_COUNT));
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			jsonObject.Put("attackCount", new LogicJSONNumber(i_attackCount));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventCapitalRaid.EVENT_TYPE;
		}

		public override bool HasEventEntry()
		{
			// v17.360.13 LogicCalendarEventCapitalRaid::supportsEventEntry (0x1007A89B0)
			return GetSCFile() != null;
		}
	}
}