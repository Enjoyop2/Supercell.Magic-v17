namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicTaskGenerator.</summary>
    public static class LogicTaskGenerator
    {
        public static LogicTask CreateTaskFromData(LogicTaskData data)
        {
            Debugger.DoAssert(data != null, string.Empty);

            LogicTask task = new LogicTask
            {
                Data = data,
                Points = data.GetScore(),
                Duration = data.GetDurationSeconds(),
                Quantity = data.GetQuantity(),
                Quantity2 = data.GetQuantity2(),
                DataParam = data.GetData1(),
                DataParam2 = data.GetData2()
            };

            // The best loot of one battle: the amount is the condition of a battle and the goal is the number of battles.
            if (data.GetObjectiveType() == LogicTaskObjectiveType.LOOT_RESOURCES && data.GetProgressType() == 2)
            {
                task.Quantity = LogicMath.Max(data.GetQuantity2(), 1);
                task.Quantity2 = data.GetQuantity();
            }

            return task;
        }
    }
}
