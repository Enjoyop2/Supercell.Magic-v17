namespace Supercell.Magic.Servers.Stream.Logic
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    internal static class ClanGamesTasks
    {
        internal static List<(int Data, int Weight, int Points)> Pool(LogicJSONObject config, HashSet<int> available)
        {
            var weights = Overrides(config.GetJSONArray("overriddenTaskProbabilities"), "probability");
            var scores = Overrides(config.GetJSONArray("overriddenTaskScores"), "score");
            var boosted = config.GetJSONArray("boostedTasks");
            var boosts = new HashSet<LogicData>();
            for (int i = 0; i < boosted.Size(); i++)
                boosts.Add(LogicJSONHelper.GetDataFromArray(boosted, i));

            var pool = new List<(int, int, int)>();
            var table = LogicDataTables.GetTable(LogicDataType.TASK);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var task = (LogicTaskData)table.GetItemAt(i);
                int id = task.GetGlobalID();
                if (task.IsDisabled() || task.GetDurationSeconds() <= 0 || available.Contains(id))
                    continue;
                int weight = weights.GetValueOrDefault(id, task.GetSelectionWeight());
                int score = scores.GetValueOrDefault(id, task.GetScore());
                if (boosts.Contains(task))
                {
                    weight += weight * LogicJSONHelper.GetInt(config, "boostedTaskExtraProbabilityPercentage") / 100;
                    score += score * LogicJSONHelper.GetInt(config, "boostedTaskExtraScorePercentage") / 100;
                }
                if (weight > 0 && score > 0)
                    pool.Add((id, weight, score));
            }
            return pool;
        }

        private static Dictionary<int,int> Overrides(LogicJSONArray values, string key)
        {
            var overrides = new Dictionary<int,int>();
            for (int i = 0; i < values.Size(); i++)
            {
                var value = values.GetJSONObject(i);
                if (LogicJSONHelper.GetLogicData(value, "task") is LogicTaskData task)
                    overrides[task.GetGlobalID()] = LogicJSONHelper.GetInt(value, key);
            }
            return overrides;
        }
    }
}
