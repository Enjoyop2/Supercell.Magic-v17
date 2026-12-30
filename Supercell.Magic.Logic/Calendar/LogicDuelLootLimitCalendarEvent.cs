using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicDuelLootLimitCalendarEvent : LogicCalendarEvent
	{
		private int i_duelLootLimitCooldownInMinutes;
		private int i_duelBonusPercentWin;
		private int i_duelBonusPercentLose;
		private int i_duelBonusPercentDraw;
		private int i_duelBonusMaxDiamondCostPercent;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_duelLootLimitCooldownInMinutes = LogicJSONHelper.GetInt(jsonObject, "lootLimitCooldownInMinutes", 1320);
			i_duelBonusPercentWin = LogicJSONHelper.GetInt(jsonObject, "duelBonusPercentWin", 100);
			i_duelBonusPercentLose = LogicJSONHelper.GetInt(jsonObject, "duelBonusPercentLose", 100);
			i_duelBonusPercentDraw = LogicJSONHelper.GetInt(jsonObject, "duelBonusPercentDraw", 100);
			i_duelBonusMaxDiamondCostPercent = LogicJSONHelper.GetInt(jsonObject, "duelBonusMaxDiamondCostPercent", 100);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("lootLimitCooldownInMinutes", new LogicJSONNumber(i_duelLootLimitCooldownInMinutes));
			jsonObject.Put("duelBonusPercentWin", new LogicJSONNumber(i_duelBonusPercentWin));
			jsonObject.Put("duelBonusPercentLose", new LogicJSONNumber(i_duelBonusPercentLose));
			jsonObject.Put("duelBonusPercentDraw", new LogicJSONNumber(i_duelBonusPercentDraw));
			jsonObject.Put("duelBonusMaxDiamondCostPercent", new LogicJSONNumber(i_duelBonusMaxDiamondCostPercent));

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEvent.EVENT_TYPE_DUEL_LOOT_LIMIT;
		}

		public int GetDuelLootLimitCooldownInMinutes()
		{
			return i_duelLootLimitCooldownInMinutes;
		}

		public void SetDuelLootLimitCooldownInMinutes(int value)
		{
			i_duelLootLimitCooldownInMinutes = value;
		}

		public int GetDuelBonusPercentWin()
		{
			return i_duelBonusPercentWin;
		}

		public void SetDuelBonusPercentWin(int value)
		{
			i_duelBonusPercentWin = value;
		}

		public int GetDuelBonusPercentLose()
		{
			return i_duelBonusPercentLose;
		}

		public void SetDuelBonusPercentLose(int value)
		{
			i_duelBonusPercentLose = value;
		}

		public int GetDuelBonusPercentDraw()
		{
			return i_duelBonusPercentDraw;
		}

		public void SetDuelBonusPercentDraw(int value)
		{
			i_duelBonusPercentDraw = value;
		}

		public int GetDuelBonusMaxDiamondCostPercent()
		{
			return i_duelBonusMaxDiamondCostPercent;
		}

		public void SetDuelBonusMaxDiamondCostPercent(int value)
		{
			i_duelBonusMaxDiamondCostPercent = value;
		}
	}
}