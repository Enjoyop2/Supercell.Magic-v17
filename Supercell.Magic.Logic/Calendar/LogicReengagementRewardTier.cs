namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicReengagementRewardTier: the reward for some points, one for each range of town hall levels.</summary>
    public class LogicReengagementRewardTier
    {
        private int m_points;
        private readonly LogicArrayList<LogicReengagementRewardType> m_rewards = new LogicArrayList<LogicReengagementRewardType>();

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_points = LogicJSONHelper.GetInt(jsonObject, "points", 0);
            this.m_rewards.Clear();

            LogicJSONArray rewardArray = jsonObject.GetJSONArray("rewards");

            for (int i = 0; rewardArray != null && i < rewardArray.Size(); i++)
            {
                LogicReengagementRewardType reward = new LogicReengagementRewardType();
                reward.Load(rewardArray.GetJSONObject(i));
                this.m_rewards.Add(reward);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("points", new LogicJSONNumber(this.m_points));

            if (this.m_rewards.Size() > 0)
            {
                LogicJSONArray rewardArray = new LogicJSONArray(this.m_rewards.Size());

                for (int i = 0; i < this.m_rewards.Size(); i++)
                {
                    rewardArray.Add(this.m_rewards[i].Save());
                }

                jsonObject.Put("rewards", rewardArray);
            }

            return jsonObject;
        }

        /// <summary>The last reward that the town hall reaches. The first one also counts below its own level.</summary>
        public LogicReengagementRewardType GetRewardForTownHall(int townHallLevel)
        {
            LogicReengagementRewardType rewardForTownHall = null;

            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                if (i > 0 && this.m_rewards[i].GetMinTownHall() - 1 > townHallLevel)
                {
                    break;
                }

                rewardForTownHall = this.m_rewards[i];
            }

            return rewardForTownHall;
        }

        public int GetPoints()
        {
            return this.m_points;
        }

        public int GetRewardCount()
        {
            return this.m_rewards.Size();
        }

        public LogicReengagementRewardType GetReward(int index)
        {
            return this.m_rewards[index];
        }
    }
}
