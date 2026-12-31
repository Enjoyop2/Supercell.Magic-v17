namespace Supercell.Magic.Logic.Manager
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicRewardBoxManager
    {
        private readonly LogicArrayList<LogicRewardBox> m_unopenedBoxes = new LogicArrayList<LogicRewardBox>();
        private readonly LogicArrayList<LogicRewardBoxInfo> m_openBoxes = new LogicArrayList<LogicRewardBoxInfo>();

        private readonly Dictionary<string, int> m_poolSeeds = new Dictionary<string, int>();
        private readonly Dictionary<string, LogicRewardBoxPool> m_pools = new Dictionary<string, LogicRewardBoxPool>();

        private readonly LogicRandom m_random = new LogicRandom();
        private readonly LogicLevel m_level;

        private string m_debugWeightReward = string.Empty;
        private int m_debugWeight;

        public void SetDebugReward(string name, int count)
        {
            this.m_debugWeightReward = count > 0 ? name : string.Empty;
            this.m_debugWeight = LogicMath.Clamp(count, 0, 1000000);
        }

        public LogicRewardBoxManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public int GetUnopenedBoxCount()
        {
            return this.m_unopenedBoxes.Size();
        }

        public LogicRewardBox GetUnopenedBox(int index)
        {
            return this.m_unopenedBoxes[index];
        }

        public int GetOpenBoxCount()
        {
            return this.m_openBoxes.Size();
        }

        public LogicRewardBoxInfo GetOpenBox(int index)
        {
            return this.m_openBoxes[index];
        }

        public void LoadingFinished()
        {
            LogicCalendarEventHiddenTreasure calendarEvent =
                LogicHiddenTreasureEventUtil.GetPlayerActiveHiddenTreasureEvent(this.m_level, this.m_level.GetGameMode().GetCurrentTime());

            this.GivePendingBoxes("PendingRewardBoxCommon", calendarEvent?.GetTreasurePool()?.GetName() ?? "CommonPool", calendarEvent);
            this.GivePendingBoxes("PendingRewardBoxRare", "RarePool", calendarEvent);
            this.GivePendingBoxes("PendingRewardBoxEpic", "EpicPool", calendarEvent);
        }

        private void GivePendingBoxes(string variableName, string poolId, LogicCalendarEventHiddenTreasure calendarEvent)
        {
            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
            int count = playerAvatar.GetVariableByName(variableName);

            if (count >= 1)
            {
                this.GiveBox(poolId, count, calendarEvent?.GetId() ?? 0, calendarEvent?.GetVariantId() ?? 0, 0, calendarEvent != null ? 3 : -1);
                playerAvatar.SetVariableByName(variableName, 0);
            }
        }

        public void GiveBox(string poolId, int count, int calendarEventId, int calendarEventVariantId, int coi, int source)
        {
            for (int i = 0; i < count; i++)
            {
                LogicRandomRewardBoxData boxData = LogicDataTables.GetRandomRewardBoxByName(this.GetRandomBoxFromPool(poolId, this.m_level.GetPlayerAvatar()), null);
                LogicRandomRewardPoolData poolData = LogicDataTables.GetRandomRewardPoolByName(poolId, null);

                this.m_unopenedBoxes.Add(new LogicRewardBox(boxData, poolData, poolData.GetInitialRarity(), calendarEventId, calendarEventVariantId, coi, source));
            }
        }

        public void DebugGenerateReward()
        {
            const string poolId = "CommonPool";
            if (this.m_pools.TryGetValue(poolId, out LogicRewardBoxPool pool))
                pool.GetBoxes().Clear();
            this.FillPool(poolId);
            this.m_poolSeeds.Clear();
            this.m_poolSeeds[poolId] = 1;

            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            for (int i = 0; i < 10000; i++)
            {
                string boxId = this.GetRandomBoxFromPool(poolId, avatar);
                this.GetRandomRewardsFromBox(LogicDataTables.GetRandomRewardBoxByName(boxId, null), avatar, false);
            }
        }

        public void GiveSpecificBox(string boxId, int count, int calendarEventId, int calendarEventVariantId, int coi, int source)
        {
            this.GiveSpecificBox(boxId, count, calendarEventId, calendarEventVariantId, coi, source, 0);
        }

        internal void GiveSpecificBox(string boxId, int count, int calendarEventId, int calendarEventVariantId, int coi, int source, int overrideAmount)
        {
            for (int i = 0; i < count; i++)
            {
                LogicRandomRewardBoxData boxData = LogicDataTables.GetRandomRewardBoxByName(boxId, null);
                var box = new LogicRewardBox(boxData, null, boxData.GetBoxRarity(), calendarEventId, calendarEventVariantId, coi, source);
                if (overrideAmount > 0)
                    box.SetOverrideAmount(overrideAmount);
                this.m_unopenedBoxes.Add(box);
            }
        }

        private void FillPool(string poolId)
        {
            if (this.m_pools.TryGetValue(poolId, out LogicRewardBoxPool pool) && pool.GetBoxes().Count > 0)
            {
                return;
            }

            if (pool == null)
            {
                pool = new LogicRewardBoxPool(poolId);
                this.m_pools.Add(poolId, pool);
            }

            LogicRandomRewardPoolData poolData = LogicDataTables.GetRandomRewardPoolByName(poolId, null);

            for (int i = 0; i < poolData.GetBoxCount(); i++)
            {
                if (poolData.GetAmount(i) >= 1)
                {
                    pool.GetBoxes()[poolData.GetBox(i).GetName()] = poolData.GetAmount(i);
                }
            }
        }

        private string GetRandomBoxFromPool(string poolId, LogicClientAvatar avatar)
        {
            this.FillPool(poolId);

            Dictionary<string, int> boxes = this.m_pools[poolId].GetBoxes();
            List<string> boxIds = new List<string>(boxes.Keys);

            boxIds.Sort(string.CompareOrdinal);

            LogicRandomRewardPoolData poolData = LogicDataTables.GetRandomRewardPoolByName(poolId, null);

            // The guaranteed boxes are drawn before the others.
            if (boxIds.Exists(id => LogicRewardBoxManager.IsGuaranteedBox(poolData, id, boxes[id])))
            {
                boxIds.RemoveAll(id => !LogicRewardBoxManager.IsGuaranteedBox(poolData, id, boxes[id]));
            }

            int totalAmount = 0;

            for (int i = 0; i < boxIds.Count; i++)
            {
                totalAmount += boxes[boxIds[i]];
            }

            int random = this.GetRandomForId(poolData, avatar, totalAmount);

            for (int i = 0; i < boxIds.Count; i++)
            {
                random -= boxes[boxIds[i]];

                if (random < 0)
                {
                    if (boxes[boxIds[i]] == 1)
                    {
                        boxes.Remove(boxIds[i]);
                    }
                    else
                    {
                        boxes[boxIds[i]] -= 1;
                    }

                    return boxIds[i];
                }
            }

            return string.Empty;
        }

        private static bool IsGuaranteedBox(LogicRandomRewardPoolData poolData, string boxId, int remaining)
        {
            for (int i = 0; i < poolData.GetBoxCount(); i++)
            {
                if (poolData.GetBox(i)?.GetName() == boxId)
                {
                    int guaranteed = i < poolData.GetArraySize("Guaranteed") ? poolData.GetGuaranteed(i) : 0;
                    return guaranteed >= 1 && poolData.GetAmount(i) - remaining < guaranteed;
                }
            }

            return false;
        }

        // Each row has its own random sequence.
        private int GetRandomForId(LogicData data, LogicClientAvatar avatar, int max)
        {
            if (!this.m_poolSeeds.TryGetValue(data.GetName(), out int seed))
            {
                int hashCode = avatar.GetId().HashCode();
                seed = ((hashCode << 6) + (hashCode >> 2) - 1640531527 + data.GetGlobalID()) ^ hashCode;
            }

            this.m_random.SetIteratedRandomSeed(seed);

            int random = this.m_random.Rand(max);

            this.m_poolSeeds[data.GetName()] = this.m_random.GetIteratedRandomSeed();

            return random;
        }

        public static bool GetEligibleBoxRewards(LogicRandomRewardBoxData boxData, int townHallLevel, int builderHallLevel, LogicBoxContents contents, bool ignoreOwned, LogicLevel level)
        {
            bool hasRewards = false;

            for (int i = 0; i < LogicMath.Max(boxData.GetRewardCount(), boxData.GetRewardBoxCount()); i++)
            {
                if (boxData.GetRequiredTHLevel(i) > townHallLevel + 1)
                {
                    continue;
                }

                LogicRandomRewardBoxData childBoxData = i < boxData.GetRewardBoxCount() ? boxData.GetRewardBox(i) : null;

                if (childBoxData != null)
                {
                    LogicBoxContents childContents = new LogicBoxContents();

                    if (LogicRewardBoxManager.GetEligibleBoxRewards(childBoxData, townHallLevel, builderHallLevel, childContents, ignoreOwned, level))
                    {
                        contents.Add(childBoxData, boxData.GetWeight(i), 1, 1, childContents);
                        hasRewards = true;
                    }

                    continue;
                }

                LogicRandomRewardData rewardData = boxData.GetReward(i);
                int weight = LogicRewardBoxManager.GetRewardWeight(rewardData, boxData.GetWeight(i), level);

                hasRewards |= LogicRewardBoxManager.AddEligibleReward(rewardData, weight, townHallLevel, builderHallLevel, contents, ignoreOwned, level);
            }

            return hasRewards || LogicRewardBoxManager.AddEligibleReward(LogicDataTables.GetRandomRewardByName(boxData.GetFallbackReward(), null), 1, townHallLevel, builderHallLevel,
                                                                         contents, ignoreOwned, level);
        }

        private static int GetRewardWeight(LogicRandomRewardData rewardData, int weight, LogicLevel level)
        {
            LogicRewardBoxManager manager = level?.GetRewardBoxManager();

            return manager != null && manager.m_debugWeight >= 1 && rewardData?.GetName() == manager.m_debugWeightReward ? manager.m_debugWeight : weight;
        }

        private static bool AddEligibleReward(LogicRandomRewardData rewardData, int weight, int townHallLevel, int builderHallLevel, LogicBoxContents contents, bool ignoreOwned, LogicLevel level)
        {
            int rewardLevel = LogicRewardBoxManager.GetRewardLevel(rewardData, townHallLevel, builderHallLevel, ignoreOwned, level);

            if (rewardLevel < 0)
            {
                return false;
            }

            contents.Add(rewardData, weight, rewardData.GetMinAmount(rewardLevel), rewardData.GetMaxAmount(rewardLevel), null);
            return true;
        }

        private static int GetRewardLevel(LogicRandomRewardData rewardData, int townHallLevel, int builderHallLevel, bool ignoreOwned, LogicLevel level)
        {
            LogicData data = rewardData != null ? LogicRewardBoxManager.GetRewardData(rewardData) : null;

            if (data == null || data is LogicEmoteData && (townHallLevel < LogicDataTables.GetGlobals().GetMinTownHallLevelForEmotes() ||
                                                           level != null && !level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("Emotes", true)))
            {
                return -1;
            }

            if (level != null)
            {
                if (!ignoreOwned && LogicRewardBoxManager.IsAlreadyOwned(data, level))
                {
                    return -1;
                }

                if (data == LogicDataTables.GetEventTokenData())
                {
                    LogicCalendarEventProgressTrack calendarEvent = level.GetProgressTrackEventManager().GetActiveEvent();

                    if (calendarEvent == null ||
                        level.GetGameMode().GetCurrentTime() + level.GetLiveGlobalManager().GetEventCurrencyRewardCutoffSeconds() > calendarEvent.GetEndTime())
                    {
                        return -1;
                    }
                }
            }

            int rewardLevel = -1;
            int highestRequiredLevel = 0;

            for (int i = 0; i < rewardData.GetLevelCount(); i++)
            {
                int requiredLevel = LogicMath.Max(rewardData.GetRequiredTownHallLevel(i), rewardData.GetRequiredBuilderHallLevel(i));

                if (rewardData.GetRequiredTownHallLevel(i) <= townHallLevel + 1 && rewardData.GetRequiredBuilderHallLevel(i) <= builderHallLevel + 1 &&
                    requiredLevel > highestRequiredLevel)
                {
                    highestRequiredLevel = requiredLevel;
                    rewardLevel = i;
                }
            }

            return rewardLevel;
        }

        private static bool IsAlreadyOwned(LogicData data, LogicLevel level)
        {
            switch (data)
            {
                case LogicDecoData decoData:
                    return level.GetPurchasedBuildingCountPerData(decoData, decoData.GetVillageType()) >= decoData.GetMaxCount();
                case LogicSkinData skinData:
                    return level.HasSkin(skinData);
                case LogicVillageBackgroundData backgroundData:
                    return level.HasVillageBackground(backgroundData, false);
                case LogicBuildingPartData buildingPartData:
                    return level.GetPlayerAvatar().IsBuildingPartOwned(buildingPartData);
                case LogicCharacterItemData characterItemData:
                    return level.GetPlayerAvatar().IsCharacterItemClaimed(characterItemData);
                case LogicConsumableData consumableData:
                    return consumableData.GetUniqueInStorage() &&
                           (level.GetIntermediateStorageManager().HasItemInStorage(consumableData) || level.GetConsumableManager().HasConsumable(consumableData));
                case LogicEmoteData emoteData:
                    return level.GetEmoteManager().HasEmote(emoteData);
                default:
                    return false;
            }
        }

        private static LogicData GetRewardData(LogicRandomRewardData rewardData)
        {
            return rewardData.GetRewardType() < 0 ? null : LogicDataTables.GetTable((LogicDataType) rewardData.GetRewardType()).GetDataByName(rewardData.GetRewardId(), null);
        }

        private LogicRewardBoxInfo GetRewardRecursive(LogicRandomRewardBoxData boxData, LogicBoxContents contents, LogicClientAvatar avatar)
        {
            int index = contents.GetIndexByWeight(this.GetRandomForId(boxData, avatar, contents.GetTotalWeight()));

            if (index == -1)
            {
                return null;
            }

            if (contents.GetBox(index) != null)
            {
                return this.GetRewardRecursive((LogicRandomRewardBoxData) contents.GetData(index), contents.GetBox(index), avatar);
            }

            LogicRandomRewardData rewardData = (LogicRandomRewardData) contents.GetData(index);

            int amount = contents.GetMinAmount(index) + this.GetRandomForId(rewardData, avatar, contents.GetMaxAmount(index) - contents.GetMinAmount(index) + 1);
            int unit = 1;

            while (amount / unit >= 1000)
            {
                unit *= 10;
            }

            LogicData data = LogicRewardBoxManager.GetRewardData(rewardData);

            if (data == null)
            {
                Debugger.Warning("LogicRewardBoxManager::getReward - reward data not found for id " + rewardData.GetRewardId());
            }

            return new LogicRewardBoxInfo(data != null ? new LogicDataSlot(data, amount / unit * unit) : null, rewardData.GetIconSWF(), rewardData.GetIconExportName());
        }

        private LogicRewardBoxInfo GetRandomRewardsFromBox(LogicRandomRewardBoxData boxData, LogicClientAvatar avatar, bool ignoreOwned)
        {
            LogicVillageObject shipyard = this.m_level.GetGameObjectManagerAt(1).GetShipyard();
            LogicBoxContents contents = new LogicBoxContents();

            int townHallLevel = this.m_level.GetTownHallLevel(0);
            int builderHallLevel = shipyard != null && townHallLevel >= shipyard.GetRequiredTownHallLevelForUpgrade() ? this.m_level.GetTownHallLevel(1) : -1;

            LogicRewardBoxManager.GetEligibleBoxRewards(boxData, townHallLevel, builderHallLevel, contents, ignoreOwned, this.m_level);

            return this.GetRewardRecursive(boxData, contents, avatar);
        }

        public LogicRewardBoxInfo OpenBox(int index, LogicClientAvatar avatar)
        {
            if (index < 0 || index >= this.m_unopenedBoxes.Size())
            {
                Debugger.Warning("LogicRewardBoxManager::openBox - invalid box index");
                return null;
            }

            LogicRewardBox box = this.m_unopenedBoxes[index];
            LogicRewardBoxInfo info = this.GetRandomRewardsFromBox(box.GetBox(), avatar, false);

            if (info == null)
            {
                Debugger.Warning("Unable to get reward from box! Player loses a reward box!");
                this.m_unopenedBoxes.Remove(index);
                return null;
            }

            info.SetRarity(box.GetBox().GetBoxRarity());
            info.SetInitialRarity(box.GetInitialRarity());
            info.SetSourceBox(box.GetBox());

            LogicIntermediateStorageManager intermediateStorageManager = this.m_level.GetIntermediateStorageManager();
            LogicDataSlot reward = info.GetReward();
            if (box.GetOverrideAmount() > 0)
                reward.SetCount(box.GetOverrideAmount());

            int expirationTimestamp = this.m_level.GetGameMode().GetCurrentTime() + 86400;

            if (reward.GetData().GetDataType() == LogicDataType.CONSUMABLE)
            {
                intermediateStorageManager.AddToIntermediateStorage(reward.GetData(), reward.GetCount(), expirationTimestamp, 14);
                info.SetDeliverStatus(LogicRewardBoxInfo.DELIVER_STATUS_CONSUMABLE);
            }
            else
            {
                info.SetDeliverStatus(intermediateStorageManager.DeliverReward(reward, this.m_level.GetPlayerAvatar(), this.m_level, 22, 14, expirationTimestamp, false));
            }

            this.m_unopenedBoxes.Remove(index);
            this.m_openBoxes.Add(info);

            return info;
        }

        public void BoxOpenSeen(int index)
        {
            if (index < 0 || index >= this.m_openBoxes.Size())
            {
                Debugger.Warning("LogicRewardBoxManager::boxOpenSeen - invalid box index");
                return;
            }

            this.m_openBoxes.Remove(index);
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray unopenedBoxArray = jsonObject.GetJSONArray("m_unopenedBoxes");

            for (int i = 0; unopenedBoxArray != null && i < unopenedBoxArray.Size(); i++)
            {
                LogicRewardBox unopenedBox = null;

                if (unopenedBoxArray.Get(i) is LogicJSONObject unopenedBoxObject)
                {
                    unopenedBox = new LogicRewardBox();
                    unopenedBox.Load(unopenedBoxObject);
                }

                this.m_unopenedBoxes.Add(unopenedBox);
            }

            LogicJSONArray openBoxArray = jsonObject.GetJSONArray("m_openBoxes");

            for (int i = 0; openBoxArray != null && i < openBoxArray.Size(); i++)
            {
                LogicRewardBoxInfo openBox = null;

                if (openBoxArray.Get(i) is LogicJSONObject openBoxObject)
                {
                    openBox = new LogicRewardBoxInfo();
                    openBox.Load(openBoxObject);
                }

                this.m_openBoxes.Add(openBox);
            }

            LogicJSONArray poolSeedArray = jsonObject.GetJSONArray("poolSeeds");

            for (int i = 0; poolSeedArray != null && i < poolSeedArray.Size(); i++)
            {
                LogicJSONObject poolSeedObject = poolSeedArray.GetJSONObject(i);
                this.m_poolSeeds[LogicJSONHelper.GetString(poolSeedObject, "key")] = LogicJSONHelper.GetInt(poolSeedObject, "value");
            }

            LogicJSONObject poolsObject = jsonObject.GetJSONObject("pools");

            for (int i = 0; poolsObject != null && i < poolsObject.GetObjectCount(); i++)
            {
                LogicRewardBoxPool pool = new LogicRewardBoxPool();
                pool.Load(poolsObject.GetJSONObject(poolsObject.GetKey(i)));
                this.m_pools[poolsObject.GetKey(i)] = pool;
            }

            this.m_debugWeightReward = LogicJSONHelper.GetString(jsonObject, "debugWeightReward", string.Empty, false);
            this.m_debugWeight = LogicJSONHelper.GetInt(jsonObject, "debugWeight", 0);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_unopenedBoxes.Size() > 0)
            {
                LogicJSONArray unopenedBoxArray = new LogicJSONArray(this.m_unopenedBoxes.Size());

                for (int i = 0; i < this.m_unopenedBoxes.Size(); i++)
                {
                    unopenedBoxArray.Add(this.m_unopenedBoxes[i] != null ? (LogicJSONNode) this.m_unopenedBoxes[i].Save() : new LogicJSONNull());
                }

                jsonObject.Put("m_unopenedBoxes", unopenedBoxArray);
            }

            if (this.m_openBoxes.Size() > 0)
            {
                LogicJSONArray openBoxArray = new LogicJSONArray(this.m_openBoxes.Size());

                for (int i = 0; i < this.m_openBoxes.Size(); i++)
                {
                    openBoxArray.Add(this.m_openBoxes[i] != null ? (LogicJSONNode) this.m_openBoxes[i].Save() : new LogicJSONNull());
                }

                jsonObject.Put("m_openBoxes", openBoxArray);
            }

            LogicJSONArray poolSeedArray = new LogicJSONArray(this.m_poolSeeds.Count);

            foreach (KeyValuePair<string, int> poolSeed in this.m_poolSeeds.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                LogicJSONObject poolSeedObject = new LogicJSONObject();
                poolSeedObject.Put("key", new LogicJSONString(poolSeed.Key));
                poolSeedObject.Put("value", new LogicJSONNumber(poolSeed.Value));
                poolSeedArray.Add(poolSeedObject);
            }

            jsonObject.Put("poolSeeds", poolSeedArray);

            LogicJSONObject poolsObject = new LogicJSONObject();

            foreach (KeyValuePair<string, LogicRewardBoxPool> pool in this.m_pools.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                poolsObject.Put(pool.Key, pool.Value.Save());
            }

            jsonObject.Put("pools", poolsObject);

            if (this.m_debugWeight >= 1 && this.m_debugWeightReward.Length != 0)
            {
                jsonObject.Put("debugWeightReward", new LogicJSONString(this.m_debugWeightReward));
                jsonObject.Put("debugWeight", new LogicJSONNumber(this.m_debugWeight));
            }

            return jsonObject;
        }
    }
}
