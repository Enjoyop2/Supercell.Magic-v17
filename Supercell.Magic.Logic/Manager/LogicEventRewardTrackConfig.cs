namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicEventRewardTrackConfig
    {
        private bool m_scaleRewardsByTH;
        private bool m_autoClaimAtEnd;

        private readonly LogicArrayList<LogicEventRewardTrackTier> m_tiers = new LogicArrayList<LogicEventRewardTrackTier>();

        public bool IsAutoClaimAtEnd()
        {
            return this.m_autoClaimAtEnd;
        }

        public LogicArrayList<LogicEventRewardTrackTier> GetTiers()
        {
            return this.m_tiers;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_scaleRewardsByTH = LogicJSONHelper.GetBool(jsonObject, "scaleRewardsByTH");
            this.m_autoClaimAtEnd = LogicJSONHelper.GetBool(jsonObject, "autoClaimAtEnd");

            LogicJSONArray tierArray = jsonObject.GetJSONArray("tiers");

            this.m_tiers.Clear();

            for (int i = 0; tierArray != null && i < tierArray.Size(); i++)
            {
                LogicJSONObject tierObject = tierArray.GetJSONObject(i);
                LogicJSONObject rewardObject = tierObject?.GetJSONObject("reward");

                this.m_tiers.Add(new LogicEventRewardTrackTier(tierObject != null ? LogicJSONHelper.GetLong(tierObject, "progress", 0) : 0,
                                                               rewardObject != null ? LogicJSONHelper.GetLogicData(rewardObject, "data", null) : null,
                                                               rewardObject != null ? LogicJSONHelper.GetInt(rewardObject, "count", 1) : 1));
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("scaleRewardsByTH", new LogicJSONBoolean(this.m_scaleRewardsByTH));
            jsonObject.Put("autoClaimAtEnd", new LogicJSONBoolean(this.m_autoClaimAtEnd));

            LogicJSONArray tierArray = new LogicJSONArray(this.m_tiers.Size());

            for (int i = 0; i < this.m_tiers.Size(); i++)
            {
                LogicDataSlot reward = this.m_tiers[i].GetReward();

                if (reward != null && reward.GetCount() >= 1)
                {
                    LogicJSONObject tierObject = new LogicJSONObject();
                    LogicJSONObject rewardObject = new LogicJSONObject();

                    LogicJSONHelper.SetLong(tierObject, "progress", this.m_tiers[i].GetProgress());
                    LogicJSONHelper.PutDataToObjectAsInt(rewardObject, "data", reward.GetData());
                    rewardObject.Put("count", new LogicJSONNumber(reward.GetCount()));
                    tierObject.Put("reward", rewardObject);
                    tierArray.Add(tierObject);
                }
            }

            jsonObject.Put("tiers", tierArray);

            return jsonObject;
        }
    }
}
