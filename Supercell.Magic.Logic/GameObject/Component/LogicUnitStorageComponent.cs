using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public class LogicUnitStorageComponent : LogicComponent
	{
		private int i_storageType;
		private int i_maxCapacity;

		private LogicArrayList<LogicUnitSlot> m_slots;

		public LogicUnitStorageComponent(LogicGameObject gameObject, int capacity) : base(gameObject)
		{
			m_slots = new LogicArrayList<LogicUnitSlot>();
			i_maxCapacity = capacity;
			SetStorageType(gameObject);
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_slots != null)
			{
				for (int i = m_slots.Size() - 1; i >= 0; i--)
				{
					m_slots[i].Destruct();
					m_slots.Remove(i);
				}

				m_slots = null;
			}
		}

		public LogicArrayList<LogicUnitSlot> GetSlots()
		{
			return m_slots;
		}

		public int GetStorageType()
		{
			return i_storageType;
		}

		public void SetStorageType(LogicGameObject gameObject)
		{
			i_storageType = 0;

			if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				LogicBuildingData buildingData = ((LogicBuilding)gameObject).GetBuildingData();
				i_storageType = buildingData.IsForgesSpells() ? 1 : buildingData.GetProducesUnitsOfType() == 3 ? 3 : 0;
			}
		}

		public int GetMaxCapacity()
		{
			return i_maxCapacity;
		}

		public void SetMaxCapacity(int capacity)
		{
			i_maxCapacity = capacity;
		}

		public int GetUnusedCapacity()
		{
			return LogicMath.Max(i_maxCapacity - GetUsedCapacity(), 0);
		}

		public int GetUsedCapacity()
		{
			int usedCapacity = 0;

			for (int i = 0; i < m_slots.Size(); i++)
			{
				LogicUnitSlot unitSlot = m_slots[i];
				LogicCombatItemData combatItemData = (LogicCombatItemData)unitSlot.GetData();

				usedCapacity += combatItemData.GetHousingSpace() * unitSlot.GetCount();
			}

			return usedCapacity;
		}

		public bool CanAddUnit(LogicCombatItemData data)
		{
			// v17.360.13 LogicUnitStorageComponent::canAddUnit (0x100B81104)
			if (m_parent.GetLevel().GetMatchType() == 2)
			{
				return true;
			}

			if (data.GetProductionQueueType() != i_storageType)
			{
				return false;
			}

			if (GetComponentType() != LogicComponentType.UNIT_STORAGE)
			{
				return i_maxCapacity >= data.GetHousingSpace() + GetUsedCapacity();
			}

			LogicComponentManager componentManager = m_parent.GetComponentManager();

			return GetUsedCapacity() < i_maxCapacity &&
				   componentManager.GetTotalMaxHousing(i_storageType) >= componentManager.GetTotalUsedHousing(i_storageType) + data.GetHousingSpace();
		}

		public void AddUnit(LogicCombatItemData data)
		{
			AddUnitImpl(data, -1);
		}

		public void AddUnitImpl(LogicCombatItemData data, int upgLevel)
		{
			// v17.360.13 LogicUnitStorageComponent::addUnitImpl
			if (data == null)
			{
				Debugger.Error("LogicUnitStorageComponent::addUnit called with CharacterData NULL");
			}

			if (CanAddUnit(data))
			{
				int index = GetUnitTypeIndex(data, upgLevel);

				if (index != -1)
				{
					m_slots[index].SetCount(m_slots[index].GetCount() + 1);
				}
				else
				{
					m_slots.Add(new LogicUnitSlot(data, upgLevel, 1));
				}
			}
		}

		public void RemoveAllUnits()
		{
			for (int i = m_slots.Size() - 1; i >= 0; i--)
			{
				m_slots[i].Destruct();
				m_slots.Remove(i);
			}
		}

		public void RemoveUnits(LogicCombatItemData data, int count)
		{
			RemoveUnitsImpl(data, -1, count);
		}

		public void RemoveUnits(LogicCombatItemData data, int upgLevel, int count)
		{
			RemoveUnitsImpl(data, upgLevel, count);
		}

		private void RemoveUnitsImpl(LogicCombatItemData data, int upgLevel, int count)
		{
			if (data != null)
			{
				int index = GetUnitTypeIndex(data, upgLevel);

				if (index != -1)
				{
					LogicUnitSlot slot = m_slots[index];

					if (slot.GetCount() - count <= 0)
					{
						m_slots[index].Destruct();
						m_slots.Remove(index);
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
			LogicUnitSlot.SortArray(m_slots);
		}

		public int GetUnitTypeCount()
		{
			return m_slots.Size();
		}

		public LogicCombatItemData GetUnitType(int idx)
		{
			return (LogicCombatItemData)m_slots[idx].GetData();
		}

		public int GetUnitCount(int idx)
		{
			return m_slots[idx].GetCount();
		}

		public int GetUnitLevel(int idx)
		{
			return m_slots[idx].GetLevel();
		}

		public int GetUnitTypeIndex(LogicCombatItemData data)
		{
			if (data.GetProductionQueueType() == i_storageType)
			{
				for (int i = 0; i < m_slots.Size(); i++)
				{
					if (m_slots[i].GetData() == data)
					{
						return i;
					}
				}
			}

			return -1;
		}

		public int GetUnitTypeIndex(LogicCombatItemData data, int upgLevel)
		{
			if (data.GetProductionQueueType() == i_storageType)
			{
				for (int i = 0; i < m_slots.Size(); i++)
				{
					if (m_slots[i].GetData() == data && m_slots[i].GetLevel() == upgLevel)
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

			for (int i = 0; i < m_slots.Size(); i++)
			{
				LogicUnitSlot slot = m_slots[i];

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
				if (m_slots.Size() > 0)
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

								m_slots.Add(new LogicUnitSlot(data, -1, countObject.GetIntValue()));
							}
						}
					}
				}
			}
		}

		public bool IsEmpty()
		{
			for (int i = 0; i < m_slots.Size(); i++)
			{
				if (m_slots[i].GetCount() > 0)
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