namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicEventRewardTrackTier: the progress that a reward needs.</summary>
    public class LogicEventRewardTrackTier
    {
        private long m_progress;
        private LogicDataSlot m_reward;

        public LogicEventRewardTrackTier()
        {
            // LogicEventRewardTrackTier.
        }

        public LogicEventRewardTrackTier(long progress, LogicData data, int count)
        {
            this.m_progress = progress;
            this.m_reward = new LogicDataSlot(data, count);
        }

        public long GetProgress()
        {
            return this.m_progress;
        }

        public LogicDataSlot GetReward()
        {
            return this.m_reward;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_progress = LogicJSONHelper.GetLong(jsonObject, "progress", 0);

            LogicJSONObject rewardObject = jsonObject.GetJSONObject("reward");

            if (rewardObject != null)
            {
                this.m_reward = new LogicDataSlot(LogicDataTables.GetDataById(LogicJSONHelper.GetInt(rewardObject, "data", 0)),
                                                  LogicJSONHelper.GetInt(rewardObject, "count", 0));
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            LogicJSONHelper.SetLong(jsonObject, "progress", this.m_progress);

            if (this.m_reward != null)
            {
                LogicJSONObject rewardObject = new LogicJSONObject();

                LogicJSONHelper.PutDataToObjectAsInt(rewardObject, "data", this.m_reward.GetData());
                rewardObject.Put("count", new LogicJSONNumber(this.m_reward.GetCount()));
                jsonObject.Put("reward", rewardObject);
            }

            return jsonObject;
        }

        /// <summary>A tier can be missing.</summary>
        public static void Load(LogicJSONArray tierArray, LogicArrayList<LogicEventRewardTrackTier> tiers)
        {
            tiers.Clear();

            for (int i = 0; tierArray != null && i < tierArray.Size(); i++)
            {
                LogicEventRewardTrackTier tier = null;

                if (tierArray.Get(i) is LogicJSONObject tierObject)
                {
                    tier = new LogicEventRewardTrackTier();
                    tier.Load(tierObject);
                }

                tiers.Add(tier);
            }
        }

        public static LogicJSONArray Save(LogicArrayList<LogicEventRewardTrackTier> tiers)
        {
            LogicJSONArray tierArray = new LogicJSONArray(tiers.Size());

            for (int i = 0; i < tiers.Size(); i++)
            {
                tierArray.Add(tiers[i] != null ? (LogicJSONNode) tiers[i].Save() : new LogicJSONNull());
            }

            return tierArray;
        }
    }
}
