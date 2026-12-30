using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicSuperTroopDiscountEvent: super licences are cheaper.</summary>
	public class LogicSuperTroopDiscountEvent : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 19;

		private int i_discountedCostPercent;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_discountedCostPercent = LogicJSONHelper.GetInt(jsonObject, "discountedCostPercent");
			DoFieldAssert(i_discountedCostPercent > 0, "discountedCostPercent", "Cannot give for free");
			DoFieldAssert(i_discountedCostPercent < 100, "discountedCostPercent", "Must provide some discount");

			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
			int minDuration = int.MaxValue;

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				minDuration = LogicMath.Min(minDuration, ((LogicSuperLicenceData)table.GetItemAt(i)).GetDuration());
			}

			DoAssert(minDuration <= GetEndTime() - GetStartTime(),
						  string.Format("Event must last at least {0} hours so that any player who has bought a licence has the chance to benefit",
										minDuration / 3600));
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			jsonObject.Put("discountedCostPercent", new LogicJSONNumber(i_discountedCostPercent));
			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicSuperTroopDiscountEvent.EVENT_TYPE;
		}

		public override bool SupportsVisibleTime()
		{
			return GetSCFile() != null && GetImageFile() != null;
		}

		public int GetDiscountedCostPercent()
		{
			return i_discountedCostPercent;
		}
	}
}