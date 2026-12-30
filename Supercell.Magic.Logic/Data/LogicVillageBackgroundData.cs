using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicVillageBackgroundData (village_backgrounds): a scenery.</summary>
	public class LogicVillageBackgroundData : LogicData
	{
		public const int
			HOME_TYPE_HOME = 0,
			HOME_TYPE_WAR = 1,
			HOME_TYPE_BUILDER_BASE = 2,
			HOME_TYPE_NPC = 3,
			HOME_TYPE_CAPITAL = 4;

		private bool
			b_enableByCalendar,
			b_defaultBackground,
			b_freeBackground;

		private int
			i_homeType,
			i_requiredTownHallLevel,
			i_purchasePrice;

		public LogicVillageBackgroundData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicVillageBackgroundData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_enableByCalendar = GetBooleanValue("EnabledByCalendar", 0);
			b_defaultBackground = GetBooleanValue("DefaultBackground", 0);
			b_freeBackground = b_defaultBackground || GetBooleanValue("FreeBackground", 0);
			i_requiredTownHallLevel = GetIntegerValue("RequiredTHLevel", 0) - 1;
			i_purchasePrice = GetIntegerValue("PurchasePrice", 0);

			if (!b_enableByCalendar)
			{
				i_homeType = LogicVillageBackgroundData.ToHomeType(GetValue("HomeType", 0));
			}
		}

		private static int ToHomeType(string value)
		{
			switch (value)
			{
				case "HOME":
					return LogicVillageBackgroundData.HOME_TYPE_HOME;
				case "WAR":
					return LogicVillageBackgroundData.HOME_TYPE_WAR;
				case "BB":
					return LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;
				case "NPC":
					return LogicVillageBackgroundData.HOME_TYPE_NPC;
				case "CAPITAL":
					return LogicVillageBackgroundData.HOME_TYPE_CAPITAL;
				default:
					Debugger.Error(string.Format("unknown home type ({0})", value));
					return LogicVillageBackgroundData.HOME_TYPE_HOME;
			}
		}

		public override bool IsEnableByCalendar() =>
			b_enableByCalendar;

		public bool IsDefaultBackground() =>
			b_defaultBackground;

		public bool IsFreeBackground() =>
			b_freeBackground;

		public int GetHomeType() =>
			i_homeType;

		public int GetRequiredTownHallLevel() =>
			i_requiredTownHallLevel;

		public bool IsPlayerBackground() =>
			i_homeType < LogicVillageBackgroundData.HOME_TYPE_NPC;

		/// <summary>The price of the offer of the calendar, or the price that the scenery always has. 0 when it is not for sale.</summary>
		public int GetDiamondPurchasePrice(LogicCalendar calendar)
		{
			if (!IsPlayerBackground())
			{
				return 0;
			}

			LogicArrayList<LogicCalendarEvent> events = calendar.GetActiveCalendarEvents();

			for (int i = 0; i < events.Size(); i++)
			{
				if (events[i] is LogicEnableVillageBackgroundPurchaseEvent purchaseEvent && purchaseEvent.GetBackground() == this)
				{
					return purchaseEvent.GetPrice();
				}
			}

			return i_purchasePrice;
		}
	}
}