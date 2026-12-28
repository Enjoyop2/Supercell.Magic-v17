namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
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

    /// <summary>v17.360.13 LogicRewardBoxManager: the chests of the player, and what the next ones will be.</summary>
    public class LogicRewardBoxManager
    {
        private readonly LogicArrayList<LogicRewardBox> m_unopenedBoxes = new LogicArrayList<LogicRewardBox>();
        private readonly LogicArrayList<LogicRewardBoxInfo> m_openBoxes = new LogicArrayList<LogicRewardBoxInfo>();

        private readonly Dictionary<string, int> m_poolSeeds = new Dictionary<string, int>();
        private readonly Dictionary<string, LogicRewardBoxPool> m_pools = new Dictionary<string, LogicRewardBoxPool>();

        private readonly LogicRandom m_random = new LogicRandom();
        private readonly LogicLevel m_level;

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

        /// <summary>Gives the boxes that the player found in battles.</summary>
        public void LoadingFinished()
        {
            LogicCalendarEventHiddenTreasure calendarEvent =
                LogicHiddenTreasureEventUtil.GetPlayerActiveHiddenTreasureEvent(this.m_level, this.m_level.GetGameMode().GetCurrentTime());

            this.GivePendingBoxes("PendingRewardBoxCommon", "CommonPool", calendarEvent);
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

        /// <summary>Gives boxes that are drawn from a pool.</summary>
        public void GiveBox(string poolId, int count, int calendarEventId, int calendarEventVariantId, int coi, int source)
        {
            for (int i = 0; i < count; i++)
            {
                LogicRandomRewardBoxData boxData = LogicDataTables.GetRandomRewardBoxByName(this.GetRandomBoxFromPool(poolId, this.m_level.GetPlayerAvatar()), null);
                LogicRandomRewardPoolData poolData = LogicDataTables.GetRandomRewardPoolByName(poolId, null);

                this.m_unopenedBoxes.Add(new LogicRewardBox(boxData, poolData.GetInitialRarity(), calendarEventId, calendarEventVariantId, coi, source));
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

            // Native samples 10,000 times for diagnostics. Both draws advance the saved seeds.
            LogicClientAvatar avatar = this.m_level.GetPlayerAvatar();
            for (int i = 0; i < 10000; i++)
            {
                string boxId = this.GetRandomBoxFromPool(poolId, avatar);
                this.GetRandomRewardsFromBox(LogicDataTables.GetRandomRewardBoxByName(boxId, null), avatar, false);
            }
        }

        public void GiveSpecificBox(string boxId, int count, int calendarEventId, int calendarEventVariantId, int coi, int source)
        {
            for (int i = 0; i < count; i++)
            {
                LogicRandomRewardBoxData boxData = LogicDataTables.GetRandomRewardBoxByName(boxId, null);
                this.m_unopenedBoxes.Add(new LogicRewardBox(boxData, boxData.GetBoxRarity(), calendarEventId, calendarEventVariantId, coi, source));
            }
        }

        /// <summary>Every box of a pool comes as often as the table says before the pool starts again.</summary>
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
                pool.GetBoxes()[poolData.GetBox(i).GetName()] = poolData.GetAmount(i);
            }
        }

        private string GetRandomBoxFromPool(string poolId, LogicClientAvatar avatar)
        {
            this.FillPool(poolId);

            Dictionary<string, int> boxes = this.m_pools[poolId].GetBoxes();
            List<string> boxIds = new List<string>(boxes.Keys);

            boxIds.Sort(string.CompareOrdinal);

            int totalAmount = 0;

            for (int i = 0; i < boxIds.Count; i++)
            {
                totalAmount += boxes[boxIds[i]];
            }

            int random = this.GetRandomForId(LogicDataTables.GetRandomRewardPoolByName(poolId, null), avatar, totalAmount);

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

        /// <summary>Every table row has its own random numbers, so the client and the server draw the same ones in any order.</summary>
        private int GetRandomForId(LogicData data, LogicClientAvatar avatar, int max)
        {
            if (!this.m_poolSeeds.TryGetValue(data.GetName(), out int seed))
            {
                uint hashCode = (uint) avatar.GetId().HashCode();
                seed = (int) (((hashCode << 6) + (hashCode >> 2) - 1640531527 + (uint) data.GetGlobalID()) ^ hashCode);
            }

            this.m_random.SetIteratedRandomSeed(seed);

            int random = this.m_random.Rand(max);

            this.m_poolSeeds[data.GetName()] = this.m_random.GetIteratedRandomSeed();

            return random;
        }

        /// <summary>Collects what a box can give at a town hall level. A box inside of the box counts only when it can give something.</summary>
        public static bool GetEligibleBoxRewards(LogicRandomRewardBoxData boxData, int townHallLevel, int builderHallLevel, LogicBoxContents contents, bool ignoreOwned, LogicLevel level)
        {
            bool hasRewards = false;

            for (int i = 0; i < LogicMath.Max(boxData.GetRewardCount(), boxData.GetRewardBoxCount()); i++)
            {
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

                if (!ignoreOwned && level != null && LogicRewardBoxManager.IsAlreadyOwned(rewardData, level))
                {
                    continue;
                }

                int rewardLevel = -1;
                int highestRequiredLevel = 0;

                for (int j = 0; j < rewardData.GetLevelCount(); j++)
                {
                    int requiredLevel = LogicMath.Max(rewardData.GetRequiredTownHallLevel(j), rewardData.GetRequiredBuilderHallLevel(j));

                    if (rewardData.GetRequiredTownHallLevel(j) <= townHallLevel + 1 && rewardData.GetRequiredBuilderHallLevel(j) <= builderHallLevel + 1 &&
                        requiredLevel > highestRequiredLevel)
                    {
                        highestRequiredLevel = requiredLevel;
                        rewardLevel = j;
                    }
                }

                if (rewardLevel >= 0)
                {
                    contents.Add(rewardData, boxData.GetWeight(i), rewardData.GetMinAmount(rewardLevel), rewardData.GetMaxAmount(rewardLevel), null);
                    hasRewards = true;
                }
            }

            return hasRewards;
        }

        private static bool IsAlreadyOwned(LogicRandomRewardData rewardData, LogicLevel level)
        {
            switch ((LogicDataType) rewardData.GetRewardType())
            {
                case LogicDataType.DECO:
                {
                    LogicDecoData decoData = (LogicDecoData) LogicRewardBoxManager.GetRewardData(rewardData);
                    return level.GetPurchasedBuildingCountPerData(decoData, decoData.GetVillageType()) >= decoData.GetMaxCount();
                }

                case LogicDataType.SKIN:
                    return level.HasSkin((LogicSkinData) LogicRewardBoxManager.GetRewardData(rewardData));
                case LogicDataType.VILLAGE_BACKGROUND:
                    return level.HasVillageBackground((LogicVillageBackgroundData) LogicRewardBoxManager.GetRewardData(rewardData), false);
                case LogicDataType.BUILDING_PART:
                    return level.GetPlayerAvatar().IsBuildingPartOwned((LogicBuildingPartData) LogicRewardBoxManager.GetRewardData(rewardData));
                case LogicDataType.CHARACTER_ITEM:
                    return level.GetPlayerAvatar().IsCharacterItemClaimed((LogicCharacterItemData) LogicRewardBoxManager.GetRewardData(rewardData));
                default:
                    return false;
            }
        }

        private static LogicData GetRewardData(LogicRandomRewardData rewardData)
        {
            return LogicDataTables.GetTable((LogicDataType) rewardData.GetRewardType()).GetDataByName(rewardData.GetRewardId(), null);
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

        /// <returns>Null when the box has nothing for the player. The box stays then.</returns>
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
                return null;
            }

            info.SetRarity(box.GetBox().GetBoxRarity());
            info.SetInitialRarity(box.GetInitialRarity());

            LogicIntermediateStorageManager intermediateStorageManager = this.m_level.GetIntermediateStorageManager();
            LogicDataSlot reward = info.GetReward();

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

            foreach (KeyValuePair<string, int> poolSeed in this.m_poolSeeds)
            {
                LogicJSONObject poolSeedObject = new LogicJSONObject();
                poolSeedObject.Put("key", new LogicJSONString(poolSeed.Key));
                poolSeedObject.Put("value", new LogicJSONNumber(poolSeed.Value));
                poolSeedArray.Add(poolSeedObject);
            }

            jsonObject.Put("poolSeeds", poolSeedArray);

            LogicJSONObject poolsObject = new LogicJSONObject();

            foreach (KeyValuePair<string, LogicRewardBoxPool> pool in this.m_pools)
            {
                poolsObject.Put(pool.Key, pool.Value.Save());
            }

            jsonObject.Put("pools", poolsObject);

            return jsonObject;
        }
    }
}
