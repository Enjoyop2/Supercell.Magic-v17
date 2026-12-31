namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventCollectionOffer : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 70;

        private readonly LogicArrayList<int> m_costs = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_rewards = new LogicArrayList<LogicData>();

        private LogicLevel m_level;

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;
        public override void EventStarted(LogicAvatar owner, LogicLevel level) => this.m_level = level;
        public override void EventRefreshed(LogicAvatar owner, LogicLevel level) => this.m_level = level;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_costs.Clear();
            this.m_rewards.Clear();

            LogicJSONArray offers = jsonObject.GetJSONArray("offers");

            for (int i = 0; offers != null && i < offers.Size(); i++)
            {
                LogicJSONObject offer = offers.GetJSONObject(i);

                if (offer == null)
                {
                    continue;
                }

                LogicData reward = GetReward(offer, "box", LogicDataType.RANDOM_REWARD_BOX) ??
                                   GetReward(offer, "pool", LogicDataType.RANDOM_REWARD_POOL);

                if (reward != null)
                {
                    this.m_costs.Add(LogicJSONHelper.GetInt(offer, "cost", -1));
                    this.m_rewards.Add(reward);
                }
            }
        }

        private static LogicData GetReward(LogicJSONObject offer, string key, LogicDataType dataType)
        {
            LogicData data = LogicJSONHelper.GetLogicData(offer, key, null);
            return data?.GetDataType() == dataType ? data : null;
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            LogicJSONArray offers = new LogicJSONArray(this.m_rewards.Size());

            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                LogicJSONObject offer = new LogicJSONObject();

                offer.Put("cost", new LogicJSONNumber(this.m_costs[i]));
                LogicJSONHelper.SetLogicData(offer, this.IsSpecificBox(i) ? "box" : "pool", this.m_rewards[i]);
                offers.Add(offer);
            }

            json.Put("offers", offers);
            return json;
        }

        public int GetOfferCount() => this.m_rewards.Size();
        public int GetCost(int index) => (uint) index < this.GetOfferCount() ? this.m_costs[index] : -1;
        public bool IsSpecificBox(int index) => (uint) index < this.GetOfferCount() && this.m_rewards[index].GetDataType() == LogicDataType.RANDOM_REWARD_BOX;
        public string GetRewardBoxId(int index) => (uint) index < this.GetOfferCount() ? this.m_rewards[index].GetName() : null;

        public void CollectionOfferPurchased() => this.m_level?.GetGameListener()?.CollectionOfferPurchased();
    }
}
