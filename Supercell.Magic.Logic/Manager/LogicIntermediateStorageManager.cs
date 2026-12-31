namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicIntermediateStorageManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicIntermediateStorageItem> m_intermediateStorage = new LogicArrayList<LogicIntermediateStorageItem>();

        public LogicIntermediateStorageManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray itemArray = jsonObject.GetJSONArray("m_intermediateStorage");

            for (int i = 0; itemArray != null && i < itemArray.Size(); i++)
            {
                LogicIntermediateStorageItem item = null;

                if (itemArray.Get(i) is LogicJSONObject itemObject)
                {
                    item = new LogicIntermediateStorageItem();
                    item.Load(itemObject);
                }

                this.m_intermediateStorage.Add(item);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_intermediateStorage.Size() > 0)
            {
                LogicJSONArray itemArray = new LogicJSONArray(this.m_intermediateStorage.Size());

                for (int i = 0; i < this.m_intermediateStorage.Size(); i++)
                {
                    itemArray.Add(this.m_intermediateStorage[i] != null ? (LogicJSONNode) this.m_intermediateStorage[i].Save() : new LogicJSONNull());
                }

                jsonObject.Put("m_intermediateStorage", itemArray);
            }

            return jsonObject;
        }

        public int GetItemCount()
        {
            return this.m_intermediateStorage.Size();
        }

        public LogicIntermediateStorageItem GetItem(int index)
        {
            return this.m_intermediateStorage[index];
        }

        public bool HasItemInStorage(LogicData data)
        {
            for (int i = this.m_intermediateStorage.Size() - 1; i >= 0; i--)
            {
                if (this.m_intermediateStorage[i].GetReward().GetData() == data)
                {
                    return true;
                }
            }

            return false;
        }

        public void AddToIntermediateStorage(LogicData data, int count, int expirationTimestamp, int source)
        {
            if (data is LogicConsumableData consumableData)
            {
                if (consumableData.IsTicket())
                {
                    for (int i = 0; i < count; i++)
                    {
                        this.m_level.GetConsumableManager().AddConsumable(consumableData);
                    }

                    return;
                }

                if (consumableData.GetActivationExpirySeconds() > 0)
                {
                    expirationTimestamp = consumableData.GetActivationExpirySeconds() + this.m_level.GetGameMode().GetCurrentTime();
                }
            }

            int index = 0;

            while (index < this.m_intermediateStorage.Size() && this.m_intermediateStorage[index].GetExpirationTimestamp() < expirationTimestamp)
            {
                index += 1;
            }

            for (int i = 0; i < count; i++)
            {
                this.m_intermediateStorage.Add(index, new LogicIntermediateStorageItem(expirationTimestamp, new LogicDataSlot(data, 1)));
            }
        }

        public int DeliverReward(LogicDataSlot reward, LogicClientAvatar avatar, LogicLevel level, int diamondReason, int source, int expirationTimestamp, bool ignoreCap)
        {
            LogicData data = reward.GetData();
            int count = reward.GetCount();

            switch (data.GetDataType())
            {
                case LogicDataType.RESOURCE:
                {
                    LogicResourceData resourceData = (LogicResourceData) data;

                    if (resourceData.IsUncapped())
                    {
                        int receivedCount = avatar.CommodityCountChangeHelper(0, resourceData, count, true);

                        if (receivedCount < 1)
                        {
                            return LogicRewardBoxInfo.DELIVER_STATUS_STORAGE_FULL;
                        }

                        return receivedCount >= count ? LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED : LogicRewardBoxInfo.DELIVER_STATUS_UNCAPPED_PARTIAL;
                    }

                    int resourceCount = avatar.GetResourceCount(resourceData);
                    int resourceCap = avatar.GetResourceCap(resourceData);

                    if (resourceCount > resourceCap)
                    {
                        return LogicRewardBoxInfo.DELIVER_STATUS_STORAGE_FULL;
                    }

                    int status = count + resourceCount <= resourceCap ? LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED : LogicRewardBoxInfo.DELIVER_STATUS_PARTIAL;

                    if (resourceData == LogicDataTables.GetDiamondsData())
                    {
                        avatar.AddFreeDiamonds(count, diamondReason);
                    }
                    else if (resourceData == LogicDataTables.GetCapitalResourceData())
                    {
                        avatar.AddCapitalResource(count);
                    }
                    else
                    {
                        avatar.CommodityCountChangeHelper(0, resourceData, count, true);
                    }

                    return status;
                }

                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.SUPER_LICENCE:
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                case LogicDataType.DECO:
                {
                    if (level != null)
                    {
                        LogicDecoData decoData = (LogicDecoData) data;
                        int decoCount = LogicMath.Min(count, decoData.GetMaxCount() - level.GetPurchasedDecoCountPerData(decoData, decoData.GetVillageType()));

                        for (int i = 0; i < decoCount; i++)
                        {
                            level.AddUnplacedBuilding(new LogicDataSlot(decoData, 0));
                        }
                    }

                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;
                }

                case LogicDataType.VARIABLE:
                    avatar.SetVariable((LogicVariableData) data, count);
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                case LogicDataType.BOOSTER:
                case LogicDataType.CHARACTER_ITEM:
                {
                    int addedCount = avatar.CommodityCountChangeHelper(0, data, count, ignoreCap);

                    if (count > addedCount)
                    {
                        this.AddToIntermediateStorage(data, count - addedCount, expirationTimestamp, source);
                        return LogicRewardBoxInfo.DELIVER_STATUS_INTERMEDIATE_STORAGE;
                    }

                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;
                }

                case LogicDataType.SKIN:
                    if (avatar != null)
                    {
                        level.AddSkin((LogicSkinData) data);
                    }

                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                case LogicDataType.VILLAGE_BACKGROUND:
                    level?.AddVillageBackground((LogicVillageBackgroundData) data);
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                case LogicDataType.BUILDING_PART:
                    avatar.SetBuildingPartOwned((LogicBuildingPartData) data, true);
                    avatar.GetChangeListener()?.CommodityCountChanged(0, data, 1);
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                case LogicDataType.CONSUMABLE:
                    level?.GetConsumableManager().AddConsumable((LogicConsumableData) data);
                    return LogicRewardBoxInfo.DELIVER_STATUS_CONSUMABLE;

                case LogicDataType.COLLECTION_ITEM:
                    level?.GetCollectionItemManager().AddItem((LogicCollectionItemData) data, 2, count);
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                case LogicDataType.EMOTE:
                    level?.GetEmoteManager().AddEmote((LogicEmoteData) data, 1, null, 0);
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;

                default:
                    Debugger.Warning(string.Format("LogicRewardBoxManager::deliverReward unhandled reward type {0}", (int) data.GetDataType()));
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;
            }
        }

        public void ClaimRewardFromIntermediateStorage(int index, bool ignoreCap)
        {
            if (index < 0 || index >= this.m_intermediateStorage.Size())
            {
                return;
            }

            LogicIntermediateStorageItem item = this.m_intermediateStorage[index];

            this.m_intermediateStorage.Remove(index);

            if (this.m_level.GetGameMode().GetCurrentTime() < item.GetExpirationTimestamp())
            {
                this.DeliverReward(item.GetReward(), this.m_level.GetPlayerAvatar(), this.m_level, 22, 14, item.GetExpirationTimestamp(), ignoreCap);
            }
        }

        public int RemoveFromIntermediateStorage(LogicConsumableData data, int count)
        {
            int removed = 0;
            for (int i = this.m_intermediateStorage.Size() - 1; i >= 0 && removed < count; i--)
            {
                if (this.m_intermediateStorage[i]?.GetReward()?.GetData() != data)
                    continue;

                this.m_intermediateStorage.Remove(i);
                this.m_level.GetGameListener().IntermediateStorageItemRemoved(i);
                removed++;
            }
            if (removed > 0)
                this.m_level.GetGameListener().ConsumablesChanged();
            return removed;
        }

        public int HalveActivationExpiry(LogicConsumableData data, out int secondsRemaining)
        {
            int now = this.m_level.GetGameMode().GetCurrentTime();
            int changed = 0;
            secondsRemaining = int.MaxValue;
            for (int i = 0; i < this.m_intermediateStorage.Size(); i++)
            {
                LogicIntermediateStorageItem item = this.m_intermediateStorage[i];
                if (item?.GetReward()?.GetData() != data)
                    continue;

                int seconds = item.GetExpirationTimestamp() - now;
                if (seconds > 0)
                {
                    seconds /= 2;
                    item.SetExpirationTimestamp(now + seconds);
                    changed++;
                }
                secondsRemaining = LogicMath.Min(secondsRemaining, LogicMath.Max(0, seconds));
            }
            if (changed > 0)
                this.m_level.GetGameListener().ConsumablesChanged();
            return changed;
        }

        public void UseFromIntermediateStorage(LogicData data, int count, bool ignoreCap)
        {
            int claimedCount = 0;

            for (int i = 0; i < this.m_intermediateStorage.Size(); i++)
            {
                LogicDataSlot reward = this.m_intermediateStorage[i].GetReward();

                if (reward.GetData() == data)
                {
                    claimedCount += reward.GetCount();
                    this.ClaimRewardFromIntermediateStorage(i, ignoreCap);

                    if (claimedCount >= count)
                    {
                        return;
                    }

                    i -= 1;
                }
            }
        }

        // Seconds until the next stored treat starts, or -1.
        public int GetMaxFastForwardTime(int timestamp)
        {
            int limit = -1;

            if (this.m_level.GetState() != 1)
                return limit;

            for (int i = 0; i < this.m_intermediateStorage.Size(); i++)
            {
                LogicIntermediateStorageItem item = this.m_intermediateStorage[i];

                if (item?.GetReward()?.GetData() is LogicConsumableData)
                {
                    int seconds = LogicMath.Max(1, item.GetExpirationTimestamp() - timestamp);
                    limit = limit < 0 ? seconds : LogicMath.Min(limit, seconds);
                }
            }

            return limit;
        }

        // Uses the expired consumables. The other items wait for the next tick.
        public void FastForwardTime(int timestamp)
        {
            if (this.m_level.GetState() != 1)
                return;

            int initialCount = this.m_intermediateStorage.Size();
            for (int i = initialCount - 1; i >= 0; i--)
            {
                LogicIntermediateStorageItem item = this.m_intermediateStorage[i];

                if (item != null && item.GetExpirationTimestamp() <= timestamp && item.GetReward()?.GetData() is LogicConsumableData consumableData)
                {
                    this.m_intermediateStorage.Remove(i);
                    this.m_level.GetGameListener()?.IntermediateStorageItemRemoved(i);
                    this.m_level.GetConsumableManager().AddConsumable(consumableData);
                }
            }

            if (initialCount != this.m_intermediateStorage.Size())
                this.m_level.GetGameListener()?.ConsumablesChanged();
        }

        public void Tick()
        {
            if (this.m_level.GetState() != 1)
                return;

            int initialCount = this.m_intermediateStorage.Size();
            for (int i = initialCount - 1; i >= 0; i--)
            {
                LogicIntermediateStorageItem item = this.m_intermediateStorage[i];

                if (item != null && item.GetExpirationTimestamp() <= this.m_level.GetGameMode().GetCurrentTime())
                {
                    this.m_intermediateStorage.Remove(i);
                    this.m_level.GetGameListener()?.IntermediateStorageItemRemoved(i);

                    var reward = item.GetReward();
                    var data = reward?.GetData();
                    if (data == null)
                        continue;

                    var avatar = this.m_level.GetPlayerAvatar();
                    if (data is LogicConsumableData)
                    {
                        this.DeliverReward(reward, avatar, this.m_level, 22, 14, item.GetExpirationTimestamp(), false);
                        continue;
                    }

                    int remaining = 0;
                    for (int j = 0; j < this.m_intermediateStorage.Size(); j++)
                        if (this.m_intermediateStorage[j]?.GetReward()?.GetData()?.GetGlobalID() == data.GetGlobalID())
                            remaining++;

                    if (data is LogicBoosterData booster)
                        avatar.AddFreeDiamonds(booster.GetDiamondValue(), 11, booster);
                    avatar.GetChangeListener()?.BoosterUsed(data, 15, 0, 0, 1, remaining, 0);
                }
            }

            if (initialCount != this.m_intermediateStorage.Size())
                this.m_level.GetGameListener()?.ConsumablesChanged();
        }
    }
}
