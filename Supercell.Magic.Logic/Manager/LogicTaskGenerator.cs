namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    public static class LogicTaskGenerator
    {
        public static LogicTask CreateTaskFromData(LogicTaskData data)
        {
            Debugger.DoAssert(data != null, string.Empty);

            LogicTask task = new LogicTask();
            task.SetData(data);
            task.SetPoints(data.GetScore());
            task.SetDuration(data.GetDurationSeconds());
            task.SetQuantity(data.GetQuantity());
            task.SetQuantity2(data.GetQuantity2());
            task.SetDataParam(data.GetData1());
            task.SetDataParam2(data.GetData2());

            if (data.GetObjectiveType() == LogicTaskObjectiveType.LOOT_RESOURCES && data.GetProgressType() == 2)
            {
                task.SetQuantity(LogicMath.Max(data.GetQuantity2(), 1));
                task.SetQuantity2(data.GetQuantity());
            }

            return task;
        }
    }
}
