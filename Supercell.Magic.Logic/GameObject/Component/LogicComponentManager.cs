namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicComponentManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicComponent>[] m_components;
        private readonly LogicArrayList<LogicDataSlot> m_units;

        public LogicComponentManager(LogicLevel level)
        {
            this.m_level = level;
            this.m_units = new LogicArrayList<LogicDataSlot>();
            this.m_components = new LogicArrayList<LogicComponent>[(int) LogicComponent.COMPONENT_TYPE_COUNT];

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                this.m_components[i] = new LogicArrayList<LogicComponent>(32);
            }
        }

        public void Destruct()
        {
            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                if (this.m_components[i] != null)
                {
                    this.m_components[i].Destruct();
                    this.m_components[i] = null;
                }
            }

            if (this.m_units != null)
            {
                for (int i = this.m_units.Size() - 1; i >= 0; i--)
                {
                    this.m_units[i].Destruct();
                    this.m_units.Remove(i);
                }
            }
        }

        // LogicComponentManager::clearComponents (0x100B54E0C)
        public void ClearComponents()
        {
            for (int i = 0; i < this.m_components.Length; i++)
                this.m_components[i].Clear();
        }

        public void AddComponent(LogicComponent component)
        {
            this.m_components[(int) component.GetComponentType()].Add(component);
        }

        public void ValidateTroopUpgradeLevels()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null)
            {
                if (homeOwnerAvatar.IsClientAvatar())
                {
                    int[] laboratoryLevels = new int[2];

                    for (int i = 0; i < 2; i++)
                    {
                        LogicBuilding laboratory = this.m_level.GetGameObjectManagerAt(i).GetLaboratory();

                        if (laboratory != null)
                        {
                            laboratoryLevels[i] = laboratory.GetUpgradeLevel();
                        }
                    }

                    LogicDataTable characterTable = LogicDataTables.GetTable(LogicDataType.CHARACTER);

                    for (int i = 0; i < characterTable.GetItemCount(); i++)
                    {
                        LogicCharacterData characterData = (LogicCharacterData) characterTable.GetItemAt(i);

                        int upgradeLevel = homeOwnerAvatar.GetUnitUpgradeLevel(characterData);
                        int villageType = characterData.GetVillageType();
                        int newUpgradeLevel = upgradeLevel;

                        if (upgradeLevel >= characterData.GetUpgradeLevelCount())
                        {
                            newUpgradeLevel = characterData.GetUpgradeLevelCount() - 1;
                        }

                        int laboratoryLevel = laboratoryLevels[villageType];
                        int requireLaboratoryLevel;

                        do
                        {
                            requireLaboratoryLevel = characterData.GetRequiredLaboratoryLevel(newUpgradeLevel--);
                        } while (newUpgradeLevel >= 0 && requireLaboratoryLevel > laboratoryLevel);

                        newUpgradeLevel += 1;

                        if (upgradeLevel > newUpgradeLevel)
                        {
                            homeOwnerAvatar.SetUnitUpgradeLevel(characterData, newUpgradeLevel);
                            homeOwnerAvatar.GetChangeListener().CommodityCountChanged(1, characterData, newUpgradeLevel);
                        }
                    }

                    LogicDataTable spellTable = LogicDataTables.GetTable(LogicDataType.SPELL);

                    for (int i = 0; i < spellTable.GetItemCount(); i++)
                    {
                        LogicSpellData spellData = (LogicSpellData) spellTable.GetItemAt(i);

                        int upgradeLevel = homeOwnerAvatar.GetUnitUpgradeLevel(spellData);
                        int villageType = spellData.GetVillageType();
                        int newUpgradeLevel = upgradeLevel;

                        if (upgradeLevel >= spellData.GetUpgradeLevelCount())
                        {
                            newUpgradeLevel = spellData.GetUpgradeLevelCount() - 1;
                        }

                        int laboratoryLevel = laboratoryLevels[villageType];
                        int requireLaboratoryLevel;

                        do
                        {
                            requireLaboratoryLevel = spellData.GetRequiredLaboratoryLevel(newUpgradeLevel--);
                        } while (newUpgradeLevel >= 0 && requireLaboratoryLevel > laboratoryLevel);

                        newUpgradeLevel += 1;

                        if (upgradeLevel > newUpgradeLevel)
                        {
                            homeOwnerAvatar.SetUnitUpgradeLevel(spellData, newUpgradeLevel);
                            homeOwnerAvatar.GetChangeListener().CommodityCountChanged(1, spellData, newUpgradeLevel);
                        }
                    }
                }
            }
        }

        public void CalculateLoot(bool includeStorage)
        {
            if (includeStorage)
            {
                LogicArrayList<LogicComponent> resourceStorageComponents = this.m_components[(int) LogicComponentType.RESOURCE_STORAGE];

                for (int i = 0; i < resourceStorageComponents.Size(); i++)
                {
                    ((LogicResourceStorageComponent) resourceStorageComponents[i]).RecalculateAvailableLoot();
                }
            }

            LogicArrayList<LogicComponent> resourceProductionComponents = this.m_components[(int) LogicComponentType.RESOURCE_PRODUCTION];

            for (int i = 0; i < resourceProductionComponents.Size(); i++)
            {
                ((LogicResourceProductionComponent) resourceProductionComponents[i]).RecalculateAvailableLoot();
            }

            LogicArrayList<LogicComponent> warResourceStorageComponents = this.m_components[(int) LogicComponentType.WAR_RESOURCE_STORAGE];
            Debugger.DoAssert(warResourceStorageComponents.Size() < 2, "Too many war storage components");

            for (int i = 0; i < warResourceStorageComponents.Size(); i++)
            {
                ((LogicWarResourceStorageComponent) warResourceStorageComponents[i]).RecalculateAvailableLoot();
            }
        }

        /// <summary>v17.360.13 LogicComponentManager::addAvatarAllianceUnitsToCastle (0x100B55B00)</summary>
        public void AddAvatarAllianceUnitsToCastle()
        {
            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);
            LogicBuilding allianceCastle = gameObjectManager.GetAllianceCastle();

            if (allianceCastle != null)
            {
                LogicBunkerComponent bunkerComponent = allianceCastle.GetBunkerComponent();

                if (bunkerComponent != null)
                {
                    bunkerComponent.RemoveAllUnits();

                    LogicArrayList<LogicUnitSlot> units = new LogicArrayList<LogicUnitSlot>();
                    units.AddAll(this.m_level.GetHomeOwnerAvatar().GetAllianceUnits());
                    LogicUnitSlot.SortArray(units);

                    for (int i = 0; i < units.Size(); i++)
                    {
                        LogicUnitSlot unitSlot = units[i];
                        LogicCombatItemData data = (LogicCombatItemData) unitSlot.GetData();
                        int count = unitSlot.GetCount();

                        if (data != null)
                        {
                            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                            {
                                for (int j = 0; j < count; j++)
                                {
                                    if (bunkerComponent.GetUnusedCapacity() >= data.GetHousingSpace() || this.m_level.GetMatchType() == 2)
                                    {
                                        bunkerComponent.AddUnitImpl(data, unitSlot.GetLevel());
                                    }
                                }
                            }
                        }
                        else
                        {
                            Debugger.Error("LogicComponentManager::addAvatarAllianceUnitsToCastle - nullptr character");
                        }
                    }

                    bunkerComponent.SetValue187(true);

                    if (this.m_level.GetBattleLog() != null)
                    {
                        this.m_level.GetBattleLog().SetDefenderClanCastleUnits(bunkerComponent.GetSlots());
                    }
                }
            }
        }

        public void DivideAvatarResourcesToStorages()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null)
            {
                LogicArrayList<LogicComponent> resourceStorageComponents = this.m_components[(int) LogicComponentType.RESOURCE_STORAGE];
                LogicArrayList<LogicComponent> warResourceStorageComponents = this.m_components[(int) LogicComponentType.WAR_RESOURCE_STORAGE];
                LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

                for (int i = 0; i < resourceTable.GetItemCount(); i++)
                {
                    LogicResourceData data = (LogicResourceData) resourceTable.GetItemAt(i);

                    if (!data.IsPremiumCurrency())
                    {
                        if (data.GetWarResourceReferenceData() != null)
                        {
                            Debugger.DoAssert(warResourceStorageComponents.Size() < 2, "Too many war storage components");

                            for (int j = 0; j < warResourceStorageComponents.Size(); j++)
                            {
                                LogicWarResourceStorageComponent warResourceStorageComponent = (LogicWarResourceStorageComponent) warResourceStorageComponents[j];
                                warResourceStorageComponent.SetCount(i, homeOwnerAvatar.GetResourceCount(data));
                            }
                        }
                        else
                        {
                            for (int j = 0; j < resourceStorageComponents.Size(); j++)
                            {
                                ((LogicResourceStorageComponent) resourceStorageComponents[j]).SetCount(i, 0);
                            }

                            int resourceCount = homeOwnerAvatar.GetResourceCount(data);

                            if (this.m_level.GetBattleLog() != null && data.GetVillageType() == 1)
                            {
                                resourceCount = LogicMath.Max(resourceCount - this.m_level.GetBattleLog().GetCombatCost(data), 0);
                            }

                            this.AddResources(i, resourceCount, true);
                        }
                    }
                }
            }
        }

        public int AddResources(int idx, int count, bool useRecommencedMax)
        {
            LogicArrayList<LogicComponent> resourceStorageComponents = this.m_components[(int) LogicComponentType.RESOURCE_STORAGE];

            while (count > 0)
            {
                int freeComponentCount = 0;

                for (int i = 0; i < resourceStorageComponents.Size(); i++)
                {
                    LogicResourceStorageComponent resourceStorageComponent = (LogicResourceStorageComponent) resourceStorageComponents[i];

                    int cap = useRecommencedMax ? resourceStorageComponent.GetRecommendedMaxWithPercentage(idx, count) : resourceStorageComponent.GetMax(idx);
                    int usedCount = resourceStorageComponent.GetCount(idx);

                    if (cap > usedCount)
                        ++freeComponentCount;
                }

                if (freeComponentCount > 0)
                {
                    int countPerStorage = (count + freeComponentCount - 1) / freeComponentCount;

                    for (int i = 0; i < resourceStorageComponents.Size(); i++)
                    {
                        LogicResourceStorageComponent resourceStorageComponent = (LogicResourceStorageComponent) resourceStorageComponents[i];

                        int cap = useRecommencedMax ? resourceStorageComponent.GetRecommendedMaxWithPercentage(idx, count) : resourceStorageComponent.GetMax(idx);
                        int usedCount = resourceStorageComponent.GetCount(idx);
                        int unusedResourceCap = cap - usedCount;

                        if (unusedResourceCap > 0)
                        {
                            int resourceCount = LogicMath.Min(countPerStorage, count);

                            if (resourceCount >= unusedResourceCap)
                                --freeComponentCount;
                            if (resourceCount <= unusedResourceCap)
                                unusedResourceCap = resourceCount;
                            resourceStorageComponent.SetCount(idx, unusedResourceCap + usedCount);
                            count -= unusedResourceCap;

                            if (count == 0)
                                return 0;
                        }
                    }
                }

                if (freeComponentCount <= 0 && !useRecommencedMax)
                    return count;
                useRecommencedMax &= freeComponentCount > 0;
            }

            return 0;
        }

        public LogicArrayList<LogicComponent> GetComponents(LogicComponentType componentType)
        {
            return this.m_components[(int) componentType];
        }

        public void RemoveComponent(LogicComponent component)
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) component.GetComponentType()];

            for (int i = 0, j = components.Size(); i < j; i++)
            {
                if (components[i] == component)
                {
                    components.Remove(i);
                    break;
                }
            }
        }

        public void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicComponent> components = this.m_components[i];

                for (int j = 0; j < components.Size(); j++)
                {
                    components[j].RemoveGameObjectReferences(gameObject);
                }
            }
        }

        public LogicComponent GetClosestComponent(int x, int y, LogicComponentFilter filter)
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) filter.GetComponentType()];
            LogicComponent closestComponent = null;

            int closestDistance = 0;

            for (int i = 0, size = components.Size(); i < size; i++)
            {
                LogicComponent component = components[i];

                if (filter.TestComponent(component))
                {
                    int distance = component.GetParent().GetPosition().GetDistanceSquaredTo(x, y);

                    if (distance < closestDistance || closestComponent == null)
                    {
                        closestDistance = distance;
                        closestComponent = component;
                    }
                }
            }

            return closestComponent;
        }

        public int GetTotalUsedHousing(int unitType)
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_STORAGE];

            int housingSpace = 0;

            for (int i = 0; i < components.Size(); i++)
            {
                LogicUnitStorageComponent unitStorageComponent = (LogicUnitStorageComponent) components[i];

                if (unitStorageComponent.GetStorageType() == unitType)
                {
                    housingSpace += unitStorageComponent.GetUsedCapacity();
                }
            }

            return housingSpace;
        }

        public bool AllProductionBuildingsUpgrading(LogicBuildingData productionBuildingData)
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_PRODUCTION];

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject parent = components[i].GetParent();

                if (parent.GetData() == productionBuildingData && !((LogicBuilding) parent).IsConstructing())
                {
                    return false;
                }
            }

            return true;
        }

        public int GetTotalMaxHousing(int combatItemType)
        {
            LogicArrayList<LogicComponent> unitStorageComponents = this.m_components[(int) LogicComponentType.UNIT_STORAGE];
            LogicArrayList<LogicComponent> village2UnitComponents = this.m_components[(int) LogicComponentType.VILLAGE2_UNIT];

            int housing = 0;

            for (int i = 0; i < unitStorageComponents.Size(); i++)
            {
                LogicUnitStorageComponent unitStorageComponent = (LogicUnitStorageComponent) unitStorageComponents[i];

                if (unitStorageComponent.GetStorageType() == combatItemType)
                {
                    housing += unitStorageComponent.GetMaxCapacity();
                }
            }

            return housing + (int) (village2UnitComponents.Size() * 30f);
        }

        /// <summary>Level of the best finished building of this kind, or -1 without one.</summary>
        public int GetMaxUnitProductionBuildingLevel(LogicBuildingData data)
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_PRODUCTION];
            int maxLevel = -1;

            for (int i = 0; i < components.Size(); i++)
            {
                LogicBuilding building = components[i].GetParent() as LogicBuilding;

                if (building != null && building.GetBuildingData() == data && (!building.IsConstructing() || building.IsUpgrading()))
                {
                    maxLevel = LogicMath.Max(maxLevel, building.GetUpgradeLevel());
                }
            }

            return maxLevel;
        }

        public int GetMaxBarrackLevel()
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_PRODUCTION];

            if (components.Size() > 0)
            {
                int maxUpgLevel = -1;
                int idx = 0;

                do
                {
                    LogicUnitProductionComponent component = (LogicUnitProductionComponent) components[idx];

                    if (component.GetProductionType() == 0)
                    {
                        if (component.GetParent().GetGameObjectType() == LogicGameObjectType.BUILDING)
                        {
                            LogicBuilding parent = (LogicBuilding) component.GetParent();

                            if (parent.GetBuildingData().GetProducesUnitsOfType() == 1)
                            {
                                maxUpgLevel = LogicMath.Max(parent.GetUpgradeLevel(), maxUpgLevel);
                            }
                        }
                    }
                } while (++idx != components.Size());

                return maxUpgLevel;
            }

            return -1;
        }

        public int GetMaxSpellForgeLevel()
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_PRODUCTION];

            if (components.Size() > 0)
            {
                int maxUpgLevel = -1;
                int idx = 0;

                do
                {
                    LogicUnitProductionComponent component = (LogicUnitProductionComponent) components[idx];

                    if (component.GetProductionType() != 0)
                    {
                        if (component.GetParent().GetGameObjectType() == LogicGameObjectType.BUILDING)
                        {
                            LogicBuilding parent = (LogicBuilding) component.GetParent();

                            if (parent.GetBuildingData().GetProducesUnitsOfType() == 1 && (!parent.IsConstructing() || parent.IsUpgrading()))
                            {
                                maxUpgLevel = LogicMath.Max(parent.GetUpgradeLevel(), maxUpgLevel);
                            }
                        }
                    }
                } while (++idx != components.Size());

                return maxUpgLevel;
            }

            return -1;
        }

        public int GetMaxMiniSpellForgeLevel()
        {
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_PRODUCTION];

            if (components.Size() > 0)
            {
                int maxUpgLevel = -1;
                int idx = 0;

                do
                {
                    LogicUnitProductionComponent component = (LogicUnitProductionComponent) components[idx];

                    if (component.GetProductionType() != 0)
                    {
                        if (component.GetParent().GetGameObjectType() == LogicGameObjectType.BUILDING)
                        {
                            LogicBuilding parent = (LogicBuilding) component.GetParent();

                            if (parent.GetBuildingData().GetProducesUnitsOfType() == 2 && (!parent.IsConstructing() || parent.IsUpgrading()))
                            {
                                maxUpgLevel = LogicMath.Max(parent.GetUpgradeLevel(), maxUpgLevel);
                            }
                        }
                    }
                } while (++idx != components.Size());

                return maxUpgLevel;
            }

            return -1;
        }

        public void DivideAvatarUnitsToStorages(int villageType)
        {
            if (this.m_level.GetHomeOwnerAvatar() != null)
            {
                if (villageType == 1)
                {
                    this.RefreshVillage2Camps();
                }
                else
                {
                    for (int i = this.m_units.Size() - 1; i >= 0; i--)
                    {
                        this.m_units[i].Destruct();
                        this.m_units.Remove(i);
                    }

                    LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_STORAGE];

                    for (int i = 0; i < components.Size(); i++)
                    {
                        LogicUnitStorageComponent storageComponent = (LogicUnitStorageComponent) components[i];

                        for (int j = 0; j < storageComponent.GetUnitTypeCount(); j++)
                        {
                            LogicDataSlot.AddCount(this.m_units, storageComponent.GetUnitType(j), -storageComponent.GetUnitCount(j));
                        }
                    }

                    LogicArrayList<LogicDataSlot>[] units =
                    {
                        this.m_level.GetHomeOwnerAvatar().GetUnits(),
                        this.m_level.GetHomeOwnerAvatar().GetCombatItemCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE),
                        this.m_level.GetHomeOwnerAvatar().GetSpells()
                    };

                    for (int i = 0; i < units.Length; i++)
                    {
                        for (int j = 0; j < units[i].Size(); j++)
                        {
                            LogicDataSlot.AddCount(this.m_units, units[i][j].GetData(), units[i][j].GetCount());
                        }
                    }

                    for (int i = 0; i < this.m_units.Size(); i++)
                    {
                        LogicDataSlot slot = this.m_units[i];
                        LogicCombatItemData data = (LogicCombatItemData) slot.GetData();
                        int unitCount = slot.GetCount();

                        if (unitCount != 0)
                        {
                            for (int j = 0; j < components.Size() && unitCount != 0; j++)
                            {
                                LogicUnitStorageComponent unitStorageComponent = (LogicUnitStorageComponent) components[j];

                                if (unitCount >= 0)
                                {
                                    while (unitStorageComponent.CanAddUnit(data))
                                    {
                                        unitStorageComponent.AddUnit(data);

                                        if (--unitCount <= 0)
                                        {
                                            break;
                                        }
                                    }
                                }
                                else
                                {
                                    int idx = unitStorageComponent.GetUnitTypeIndex(data);

                                    if (idx != -1)
                                    {
                                        int count = unitStorageComponent.GetUnitCount(idx);

                                        if (count < -unitCount)
                                        {
                                            unitStorageComponent.RemoveUnits(data, count);
                                            unitCount += count;
                                        }
                                        else
                                        {
                                            unitStorageComponent.RemoveUnits(data, -unitCount);
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>Takes the units out of the camps. The avatar counts them on its own.</summary>
        public void RemoveUnitsFromStorages(LogicCombatItemData data, int count)
        {
            // v17.360.13 LogicComponentManager::removeUnitsFromStorages (0x100B555A0)
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.UNIT_STORAGE];

            for (int i = 0; i < components.Size() && count > 0; i++)
            {
                LogicUnitStorageComponent storage = (LogicUnitStorageComponent) components[i];
                int index = storage.GetUnitTypeIndex(data);

                if (index != -1)
                {
                    int removedCount = LogicMath.Min(count, storage.GetUnitCount(index));

                    storage.RemoveUnits(data, removedCount);
                    count -= removedCount;
                }
            }
        }

        private void RefreshVillage2Camps()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.VILLAGE2_UNIT];

            if (homeOwnerAvatar.IsNpcAvatar() || components.Size() == 0)
            {
                return;
            }

            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(1);
            int barrackLevel = gameObjectManager.GetBarrackCount() > 0 ? ((LogicBuilding) gameObjectManager.GetBarrack(0)).GetUpgradeLevel() : 0;

            for (int i = 0; i < components.Size(); i++)
            {
                LogicVillage2UnitComponent component = (LogicVillage2UnitComponent) components[i];
                component.AssignFirstUnusedSlot(false);

                LogicCombatItemData unitData =
                    (LogicCombatItemData) homeOwnerAvatar.GetBuilderBaseChangedUnitSlot(component.GetSlotData()) ?? component.GetUnitData();

                if (unitData != null && (!unitData.IsUnlockedForProductionHouseLevel(barrackLevel, this.m_level) || !this.m_level.GetCalendar().IsProductionEnabled(unitData)))
                {
                    unitData = null;
                }

                component.SetUnitType(unitData);
            }

            homeOwnerAvatar.GetBuilderBaseChangedUnitSlots().Clear();
        }

        public void DebugVillage2UnitAdded(bool updateComponents)
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null)
            {
                if (updateComponents)
                {
                    LogicArrayList<LogicComponent> components = this.m_components[(int) LogicComponentType.VILLAGE2_UNIT];
                    LogicArrayList<LogicDataSlot> units = homeOwnerAvatar.GetUnitsVillage2();

                    for (int i = 0; i < LogicMath.Min(components.Size(), units.Size()); i++)
                    {
                        LogicVillage2UnitComponent component = (LogicVillage2UnitComponent) components[i];
                        LogicDataSlot unitSlot = units[i];
                        LogicCharacterData characterData = (LogicCharacterData) unitSlot.GetData();

                        component.SetUnitType(characterData);
                    }
                }
            }
        }

        public void Tick()
        {
            bool isInCombatState = this.m_level.IsInCombatState();

            for (int i = 0; i < LogicComponent.COMPONENT_TYPE_COUNT; i++)
            {
                LogicArrayList<LogicComponent> components = this.m_components[i];

                for (int j = 0, size = components.Size(); j < size; j++)
                {
                    LogicComponent component = components[j];

                    if (component.IsEnabled())
                    {
                        component.Tick();
                    }
                }

                if (i == 0 && !isInCombatState)
                {
                    i = 1;
                }
            }
        }

        public void SubTick()
        {
        }
    }
}