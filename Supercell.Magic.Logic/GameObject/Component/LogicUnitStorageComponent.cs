namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicUnitStorageComponent : LogicComponent
    {
        private int m_storageType;
        private int m_maxCapacity;

        private LogicArrayList<LogicUnitSlot> m_slots;

        public LogicUnitStorageComponent(LogicGameObject gameObject, int capacity) : base(gameObject)
        {
            this.m_slots = new LogicArrayList<LogicUnitSlot>();
            this.m_maxCapacity = capacity;
            this.SetStorageType(gameObject);
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_slots != null)
            {
                for (int i = this.m_slots.Size() - 1; i >= 0; i--)
                {
                    this.m_slots[i].Destruct();
                    this.m_slots.Remove(i);
                }

                this.m_slots = null;
            }
        }

        public LogicArrayList<LogicUnitSlot> GetSlots()
        {
            return this.m_slots;
        }

        public int GetStorageType()
        {
            return this.m_storageType;
        }

        public void SetStorageType(LogicGameObject gameObject)
        {
            this.m_storageType = 0;

            if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                LogicBuildingData buildingData = ((LogicBuilding) gameObject).GetBuildingData();
                this.m_storageType = buildingData.IsForgesSpells() ? 1 : buildingData.GetProducesUnitsOfType() == 3 ? 3 : 0;
            }
        }

        public int GetMaxCapacity()
        {
            return this.m_maxCapacity;
        }

        public void SetMaxCapacity(int capacity)
        {
            this.m_maxCapacity = capacity;
        }

        public int GetUnusedCapacity()
        {
            return LogicMath.Max(this.m_maxCapacity - this.GetUsedCapacity(), 0);
        }

        public int GetUsedCapacity()
        {
            int usedCapacity = 0;

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                LogicUnitSlot unitSlot = this.m_slots[i];
                LogicCombatItemData combatItemData = (LogicCombatItemData) unitSlot.GetData();

                usedCapacity += this.GetHousingSpace(combatItemData, unitSlot.GetLevel()) * unitSlot.GetCount();
            }

            return usedCapacity;
        }

        private int GetHousingSpace(LogicCombatItemData data, int level)
        {
            if (level == -1)
            {
                level = this.m_parent.GetLevel().GetHomeOwnerAvatar()?.GetUnitUpgradeLevel(data) ?? 0;
            }
            return data.GetClampedIntegerValue("HousingSpace", LogicMath.Max(0, level));
        }

        public bool CanAddUnit(LogicCombatItemData data, int upgLevel = -1)
        {
            if (this.m_parent.GetLevel().GetMatchType() == 2)
            {
                return true;
            }

            if (data.GetProductionQueueType() != this.m_storageType)
            {
                return false;
            }

            if (this.GetComponentType() != LogicComponentType.UNIT_STORAGE)
            {
                return this.m_maxCapacity >= this.GetHousingSpace(data, upgLevel) + this.GetUsedCapacity();
            }

            LogicComponentManager componentManager = this.m_parent.GetComponentManager();

            return this.GetUsedCapacity() < this.m_maxCapacity &&
                   componentManager.GetTotalMaxHousing(this.m_storageType) >= componentManager.GetTotalUsedHousing(this.m_storageType) + this.GetHousingSpace(data, upgLevel);
        }

        public void AddUnit(LogicCombatItemData data)
        {
            this.AddUnitImpl(data, -1);
        }

        public void AddUnitImpl(LogicCombatItemData data, int upgLevel)
        {
            if (data == null)
            {
                Debugger.Error("LogicUnitStorageComponent::addUnit called with CharacterData NULL");
            }

            if (this.CanAddUnit(data, upgLevel))
            {
                int index = this.GetUnitTypeIndex(data, upgLevel);

                if (index != -1)
                {
                    this.m_slots[index].SetCount(this.m_slots[index].GetCount() + 1);
                }
                else
                {
                    this.m_slots.Add(new LogicUnitSlot(data, upgLevel, 1));
                }
            }
        }

        public void RemoveAllUnits()
        {
            for (int i = this.m_slots.Size() - 1; i >= 0; i--)
            {
                this.m_slots[i].Destruct();
                this.m_slots.Remove(i);
            }
        }

        public void RemoveUnits(LogicCombatItemData data, int count)
        {
            this.RemoveUnitsImpl(data, -1, count);
        }

        public void RemoveUnits(LogicCombatItemData data, int upgLevel, int count)
        {
            this.RemoveUnitsImpl(data, upgLevel, count);
        }

        private void RemoveUnitsImpl(LogicCombatItemData data, int upgLevel, int count)
        {
            if (data != null)
            {
                int index = this.GetUnitTypeIndex(data, upgLevel);

                if (index != -1)
                {
                    LogicUnitSlot slot = this.m_slots[index];

                    if (slot.GetCount() - count <= 0)
                    {
                        this.m_slots[index].Destruct();
                        this.m_slots.Remove(index);
                    }
                    else
                    {
                        slot.SetCount(slot.GetCount() - count);
                    }

                    Debugger.Print("LogicUnitStorageComponent::removeUnitsImpl remove " + count + " units");
                }
                else
                {
                    Debugger.Error("LogicUnitStorageComponent::removeUnitsImpl No units with the given type found");
                }
            }
            else
            {
                Debugger.Error("LogicUnitStorageComponent::removeUnits called with CharacterData NULL");
            }
        }

        public void SortUnits()
        {
            LogicUnitSlot.SortArray(this.m_slots);
        }

        public int GetUnitTypeCount()
        {
            return this.m_slots.Size();
        }

        public LogicCombatItemData GetUnitType(int idx)
        {
            return (LogicCombatItemData) this.m_slots[idx].GetData();
        }

        public int GetUnitCount(int idx)
        {
            return this.m_slots[idx].GetCount();
        }

        public int GetUnitLevel(int idx)
        {
            return this.m_slots[idx].GetLevel();
        }

        public int GetUnitTypeIndex(LogicCombatItemData data)
        {
            if (data.GetProductionQueueType() == this.m_storageType)
            {
                for (int i = 0; i < this.m_slots.Size(); i++)
                {
                    if (this.m_slots[i].GetData() == data)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        public int GetUnitTypeIndex(LogicCombatItemData data, int upgLevel)
        {
            if (data.GetProductionQueueType() == this.m_storageType)
            {
                for (int i = 0; i < this.m_slots.Size(); i++)
                {
                    if (this.m_slots[i].GetData() == data && this.m_slots[i].GetLevel() == upgLevel)
                    {
                        return i;
                    }
                }
            }

            return -1;
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            LogicJSONArray unitArray = new LogicJSONArray();

            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                LogicUnitSlot slot = this.m_slots[i];

                if (slot.GetData() != null && slot.GetCount() > 0)
                {
                    if (slot.GetLevel() != -1)
                    {
                        Debugger.Error("Invalid unit level.");
                    }

                    LogicJSONArray unitObject = new LogicJSONArray(2);
                    unitObject.Add(new LogicJSONNumber(slot.GetData().GetGlobalID()));
                    unitObject.Add(new LogicJSONNumber(slot.GetCount()));
                    unitArray.Add(unitObject);
                }
            }

            jsonObject.Put("units", unitArray);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray unitArray = jsonObject.GetJSONArray("units");

            if (unitArray != null)
            {
                if (this.m_slots.Size() > 0)
                {
                    Debugger.Error("LogicUnitStorageComponent::load - Unit array size > 0!");
                }

                for (int i = 0, size = unitArray.Size(); i < size; i++)
                {
                    LogicJSONArray unitObject = unitArray.GetJSONArray(i);

                    if (unitObject != null && unitObject.Size() > 1)
                    {
                        LogicJSONNumber dataObject = unitObject.GetJSONNumber(0);
                        LogicJSONNumber countObject = unitObject.GetJSONNumber(1);

                        if (dataObject != null)
                        {
                            if (countObject != null)
                            {
                                LogicData data = LogicDataTables.GetDataById(dataObject.GetIntValue());

                                if (data == null)
                                {
                                    Debugger.Error("LogicUnitStorageComponent::load - Character data is NULL!");
                                }

                                this.m_slots.Add(new LogicUnitSlot(data, -1, countObject.GetIntValue()));
                            }
                        }
                    }
                }
            }
        }

        public bool IsEmpty()
        {
            for (int i = 0; i < this.m_slots.Size(); i++)
            {
                if (this.m_slots[i].GetCount() > 0)
                {
                    return false;
                }
            }

            return true;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.UNIT_STORAGE;
        }
    }
}