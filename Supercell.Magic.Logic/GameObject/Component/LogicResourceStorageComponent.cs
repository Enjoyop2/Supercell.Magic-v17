namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicResourceStorageComponent : LogicComponent
    {
        protected LogicArrayList<int> m_resourceCount;
        protected LogicArrayList<int> m_maxResourceCount;
        protected LogicArrayList<int> m_maxPercentageResourceCount;
        protected LogicArrayList<int> m_stealableResourceCount;

        public LogicResourceStorageComponent(LogicGameObject gameObject) : base(gameObject)
        {
            int resourceCount = LogicDataTables.GetTable(LogicDataType.RESOURCE).GetItemCount();

            this.m_maxResourceCount = new LogicArrayList<int>(resourceCount);
            this.m_stealableResourceCount = new LogicArrayList<int>(resourceCount);
            this.m_resourceCount = new LogicArrayList<int>(resourceCount);
            this.m_maxPercentageResourceCount = new LogicArrayList<int>(resourceCount);

            for (int i = 0; i < resourceCount; i++)
            {
                this.m_resourceCount.Add(0);
                this.m_maxResourceCount.Add(0);
                this.m_stealableResourceCount.Add(0);
                this.m_maxPercentageResourceCount.Add(100);
            }
        }

        public LogicResourceData GetStoredResource()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);
            LogicResourceData storedResource = null;

            int count = 0;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                if (this.GetMax(i) >= 1)
                {
                    storedResource = (LogicResourceData) table.GetItemAt(i);
                    count += 1;
                }
            }

            return count == 1 ? storedResource : null;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_maxResourceCount = null;
            this.m_stealableResourceCount = null;
            this.m_resourceCount = null;
            this.m_maxPercentageResourceCount = null;
        }

        public int GetStealableResourceCount(int idx)
        {
            return LogicMath.Min(this.m_resourceCount[idx], this.m_stealableResourceCount[idx]);
        }

        public virtual void ResourcesStolen(int damage, int hp, int lootIncreasePercentage)
        {
            if (damage > 0 && hp > 0)
            {
                LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

                for (int i = 0; i < this.m_stealableResourceCount.Size(); i++)
                {
                    LogicResourceData data = (LogicResourceData) table.GetItemAt(i);

                    int stealableResource = this.GetStealableResourceCount(i);

                    if (damage < hp)
                    {
                        stealableResource = damage * stealableResource / hp;
                    }

                    if (stealableResource > 0)
                    {
                        int extraResource = stealableResource * lootIncreasePercentage / 100;

                        this.m_parent.GetLevel().GetBattleLog().IncreaseStolenResourceCount(data, stealableResource, extraResource);
                        this.m_resourceCount[i] -= stealableResource;

                        LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
                        LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();

                        if (data.IsRemovedFromHomeOwnerWhenLooted())
                        {
                            homeOwnerAvatar.CommodityCountChangeHelper(0, data, -stealableResource);
                        }

                        int receivedResource = visitorAvatar.CommodityCountChangeHelper(0, data, extraResource + stealableResource);

                        LogicResourceData bankedResourceData = data.GetBankedResourceData();

                        if (bankedResourceData != null)
                        {
                            visitorAvatar.CommodityCountChangeHelper(0, bankedResourceData, visitorAvatar.GetVariableByName("PassPerkSavingsMultiplier") * receivedResource);
                        }

                        if (homeOwnerAvatar.IsNpcAvatar())
                        {
                            LogicNpcData npcData = ((LogicNpcAvatar) homeOwnerAvatar).GetNpcData();
                            if (npcData is LogicCalendarEventNpcData challenge)
                                npcData = challenge.GetEventSlot();

                            if (data == LogicDataTables.GetGoldData())
                            {
                                visitorAvatar.CommodityCountChangeHelper(1, npcData, stealableResource);
                            }
                            else if (data == LogicDataTables.GetElixirData())
                            {
                                visitorAvatar.CommodityCountChangeHelper(2, npcData, stealableResource);
                            }
                            else if (data == LogicDataTables.GetDarkElixirData())
                            {
                                visitorAvatar.CommodityCountChangeHelper(3, npcData, stealableResource);
                            }
                        }

                        this.m_stealableResourceCount[i] = LogicMath.Max(this.m_stealableResourceCount[i] - stealableResource, 0);
                        this.m_parent.GetListener().RefreshResourceCount();
                    }
                }
            }
        }

        public void SetCount(int idx, int count)
        {
            this.m_resourceCount[idx] = LogicMath.Clamp(count, 0, this.GetMax(idx));

            if (this.m_parent.GetListener() != null)
                this.m_parent.GetListener().RefreshResourceCount();
        }

        public virtual int GetMax(int idx)
        {
            if (this.m_parent.GetData() != LogicDataTables.GetTownHallData() || !this.m_parent.GetLevel().IsNpcVillage())
                return this.m_maxResourceCount[idx];
            return 10000000;
        }

        public int GetCount(int idx)
        {
            return this.m_resourceCount[idx];
        }

        public int GetRecommendedMaxWithPercentage(int idx, int count)
        {
            long max = this.GetMax(idx);

            LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

            if (hitpointComponent != null)
            {
                // A locked building has no hitpoints.
                max = hitpointComponent.GetMaxHitpoints() == 0 ? 0 : max * hitpointComponent.GetHitpoints() / hitpointComponent.GetMaxHitpoints();

                if (max > int.MaxValue)
                {
                    Debugger.Error("Trying to grant more than INT_MAX_VALUE loot from Resource storage!");
                }
            }

            if (this.m_maxPercentageResourceCount[idx] != 0)
                return LogicMath.Min(this.m_maxPercentageResourceCount[idx] * count / 100, (int) max);
            return (int) max;
        }

        public void SetMaxArray(LogicArrayList<int> max)
        {
            for (int i = 0; i < max.Size(); i++)
            {
                this.m_maxResourceCount[i] = max[i];
            }

            this.m_parent.GetLevel().RefreshResourceCaps();
        }

        public void SetMaxPercentageArray(LogicArrayList<int> max)
        {
            for (int i = 0; i < max.Size(); i++)
            {
                this.m_maxPercentageResourceCount[i] = max[i];
            }
        }

        public virtual void RecalculateAvailableLoot()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            LogicAvatar visitorAvatar = level.GetVisitorAvatar();
            LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

            int matchType = level.GetMatchType();
            bool isTownHall = this.m_parent.GetData() == LogicDataTables.GetTownHallData();

            for (int i = 0; i < this.m_resourceCount.Size(); i++)
            {
                LogicResourceData data = (LogicResourceData) resourceTable.GetItemAt(i);
                int resourceCount = this.m_resourceCount[i];
                int stealableResourceCount = 0;

                if (matchType == 5 && level.GetArrangedWar())
                {
                }
                else if (homeOwnerAvatar.IsNpcAvatar())
                {
                    int npcResourceCount = homeOwnerAvatar.GetResourceCount(data);

                    if (globals.ShowNpcLootInStorages() && !isTownHall && !data.IsPremiumCurrency() && npcResourceCount >= 1)
                    {
                        LogicNpcData npcData = ((LogicNpcAvatar) homeOwnerAvatar).GetNpcData();

                        int lootMultiplier = npcData.GetLootMultiplier(visitorAvatar.GetTownHallLevel());
                        int npcLoot = 0;

                        if (data == LogicDataTables.GetGoldData())
                        {
                            npcLoot = npcData.GetGold(lootMultiplier);
                        }
                        else if (data == LogicDataTables.GetElixirData())
                        {
                            npcLoot = npcData.GetElixir(lootMultiplier);
                        }
                        else if (data == LogicDataTables.GetDarkElixirData())
                        {
                            npcLoot = npcData.GetDarkElixir(lootMultiplier);
                        }

                        if (npcLoot >= 1)
                        {
                            this.m_resourceCount[i] = LogicMath.Max(resourceCount, (int) ((long) this.GetMax(i) * npcResourceCount / npcLoot));
                        }
                    }

                    stealableResourceCount = resourceCount;
                }
                else if (matchType == 4)
                {
                    this.m_resourceCount[i] = LogicDataTables.IsOre(data) ? 0 : resourceCount;
                    stealableResourceCount = this.m_resourceCount[i];
                }
                else if (level.GetState() == 5 && matchType == 2)
                {
                    stealableResourceCount = resourceCount;
                }
                else if (!globals.UseTownHallLootPenaltyInWar() && (matchType == 5 || level.GetGameMode().IsWarScout()))
                {
                    stealableResourceCount = LogicDataTables.IsOre(data) ? 0 : resourceCount;
                }
                else if (matchType is 10 or 15)
                {
                    int legendPrize = globals.ShowLegendLootInStorages() ? LogicResourceStorageComponent.GetLegendPrize(data) : 0;

                    if (legendPrize >= 1)
                    {
                        int resourceCap = homeOwnerAvatar.GetResourceCap(data);

                        if (resourceCap == 0)
                        {
                            LogicArrayList<LogicComponent> components = this.m_parent.GetComponentManager().GetComponents(LogicComponentType.RESOURCE_STORAGE);

                            for (int j = 0; j < components.Size(); j++)
                            {
                                resourceCap += ((LogicResourceStorageComponent) components[j]).GetMax(i);
                            }
                        }

                        if (resourceCap >= 1)
                        {
                            legendPrize = (int) ((long) this.GetMax(i) * legendPrize / resourceCap);
                        }

                        this.m_resourceCount[i] = resourceCount >= legendPrize
                            ? this.GetMax(i)
                            : LogicMath.Max(resourceCount, (int) ((long) resourceCount * this.GetMax(i) / legendPrize));
                    }

                    stealableResourceCount = resourceCount;
                }
                else if (matchType != 8 && matchType != 9)
                {
                    int multiplier = 100;

                    if (homeOwnerAvatar.IsClientAvatar() && visitorAvatar != null && visitorAvatar.IsClientAvatar())
                    {
                        multiplier = globals.GetLootMultiplierByTownHallDiff(visitorAvatar.GetTownHallLevel(), homeOwnerAvatar.GetTownHallLevel());
                    }

                    if (isTownHall && globals.GetTownHallLootPercentage() != -1)
                    {
                        stealableResourceCount = globals.GetTownHallLootPercentage() * multiplier / 100 * resourceCount / 100;
                    }
                    else if (!data.IsPremiumCurrency() && !data.IsUncapped() && !LogicDataTables.IsOre(data))
                    {
                        LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(homeOwnerAvatar.GetTownHallLevel());

                        if (matchType == 5)
                        {
                            stealableResourceCount = resourceCount;
                        }
                        else if (matchType != 3 && matchType != 7)
                        {
                            stealableResourceCount = townHallLevelData.GetStorageLootPercentage(data) * resourceCount / 100;
                        }

                        int storageLootCap = townHallLevelData.GetStorageLootCap(data);
                        int maxResourceCount = LogicMath.Min(homeOwnerAvatar.GetResourceCount(data), homeOwnerAvatar.GetResourceCap(data));

                        if (maxResourceCount > storageLootCap && maxResourceCount >= 1 && resourceCount >= 1)
                        {
                            int step = storageLootCap >= 1000000 ? 40000 : storageLootCap >= 100000 ? 10000 : storageLootCap >= 10000 ? 1000 : storageLootCap >= 1000 ? 100 : 1;

                            while (globals.UseMoreAccurateLootCap() && step > 1 && maxResourceCount / storageLootCap >= resourceCount / step)
                            {
                                step = step == 40000 ? 10000 : step == 100 ? 1 : step / 10;
                            }

                            long cappedCount = step * (((long) (storageLootCap / step) * resourceCount + (maxResourceCount >> 1)) / maxResourceCount);

                            if (cappedCount > int.MaxValue)
                            {
                                Debugger.Error("Trying to grant more than INT_MAX_VALUE loot from Resource storage!");
                            }

                            stealableResourceCount = LogicMath.Min(stealableResourceCount, (int) cappedCount);
                        }

                        stealableResourceCount = stealableResourceCount * multiplier / 100;
                    }
                }

                this.m_stealableResourceCount[i] = LogicMath.Min(stealableResourceCount, resourceCount);
            }
        }

        private static int GetLegendPrize(LogicResourceData data)
        {
            LogicDataTable leagueTierTable = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);

            if (leagueTierTable != null && leagueTierTable.GetItemCount() > 0)
            {
                return ((LogicLeagueTierData) leagueTierTable.GetItemAt(leagueTierTable.GetItemCount() - 1))
                    .GetMaxLoot(data, LogicDataTables.GetTownHallData().GetUpgradeLevelCount() - 1);
            }

            LogicDataTable townHallLevelTable = LogicDataTables.GetTable(LogicDataType.TOWNHALL_LEVEL);

            return ((LogicTownhallLevelData) townHallLevelTable.GetItemAt(townHallLevelTable.GetItemCount() - 1)).GetResourceCapLegendPrize(data);
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.RESOURCE_STORAGE;
        }
    }
}