using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>A Builder Base camp. Its unit is always at full strength: v17 has no training time or cost here.</summary>
	public sealed class LogicVillage2UnitComponent : LogicComponent
	{
		private LogicData m_slotData;
		private LogicCombatItemData m_unitData;

		private int i_unitCount;
		private bool b_refreshPending;

		public LogicVillage2UnitComponent(LogicGameObject gameObject) : base(gameObject)
		{
		}

		public void SetUnitType(LogicCombatItemData data)
		{
			m_unitData = data;
			i_unitCount = data != null ? GetMaxUnitCount(data) : 0;
			m_parent.GetLevel().GetHomeOwnerAvatar().SetBuilderBaseUnitSlot(m_slotData, data, GetStage());
		}

		public void RefreshUnitCount()
		{
			if (m_unitData != null)
			{
				SetUnitType(m_unitData);
			}
		}

		public int GetMaxUnitCount(LogicCombatItemData data)
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			if (homeOwnerAvatar == null)
			{
				Debugger.Error("AVATAR = nullptr");
			}

			return ((LogicCharacterData)data).GetUnitsInCamp(homeOwnerAvatar.GetUnitUpgradeLevelWithBooster(data));
		}

		public void AssignFirstUnusedSlot(bool reassign)
		{
			if (reassign)
			{
				m_slotData = null;
			}
			else if (m_slotData != null)
			{
				return;
			}

			LogicArrayList<LogicComponent> components =
				m_parent.GetLevel().GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
			LogicDataTable slotTable = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);

			for (int i = 0; i < slotTable.GetItemCount(); i++)
			{
				LogicData slotData = slotTable.GetItemAt(i);

				if (!slotData.GetBooleanValue("Hero", 0) && !LogicVillage2UnitComponent.IsSlotUsed(components, slotData))
				{
					m_slotData = slotData;
					return;
				}
			}

			Debugger.Error("Failed to assign unit slot");
		}

		private static bool IsSlotUsed(LogicArrayList<LogicComponent> components, LogicData slotData)
		{
			for (int i = 0; i < components.Size(); i++)
			{
				if (((LogicVillage2UnitComponent)components[i]).m_slotData == slotData)
				{
					return true;
				}
			}

			return false;
		}

		public bool IsReinforcementCamp()
		{
			return m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING &&
				   ((LogicBuilding)m_parent).GetBuildingData().GetArmySlotType() == LogicArmySlotType.REINFORCEMENT;
		}

		public int GetStage()
		{
			return IsReinforcementCamp() ? m_parent.GetStage() : 0;
		}

		public bool IsEmpty()
		{
			return m_unitData == null || i_unitCount == 0;
		}

		public LogicData GetSlotData()
		{
			return m_slotData;
		}

		public LogicCombatItemData GetUnitData()
		{
			return m_unitData;
		}

		public int GetUnitCount()
		{
			return i_unitCount;
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.VILLAGE2_UNIT;
		}

		public override void Tick()
		{
			if (b_refreshPending && m_parent.GetLevel().GetState() == 1)
			{
				RefreshUnitCount();
				b_refreshPending = false;
			}
		}

		public override void LoadingFinished()
		{
			b_refreshPending = true;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject campObject = jsonObject.GetJSONObject("up2");

			if (campObject == null)
			{
				return;
			}

			LogicJSONArray unitArray = campObject.GetJSONArray("unit");

			if (unitArray != null && unitArray.Size() >= 2)
			{
				m_unitData = (LogicCombatItemData)LogicDataTables.GetDataById(unitArray.GetJSONNumber(0).GetIntValue(), LogicDataType.CHARACTER);

				if (m_unitData == null)
				{
					Debugger.Error("LogicVillage2UnitComponent::load - Character data is nullptr!");
				}
			}

			LogicJSONNumber slotObject = campObject.GetJSONNumber("slot");

			if (slotObject != null)
			{
				int slot = slotObject.GetIntValue();
				LogicDataTable slotTable = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);
				m_slotData = slot >= 0 && slot < slotTable.GetItemCount() ? slotTable.GetItemAt(slot) : null;
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			LogicJSONObject campObject = new LogicJSONObject();

			if (m_unitData != null)
			{
				LogicJSONArray unitArray = new LogicJSONArray();
				unitArray.Add(new LogicJSONNumber(m_unitData.GetGlobalID()));
				unitArray.Add(new LogicJSONNumber(i_unitCount));
				campObject.Put("unit", unitArray);
			}

			if (m_slotData != null)
			{
				campObject.Put("slot", new LogicJSONNumber(m_slotData.GetInstanceID()));
			}

			jsonObject.Put("up2", campObject);
		}
	}
}