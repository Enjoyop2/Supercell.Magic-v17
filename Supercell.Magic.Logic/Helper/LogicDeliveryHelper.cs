namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Debug;

    public static class LogicDeliveryHelper
    {
        public static void Deliver(LogicLevel level, LogicDeliverable deliverable, LogicDeliveryResult result = null)
        {
            Debugger.DoAssert(deliverable != null, "Deliverable is null!");

            if (deliverable.GetDeliverableType() == 5)
            {
                LogicDeliverableBundle bundle = (LogicDeliverableBundle) deliverable;

                for (int i = 0; i < bundle.GetDeliverableCount(); i++)
                {
                    LogicDeliveryHelper.Deliver(level, bundle.GetDeliverable(i), result);
                }
            }
            else if (deliverable.Deliver(level))
            {
                result?.AddDeliverable(deliverable, null);
            }
            else
            {
                LogicDeliverableBundle compensation = deliverable.Compensate(level);

                if (compensation != null)
                {
                    if (compensation.Deliver(level))
                    {
                        result?.AddDeliverable(deliverable, compensation);
                    }
                    else
                    {
                        Debugger.Error("Delivery compensation failed!");
                    }
                }
            }
        }
    }
}