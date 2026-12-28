namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicEventRewardTrack: the tiers of one track of an event and the claimed ones.</summary>
    public class LogicEventRewardTrack
    {
        private int m_endTime = -1;
        private int m_diamondSource = -1;
        private int m_rewardBoxSource = -1;
        private int m_boosterSource = -1;

        private readonly LogicArrayList<LogicEventRewardTrackTier> m_tiers = new LogicArrayList<LogicEventRewardTrackTier>();
        private readonly LogicArrayList<int> m_claimed = new LogicArrayList<int>();

        public LogicEventRewardTrack()
        {
            // LogicEventRewardTrack.
        }

        public LogicEventRewardTrack(LogicEventRewardTrackConfig config, int endTime, int diamondSource, int rewardBoxSource, int boosterSource, int townHallLevel,
                                     int village2TownHallLevel)
        {
            this.ConfigureRewards(config, townHallLevel, village2TownHallLevel);

            this.m_endTime = endTime;
            this.m_diamondSource = diamondSource;
            this.m_rewardBoxSource = rewardBoxSource;
            this.m_boosterSource = boosterSource;
        }

        public void ConfigureRewards(LogicEventRewardTrackConfig config, int townHallLevel, int village2TownHallLevel)
        {
            this.m_tiers.Clear();

            for (int i = 0; i < config.GetTiers().Size(); i++)
            {
                LogicEventRewardTrackTier tier = config.GetTiers()[i];
                LogicDataSlot reward = tier?.GetReward();

                if (reward?.GetData() != null)
                {
                    int scaleFactor = config.IsScaleByTH()
                        ? LogicEventRewardTrackUtil.GetRewardScaleFactor(reward.GetData(), townHallLevel, village2TownHallLevel)
                        : 100;

                    this.m_tiers.Add(new LogicEventRewardTrackTier(tier.GetProgress(), reward.GetData(), reward.GetCount() * scaleFactor / 100));
                }
            }
        }

        public int GetEndTime()
        {
            return this.m_endTime;
        }

        public void SetEndTime(int value)
        {
            this.m_endTime = value;
        }

        public int GetDiamondSource()
        {
            return this.m_diamondSource;
        }

        public int GetRewardBoxSource()
        {
            return this.m_rewardBoxSource;
        }

        public int GetBoosterSource()
        {
            return this.m_boosterSource;
        }

        public LogicArrayList<LogicEventRewardTrackTier> GetTiers()
        {
            return this.m_tiers;
        }

        public bool IsTierUnlocked(int tierIndex, long progress)
        {
            return tierIndex >= 0 && tierIndex < this.m_tiers.Size() && this.m_tiers[tierIndex] != null && this.m_tiers[tierIndex].GetProgress() <= progress;
        }

        public LogicArrayList<int> GetClaimed()
        {
            return this.m_claimed;
        }

        public void SetRewardClaimed(int tierIndex, bool claimed)
        {
            int index = this.m_claimed.IndexOf(tierIndex);

            if (claimed && index == -1)
            {
                this.m_claimed.Add(tierIndex);
            }
            else if (!claimed && index != -1)
            {
                this.m_claimed.Remove(index);
            }
        }

        public LogicDataSlot GetRewardIfClaimable(int tierIndex, long progress)
        {
            return this.IsTierUnlocked(tierIndex, progress) && this.m_claimed.IndexOf(tierIndex) == -1 ? this.m_tiers[tierIndex].GetReward() : null;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_endTime = LogicJSONHelper.GetInt(jsonObject, "endTime", -1);
            this.m_diamondSource = LogicJSONHelper.GetInt(jsonObject, "diamondSource", -1);
            this.m_rewardBoxSource = LogicJSONHelper.GetInt(jsonObject, "rewardBoxSource", -1);
            this.m_boosterSource = LogicJSONHelper.GetInt(jsonObject, "boosterSource", -1);

            LogicEventRewardTrackTier.Load(jsonObject.GetJSONArray("tiers"), this.m_tiers);
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("claimed"), this.m_claimed);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("endTime", new LogicJSONNumber(this.m_endTime));
            jsonObject.Put("diamondSource", new LogicJSONNumber(this.m_diamondSource));
            jsonObject.Put("rewardBoxSource", new LogicJSONNumber(this.m_rewardBoxSource));
            jsonObject.Put("boosterSource", new LogicJSONNumber(this.m_boosterSource));

            if (this.m_tiers.Size() > 0)
            {
                jsonObject.Put("tiers", LogicEventRewardTrackTier.Save(this.m_tiers));
            }

            jsonObject.Put("claimed", LogicJSONHelper.CreateJSONArray(this.m_claimed));
            return jsonObject;
        }
    }
}
