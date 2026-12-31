namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCollectionItemManager
    {
        private readonly LogicLevel m_level;
        private readonly SortedDictionary<int, int> m_counts = new SortedDictionary<int, int>();
        private LogicCollectionItemSeasonData m_season;
        private int m_seasonEventId = -1;

        private int m_seasonEndTime = -1;
        private int m_seasonCompletionTime = -1;
        private int m_seasonUniqueCountTime = -1;
        private readonly LogicArrayList<int> m_claimedRarity = new();
        private readonly LogicArrayList<int> m_claimedTier = new();
        private readonly List<(LogicCollectionItemSeasonData Season, SortedDictionary<int, int> Items)> m_archived = new();
        private LogicTimer m_ciReqTime;

        public LogicCollectionItemManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject json)
        {
            this.m_season = LogicJSONHelper.GetLogicData(json, "season_data", null) as LogicCollectionItemSeasonData;
            this.m_seasonEventId = LogicJSONHelper.GetInt(json, "season_event_id", -1);
            this.m_counts.Clear();
            this.m_seasonEndTime = LogicJSONHelper.GetInt(json, "season_end_time", -1);
            this.m_seasonCompletionTime = LogicJSONHelper.GetInt(json, "season_completion_time", -1);
            this.m_seasonUniqueCountTime = LogicJSONHelper.GetInt(json, "season_unique_count_time", -1);
            LogicJSONHelper.CopyIntArray(json.GetJSONArray("claimed_rarity"), this.m_claimedRarity);
            LogicJSONHelper.CopyIntArray(json.GetJSONArray("claimed_tier"), this.m_claimedTier);
            this.m_ciReqTime = LogicTimer.Load(json, this.m_level.GetLogicTime(), "ci_req_time", "ci_req_time_end", "ci_req_time_ff");
            this.m_archived.Clear();
            var archived = json.GetJSONArray("archived");
            for (int i = 0; i < (archived?.Size() ?? 0); i++)
            {
                if (archived.GetJSONObject(i) is not LogicJSONObject row)
                    continue;
                var counts = new SortedDictionary<int, int>();
                LoadItems(row, counts);
                this.m_archived.Add((LogicJSONHelper.GetLogicData(row, "season_data", null) as LogicCollectionItemSeasonData, counts));
            }
            LoadItems(json, this.m_counts);
        }

        public void LoadingFinished()
        {
            this.m_ciReqTime?.Clamp(this.m_level, GetRequestCooldown(), false);
        }

        private static int GetRequestCooldown()
        {
            return LogicDataTables.GetGlobalByName("CARD_COLLECTION_REQUEST_COOLDOWN", null).GetNumberValue();
        }

        private static void LoadItems(LogicJSONObject json, SortedDictionary<int, int> counts)
        {
            var items = json.GetJSONArray("items");
            for (int i = 0; i < (items?.Size() ?? 0); i++)
            {
                var row = items.GetJSONObject(i);
                if (row == null)
                    continue;
                counts[LogicJSONHelper.GetInt(row, "id")] = LogicJSONHelper.GetInt(row, "cnt");
            }
        }

        public LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            if (this.m_season != null)
                LogicJSONHelper.SetLogicData(json, "season_data", this.m_season);
            if (this.m_seasonEventId >= 0)
                json.Put("season_event_id", new LogicJSONNumber(this.m_seasonEventId));
            if (this.m_seasonEndTime >= 0)
                json.Put("season_end_time", new LogicJSONNumber(this.m_seasonEndTime));
            if (this.m_seasonCompletionTime >= 0)
                json.Put("season_completion_time", new LogicJSONNumber(this.m_seasonCompletionTime));
            if (this.m_seasonUniqueCountTime >= 0)
                json.Put("season_unique_count_time", new LogicJSONNumber(this.m_seasonUniqueCountTime));
            json.Put("items", SaveItems(this.m_counts));
            if (this.m_claimedRarity.Size() > 0)
                json.Put("claimed_rarity", LogicJSONHelper.CreateJSONArray(this.m_claimedRarity));
            if (this.m_claimedTier.Size() > 0)
                json.Put("claimed_tier", LogicJSONHelper.CreateJSONArray(this.m_claimedTier));
            var archived = new LogicJSONArray();
            foreach (var entry in this.m_archived)
            {
                var row = new LogicJSONObject();
                if (entry.Season != null)
                    LogicJSONHelper.SetLogicData(row, "season_data", entry.Season);
                row.Put("items", SaveItems(entry.Items));
                archived.Add(row);
            }
            json.Put("archived", archived);
            if (this.m_ciReqTime?.GetRemainingSeconds(this.m_level.GetLogicTime()) > 0)
            {
                this.m_ciReqTime.Save(json, this.m_level.GetLogicTime(), "ci_req_time", "ci_req_time_end", "ci_req_time_ff");
            }

            return json;
        }

        private static LogicJSONArray SaveItems(SortedDictionary<int, int> counts)
        {
            var items = new LogicJSONArray();
            foreach (var item in counts.OrderBy(item => item.Key))
            {
                var row = new LogicJSONObject();
                row.Put("id", new LogicJSONNumber(item.Key));
                row.Put("cnt", new LogicJSONNumber(item.Value));
                items.Add(row);
            }
            return items;
        }

        public void SetSeason(LogicCollectionItemSeasonData season)
        {
            if (season == this.m_season)
                return;
            if (this.m_season != null)
            {
                this.m_archived.Add((this.m_season, new SortedDictionary<int, int>(this.m_counts)));
                this.m_level.GetOfferManager().SetValue33(true);
            }

            this.m_claimedRarity.Clear();
            this.m_claimedTier.Clear();
            this.m_seasonEndTime = this.m_seasonCompletionTime = this.m_seasonUniqueCountTime = -1;
            this.m_counts.Clear();
            this.m_season = season;
        }

        public int GetArchivedItemCount(int seasonId, LogicCollectionItemData item)
        {
            if (item == null)
                return 0;
            for (int i = this.m_archived.Count - 1; i >= 0; i--)
            {
                if (this.m_archived[i].Season?.GetSeasonId() == seasonId)
                    return this.m_archived[i].Items.GetValueOrDefault(item.GetGlobalID());
            }
            return 0;
        }

        public void SetArchivedItemCount(int seasonId, LogicCollectionItemData item, int count)
        {
            if (count < 0)
                Debugger.Error("setArchivedItemCount: count must be >= 0");
            if (item == null)
                return;
            SortedDictionary<int, int> items = null;
            for (int i = this.m_archived.Count - 1; i >= 0; i--)
            {
                if (this.m_archived[i].Season?.GetSeasonId() == seasonId)
                {
                    items = this.m_archived[i].Items;
                    break;
                }
            }
            if (items == null)
                return;
            LogicDataTable seasons = LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM_SEASON);
            for (int i = seasons.GetItemCount() - 1; i >= 0; i--)
            {
                if (seasons.GetItemAt(i) is LogicCollectionItemSeasonData season && season.GetSeasonId() == seasonId)
                {
                    for (int j = 0; j < season.GetArraySize("CollectionItem"); j++)
                        if (season.GetCollectionItem(j) == item)
                            items[item.GetGlobalID()] = count;
                    return;
                }
            }
        }

        public void StartSeason(LogicCollectionItemSeasonData season, int eventId)
        {
            if (this.m_level.GetState() != 1)
                return;
            if (this.m_season != season)
            {
                if (this.m_season != null)
                {
                    if (this.m_seasonEventId >= 0 &&
                        this.m_level.GetCalendar().GetCalendarEventById(this.m_seasonEventId) is LogicCalendarEventCollectionSeason previous &&
                        previous.GetRewardTrack() is LogicJSONObject track && LogicJSONHelper.GetBool(track, "autoClaimAtEnd"))
                        this.AutoClaimRewards(previous);
                    this.m_archived.Add((this.m_season, new SortedDictionary<int, int>(this.m_counts)));
                    this.m_level.GetOfferManager().SetValue33(true);
                }
                this.m_claimedRarity.Clear();
                this.m_claimedTier.Clear();
                this.m_seasonEndTime = this.m_seasonCompletionTime = this.m_seasonUniqueCountTime = -1;
                this.m_counts.Clear();
                this.m_season = season;
                this.m_seasonEventId = eventId;
                this.m_level.GetMissionManager().OnCollectionSeasonStarted();
            }
            else if (eventId >= 0)
                this.m_seasonEventId = eventId;
        }

        // Claim indices refer to the previous season.
        private void AutoClaimRewards(LogicCalendarEventCollectionSeason previous)
        {
            int progress = this.GetUniqueCount();
            var tiers = previous.GetRewardTrack().GetJSONArray("tiers");
            for (int i = 0; i < (tiers?.Size() ?? 0); i++)
            {
                var tier = tiers.GetJSONObject(i);
                if (tier != null && this.m_claimedTier.IndexOf(i) < 0 && LogicJSONHelper.GetLong(tier, "progress", 0) <= progress &&
                    Grant(tier.GetJSONObject("reward"), tier.GetJSONObject("fallback")))
                    this.m_claimedTier.Add(i);
            }

            var rewards = previous.GetRarityRewards();
            var rarities = LogicDataTables.GetTable(LogicDataType.COLLECTION_RARITY);
            for (int i = 0; i < rarities.GetItemCount() && rewards != null; i++)
            {
                if (this.m_claimedRarity.IndexOf(i) >= 0)
                    continue;
                int total = 0;
                int owned = 0;
                for (int j = 0; j < this.m_season.GetArraySize("CollectionItem"); j++)
                {
                    var card = this.m_season.GetCollectionItem(j);
                    if (card.GetRarity() != rarities.GetItemAt(i))
                        continue;
                    total++;
                    if (this.GetItemCount(card) > 0)
                        owned++;
                }
                if (total == 0 || owned != total)
                    continue;
                for (int j = 0; j < rewards.Size(); j++)
                {
                    var row = rewards.GetJSONObject(j);
                    if (row == null || (LogicJSONHelper.GetLogicData(row, "rarity", null)?.GetInstanceID() ?? j) != i)
                        continue;
                    if (Grant(row, row.GetJSONObject("fallback")))
                        this.m_claimedRarity.Add(i);
                    break;
                }
            }

            bool Grant(LogicJSONObject row, LogicJSONObject fallback)
            {
                if (row == null || LogicJSONHelper.GetLogicData(row, "data", null) is not LogicData data)
                    return false;
                bool unavailable = LogicEventRewardTrackUtil.ShouldUseFallback(data, this.m_level);
                int count = LogicJSONHelper.GetInt(row, "count", 1);
                if (unavailable && fallback != null && LogicJSONHelper.GetLogicData(fallback, "data", null) is LogicData replacement &&
                    LogicJSONHelper.GetInt(fallback, "count", 1) > 0)
                {
                    data = replacement;
                    count = LogicJSONHelper.GetInt(fallback, "count", 1);
                }
                else if (unavailable && data is LogicSkinData or LogicDecoData)
                    return true;

                var slot = new LogicDataSlot(data, count);
                if (count <= 0 || data.GetDataType() == LogicDataType.VARIABLE ||
                    !LogicEventRewardTrackUtil.CanClaimReward(slot, this.m_level))
                    return false;
                LogicEventRewardTrackUtil.DeliverReward(slot, this.m_level, 29, 12, 25, previous.GetId(), previous.GetVariantId());
                return true;
            }
        }

        public bool IsItemInCurrentSeason(LogicCollectionItemData data)
        {
            if (data == null || this.m_season == null)
                return false;

            for (int i = 0; i < this.m_season.GetArraySize("CollectionItem"); i++)
                if (this.m_season.GetCollectionItem(i) == data)
                    return true;

            return false;
        }

        public int GetItemCount(LogicCollectionItemData data)
        {
            return data != null && this.m_counts.TryGetValue(data.GetGlobalID(), out int count) ? count : 0;
        }

        private int GetUniqueCount()
        {
            int count = 0;
            for (int i = 0; i < this.m_season.GetArraySize("CollectionItem"); i++)
                if (this.GetItemCount(this.m_season.GetCollectionItem(i)) > 0)
                    count++;
            return count;
        }

        public void AddItem(LogicCollectionItemData data, int source, int amount)
        {
            if (amount < 1 || !this.IsItemInCurrentSeason(data))
                return;
            if (this.m_counts.TryGetValue(data.GetGlobalID(), out int count))
                this.m_counts[data.GetGlobalID()] = count + amount;
            else
            {
                this.m_counts.Add(data.GetGlobalID(), amount);
                this.m_seasonUniqueCountTime = this.m_level.GetGameMode().GetCurrentTime();
                if (this.m_seasonCompletionTime < 0 && this.GetUniqueCount() == this.m_season.GetArraySize("CollectionItem"))
                    this.m_seasonCompletionTime = this.m_seasonUniqueCountTime;
            }
            this.m_level.GetGameListener()?.CollectionItemChanged(data, amount, source);
            this.m_level.GetGameListener()?.CollectionItemCountChanged(data, amount, source);
        }

        public void RemoveItem(LogicCollectionItemData data, int source, int amount)
        {
            int count = this.GetItemCount(data);
            if (amount <= 0 || count < amount)
                return;
            if (count == amount)
                this.m_counts.Remove(data.GetGlobalID());
            else
                this.m_counts[data.GetGlobalID()] = count - amount;
            this.m_level.GetGameListener()?.CollectionItemChanged(data, -amount, source);
            this.m_level.GetGameListener()?.CollectionItemCountChanged(data, -amount, source);
        }

        public LogicRandomRewardPoolData GetCurrentCardPool()
        {
            if (this.m_season == null)
                return null;

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RANDOM_REWARD_POOL);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var pool = (LogicRandomRewardPoolData) table.GetItemAt(i);
                if (pool == null)
                    continue;

                var visited = new HashSet<LogicRandomRewardBoxData>();
                bool found = false;
                bool valid = true;
                for (int j = 0; j < pool.GetBoxCount() && valid; j++)
                    valid = this.CheckBox(pool.GetBox(j), visited, ref found);
                if (found && valid)
                    return pool;
            }
            return null;
        }

        private bool CheckBox(LogicRandomRewardBoxData box, HashSet<LogicRandomRewardBoxData> visited, ref bool found)
        {
            if (box == null || !visited.Add(box))
                return true;

            for (int i = 0; i < box.GetRewardCount(); i++)
            {
                LogicRandomRewardData reward = box.GetReward(i);
                if (reward?.GetValue("RewardType", 0) != "CollectionItem")
                    continue;

                var card = (LogicCollectionItemData) LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM).GetDataByName(reward.GetRewardId(), null);
                if (!this.IsItemInCurrentSeason(card))
                    return false;
                found = true;
            }
            for (int i = 0; i < box.GetRewardBoxCount(); i++)
                if (!this.CheckBox(box.GetRewardBox(i), visited, ref found))
                    return false;
            return true;
        }

        public int GetCount(LogicCollectionItemData item) => this.GetItemCount(item);
        public bool CanDonate(LogicCollectionItemData item) => this.GetItemCount(item) > 1;
        public bool CanRequest(LogicCollectionItemData item) => this.GetItemCount(item) == 0;

        public bool CanTradeForDiamonds()
        {
            var workers = this.m_level.GetWorkerManagerById(0);
            return workers.GetTotalWorkers() + this.m_level.GetUnplacedBuildingCountPerData(LogicDataTables.GetWorkerData())
                - workers.GetWorkersByType(4) > 4;
        }

        public int GetTradeCooldown() => this.m_ciReqTime?.GetRemainingSeconds(this.m_level.GetLogicTime()) ?? 0;

        public void StartTradeCooldown()
        {
            this.m_ciReqTime ??= new LogicTimer();
            this.m_ciReqTime.StartTimer(GetRequestCooldown(), this.m_level.GetLogicTime(), false, -1);
        }

        public void ClearTradeCooldown() => this.m_ciReqTime = null;
        internal void FastForwardTime(int seconds) => this.m_ciReqTime?.FastForward(seconds);

        public void InitiateTrade(LogicCollectionItemData source, LogicCollectionItemData target)
        {
            this.m_level.GetGameListener()?.InitiateCollectionItemTrade(source, target);
        }

        public void Trade(long id, LogicCollectionItemData source, LogicCollectionItemData target, int cost)
        {
            this.m_level.GetGameListener()?.TradeCollectionItem(id, source, target, cost);
        }

        public void GemCompleted(LogicCollectionItemData item, int cost) => this.m_level.GetGameListener()?.CollectionItemGemCompleted(item, cost);

        public int GetSeason() => this.m_season?.GetSeasonId() ?? 0;
        public int GetScore() => this.m_season != null ? this.GetUniqueCount() : 0;
        public int GetCollectedCount(int rarity) => this.CountCards(rarity, true);
        public int GetTotalCount(int rarity) => this.CountCards(rarity, false);

        private int CountCards(int rarity, bool owned)
        {
            int count = 0;
            for (int i = 0; i < (this.m_season?.GetArraySize("CollectionItem") ?? 0); i++)
            {
                var item = this.m_season.GetCollectionItem(i);
                if (item?.GetRarity()?.GetInstanceID() == rarity && (!owned || this.GetItemCount(item) > 0))
                    count++;
            }
            return count;
        }

        public bool IsTierClaimed(int tier) => this.m_claimedTier.IndexOf(tier) >= 0;
        public bool IsRarityClaimed(int rarity) => this.m_claimedRarity.IndexOf(rarity) >= 0;

        public void ClaimTier(int tier)
        {
            if (!this.IsTierClaimed(tier))
                this.m_claimedTier.Add(tier);
        }

        public void ClaimRarity(int rarity)
        {
            if (!this.IsRarityClaimed(rarity))
                this.m_claimedRarity.Add(rarity);
        }

        internal void Tick()
        {
            if (this.m_season == null || this.m_level.GetState() != 1 || this.m_seasonEventId < 0)
                return;
            var entry = this.m_level.GetCalendar().GetCalendarEventById(this.m_seasonEventId);
            if (entry != null)
                this.m_seasonEndTime = entry.GetEndTime();
            if (this.m_seasonEndTime < 0 || this.m_level.GetGameMode().GetCurrentTime() <= this.m_seasonEndTime)
                return;
            if (entry is LogicCalendarEventCollectionSeason season && season.GetRewardTrack() is LogicJSONObject track &&
                LogicJSONHelper.GetBool(track, "autoClaimAtEnd"))
                this.AutoClaimRewards(season);
            this.SetSeason(null);
            this.m_seasonEventId = -1;
        }
    }
}
