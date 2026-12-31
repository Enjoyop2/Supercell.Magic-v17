namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicUnitProduction
    {
        public const int TUTORIAL_MAX_CAPACITY = 20;

        private LogicLevel m_level;
        private LogicTimer m_timer;
        private LogicTimer m_boostTimer;
        private readonly LogicArrayList<LogicUnitProductionSlot> m_slots;

        private readonly int m_villageType;
        private readonly int m_unitProductionType;
        private int m_nextProduction;

        private bool m_locked;
        private bool m_boostPause;

        public LogicUnitProduction(LogicLevel level, int unitProductionType, int villageType)
        {
            this.m_level = level;
            this.m_villageType = villageType;
            this.m_unitProductionType = unitProductionType;

            this.m_slots = new LogicArrayList<LogicUnitProductionSlot>();
        }

        public void Destruct()
        {
            for (int i = this.m_slots.Size() - 1; i >= 0; i--)
            {
                this.m_slots[i].Destruct();
                this.m_slots.Remove(i);
            }

            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

            if (this.m_boostTimer != null)
            {
                this.m_boostTimer.Destruct();
                this.m_boostTimer = null;
            }

            this.m_level = null;
        }

        public int GetUnitProductionType()
        {
            return this.m_unitProductionType;
        }

        public bool IsLocked()
        {
            return this.m_locked;
        }

        public void SetLocked(bool state)
        {
            this.m_locked = state;
        }

        public bool IsBoostPaused()
        {
            return this.m_boostPause;
        }

        public void SetBoostPause(bool state)
        {
            this.m_boostPause = state;
        }

        public int GetRemainingBoostTimeSecs()
        {
            if (this.m_boostTimer != null)
            {
                return this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetMaxBoostTimeSecs()
        {
            return this.m_unitProductionType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL
                ? LogicDataTables.GetGlobals().GetSpellFactoryBoostSecs()
                : LogicDataTables.GetGlobals().GetBarracksBoostSecs();
        }

        public int GetRemainingSeconds()
        {
            if (this.m_timer != null)
            {
                return this.m_timer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetRemainingMS()
        {
            if (this.m_timer != null)
            {
                return this.m_timer.GetRemainingMS(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetTotalSeconds()
        {
            LogicUnitProductionSlot slot = null;

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                LogicUnitProductionSlot tmp = this.m_slots[i];

                if (!tmp.IsTerminate())
                {
                    slot = tmp;
                    break;
                }
            }

            if (slot != null)
            {
                LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                return this.m_level.GetCalendar().GetTrainingTime(data, homeOwnerAvatar.GetUnitUpgradeLevel(data));
            }

            return 0;
        }

        public int GetTotalRemainingMS()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            LogicComponentManager componentManager = this.m_level.GetComponentManagerById(this.m_villageType);

            int totalMaxHousing = componentManager.GetTotalMaxHousing(this.m_unitProductionType);
            int totalUsedCapacity = homeOwnerAvatar.GetCombatItemTotalCapacity(this.m_unitProductionType);
            int freeCapacity = totalMaxHousing - totalUsedCapacity;
            int remainingMS = 0;

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                LogicUnitProductionSlot slot = this.m_slots[i];
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();
                int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data));
                int count = slot.GetCount();

                if (count > 0)
                {
                    if (i == 0)
                    {
                        if (!slot.IsTerminate() && freeCapacity - housingSpace >= 0)
                        {
                            if (this.m_timer != null)
                            {
                                remainingMS += this.m_timer.GetRemainingMS(this.m_level.GetLogicTime());
                            }
                        }

                        freeCapacity -= housingSpace;
                        count -= 1;
                    }

                    for (int j = 0; j < count; j++)
                    {
                        if (!slot.IsTerminate() && freeCapacity - housingSpace >= 0)
                        {
                            remainingMS += 1000 * this.m_level.GetCalendar().GetTrainingTime(data, homeOwnerAvatar.GetUnitUpgradeLevel(data));
                        }

                        freeCapacity -= housingSpace;
                    }
                }
            }

            return remainingMS;
        }

        public int GetSpeedUpCost()
        {
            return LogicGamePlayUtil.GetSpeedUpCost(this.GetTotalRemainingMS() / 1000, this.m_unitProductionType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL ? 1 : 4, this.m_villageType, this.m_level);
        }

        public bool IsTutorialCapacityFull()
        {
            return this.m_level.GetHomeOwnerAvatar().GetUnitsTotalCapacity() + this.GetTotalCount() >= LogicUnitProduction.TUTORIAL_MAX_CAPACITY;
        }

        public int GetMaxTrainCount()
        {
            return this.m_level.GetComponentManagerById(this.m_villageType).GetTotalMaxHousing(this.m_unitProductionType) * 2;
        }

        public int GetMaxArmyCapacity()
        {
            return this.m_level.GetComponentManagerById(this.m_villageType).GetTotalMaxHousing(this.m_unitProductionType);
        }

        public bool IsInQueue(LogicCombatItemData data)
        {
            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                if (this.m_slots[i].GetData() == data)
                {
                    return true;
                }
            }

            return false;
        }

        public int GetAvailableTrainingCapacity()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            return this.GetMaxTrainCount() - this.GetTotalCount() -
                   homeOwnerAvatar.GetCombatItemTotalCapacity(this.m_unitProductionType);
        }

        public int GetTutorialMax()
        {
            return LogicUnitProduction.TUTORIAL_MAX_CAPACITY;
        }

        public int GetTutorialCount()
        {
            return this.m_level.GetHomeOwnerAvatar().GetUnitsTotalCapacity() + this.GetTotalCount();
        }

        public int GetSlotCount()
        {
            return this.m_slots.Size();
        }

        public int GetTrainingCount(int idx)
        {
            return this.m_slots[idx].GetCount();
        }

        public LogicCombatItemData GetCurrentlyTrainedUnit()
        {
            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                if (!this.m_slots[i].IsTerminate())
                {
                    return (LogicCombatItemData) this.m_slots[i].GetData();
                }
            }

            return null;
        }

        public int GetCurrentlyTrainedIndex()
        {
            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                if (!this.m_slots[i].IsTerminate())
                {
                    return i;
                }
            }

            return -1;
        }

        public int GetWaitingForSpaceUnitCount(LogicCombatItemData data)
        {
            int count = 0;

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                LogicUnitProductionSlot slot = this.m_slots[i];

                if (slot.GetData() == data)
                {
                    if (slot.IsTerminate())
                    {
                        count += slot.GetCount();
                    }
                }
            }

            return count;
        }

        public LogicUnitProductionSlot GetCurrentlyTrainedSlot()
        {
            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                if (!this.m_slots[i].IsTerminate())
                {
                    return this.m_slots[i];
                }
            }

            return null;
        }

        public LogicCombatItemData GetWaitingForSpaceUnit()
        {
            if (this.m_slots.Size() > 0)
            {
                LogicUnitProductionSlot slot = this.m_slots[0];

                if (slot.IsTerminate() || this.m_timer != null && this.m_timer.GetRemainingSeconds(this.m_level.GetLogicTime()) == 0)
                {
                    return (LogicCombatItemData) slot.GetData();
                }
            }

            return null;
        }

        public int GetBoostMultiplier()
        {
            if (this.m_unitProductionType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
            {
                return LogicDataTables.GetGlobals().GetSpellFactoryBoostNewMultiplier();
            }

            return LogicDataTables.GetGlobals().GetBarracksBoostNewMultiplier();
        }

        public bool ProductionCompleted(bool speedUp)
        {
            if (this.m_locked)
            {
                return false;
            }

            LogicComponentFilter filter = new LogicComponentFilter();
            bool success = false;

            filter.SetComponentType(0);

            while (true)
            {
                LogicCombatItemData productionData = this.GetWaitingForSpaceUnit();

                if (speedUp)
                {
                    productionData = this.m_slots.Size() > 0 ? (LogicCombatItemData) this.m_slots[0].GetData() : null;
                }

                if (productionData == null)
                {
                    filter.Destruct();
                    return false;
                }

                LogicComponentManager componentManager = this.m_level.GetComponentManagerById(this.m_villageType);
                LogicBuilding productionHouse = this.m_level.GetGameObjectManagerAt(this.m_villageType).GetHighestBuilding(productionData.GetProductionHouseData());

                if (LogicDataTables.GetGlobals().UseTroopWalksOutFromTraining())
                {
                    LogicArrayList<LogicComponent> components = componentManager.GetComponents(LogicComponentType.UNIT_PRODUCTION);

                    for (int i = 0; i < components.Size(); i++)
                    {
                        LogicUnitProductionComponent unitProductionComponent = (LogicUnitProductionComponent) components[i];

                        if (unitProductionComponent.GetProductionType() == productionData.GetProductionQueueType() && unitProductionComponent.GetParent() is LogicBuilding building &&
                            !building.IsConstructing() && building.GetBuildingData() == productionData.GetProductionHouseData() &&
                            productionData.IsUnlockedForProductionHouseLevel(building.GetUpgradeLevel(), this.m_level))
                        {
                            if (productionHouse == null || building.Rand(this.m_level.GetPlayerAvatar().GetExpPoints()) % 1000 >= 750)
                            {
                                productionHouse = building;
                            }
                        }
                    }
                }

                LogicUnitStorageComponent unitStorageComponent = productionHouse == null
                    ? null
                    : (LogicUnitStorageComponent) componentManager.GetClosestComponent(productionHouse.GetX(), productionHouse.GetY(), filter);

                if (unitStorageComponent == null)
                {
                    if (this.m_timer != null && this.m_timer.GetRemainingSeconds(this.m_level.GetLogicTime()) == 0)
                    {
                        success = this.TrainingFinished();
                    }

                    break;
                }

                if (!unitStorageComponent.CanAddUnit(productionData))
                {
                    filter.AddIgnoreObject(unitStorageComponent.GetParent());
                    continue;
                }

                this.m_level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, productionData, 1);
                unitStorageComponent.AddUnit(productionData);
                success = true;

                if (this.m_slots.Size() <= 0 || !this.m_slots[0].IsTerminate())
                {
                    this.StartProducingNextUnit();
                    break;
                }

                this.RemoveUnit(productionData, -1);

                if (this.m_slots.Size() <= 0)
                {
                    break;
                }
            }

            filter.Destruct();
            this.m_nextProduction = success ? 0 : 2000;

            return success;
        }

        public void RemoveAllUnits()
        {
            for (int i = 0; i < this.m_slots.Size(); i++)
                this.m_slots[i]?.Destruct();

            this.m_slots.Clear();
        }

        public void RemoveTrainedUnit(LogicCombatItemData data)
        {
            int idx = -1;

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                if (this.m_slots[i].GetData() == data)
                {
                    if (this.m_slots[i].IsTerminate())
                    {
                        idx = i;
                        break;
                    }
                }
            }

            if (idx != -1)
            {
                LogicUnitProductionSlot slot = this.m_slots[idx];

                if (slot.GetCount() > 1)
                {
                    slot.SetCount(slot.GetCount() - 1);
                }
                else
                {
                    this.m_slots.Remove(idx);

                    slot.Destruct();
                    slot = null;
                }

                this.MergeSlots();

                if (this.GetWaitingForSpaceUnit() != null)
                {
                    this.ProductionCompleted(false);
                }
            }
        }

        public bool RemoveUnit(LogicCombatItemData data, int index)
        {
            bool removed = false;

            if (index < 0 || index >= this.m_slots.Size() || this.m_slots[index].GetData() != data)
            {
                index = -1;

                for (int i = 0; i < this.m_slots.Size(); i++)
                {
                    if (this.m_slots[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }
            }

            if (index != -1 && this.m_slots[index].GetCount() > 0)
            {
                LogicUnitProductionSlot slot = this.m_slots[index];

                removed = true;
                slot.SetCount(slot.GetCount() - 1);

                if (slot.GetCount() == 0)
                {
                    if (this.GetCurrentlyTrainedIndex() == index && this.m_timer != null)
                    {
                        this.m_timer.Destruct();
                        this.m_timer = null;
                    }

                    this.m_slots.Remove(index);
                    slot.Destruct();
                }
            }

            if (this.m_timer == null)
            {
                this.RestartTimer();
            }

            if (removed)
            {
                this.MergeSlots();
            }

            return removed;
        }

        // The training takes no time.
        private bool RestartTimer()
        {
            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

            if (this.GetCurrentlyTrainedUnit() == null)
            {
                return false;
            }

            this.m_timer = new LogicTimer();
            this.m_timer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
            return true;
        }

        public void SpeedUp()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            LogicComponentManager componentManager = this.m_level.GetComponentManagerById(this.m_villageType);

            int totalMaxHousing = componentManager.GetTotalMaxHousing(this.m_unitProductionType);
            int totalUsedCapacity = homeOwnerAvatar.GetCombatItemTotalCapacity(this.m_unitProductionType);
            int freeCapacity = totalMaxHousing - totalUsedCapacity;

            bool armyCampFull = false;

            while (!armyCampFull && this.m_slots.Size() > 0)
            {
                LogicUnitProductionSlot slot = this.m_slots[0];
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                int count = slot.GetCount();

                if (count <= 0)
                {
                    break;
                }

                armyCampFull = true;
                int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data));

                do
                {
                    freeCapacity -= housingSpace;

                    if (freeCapacity >= 0)
                    {
                        this.ProductionCompleted(true);
                        armyCampFull = false;
                    }
                } while (--count > 0);
            }
        }

        public LogicUnitProductionSlot GetUnit(int index)
        {
            if (index > -1 && this.m_slots.Size() > index)
            {
                return this.m_slots[index];
            }

            return null;
        }

        public void MergeSlots()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (this.m_slots.Size() > 0)
            {
                if (this.m_slots.Size() > 1)
                {
                    for (int i = 1; i < this.m_slots.Size(); i++)
                    {
                        LogicUnitProductionSlot slot1 = this.m_slots[i];
                        LogicUnitProductionSlot slot2 = this.m_slots[i - 1];

                        if (slot1.GetData() == slot2.GetData())
                        {
                            if (slot1.IsTerminate() == slot2.IsTerminate())
                            {
                                this.m_slots.Remove(i--);

                                slot2.SetCount(slot2.GetCount() + slot1.GetCount());
                                slot1.Destruct();
                                slot1 = null;
                            }
                        }
                    }
                }
            }

            LogicComponentManager componentManager = this.m_level.GetComponentManagerById(this.m_villageType);

            int usedCapacity = homeOwnerAvatar.GetCombatItemTotalCapacity(this.m_unitProductionType);
            int totalCapacity = componentManager.GetTotalMaxHousing(this.m_unitProductionType);
            int freeCapacity = totalCapacity - usedCapacity;

            for (int i = 0, j = freeCapacity; i < this.m_slots.Size(); i++)
            {
                LogicUnitProductionSlot slot = this.m_slots[i];
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                int count = slot.GetCount();
                int unitHousingSpace = LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data));
                int housingSpace = unitHousingSpace * count;

                if (j < housingSpace)
                {
                    if (count > 1)
                    {
                        int maxInProduction = j / unitHousingSpace;

                        if (maxInProduction > 0)
                        {
                            int inQueue = count - maxInProduction;

                            if (inQueue > 0)
                            {
                                slot.SetCount(maxInProduction);
                                this.m_slots.Add(i + 1, new LogicUnitProductionSlot(data, inQueue, slot.IsTerminate()));
                            }
                        }
                    }

                    break;
                }

                j -= housingSpace;
            }
        }

        public void StartProducingNextUnit()
        {
            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

            if (this.m_slots.Size() > 0)
            {
                LogicCombatItemData unitData = this.GetCurrentlyTrainedUnit();

                if (unitData != null)
                {
                    this.RemoveUnit(unitData, -1);
                }
            }
        }

        public bool TrainingFinished()
        {
            if (this.m_slots.Size() > 0)
            {
                LogicUnitProductionSlot prodSlot = this.GetCurrentlyTrainedSlot();
                int prodIdx = this.GetCurrentlyTrainedIndex();

                if (prodSlot != null)
                {
                    if (prodSlot.GetCount() == 1)
                    {
                        prodSlot.SetTerminate(true);
                    }
                    else
                    {
                        prodSlot.SetCount(prodSlot.GetCount() - 1);

                        LogicUnitProductionSlot previousSlot = this.m_slots[LogicMath.Max(prodIdx - 1, 0)];

                        if (previousSlot != null &&
                            previousSlot.IsTerminate() &&
                            previousSlot.GetData().GetGlobalID() == prodSlot.GetData().GetGlobalID())
                        {
                            previousSlot.SetCount(previousSlot.GetCount() + 1);
                        }
                        else
                        {
                            this.m_slots.Add(prodIdx, new LogicUnitProductionSlot(prodSlot.GetData(), 1, true));
                        }
                    }
                }
            }

            if (this.RestartTimer())
            {
                return true;
            }

            this.MergeSlots();
            return false;
        }

        public bool DragSlot(int slotIdx, int dragIdx)
        {
            if (slotIdx < 0 || slotIdx >= this.m_slots.Size())
            {
                return false;
            }

            LogicCombatItemData trainedUnit = this.GetCurrentlyTrainedUnit();
            LogicUnitProductionSlot slot = this.m_slots[slotIdx];
            int index = slotIdx <= dragIdx ? dragIdx - 1 : dragIdx;

            this.m_slots.Remove(slotIdx);

            if (slot == null || index < 0 || index > this.m_slots.Size())
            {
                return false;
            }

            this.m_slots.Add(index, slot);
            this.MergeSlots();

            int trainedIdx = this.GetCurrentlyTrainedIndex();

            if (trainedUnit != this.GetCurrentlyTrainedUnit() && (index >= trainedIdx || slotIdx == trainedIdx || dragIdx == trainedIdx))
            {
                this.RestartTimer();
            }

            return true;
        }

        public int AddUnitToQueue(LogicCombatItemData data)
        {
            if (data == null)
            {
                Debugger.Error("LogicUnitProduction - Trying to add nullptr character!");
                return -1;
            }

            if (!this.CanAddUnitToQueue(data, false))
            {
                return -1;
            }

            for (int i = this.m_slots.Size() - 1; i >= 0; i--)
            {
                LogicUnitProductionSlot slot = this.m_slots[i];

                if (slot != null)
                {
                    if (slot.GetData() == data)
                    {
                        slot.SetCount(slot.GetCount() + 1);
                        this.MergeSlots();
                        return i;
                    }

                    break;
                }
            }

            this.m_slots.Add(new LogicUnitProductionSlot(data, 1, false));
            this.MergeSlots();

            if (this.m_timer == null)
            {
                this.RestartTimer();
            }

            return this.m_slots.Size() - 1;
        }

        public int AddUnitToQueue(LogicCombatItemData data, int index, bool ignoreCapacity)
        {
            if (data == null)
            {
                Debugger.Error("LogicUnitProduction - Trying to add nullptr character!");
                return -1;
            }

            if (!this.CanAddUnitToQueue(data, ignoreCapacity))
            {
                return -1;
            }

            LogicCombatItemData trainedUnit = this.GetCurrentlyTrainedUnit();

            this.m_slots.Add(index, new LogicUnitProductionSlot(data, 1, false));
            this.MergeSlots();

            if (trainedUnit == null || trainedUnit != data && this.GetCurrentlyTrainedIndex() == index)
            {
                this.RestartTimer();
            }

            return index;
        }

        public bool CanAddUnitToQueue(LogicCombatItemData data, bool ignoreCapacity)
        {
            if (data == null)
            {
                Debugger.Error("Trying to add nullptr troop to UnitProduction");
                return false;
            }

            if (data.GetProductionQueueType() != this.m_unitProductionType)
            {
                Debugger.Error("Trying to add wrong unit type to UnitProduction");
                return false;
            }

            if (data.GetVillageType() != this.m_villageType)
            {
                Debugger.Error("Trying to add unit with wrong village type to UnitProduction");
                return false;
            }

            LogicBuilding productionHouse = this.m_level.GetGameObjectManagerAt(this.m_villageType).GetHighestBuilding(data.GetProductionHouseData());

            if (productionHouse == null || !data.IsUnlockedForProductionHouseLevel(productionHouse.GetUpgradeLevel(), this.m_level))
            {
                return false;
            }

            if (!this.m_level.GetMissionManager().IsTutorialCompleted() && this.IsTutorialCapacityFull())
            {
                return false;
            }

            int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data));

            return housingSpace <= this.GetMaxArmyCapacity() && (ignoreCapacity || housingSpace <= this.GetAvailableTrainingCapacity());
        }

        public bool CanBeBoosted()
        {
                        return this.m_boostTimer == null && this.GetMaxBoostTimeSecs() > 0 && this.GetBoostCost() > 0;
        }

        public int GetBoostCost()
        {
            return this.m_unitProductionType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL
                ? this.m_level.GetGameMode().GetCalendar().GetSpellProductionBoostCost()
                : this.m_level.GetGameMode().GetCalendar().GetUnitProductionBoostCost();
        }

        public void Boost(int boostSecs, bool booster)
        {
            if (boostSecs <= 0)
            {
                boostSecs = this.GetMaxBoostTimeSecs();
            }

            if (this.m_boostTimer != null)
            {
                if (booster)
                {
                    boostSecs += this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
                }

                this.m_boostTimer.Destruct();
                this.m_boostTimer = null;
            }

            this.m_boostTimer = new LogicTimer();
            this.m_boostTimer.StartTimer(boostSecs, this.m_level.GetLogicTime(), false, -1);
        }

        public void CancelBoost()
        {
            this.m_boostTimer?.Destruct();
            this.m_boostTimer = null;
        }

        public void StopBoost()
        {
            if (this.m_boostTimer != null && !this.m_boostPause)
            {
                this.m_boostPause = true;
            }
        }

        public int GetTotalCount()
        {
            int count = 0;

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                LogicUnitProductionSlot slot = this.m_slots[i];
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                count += LogicGamePlayUtil.GetHousingSpace(data, this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data)) * slot.GetCount();
            }

            return count;
        }

        public void FastForwardTime(int secs)
        {
            while (secs > 0 && this.GetCurrentlyTrainedUnit() != null)
            {
                if (this.m_timer == null)
                {
                    this.RestartTimer();
                }

                int remainingSecs = this.m_timer.GetRemainingSeconds(this.m_level.GetLogicTime());

                if (remainingSecs > secs)
                {
                    this.m_timer.StartTimer(remainingSecs - secs, this.m_level.GetLogicTime(), false, -1);
                    break;
                }

                secs -= remainingSecs;
                this.m_timer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                this.ProductionCompleted(false);
            }
        }

        public void LoadingFinished()
        {
            LogicCombatItemData unitData = this.GetWaitingForSpaceUnit();

            if (unitData != null)
            {
                this.ProductionCompleted(false);
            }
        }

        public void UnitRemoved()
        {
            LogicCombatItemData unitData = this.GetWaitingForSpaceUnit();

            if (unitData != null)
            {
                this.ProductionCompleted(false);
            }
        }

        public void Load(LogicJSONObject root)
        {
            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

            if (this.m_boostTimer != null)
            {
                this.m_boostTimer.Destruct();
                this.m_boostTimer = null;
            }

            for (int i = this.m_slots.Size() - 1; i >= 0; i--)
            {
                this.m_slots[i].Destruct();
                this.m_slots.Remove(i);
            }

            LogicJSONObject jsonObject = root.GetJSONObject("unit_prod");

            if (jsonObject != null)
            {
                LogicJSONArray slotArray = jsonObject.GetJSONArray("slots");

                if (slotArray != null)
                {
                    for (int i = 0; i < slotArray.Size(); i++)
                    {
                        LogicJSONObject slotObject = slotArray.GetJSONObject(i);

                        if (slotObject != null)
                        {
                            LogicJSONNumber dataObject = slotObject.GetJSONNumber("id");

                            if (dataObject != null)
                            {
                                LogicDataType type = this.m_unitProductionType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL ? LogicDataType.SPELL : LogicDataType.CHARACTER;
                                LogicData data = LogicDataTables.GetDataById(dataObject.GetIntValue(), type);

                                if (data != null)
                                {
                                    LogicJSONNumber countObject = slotObject.GetJSONNumber("cnt");
                                    LogicJSONBoolean termineObject = slotObject.GetJSONBoolean("t");

                                    if (countObject != null)
                                    {
                                        if (countObject.GetIntValue() > 0)
                                        {
                                            LogicUnitProductionSlot slot = new LogicUnitProductionSlot(data, countObject.GetIntValue(), false);

                                            if (termineObject != null)
                                            {
                                                slot.SetTerminate(termineObject.IsTrue());
                                            }

                                            this.m_slots.Add(slot);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (this.GetCurrentlyTrainedSlot() != null)
                {
                    this.m_timer = LogicTimer.Load(jsonObject, this.m_level.GetLogicTime(), "t", "t_end", "t_ff");
                    if (this.m_timer == null)
                    {
                        this.m_timer = new LogicTimer();
                        this.m_timer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                    }
                }
            }
            else
            {
                Debugger.Warning("LogicUnitProduction::load - Component wasn't found from the JSON");
            }
        }

        public void Save(LogicJSONObject root)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_slots.Size() > 0)
            {
                LogicJSONArray slotArray = new LogicJSONArray();

                for (int i = 0; i < this.m_slots.Size(); i++)
                {
                    LogicUnitProductionSlot slot = this.m_slots[i];

                    if (slot != null)
                    {
                        LogicJSONObject slotObject = new LogicJSONObject();

                        slotObject.Put("id", new LogicJSONNumber(slot.GetData().GetGlobalID()));
                        slotObject.Put("cnt", new LogicJSONNumber(slot.GetCount()));

                        if (slot.IsTerminate())
                        {
                            slotObject.Put("t", new LogicJSONBoolean(true));
                        }

                        slotArray.Add(slotObject);
                    }
                }

                jsonObject.Put("slots", slotArray);
            }

            if (this.m_timer != null)
            {
                jsonObject.Put("t", new LogicJSONNumber(this.m_timer.GetRemainingSeconds(this.m_level.GetLogicTime())));
                if (this.m_timer.GetEndTimestamp() != -1)
                    jsonObject.Put("t_end", new LogicJSONNumber(this.m_timer.GetEndTimestamp()));
                if (this.m_timer.GetFastForward() > 0)
                    jsonObject.Put("t_ff", new LogicJSONNumber(this.m_timer.GetFastForward()));
            }

            root.Put("unit_prod", jsonObject);
        }
    }
}