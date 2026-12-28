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

    /// <summary>v17.360.13 LogicIntermediateStorageManager: the rewards that did not fit and wait for the player.</summary>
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

        /// <summary>Stores every piece on its own. The rewards that expire first come first.</summary>
        public void AddToIntermediateStorage(LogicData data, int count, int expirationTimestamp, int source)
        {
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

        /// <summary>Gives a reward to the player. What does not fit goes to the intermediate storage.</summary>
        /// <returns>How it was given, see the delivery status in <see cref="LogicRewardBoxInfo" />.</returns>
        public int DeliverReward(LogicDataSlot reward, LogicClientAvatar avatar, LogicLevel level, int diamondReason, int source, int expirationTimestamp, bool ignoreCap)
        {
            LogicData data = reward.GetData();
            int count = reward.GetCount();

            switch (data.GetDataType())
            {
                case LogicDataType.RESOURCE:
                {
                    LogicResourceData resourceData = (LogicResourceData) data;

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

                default:
                    Debugger.Warning(string.Format("LogicRewardBoxManager::deliverReward unhandled reward type {0}", (int) data.GetDataType()));
                    return LogicRewardBoxInfo.DELIVER_STATUS_DELIVERED;
            }
        }

        /// <param name="ignoreCap">Gives a magic item also when the player has the most of it.</param>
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

        /// <summary>Fills up the magic items of the player after some were used.</summary>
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

        /// <summary>Takes away the rewards that expired. A magic item turns into gems.</summary>
        public void Tick()
        {
            for (int i = this.m_intermediateStorage.Size() - 1; i >= 0; i--)
            {
                LogicIntermediateStorageItem item = this.m_intermediateStorage[i];

                if (item != null && item.GetExpirationTimestamp() <= this.m_level.GetGameMode().GetCurrentTime())
                {
                    this.m_intermediateStorage.Remove(i);

                    if (item.GetReward()?.GetData() is LogicBoosterData boosterData)
                    {
                        this.m_level.GetPlayerAvatar().AddFreeDiamonds(boosterData.GetDiamondValue(), 11);
                    }
                }
            }
        }
    }
}
