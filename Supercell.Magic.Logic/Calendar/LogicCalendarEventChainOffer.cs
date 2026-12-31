namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventChainOffer : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 74;
        private string m_chainOfferId;
        private LogicJSONArray m_steps;
        private readonly LogicArrayList<LogicDeliverableBundle> m_deliverables = new LogicArrayList<LogicDeliverableBundle>();

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public string GetChainOfferId() => this.m_chainOfferId;
        public int GetStepCount() => this.m_deliverables.Size();
        public bool IsPurchaseStep(int step) => this.GetStepType(step) == 2;
        public LogicDeliverableBundle GetDeliverables(int step) => this.m_deliverables[step];

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_chainOfferId = LogicJSONHelper.GetString(jsonObject, "chainOfferId", string.Empty, false);
            this.m_steps = jsonObject.GetJSONArray("Steps");
            int count = this.m_steps?.Size() ?? 0;
            this.m_deliverables.Clear();

            for (int i = 0; i < count; i++)
            {
                LogicJSONObject step = this.m_steps.GetJSONObject(i);
                LogicJSONArray rewards = step?.GetJSONArray("Deliverables");
                var bundle = new LogicDeliverableBundle();
                for (int j = 0; j < (rewards?.Size() ?? 0); j++)
                {
                    if (rewards.GetJSONObject(j) is LogicJSONObject reward && LogicJSONHelper.GetLogicDeliverable(reward) is LogicDeliverable deliverable)
                        bundle.AddDeliverable(deliverable);
                }
                this.m_deliverables.Add(bundle);
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("chainOfferId", new LogicJSONString(this.m_chainOfferId));
            if (this.m_steps != null)
                jsonObject.Put("Steps", this.m_steps);
            return jsonObject;
        }

        internal int GetStepType(int index)
        {
            var cost = this.m_steps.GetJSONObject(index)?.GetJSONObject("Cost");
            if (cost == null)
                return -1;
            if (cost.Get("Type") is LogicJSONNumber value)
                return value.GetIntValue() is 1 or 2 ? value.GetIntValue() : 0;
            return cost.GetJSONString("Type")?.GetStringValue() switch { "Gems" => 1, "IAP" => 2, _ => 0 };
        }

        internal int GetDiamondCost(int index)
        {
            return this.m_steps.GetJSONObject(index)?.GetJSONObject("Cost")?.GetJSONObject("Gems")?.GetJSONNumber("amount")?.GetIntValue() ?? 0;
        }

        public override void EventStarted(Avatar.LogicAvatar owner, Level.LogicLevel level)
        {
            base.EventStarted(owner, level);

            if (level.GetState() == 1)
                level.GetChainOfferManager().Refresh();
        }

        public override void EventRefreshed(Avatar.LogicAvatar owner, Level.LogicLevel level)
        {
            level.GetChainOfferManager().Register(this);
        }
    }
}
