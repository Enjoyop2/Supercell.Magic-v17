using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventTemporaryResearcher: the player can hire goblin researchers for single upgrades.</summary>
	public class LogicCalendarEventTemporaryResearcher : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 34;

		private const int SECONDS_PER_MONTH = 30 * 86400;

		private int i_requiredTownHallLevel;
		private int i_monthCost;
		private int i_minCost;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_requiredTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "requiredTownHallLevel", 0);
			i_monthCost = LogicJSONHelper.GetInt(jsonObject, "monthCost", 0);
			i_minCost = LogicJSONHelper.GetInt(jsonObject, "minCost", 0);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("requiredTownHallLevel", new LogicJSONNumber(i_requiredTownHallLevel));
			jsonObject.Put("monthCost", new LogicJSONNumber(i_monthCost));
			jsonObject.Put("minCost", new LogicJSONNumber(i_minCost));

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventTemporaryResearcher.EVENT_TYPE;
		}

		public int GetRequiredTownHallLevel() => i_requiredTownHallLevel;

		public int GetCost(LogicCombatItemData data, LogicLevel level)
		{
			// 0x1007E0E30 uses a signed 32-bit product, unlike the builder price.
			int seconds = data.GetUpgradeTime(level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data), level);
			return LogicMath.Max(unchecked(i_monthCost * seconds) / SECONDS_PER_MONTH, i_minCost);
		}
	}
}