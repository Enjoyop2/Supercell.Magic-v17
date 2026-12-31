namespace Supercell.Magic.Logic.Avatar
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBattlePassSeason
    {
        public const int TYPE_BATTLE_PASS = 0;
        public const int TYPE_STARTER_PASS = 1;
        public const int TYPE_REENGAGEMENT = 2;

        public const int NO_END = 0x7FFFFFFF;

        private int m_id;
        private int m_type;
        private int m_minimumTownHall;
        private int m_maximumTownHall;
        private int m_startTime;
        private int m_endTime;
        private int m_townHall;
        private int m_builderHall;

        private bool m_seasonFlag136;
        private int m_startingSeasonBankSize;
        private int m_startingBuilderSeasonBankSize;
        private bool m_resourceScalingEnabled;

        private LogicCalendarEvent m_event;

        private readonly LogicArrayList<int> m_overriddenTaskScores = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_tierScores = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_overriddenScoreTasks = new LogicArrayList<LogicData>();
        private readonly LogicArrayList<LogicDataSlot> m_premiumTierRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_freeTierRewards = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicArrayList<LogicData>> m_taskSets = new LogicArrayList<LogicArrayList<LogicData>>();
        private readonly LogicArrayList<KeyValuePair<int, int>> m_taskPrerequisites = new LogicArrayList<KeyValuePair<int, int>>();

        public LogicBattlePassSeason()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_minimumTownHall = globals.GetBattlePassMinTownHall();
            this.m_maximumTownHall = LogicDataTables.GetTownHallLevelCount() - 1;
            this.m_startTime = 0;
            this.m_endTime = LogicBattlePassSeason.NO_END;
            this.m_startingSeasonBankSize = globals.GetBattlePassStartingSeasonBankSize();
            this.m_startingBuilderSeasonBankSize = globals.GetBattlePassStartingBuilderSeasonBankSize();
        }

        public bool IsTimed()
        {
            return this.m_type == LogicBattlePassSeason.TYPE_BATTLE_PASS || this.m_type == LogicBattlePassSeason.TYPE_REENGAGEMENT && this.m_endTime != LogicBattlePassSeason.NO_END;
        }

        public bool IsActive(int timestamp)
        {
            return !this.IsTimed() || this.m_startTime <= timestamp && this.m_endTime >= timestamp;
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.IsActive(timestamp) && this.m_minimumTownHall <= townHallLevel && this.m_maximumTownHall >= townHallLevel;
        }

        public bool OffersDailyTasks()
        {
            return this.m_type == LogicBattlePassSeason.TYPE_BATTLE_PASS;
        }

        public LogicArrayList<LogicData> GetTaskSet(int index)
        {
            return this.m_taskSets[index];
        }

        public void AddTaskSet(LogicArrayList<LogicData> taskSet)
        {
            this.m_taskSets.Add(taskSet);
        }

        public LogicTaskData GetPrequisite(LogicTaskData data)
        {
            for (int i = 0; i < this.m_taskPrerequisites.Size(); i++)
            {
                if (this.m_taskPrerequisites[i].Key == data.GetGlobalID())
                {
                    return (LogicTaskData) LogicDataTables.GetDataById(this.m_taskPrerequisites[i].Value);
                }
            }

            return null;
        }

        public void AddPrequisite(LogicTaskData data, LogicTaskData prequisite)
        {
            this.m_taskPrerequisites.Add(new KeyValuePair<int, int>(data.GetGlobalID(), prequisite.GetGlobalID()));
        }

        public void AddRewardTier(int score, LogicDataSlot freeReward, LogicDataSlot premiumReward)
        {
            if (premiumReward != null)
            {
                this.m_seasonFlag136 = true;
            }

            this.m_tierScores.Add(score);
            this.m_freeTierRewards.Add(freeReward);
            this.m_premiumTierRewards.Add(premiumReward);
        }

        public void AddOverridenTaskScore(LogicTaskData data, int score)
        {
            this.m_overriddenScoreTasks.Add(data);
            this.m_overriddenTaskScores.Add(score);
        }

        public void Decode(ByteStream stream)
        {
            this.m_startingBuilderSeasonBankSize = stream.ReadVInt();
            this.m_startTime = stream.ReadVInt();
            this.m_townHall = stream.ReadVInt();
            this.m_premiumTierRewards.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot reward = stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null;
                reward?.Decode(stream);
                this.m_premiumTierRewards.Add(reward);
            }
            this.m_overriddenScoreTasks.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.m_overriddenScoreTasks.Add(ByteStreamHelper.ReadDataReference(stream));
            this.m_builderHall = stream.ReadVInt();
            this.m_type = stream.ReadVInt();
            this.m_minimumTownHall = stream.ReadVInt();
            this.m_overriddenTaskScores.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.m_overriddenTaskScores.Add(stream.ReadVInt());
            this.m_resourceScalingEnabled = stream.ReadBoolean();
            this.m_seasonFlag136 = stream.ReadBoolean();
            this.m_tierScores.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.m_tierScores.Add(stream.ReadVInt());
            this.m_taskSets.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicArrayList<LogicData> taskSet = stream.ReadBoolean() ? new LogicArrayList<LogicData>() : null;
                if (taskSet != null)
                {
                    for (int tasks = stream.ReadVInt(); tasks > 0; tasks--)
                        taskSet.Add(ByteStreamHelper.ReadDataReference(stream));
                }
                this.m_taskSets.Add(taskSet);
            }
            this.m_freeTierRewards.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot reward = stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null;
                reward?.Decode(stream);
                this.m_freeTierRewards.Add(reward);
            }
            this.m_maximumTownHall = stream.ReadVInt();
            this.m_endTime = stream.ReadVInt();
            this.m_id = stream.ReadVInt();
            this.m_startingSeasonBankSize = stream.ReadVInt();
            this.m_taskPrerequisites.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.m_taskPrerequisites.Add(new KeyValuePair<int, int>(stream.ReadVInt(), stream.ReadVInt()));
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_startingBuilderSeasonBankSize);
            encoder.WriteVInt(this.m_startTime);
            encoder.WriteVInt(this.m_townHall);
            encoder.WriteVInt(this.m_premiumTierRewards.Size());
            for (int i = 0; i < this.m_premiumTierRewards.Size(); i++)
            {
                LogicDataSlot reward = this.m_premiumTierRewards[i];
                encoder.WriteBoolean(reward != null);
                reward?.Encode(encoder);
            }
            encoder.WriteVInt(this.m_overriddenScoreTasks.Size());
            for (int i = 0; i < this.m_overriddenScoreTasks.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.m_overriddenScoreTasks[i]);
            encoder.WriteVInt(this.m_builderHall);
            encoder.WriteVInt(this.m_type);
            encoder.WriteVInt(this.m_minimumTownHall);
            encoder.WriteVInt(this.m_overriddenTaskScores.Size());
            for (int i = 0; i < this.m_overriddenTaskScores.Size(); i++)
                encoder.WriteVInt(this.m_overriddenTaskScores[i]);
            encoder.WriteBoolean(this.m_resourceScalingEnabled);
            encoder.WriteBoolean(this.m_seasonFlag136);
            encoder.WriteVInt(this.m_tierScores.Size());
            for (int i = 0; i < this.m_tierScores.Size(); i++)
                encoder.WriteVInt(this.m_tierScores[i]);
            encoder.WriteVInt(this.m_taskSets.Size());
            for (int i = 0; i < this.m_taskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = this.m_taskSets[i];
                encoder.WriteBoolean(taskSet != null);
                if (taskSet != null)
                {
                    encoder.WriteVInt(taskSet.Size());
                    for (int j = 0; j < taskSet.Size(); j++)
                        ByteStreamHelper.WriteDataReference(encoder, taskSet[j]);
                }
            }
            encoder.WriteVInt(this.m_freeTierRewards.Size());
            for (int i = 0; i < this.m_freeTierRewards.Size(); i++)
            {
                LogicDataSlot reward = this.m_freeTierRewards[i];
                encoder.WriteBoolean(reward != null);
                reward?.Encode(encoder);
            }
            encoder.WriteVInt(this.m_maximumTownHall);
            encoder.WriteVInt(this.m_endTime);
            encoder.WriteVInt(this.m_id);
            encoder.WriteVInt(this.m_startingSeasonBankSize);
            encoder.WriteVInt(this.m_taskPrerequisites.Size());
            for (int i = 0; i < this.m_taskPrerequisites.Size(); i++)
            {
                encoder.WriteVInt(this.m_taskPrerequisites[i].Key);
                encoder.WriteVInt(this.m_taskPrerequisites[i].Value);
            }
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_id = LogicJSONHelper.GetInt(json, "id", 0);
            this.m_type = LogicJSONHelper.GetInt(json, "t", 0);
            this.m_minimumTownHall = LogicJSONHelper.GetInt(json, "minTH", 0);
            this.m_maximumTownHall = LogicJSONHelper.GetInt(json, "maxTH", 0);
            this.m_startTime = LogicJSONHelper.GetInt(json, "st", 0);
            this.m_endTime = LogicJSONHelper.GetInt(json, "et", 0);
            this.m_townHall = LogicJSONHelper.GetInt(json, "th", 0);
            this.m_builderHall = LogicJSONHelper.GetInt(json, "bh", 0);
            this.m_seasonFlag136 = LogicJSONHelper.GetBool(json, "opr");
            this.m_startingSeasonBankSize = LogicJSONHelper.GetInt(json, "ssb", 0);
            this.m_startingBuilderSeasonBankSize = LogicJSONHelper.GetInt(json, "sbsb", 0);
            this.m_resourceScalingEnabled = LogicJSONHelper.GetBool(json, "rse");
            LogicJSONArray tiers = json.GetJSONArray("ts");
            this.m_tierScores.Clear();
            for (int i = 0; tiers != null && i < tiers.Size(); i++)
                this.m_tierScores.Add(tiers.GetJSONNumber(i).GetIntValue());
            foreach ((string key, LogicArrayList<LogicDataSlot> rewards) in new[] { ("ptr", this.m_premiumTierRewards), ("ftr", this.m_freeTierRewards) })
            {
                rewards.Clear();
                LogicJSONArray array = json.GetJSONArray(key);
                for (int i = 0; array != null && i < array.Size(); i++)
                {
                    LogicDataSlot reward = null;
                    if (array.Get(i) is LogicJSONObject entry)
                    {
                        reward = new LogicDataSlot(null, 0);
                        reward.ReadFromJSON(entry);
                    }
                    rewards.Add(reward);
                }
            }

            LogicJSONArray taskSets = json.GetJSONArray("tasks");
            this.m_taskSets.Clear();
            for (int i = 0; taskSets != null && i < taskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = new LogicArrayList<LogicData>();
                if (taskSets.Get(i) is LogicJSONArray array)
                {
                    for (int j = 0; j < array.Size(); j++)
                        taskSet.Add(array.Get(j) is LogicJSONNumber task ? LogicDataTables.GetDataById(task.GetIntValue()) : null);
                }
                this.m_taskSets.Add(taskSet);
            }
            LogicJSONArray prerequisites = json.GetJSONArray("prereq");
            this.m_taskPrerequisites.Clear();
            for (int i = 0; prerequisites != null && i + 1 < prerequisites.Size(); i += 2)
                this.m_taskPrerequisites.Add(new KeyValuePair<int, int>(prerequisites.GetJSONNumber(i).GetIntValue(), prerequisites.GetJSONNumber(i + 1).GetIntValue()));
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "id", this.m_id);
            LogicJSONHelper.SetInt(json, "t", this.m_type);
            LogicJSONHelper.SetInt(json, "minTH", this.m_minimumTownHall);
            LogicJSONHelper.SetInt(json, "maxTH", this.m_maximumTownHall);
            LogicJSONHelper.SetInt(json, "st", this.m_startTime);
            LogicJSONHelper.SetInt(json, "et", this.m_endTime);
            LogicJSONHelper.SetInt(json, "th", this.m_townHall);
            LogicJSONHelper.SetInt(json, "bh", this.m_builderHall);
            LogicJSONHelper.SetBool(json, "opr", this.m_seasonFlag136);
            LogicJSONHelper.SetInt(json, "ssb", this.m_startingSeasonBankSize);
            LogicJSONHelper.SetInt(json, "sbsb", this.m_startingBuilderSeasonBankSize);
            LogicJSONHelper.SetBool(json, "rse", this.m_resourceScalingEnabled);
            LogicJSONArray tiers = new LogicJSONArray(this.m_tierScores.Size());
            for (int i = 0; i < this.m_tierScores.Size(); i++)
                tiers.Add(new LogicJSONNumber(this.m_tierScores[i]));
            if (tiers.Size() >= 1)
                json.Put("ts", tiers);
            foreach ((string key, LogicArrayList<LogicDataSlot> rewards) in new[] { ("ptr", this.m_premiumTierRewards), ("ftr", this.m_freeTierRewards) })
            {
                LogicJSONArray array = new LogicJSONArray(rewards.Size());
                for (int i = 0; i < rewards.Size(); i++)
                {
                    if (rewards[i] != null)
                    {
                        LogicJSONObject entry = new LogicJSONObject();
                        rewards[i].WriteToJSON(entry);
                        array.Add(entry);
                    }
                    else
                        array.Add(new LogicJSONNull());
                }
                if (array.Size() >= 1)
                    json.Put(key, array);
            }

            LogicJSONArray taskSets = new LogicJSONArray(this.m_taskSets.Size());
            for (int i = 0; i < this.m_taskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = this.m_taskSets[i];
                if (taskSet != null && taskSet.Size() >= 1)
                {
                    LogicJSONArray array = new LogicJSONArray(taskSet.Size());
                    for (int j = 0; j < taskSet.Size(); j++)
                        array.Add(taskSet[j] != null ? new LogicJSONNumber(taskSet[j].GetGlobalID()) : new LogicJSONNull());
                    taskSets.Add(array);
                }
                else
                    taskSets.Add(new LogicJSONNull());
            }
            if (taskSets.Size() >= 1)
                json.Put("tasks", taskSets);
            if (this.m_taskPrerequisites.Size() >= 1)
            {
                LogicJSONArray prerequisites = new LogicJSONArray(2 * this.m_taskPrerequisites.Size());
                for (int i = 0; i < this.m_taskPrerequisites.Size(); i++)
                {
                    prerequisites.Add(new LogicJSONNumber(this.m_taskPrerequisites[i].Key));
                    prerequisites.Add(new LogicJSONNumber(this.m_taskPrerequisites[i].Value));
                }
                json.Put("prereq", prerequisites);
            }
        }

        public int GetId() => this.m_id;
        public void SetId(int value) => this.m_id = value;
        public int GetSeasonType() => this.m_type;
        public void SetSeasonType(int value) => this.m_type = value;
        public int GetMinimumTownHall() => this.m_minimumTownHall;
        public void SetMinimumTownHall(int value) => this.m_minimumTownHall = value;
        public int GetMaximumTownHall() => this.m_maximumTownHall;
        public void SetMaximumTownHall(int value) => this.m_maximumTownHall = value;
        public int GetStartTime() => this.m_startTime;
        public void SetStartTime(int value) => this.m_startTime = value;
        public int GetEndTime() => this.m_endTime;
        public void SetEndTime(int value) => this.m_endTime = value;
        public int GetTownHall() => this.m_townHall;
        public void SetTownHall(int value) => this.m_townHall = value;
        public int GetBuilderHall() => this.m_builderHall;
        public void SetBuilderHall(int value) => this.m_builderHall = value;
        public bool GetSeasonFlag136() => this.m_seasonFlag136;
        public void SetSeasonFlag136(bool value) => this.m_seasonFlag136 = value;
        public int GetStartingSeasonBankSize() => this.m_startingSeasonBankSize;
        public void SetStartingSeasonBankSize(int value) => this.m_startingSeasonBankSize = value;
        public int GetStartingBuilderSeasonBankSize() => this.m_startingBuilderSeasonBankSize;
        public void SetStartingBuilderSeasonBankSize(int value) => this.m_startingBuilderSeasonBankSize = value;
        public bool GetResourceScalingEnabled() => this.m_resourceScalingEnabled;
        public void SetResourceScalingEnabled(bool value) => this.m_resourceScalingEnabled = value;
        public LogicCalendarEvent GetEvent() => this.m_event;
        public void SetEvent(LogicCalendarEvent value) => this.m_event = value;
        public LogicArrayList<int> GetOverriddenTaskScores() => this.m_overriddenTaskScores;
        public LogicArrayList<int> GetTierScores() => this.m_tierScores;
        public LogicArrayList<LogicData> GetOverriddenScoreTasks() => this.m_overriddenScoreTasks;
        public LogicArrayList<LogicDataSlot> GetPremiumTierRewards() => this.m_premiumTierRewards;
        public LogicArrayList<LogicDataSlot> GetFreeTierRewards() => this.m_freeTierRewards;
        public LogicArrayList<LogicArrayList<LogicData>> GetTaskSets() => this.m_taskSets;
        public LogicArrayList<KeyValuePair<int, int>> GetTaskPrerequisites() => this.m_taskPrerequisites;
    }
}
