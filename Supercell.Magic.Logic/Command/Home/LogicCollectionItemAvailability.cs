namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Titan.Util;

    internal static class LogicCollectionItemAvailability
    {
        internal static bool HasUnavailableCollectionItem(LogicDeliverable deliverable, LogicLevel level)
        {
            LogicData data = deliverable.GetData();
            if (deliverable is LogicDeliverableRandomRewardBox random)
                data ??= LogicDataTables.GetRandomRewardPoolByName(random.GetPoolId(), null);
            else if (deliverable is LogicDeliverableRewardBox specific)
                data ??= LogicDataTables.GetRandomRewardBoxByName(specific.GetBoxId(), null);
            else
                return false;

            return HasUnavailableCollectionItem(data, level);
        }

        internal static bool HasUnavailableCollectionItem(LogicData data, LogicLevel level)
        {
            var visited = new LogicArrayList<LogicRandomRewardBoxData>();
            if (data is LogicRandomRewardPoolData pool)
            {
                for (int i = 0; i < pool.GetBoxCount(); i++)
                {
                    if (CheckBox(pool.GetBox(i), visited, level))
                        return true;
                }
                return false;
            }
            return CheckBox(data as LogicRandomRewardBoxData, visited, level);
        }

        // Shared boxes can occur more than once.
        private static bool CheckBox(LogicRandomRewardBoxData box, LogicArrayList<LogicRandomRewardBoxData> visited, LogicLevel level)
        {
            if (box == null || visited.IndexOf(box) >= 0)
                return false;
            visited.Add(box);
            for (int i = 0; i < box.GetRewardCount(); i++)
            {
                if (IsUnavailable(box.GetReward(i), level))
                    return true;
            }
            for (int i = 0; i < box.GetRewardBoxCount(); i++)
            {
                if (CheckBox(box.GetRewardBox(i), visited, level))
                    return true;
            }
            string fallback = box.GetFallbackReward();
            return !string.IsNullOrEmpty(fallback) && IsUnavailable(LogicDataTables.GetRandomRewardByName(fallback, null), level);
        }

        // Both dates are inclusive.
        private static bool IsUnavailable(LogicRandomRewardData reward, LogicLevel level)
        {
            if (reward == null || reward.GetValue("RewardType", 0) != "CollectionItem")
                return false;
            var item = LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM).GetDataByName(reward.GetRewardId(), null);
            if (item == null)
                return false;
            int now = level.GetGameMode().GetCurrentTime();
            var events = level.GetCalendar().GetCalendarEvents();
            var seasons = LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM_SEASON);
            for (int i = 0; i < events.Size(); i++)
            {
                var active = events[i];
                if (active.GetCalendarEventType() != 69 || now < active.GetStartTime() || now > active.GetEndTime() ||
                    !(active is LogicCalendarEventCollectionSeason collection))
                    continue;
                for (int j = 0; j < seasons.GetItemCount(); j++)
                {
                    var season = (LogicCollectionItemSeasonData) seasons.GetItemAt(j);
                    if (season.GetSeasonId() != collection.GetSeasonId())
                        continue;
                    for (int k = 0; k < season.GetArraySize("CollectionItem"); k++)
                    {
                        if (season.GetCollectionItem(k) == item)
                            return false;
                    }
                }
            }
            return true;
        }
    }
}
