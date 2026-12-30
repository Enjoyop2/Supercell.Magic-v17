using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	public sealed class LogicCalendarEventWarLeague : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 8;

		private int m_signupDuration;
		private int m_bracketSize;
		private int m_warDuration;
		private int m_warAttacks;
		private readonly LogicArrayList<int> m_warSizes = new LogicArrayList<int>();

		public override int GetCalendarEventType() => EVENT_TYPE;

		// LogicCalendarEventWarLeague::parseJson (0x1007eda14). The client's validation level is non-strict.
		public override void Load(LogicJSONObject json)
		{
			base.Load(json);
			m_signupDuration = LogicJSONHelper.GetInt(json, "signupDuration");
			m_bracketSize = LogicJSONHelper.GetInt(json, "bracketSize");
			m_warDuration = LogicJSONHelper.GetInt(json, "warDuration");
			m_warAttacks = LogicJSONHelper.GetInt(json, "warAttacks");
			LogicJSONHelper.CopyIntArray(json.GetJSONArray("warSizes"), m_warSizes);
			DoFieldAssert(m_warSizes.Size() > 0, "warSizes", "War sizes cannot be empty");
			DoFieldAssert(m_bracketSize is >= 2 and <= 8, "bracketSize", "Bracket size must be between 2 + 8");
			DoFieldAssert(m_bracketSize % 2 == 0, "bracketSize", "Bracket size cannot be odd");
			DoFieldAssert(m_signupDuration >= 60, "signupDuration", "Signup Duration needs to be longer.");
			DoFieldAssert(GetEndTime() - GetStartTime() >= m_signupDuration + m_bracketSize * (m_warDuration / 2),
							   "endTime", "End Time not long enough given Signup Duration + (BracketSize x War Duration)");

			int win = LogicJSONHelper.GetInt(json, "warWinLootMultiplier", GetAllianceWarWinLootMultiplier());
			int draw = LogicJSONHelper.GetInt(json, "warDrawLootMultiplier", GetAllianceWarDrawLootMultiplier());
			int loss = LogicJSONHelper.GetInt(json, "warLoseLootMultiplier", GetAllianceWarLooseLootMultiplier());
			DoFieldAssert(win is >= 1 and <= 10, "warWinLootMultiplier", "War league win loot multiplier must be between 1 and 10.");
			DoFieldAssert(draw > 0 && draw <= win, "warDrawLootMultiplier", "War league draw loot multiplier must be between 1 and win multiplier.");
			DoFieldAssert(loss > 0 && loss <= draw, "warLoseLootMultiplier", "War league draw loot multiplier must be between 1 and draw multiplier.");
			SetAllianceWarWinLootMultiplier(win);
			SetAllianceWarDrawLootMultiplier(draw);
			SetAllianceWarLooseLootMultiplier(loss);

			win = LogicJSONHelper.GetInt(json, "warWinLootMultiplierOre", GetAllianceWarWinOreMultiplier());
			draw = LogicJSONHelper.GetInt(json, "warDrawLootMultiplierOre", GetAllianceWarDrawOreMultiplier());
			loss = LogicJSONHelper.GetInt(json, "warLoseLootMultiplierOre", GetAllianceWarLooseOreMultiplier());
			DoFieldAssert(win is >= 1 and <= 10, "warWinLootMultiplierOre", "War league win ore multiplier must be between 1 and 10.");
			DoFieldAssert(draw > 0 && draw <= win, "warDrawLootMultiplierOre", "War league draw ore multiplier must be between 1 and win multiplier.");
			DoFieldAssert(loss > 0 && loss <= draw, "warLoseLootMultiplierOre", "War league draw ore multiplier must be between 1 and draw multiplier.");
			SetAllianceWarWinOreMultiplier(win);
			SetAllianceWarDrawOreMultiplier(draw);
			SetAllianceWarLooseOreMultiplier(loss);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject json = base.Save();
			json.Put("signupDuration", new LogicJSONNumber(m_signupDuration));
			json.Put("bracketSize", new LogicJSONNumber(m_bracketSize));
			json.Put("warSizes", LogicJSONHelper.CreateJSONArray(m_warSizes));
			json.Put("warDuration", new LogicJSONNumber(m_warDuration));
			json.Put("warAttacks", new LogicJSONNumber(m_warAttacks));
			json.Put("warWinLootMultiplier", new LogicJSONNumber(GetAllianceWarWinLootMultiplier()));
			json.Put("warDrawLootMultiplier", new LogicJSONNumber(GetAllianceWarDrawLootMultiplier()));
			json.Put("warLoseLootMultiplier", new LogicJSONNumber(GetAllianceWarLooseLootMultiplier()));
			json.Put("warWinLootMultiplierOre", new LogicJSONNumber(GetAllianceWarWinOreMultiplier()));
			json.Put("warDrawLootMultiplierOre", new LogicJSONNumber(GetAllianceWarDrawOreMultiplier()));
			json.Put("warLoseLootMultiplierOre", new LogicJSONNumber(GetAllianceWarLooseOreMultiplier()));
			return json;
		}

		public LogicArrayList<int> GetWarSizes(LogicWarLeagueData league)
		{
			LogicArrayList<int> sizes = new LogicArrayList<int>();
			for (int i = 0; i < m_warSizes.Size(); i++)
			{
				sizes.Add(m_warSizes[i]);
				if (league?.GetAllowFirstWarSizeOnly() == true)
					break;
			}
			return sizes;
		}

		public bool IsSignupPossible(int timestamp)
		{
			return GetStartTime() <= timestamp && timestamp <= GetStartTime() + m_signupDuration;
		}

		public static LogicCalendarEventWarLeague GetFirstActiveWarLeagueEvent(LogicCalendar calendar)
		{
			return (LogicCalendarEventWarLeague)calendar?.GetFirstActiveCalendarEventOfType(EVENT_TYPE);
		}
	}
}