namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicEventRewardTrackTier
    {
        private long m_progress;
        private readonly LogicArrayList<LogicDataSlot> m_rewards = new();
        private readonly LogicArrayList<int> m_minTownHallLevels = new();
        private readonly LogicArrayList<int> m_maxTownHallLevels = new();
        private int m_equipmentLevel;
        private int m_boxOverrideAmount;

        public LogicEventRewardTrackTier()
        {
            // LogicEventRewardTrackTier.
        }

        public LogicEventRewardTrackTier(long progress, LogicData data, int count)
        {
            this.m_progress = progress;

            if (data != null)
            {
                this.m_rewards.Add(new LogicDataSlot(data, count));
            }
        }

        internal LogicEventRewardTrackTier(long progress, LogicDataSlot reward)
        {
            this.m_progress = progress;
            this.m_rewards.Add(reward);
        }

        public int GetEquipmentLevel() => this.m_equipmentLevel;
        public int GetBoxOverrideAmount() => this.m_boxOverrideAmount;

        internal void SetRewardOverrides(int equipmentLevel, int boxOverrideAmount)
        {
            this.m_equipmentLevel = equipmentLevel;
            this.m_boxOverrideAmount = boxOverrideAmount;
        }

        // A missing choice still adds a threshold.
        public LogicEventRewardTrackTier(long progress, LogicJSONObject rewardChoice, int townHallLevel = -1, int builderHallLevel = -1)
        {
            this.m_progress = progress;
            LogicJSONArray choices = rewardChoice?.GetJSONArray("choice");
            for (int i = 0; i < (choices?.Size() ?? 0); i++)
            {
                var row = choices.GetJSONObject(i);
                if (row == null)
                    continue;
                var data = LogicJSONHelper.GetLogicData(row, "id", null);
                int count = LogicJSONHelper.GetInt(row, "cnt", 0);
                if (data == null || count < 1)
                    continue;
                int min = LogicJSONHelper.GetInt(row, "minTH", 0);
                int max = LogicJSONHelper.GetInt(row, "maxTH", 0);
                if (townHallLevel >= 0 && !IsRewardAvailable(min, max, townHallLevel))
                    continue;
                count = LogicEventRewardTrackUtil.ScaleReward(data, count, townHallLevel, builderHallLevel, true);
                this.m_rewards.Add(new LogicDataSlot(data, count));
                this.m_minTownHallLevels.Add(min);
                this.m_maxTownHallLevels.Add(max);
            }
        }

        public bool IsRewardAvailable(int index, int townHallLevel)
        {
            if ((uint) index >= this.m_rewards.Size())
                return false;
            int min = index < this.m_minTownHallLevels.Size() ? this.m_minTownHallLevels[index] : 0;
            int max = index < this.m_maxTownHallLevels.Size() ? this.m_maxTownHallLevels[index] : 0;
            return IsRewardAvailable(min, max, townHallLevel);
        }

        private static bool IsRewardAvailable(int min, int max, int townHallLevel)
        {
            return (min < 1 || townHallLevel + 1 >= min) && (max < 1 || townHallLevel < max);
        }

        public LogicArrayList<LogicDataSlot> GetRewards() => this.m_rewards;

        public long GetProgress()
        {
            return this.m_progress;
        }

        public LogicDataSlot GetReward()
        {
            return this.m_rewards.Size() > 0 ? this.m_rewards[0] : null;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_progress = jsonObject.GetJSONNumber("progress")?.GetLongValue() ?? 0;

            this.m_minTownHallLevels.Clear();
            this.m_maxTownHallLevels.Clear();
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_rewards"), this.m_rewards);
            this.m_equipmentLevel = jsonObject.GetJSONNumber("equipmentLevel")?.GetIntValue() ?? 0;
            this.m_boxOverrideAmount = jsonObject.GetJSONNumber("boxOverrideAmount")?.GetIntValue() ?? 0;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            LogicJSONHelper.SetLong(jsonObject, "progress", this.m_progress);

            if (this.m_rewards.Size() > 0)
            {
                jsonObject.Put("m_rewards", LogicDataSlot.WriteToJSON(this.m_rewards, false));
            }

            jsonObject.Put("equipmentLevel", new LogicJSONNumber(this.m_equipmentLevel));
            jsonObject.Put("boxOverrideAmount", new LogicJSONNumber(this.m_boxOverrideAmount));

            return jsonObject;
        }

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
