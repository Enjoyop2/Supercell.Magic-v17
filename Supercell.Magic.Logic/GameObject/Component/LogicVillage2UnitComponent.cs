namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>A Builder Base camp. Its unit is always at full strength: v17 has no training time or cost here.</summary>
    public sealed class LogicVillage2UnitComponent : LogicComponent
    {
        private LogicData m_slotData;
        private LogicCombatItemData m_unitData;

        private int m_unitCount;
        private bool m_refreshPending;

        public LogicVillage2UnitComponent(LogicGameObject gameObject) : base(gameObject)
        {
        }

        public void SetUnitType(LogicCombatItemData data)
        {
            this.m_unitData = data;
            this.m_unitCount = data != null ? this.GetMaxUnitCount(data) : 0;
            this.m_parent.GetLevel().GetHomeOwnerAvatar().SetBuilderBaseUnitSlot(this.m_slotData, data, this.GetStage());
        }

        public void RefreshUnitCount()
        {
            if (this.m_unitData != null)
            {
                this.SetUnitType(this.m_unitData);
            }
        }

        public int GetMaxUnitCount(LogicCombatItemData data)
        {
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();

            if (homeOwnerAvatar == null)
            {
                Debugger.Error("AVATAR = nullptr");
            }

            return ((LogicCharacterData) data).GetUnitsInCamp(homeOwnerAvatar.GetUnitUpgradeLevelWithBooster(data));
        }

        public void AssignFirstUnusedSlot(bool reassign)
        {
            if (reassign)
            {
                this.m_slotData = null;
            }
            else if (this.m_slotData != null)
            {
                return;
            }

            LogicArrayList<LogicComponent> components =
                this.m_parent.GetLevel().GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
            LogicDataTable slotTable = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);

            for (int i = 0; i < slotTable.GetItemCount(); i++)
            {
                LogicData slotData = slotTable.GetItemAt(i);

                if (!slotData.GetBooleanValue("Hero", 0) && !LogicVillage2UnitComponent.IsSlotUsed(components, slotData))
                {
                    this.m_slotData = slotData;
                    return;
                }
            }

            Debugger.Error("Failed to assign unit slot");
        }

        private static bool IsSlotUsed(LogicArrayList<LogicComponent> components, LogicData slotData)
        {
            for (int i = 0; i < components.Size(); i++)
            {
                if (((LogicVillage2UnitComponent) components[i]).m_slotData == slotData)
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsReinforcementCamp()
        {
            return this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING &&
                   ((LogicBuilding) this.m_parent).GetBuildingData().GetArmySlotType() == LogicArmySlotType.REINFORCEMENT;
        }

        public int GetStage()
        {
            return this.IsReinforcementCamp() ? this.m_parent.GetStage() : 0;
        }

        public bool IsEmpty()
        {
            return this.m_unitData == null || this.m_unitCount == 0;
        }

        public LogicData GetSlotData()
        {
            return this.m_slotData;
        }

        public LogicCombatItemData GetUnitData()
        {
            return this.m_unitData;
        }

        public int GetUnitCount()
        {
            return this.m_unitCount;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.VILLAGE2_UNIT;
        }

        public override void Tick()
        {
            if (this.m_refreshPending && this.m_parent.GetLevel().GetState() == 1)
            {
                this.RefreshUnitCount();
                this.m_refreshPending = false;
            }
        }

        public override void LoadingFinished()
        {
            this.m_refreshPending = true;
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
                this.m_unitData = (LogicCombatItemData) LogicDataTables.GetDataById(unitArray.GetJSONNumber(0).GetIntValue(), LogicDataType.CHARACTER);

                if (this.m_unitData == null)
                {
                    Debugger.Error("LogicVillage2UnitComponent::load - Character data is nullptr!");
                }
            }

            LogicJSONNumber slotObject = campObject.GetJSONNumber("slot");

            if (slotObject != null)
            {
                int slot = slotObject.GetIntValue();
                LogicDataTable slotTable = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);
                this.m_slotData = slot >= 0 && slot < slotTable.GetItemCount() ? slotTable.GetItemAt(slot) : null;
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            LogicJSONObject campObject = new LogicJSONObject();

            if (this.m_unitData != null)
            {
                LogicJSONArray unitArray = new LogicJSONArray();
                unitArray.Add(new LogicJSONNumber(this.m_unitData.GetGlobalID()));
                unitArray.Add(new LogicJSONNumber(this.m_unitCount));
                campObject.Put("unit", unitArray);
            }

            if (this.m_slotData != null)
            {
                campObject.Put("slot", new LogicJSONNumber(this.m_slotData.GetInstanceID()));
            }

            jsonObject.Put("up2", campObject);
        }
    }
}
