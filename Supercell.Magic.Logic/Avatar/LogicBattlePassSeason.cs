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

        public int Id { get; set; }
        public int Type { get; set; }
        public int MinimumTownHall { get; set; }
        public int MaximumTownHall { get; set; }
        public int StartTime { get; set; }
        public int EndTime { get; set; }
        public int TownHall { get; set; }
        public int BuilderHall { get; set; }

        // The native save keys for these four fields are opr, ssb, sbsb and rse.
        public bool SeasonFlag136 { get; set; }
        public int SeasonValue140 { get; set; }
        public int SeasonValue144 { get; set; }
        public bool SeasonFlag200 { get; set; }

        /// <summary>The event that brought the season, or null.</summary>
        public LogicCalendarEvent Event { get; set; }

        public LogicArrayList<int> OverriddenTaskScores { get; } = new LogicArrayList<int>();
        public LogicArrayList<int> TierScores { get; } = new LogicArrayList<int>();
        public LogicArrayList<LogicData> OverriddenScoreTasks { get; } = new LogicArrayList<LogicData>();
        public LogicArrayList<LogicDataSlot> PremiumTierRewards { get; } = new LogicArrayList<LogicDataSlot>();
        public LogicArrayList<LogicDataSlot> FreeTierRewards { get; } = new LogicArrayList<LogicDataSlot>();
        public LogicArrayList<LogicArrayList<LogicData>> TaskSets { get; } = new LogicArrayList<LogicArrayList<LogicData>>();
        public LogicArrayList<KeyValuePair<int, int>> TaskPrerequisites { get; } = new LogicArrayList<KeyValuePair<int, int>>();

        public LogicBattlePassSeason()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.MinimumTownHall = globals.GetBattlePassMinTownHall();
            this.MaximumTownHall = LogicDataTables.GetTownHallLevelCount() - 1;
            this.StartTime = 0;
            this.EndTime = LogicBattlePassSeason.NO_END;
            this.SeasonValue140 = globals.GetBattlePassStartingSeasonBankSize();
            this.SeasonValue144 = globals.GetBattlePassStartingBuilderSeasonBankSize();
        }

        public bool IsTimed()
        {
            return this.Type == LogicBattlePassSeason.TYPE_BATTLE_PASS || this.Type == LogicBattlePassSeason.TYPE_REENGAGEMENT && this.EndTime != LogicBattlePassSeason.NO_END;
        }

        public bool IsActive(int timestamp)
        {
            return !this.IsTimed() || this.StartTime <= timestamp && this.EndTime >= timestamp;
        }

        public bool IsActiveForPlayer(int timestamp, int townHallLevel)
        {
            return this.IsActive(timestamp) && this.MinimumTownHall <= townHallLevel && this.MaximumTownHall >= townHallLevel;
        }

        public bool OffersDailyTasks()
        {
            return this.Type == LogicBattlePassSeason.TYPE_BATTLE_PASS;
        }

        public LogicArrayList<LogicData> GetTaskSet(int index)
        {
            return this.TaskSets[index];
        }

        public void AddTaskSet(LogicArrayList<LogicData> taskSet)
        {
            this.TaskSets.Add(taskSet);
        }

        /// <summary>The task that must be done before the other one counts.</summary>
        public LogicTaskData GetPrequisite(LogicTaskData data)
        {
            for (int i = 0; i < this.TaskPrerequisites.Size(); i++)
            {
                if (this.TaskPrerequisites[i].Key == data.GetGlobalID())
                {
                    return (LogicTaskData) LogicDataTables.GetDataById(this.TaskPrerequisites[i].Value);
                }
            }

            return null;
        }

        public void AddPrequisite(LogicTaskData data, LogicTaskData prequisite)
        {
            this.TaskPrerequisites.Add(new KeyValuePair<int, int>(data.GetGlobalID(), prequisite.GetGlobalID()));
        }

        public void AddRewardTier(int score, LogicDataSlot freeReward, LogicDataSlot premiumReward)
        {
            if (premiumReward != null)
            {
                this.SeasonFlag136 = true;
            }

            this.TierScores.Add(score);
            this.FreeTierRewards.Add(freeReward);
            this.PremiumTierRewards.Add(premiumReward);
        }

        public void AddOverridenTaskScore(LogicTaskData data, int score)
        {
            this.OverriddenScoreTasks.Add(data);
            this.OverriddenTaskScores.Add(score);
        }

        public void Decode(ByteStream stream)
        {
            this.Type = stream.ReadVInt();
            this.SeasonFlag136 = stream.ReadBoolean();
            this.SeasonFlag200 = stream.ReadBoolean();
            this.OverriddenTaskScores.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.OverriddenTaskScores.Add(stream.ReadVInt());
            this.MaximumTownHall = stream.ReadVInt();
            this.TownHall = stream.ReadVInt();
            this.SeasonValue144 = stream.ReadVInt();
            this.MinimumTownHall = stream.ReadVInt();
            this.TierScores.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.TierScores.Add(stream.ReadVInt());
            this.SeasonValue140 = stream.ReadVInt();
            this.StartTime = stream.ReadVInt();
            this.OverriddenScoreTasks.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.OverriddenScoreTasks.Add(ByteStreamHelper.ReadDataReference(stream));
            this.PremiumTierRewards.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot reward = stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null;
                reward?.Decode(stream);
                this.PremiumTierRewards.Add(reward);
            }
            this.BuilderHall = stream.ReadVInt();
            this.FreeTierRewards.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot reward = stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null;
                reward?.Decode(stream);
                this.FreeTierRewards.Add(reward);
            }
            this.TaskSets.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicArrayList<LogicData> taskSet = stream.ReadBoolean() ? new LogicArrayList<LogicData>() : null;
                if (taskSet != null)
                {
                    for (int tasks = stream.ReadVInt(); tasks > 0; tasks--)
                        taskSet.Add(ByteStreamHelper.ReadDataReference(stream));
                }
                this.TaskSets.Add(taskSet);
            }
            this.EndTime = stream.ReadVInt();
            this.Id = stream.ReadVInt();
            this.TaskPrerequisites.Clear();
            for (int count = stream.ReadVInt(); count > 0; count--)
                this.TaskPrerequisites.Add(new KeyValuePair<int, int>(stream.ReadVInt(), stream.ReadVInt()));
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.Type);
            encoder.WriteBoolean(this.SeasonFlag136);
            encoder.WriteBoolean(this.SeasonFlag200);
            encoder.WriteVInt(this.OverriddenTaskScores.Size());
            for (int i = 0; i < this.OverriddenTaskScores.Size(); i++)
                encoder.WriteVInt(this.OverriddenTaskScores[i]);
            encoder.WriteVInt(this.MaximumTownHall);
            encoder.WriteVInt(this.TownHall);
            encoder.WriteVInt(this.SeasonValue144);
            encoder.WriteVInt(this.MinimumTownHall);
            encoder.WriteVInt(this.TierScores.Size());
            for (int i = 0; i < this.TierScores.Size(); i++)
                encoder.WriteVInt(this.TierScores[i]);
            encoder.WriteVInt(this.SeasonValue140);
            encoder.WriteVInt(this.StartTime);
            encoder.WriteVInt(this.OverriddenScoreTasks.Size());
            for (int i = 0; i < this.OverriddenScoreTasks.Size(); i++)
                ByteStreamHelper.WriteDataReference(encoder, this.OverriddenScoreTasks[i]);
            encoder.WriteVInt(this.PremiumTierRewards.Size());
            for (int i = 0; i < this.PremiumTierRewards.Size(); i++)
            {
                LogicDataSlot reward = this.PremiumTierRewards[i];
                encoder.WriteBoolean(reward != null);
                reward?.Encode(encoder);
            }
            encoder.WriteVInt(this.BuilderHall);
            encoder.WriteVInt(this.FreeTierRewards.Size());
            for (int i = 0; i < this.FreeTierRewards.Size(); i++)
            {
                LogicDataSlot reward = this.FreeTierRewards[i];
                encoder.WriteBoolean(reward != null);
                reward?.Encode(encoder);
            }
            encoder.WriteVInt(this.TaskSets.Size());
            for (int i = 0; i < this.TaskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = this.TaskSets[i];
                encoder.WriteBoolean(taskSet != null);
                if (taskSet != null)
                {
                    encoder.WriteVInt(taskSet.Size());
                    for (int j = 0; j < taskSet.Size(); j++)
                        ByteStreamHelper.WriteDataReference(encoder, taskSet[j]);
                }
            }
            encoder.WriteVInt(this.EndTime);
            encoder.WriteVInt(this.Id);
            encoder.WriteVInt(this.TaskPrerequisites.Size());
            for (int i = 0; i < this.TaskPrerequisites.Size(); i++)
            {
                encoder.WriteVInt(this.TaskPrerequisites[i].Key);
                encoder.WriteVInt(this.TaskPrerequisites[i].Value);
            }
        }

        internal void Load(LogicJSONObject json)
        {
            this.Id = LogicJSONHelper.GetInt(json, "id", 0);
            this.Type = LogicJSONHelper.GetInt(json, "t", 0);
            this.MinimumTownHall = LogicJSONHelper.GetInt(json, "minTH", 0);
            this.MaximumTownHall = LogicJSONHelper.GetInt(json, "maxTH", 0);
            this.StartTime = LogicJSONHelper.GetInt(json, "st", 0);
            this.EndTime = LogicJSONHelper.GetInt(json, "et", 0);
            this.TownHall = LogicJSONHelper.GetInt(json, "th", 0);
            this.BuilderHall = LogicJSONHelper.GetInt(json, "bh", 0);
            this.SeasonFlag136 = LogicJSONHelper.GetBool(json, "opr");
            this.SeasonValue140 = LogicJSONHelper.GetInt(json, "ssb", 0);
            this.SeasonValue144 = LogicJSONHelper.GetInt(json, "sbsb", 0);
            this.SeasonFlag200 = LogicJSONHelper.GetBool(json, "rse");
            LogicJSONArray tiers = json.GetJSONArray("ts");
            this.TierScores.Clear();
            for (int i = 0; tiers != null && i < tiers.Size(); i++)
                this.TierScores.Add(tiers.GetJSONNumber(i).GetIntValue());
            foreach ((string key, LogicArrayList<LogicDataSlot> rewards) in new[] { ("ptr", this.PremiumTierRewards), ("ftr", this.FreeTierRewards) })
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
            this.TaskSets.Clear();
            for (int i = 0; taskSets != null && i < taskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = null;
                if (taskSets.Get(i) is LogicJSONArray array)
                {
                    taskSet = new LogicArrayList<LogicData>();
                    for (int j = 0; j < array.Size(); j++)
                        taskSet.Add(LogicDataTables.GetDataById(array.GetJSONNumber(j).GetIntValue()));
                }
                this.TaskSets.Add(taskSet);
            }
            LogicJSONArray prerequisites = json.GetJSONArray("prereq");
            this.TaskPrerequisites.Clear();
            for (int i = 0; prerequisites != null && i + 1 < prerequisites.Size(); i += 2)
                this.TaskPrerequisites.Add(new KeyValuePair<int, int>(prerequisites.GetJSONNumber(i).GetIntValue(), prerequisites.GetJSONNumber(i + 1).GetIntValue()));
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "id", this.Id);
            LogicJSONHelper.SetInt(json, "t", this.Type);
            LogicJSONHelper.SetInt(json, "minTH", this.MinimumTownHall);
            LogicJSONHelper.SetInt(json, "maxTH", this.MaximumTownHall);
            LogicJSONHelper.SetInt(json, "st", this.StartTime);
            LogicJSONHelper.SetInt(json, "et", this.EndTime);
            LogicJSONHelper.SetInt(json, "th", this.TownHall);
            LogicJSONHelper.SetInt(json, "bh", this.BuilderHall);
            LogicJSONHelper.SetBool(json, "opr", this.SeasonFlag136);
            LogicJSONHelper.SetInt(json, "ssb", this.SeasonValue140);
            LogicJSONHelper.SetInt(json, "sbsb", this.SeasonValue144);
            LogicJSONHelper.SetBool(json, "rse", this.SeasonFlag200);
            LogicJSONArray tiers = new LogicJSONArray(this.TierScores.Size());
            for (int i = 0; i < this.TierScores.Size(); i++)
                tiers.Add(new LogicJSONNumber(this.TierScores[i]));
            if (tiers.Size() >= 1)
                json.Put("ts", tiers);
            foreach ((string key, LogicArrayList<LogicDataSlot> rewards) in new[] { ("ptr", this.PremiumTierRewards), ("ftr", this.FreeTierRewards) })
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

            LogicJSONArray taskSets = new LogicJSONArray(this.TaskSets.Size());
            for (int i = 0; i < this.TaskSets.Size(); i++)
            {
                LogicArrayList<LogicData> taskSet = this.TaskSets[i];
                if (taskSet != null)
                {
                    LogicJSONArray array = new LogicJSONArray(taskSet.Size());
                    for (int j = 0; j < taskSet.Size(); j++)
                        array.Add(new LogicJSONNumber(taskSet[j]?.GetGlobalID() ?? 0));
                    taskSets.Add(array);
                }
                else
                    taskSets.Add(new LogicJSONNull());
            }
            if (taskSets.Size() >= 1)
                json.Put("tasks", taskSets);
            if (this.TaskPrerequisites.Size() >= 1)
            {
                LogicJSONArray prerequisites = new LogicJSONArray(2 * this.TaskPrerequisites.Size());
                for (int i = 0; i < this.TaskPrerequisites.Size(); i++)
                {
                    prerequisites.Add(new LogicJSONNumber(this.TaskPrerequisites[i].Key));
                    prerequisites.Add(new LogicJSONNumber(this.TaskPrerequisites[i].Value));
                }
                json.Put("prereq", prerequisites);
            }
        }
    }
}
