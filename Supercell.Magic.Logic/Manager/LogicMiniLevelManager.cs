namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicMiniLevelManager
    {
        private LogicLevel m_level;

        private int m_miniLevelCount;
        private int m_loadedMiniLevelCount;
        private int m_prestigeEarned;
        private bool m_hasEverSeenInfoScreens;

        private LogicArrayList<LogicData> m_removedBuildingData;
        private LogicArrayList<LogicData> m_refundResourceData;
        private LogicArrayList<int> m_refundAmount;
        private LogicArrayList<LogicMiniLevelUpgradeEntry> m_upgradeEntries;

        public LogicMiniLevelManager(LogicLevel level)
        {
            this.m_level = level;
            this.m_removedBuildingData = new LogicArrayList<LogicData>();
            this.m_refundResourceData = new LogicArrayList<LogicData>();
            this.m_refundAmount = new LogicArrayList<int>();
            this.m_upgradeEntries = new LogicArrayList<LogicMiniLevelUpgradeEntry>();
        }

        public void Destruct()
        {
            this.m_removedBuildingData = null;
            this.m_refundResourceData = null;
            this.m_refundAmount = null;
            this.m_upgradeEntries = null;
            this.m_level = null;
        }

        public int GetMiniLevelCount()
        {
            return this.m_miniLevelCount;
        }

        public void MiniLevelAdded()
        {
            this.m_miniLevelCount += 1;
            this.AwardPrestige();
        }

        public void AddLoadedMiniLevels(int count)
        {
            this.m_loadedMiniLevelCount += count;
        }

        public void MiniLevelsRemoved(LogicBuilding building)
        {
            if (this.m_removedBuildingData.IndexOf(building.GetBuildingData()) == -1)
            {
                this.m_removedBuildingData.Add(building.GetBuildingData());
            }

            LogicMiniLevelUpgradeEntry entry = this.RemoveUpgradeEntry(building);

            if (entry != null && entry.GetResourceData() != null && entry.GetCost() > 0)
            {
                this.AddRefundData(entry.GetResourceData(), entry.GetCost());
            }
        }

        public int GetRemovedBuildingCount()
        {
            return this.m_removedBuildingData.Size();
        }

        public LogicArrayList<LogicData> GetRefundResourceData()
        {
            return this.m_refundResourceData;
        }

        public LogicArrayList<int> GetRefundAmount()
        {
            return this.m_refundAmount;
        }

        public void RemovedLevelsAcknowledged()
        {
            this.m_removedBuildingData.Clear();
            this.m_refundResourceData.Clear();
            this.m_refundAmount.Clear();
        }

        public bool HasEverSeenInfoScreens()
        {
            return this.m_hasEverSeenInfoScreens;
        }

        public void SetHasEverSeenInfoScreens(bool value)
        {
            this.m_hasEverSeenInfoScreens = value;
        }

        public void UpgradeStarted(LogicBuilding building, LogicResourceData resourceData, int cost)
        {
            this.m_upgradeEntries.Add(new LogicMiniLevelUpgradeEntry(building.GetGlobalID(), resourceData, cost));
        }

        public void UpgradeCompleted(LogicBuilding building)
        {
            this.RemoveUpgradeEntry(building);
        }

        public void UpgradeCanceled(LogicBuilding building, int refundPercentage)
        {
            LogicMiniLevelUpgradeEntry entry = this.RemoveUpgradeEntry(building);

            if (entry != null && entry.GetResourceData() != null)
            {
                this.m_level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, entry.GetResourceData(), LogicMath.Max(entry.GetCost() * refundPercentage / 100, 0));
            }
        }

        private LogicMiniLevelUpgradeEntry RemoveUpgradeEntry(LogicBuilding building)
        {
            for (int i = 0; i < this.m_upgradeEntries.Size(); i++)
            {
                LogicMiniLevelUpgradeEntry entry = this.m_upgradeEntries[i];

                if (entry != null && entry.GetGameObjectId() == building.GetGlobalID())
                {
                    this.m_upgradeEntries.Remove(i);
                    return entry;
                }
            }

            return null;
        }

        private void AddRefundData(LogicResourceData data, int amount)
        {
            int index = this.m_refundResourceData.IndexOf(data);

            if (index == -1)
            {
                this.m_refundResourceData.Add(data);
                this.m_refundAmount.Add(amount);
            }
            else
            {
                this.m_refundAmount[index] += amount;
            }
        }

        public void LoadingFinished()
        {
            this.m_miniLevelCount = LogicMath.Max(this.m_miniLevelCount, this.m_loadedMiniLevelCount);
            this.m_loadedMiniLevelCount = 0;
            this.AwardPrestige();
        }

        // The v17 tables have no Sparky Stones.
        public void AwardPrestige()
        {
            if (this.m_level.GetState() == 1 && this.m_miniLevelCount > this.m_prestigeEarned && LogicDataTables.GetSparkyStoneData() != null)
            {
                this.m_level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, LogicDataTables.GetSparkyStoneData(),
                    LogicDataTables.GetGlobals().GetSuperchargeUpgradeReward() * (this.m_miniLevelCount - this.m_prestigeEarned));
                this.m_prestigeEarned = this.m_miniLevelCount;
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("cnt", new LogicJSONNumber(this.m_miniLevelCount));
            jsonObject.Put("m_hasEverSeenInfoScreens", new LogicJSONBoolean(this.m_hasEverSeenInfoScreens));

            if (this.m_removedBuildingData.Size() > 0)
            {
                jsonObject.Put("bld", LogicJSONHelper.CreateJSONArray(this.m_removedBuildingData));
            }

            if (this.m_refundResourceData.Size() > 0)
            {
                jsonObject.Put("res", LogicJSONHelper.CreateJSONArray(this.m_refundResourceData));
            }

            if (this.m_refundAmount.Size() > 0)
            {
                jsonObject.Put("amount", LogicJSONHelper.CreateJSONArray(this.m_refundAmount));
            }

            if (this.m_upgradeEntries.Size() > 0)
            {
                LogicJSONArray upgradeArray = new LogicJSONArray(this.m_upgradeEntries.Size());

                for (int i = 0; i < this.m_upgradeEntries.Size(); i++)
                {
                    upgradeArray.Add((LogicJSONNode) this.m_upgradeEntries[i]?.Save() ?? new LogicJSONNull());
                }

                jsonObject.Put("upg", upgradeArray);
            }

            jsonObject.Put("prestigeEarned", new LogicJSONNumber(this.m_prestigeEarned));

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_miniLevelCount = LogicJSONHelper.GetInt(jsonObject, "cnt", 0);
            this.m_hasEverSeenInfoScreens = LogicJSONHelper.GetBool(jsonObject, "m_hasEverSeenInfoScreens");

            LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("bld"), this.m_removedBuildingData, LogicDataType.BUILDING);
            LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("res"), this.m_refundResourceData, LogicDataType.RESOURCE);

            this.m_refundAmount.Clear();
            this.m_upgradeEntries.Clear();

            LogicJSONArray amountArray = jsonObject.GetJSONArray("amount");

            for (int i = 0; amountArray != null && i < amountArray.Size(); i++)
            {
                this.m_refundAmount.Add(amountArray.GetJSONNumber(i)?.GetIntValue() ?? 0);
            }

            LogicJSONArray upgradeArray = jsonObject.GetJSONArray("upg");

            for (int i = 0; upgradeArray != null && i < upgradeArray.Size(); i++)
            {
                LogicMiniLevelUpgradeEntry entry = null;

                if (upgradeArray.Get(i) is LogicJSONObject entryObject)
                {
                    entry = new LogicMiniLevelUpgradeEntry();
                    entry.Load(entryObject);
                }

                this.m_upgradeEntries.Add(entry);
            }

            this.m_prestigeEarned = LogicJSONHelper.GetInt(jsonObject, "prestigeEarned", 0);
        }
    }
}
