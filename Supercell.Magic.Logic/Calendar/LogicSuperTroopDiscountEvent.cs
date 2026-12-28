namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicSuperTroopDiscountEvent: super licences are cheaper.</summary>
    public class LogicSuperTroopDiscountEvent : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 19;

        private int m_discountedCostPercent;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_discountedCostPercent = LogicJSONHelper.GetInt(jsonObject, "discountedCostPercent");
            this.DoFieldAssert(this.m_discountedCostPercent > 0, "discountedCostPercent", "Cannot give for free");
            this.DoFieldAssert(this.m_discountedCostPercent < 100, "discountedCostPercent", "Must provide some discount");

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
            int minDuration = int.MaxValue;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                minDuration = LogicMath.Min(minDuration, ((LogicSuperLicenceData) table.GetItemAt(i)).GetDuration());
            }

            this.DoAssert(minDuration <= this.GetEndTime() - this.GetStartTime(),
                          string.Format("Event must last at least {0} hours so that any player who has bought a licence has the chance to benefit",
                                        minDuration / 3600));
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("discountedCostPercent", new LogicJSONNumber(this.m_discountedCostPercent));
            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicSuperTroopDiscountEvent.EVENT_TYPE;
        }

        public override bool SupportsVisibleTime()
        {
            return this.GetSCFile() != null && this.GetImageFile() != null;
        }

        public int GetDiscountedCostPercent()
        {
            return this.m_discountedCostPercent;
        }
    }
}
