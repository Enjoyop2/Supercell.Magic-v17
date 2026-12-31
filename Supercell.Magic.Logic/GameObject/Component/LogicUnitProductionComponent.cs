namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicUnitProductionComponent : LogicComponent
    {
        private readonly LogicArrayList<LogicDataSlot> m_slots;

        private bool m_mode;
        private int m_nextProduction;
        private int m_productionType;

        public LogicUnitProductionComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_slots = new LogicArrayList<LogicDataSlot>();
            this.SetProductionType(gameObject);
        }

        public void SetProductionType(LogicGameObject gameObject)
        {
            this.m_productionType = 0;

            if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
            {
                this.m_productionType = ((LogicBuilding) gameObject).GetBuildingData().GetUnitProductionType();
            }
        }

        public int GetProductionType()
        {
            return this.m_productionType;
        }

        public LogicCombatItemData GetCurrentlyTrainedUnit()
        {
            if (this.m_slots.Size() > 0)
            {
                return (LogicCombatItemData) this.m_slots[0].GetData();
            }

            return null;
        }

        public bool ContainsUnit(LogicCombatItemData data)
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

        public bool IsWaitingForSpace()
        {
            return this.m_slots.Size() > 0 && this.m_nextProduction > 0;
        }

        private void MigrateToNewTraining()
        {
            LogicUnitProduction unitProduction = this.m_parent.GetLevel().GetGameObjectManagerAt(0).GetUnitProduction(this.m_productionType);

            if (unitProduction != null)
            {
                if (this.m_parent.GetRemainingBoostTime() >= 1)
                {
                    unitProduction.Boost(-1, false);
                    unitProduction.SetBoostPause(true);
                }

                for (int i = 0; i < this.m_slots.Size(); i++)
                {
                    for (int j = 0; j < this.m_slots[i].GetCount(); j++)
                    {
                        unitProduction.AddUnitToQueue((LogicCombatItemData) this.m_slots[i].GetData());
                    }
                }

                this.m_slots.Clear();
                this.m_mode = true;
            }
        }

        public void StartProducingNextUnit()
        {
            if (this.m_slots.Size() > 0)
            {
                this.m_slots[0].SetCount(this.m_slots[0].GetCount() - 1);

                if (this.m_slots[0].GetCount() == 0)
                {
                    this.m_slots.Remove(0);
                }

                for (int i = this.m_slots.Size() - 1; i > 0; i--)
                {
                    if (this.m_slots[i].GetData() == this.m_slots[i - 1].GetData())
                    {
                        this.m_slots[i - 1].SetCount(this.m_slots[i - 1].GetCount() + this.m_slots[i].GetCount());
                        this.m_slots.Remove(i);
                    }
                }
            }
        }

        public override void FastForwardTime(int time)
        {
            bool finished = true;

            while (finished && this.GetCurrentlyTrainedUnit() != null)
            {
                finished = this.m_parent.GetGameObjectManager().UnitFinished(this);
                this.m_nextProduction = finished ? 0 : 2000;
            }
        }

        public override void Tick()
        {
            if (!this.m_mode && this.m_parent.GetLevel().GetState() == 1 && LogicDataTables.GetGlobals().DoMigrationFromOldTrainingToNew())
            {
                this.MigrateToNewTraining();

                if (!this.m_mode)
                {
                    return;
                }
            }

            if (this.GetCurrentlyTrainedUnit() == null)
            {
                this.m_nextProduction = 0;
                return;
            }

            this.m_nextProduction = LogicMath.Max(this.m_nextProduction - 64, 0);
            if (this.m_nextProduction == 0)
            {
                bool finished = this.m_parent.GetGameObjectManager().UnitFinished(this);
                this.m_nextProduction = finished ? 0 : 2000;
            }
        }

        public override void Load(LogicJSONObject root)
        {
            for (int i = this.m_slots.Size() - 1; i >= 0; i--)
            {
                this.m_slots[i].Destruct();
                this.m_slots.Remove(i);
            }

            LogicJSONObject jsonObject = root.GetJSONObject("unit_prod");

            if (jsonObject != null)
            {
                this.m_mode = jsonObject.GetJSONNumber("m") != null;

                LogicJSONNumber unitTypeObject = jsonObject.GetJSONNumber("unit_type");

                this.m_productionType = unitTypeObject != null ? unitTypeObject.GetIntValue() : 0;

                LogicJSONArray slotArray = jsonObject.GetJSONArray("slots");

                if (slotArray != null)
                {
                    for (int i = 0; i < slotArray.Size(); i++)
                    {
                        LogicJSONObject slotObject = slotArray.GetJSONObject(i);

                        if (slotObject != null)
                        {
                            LogicJSONNumber idObject = slotObject.GetJSONNumber("id");

                            if (idObject != null)
                            {
                                LogicData data = LogicDataTables.GetDataById(idObject.GetIntValue(),
                                                                             this.m_productionType == 0 || this.m_productionType == 3 ? LogicDataType.CHARACTER : LogicDataType.SPELL);

                                if (data != null)
                                {
                                    LogicJSONNumber countObject = slotObject.GetJSONNumber("cnt");

                                    if (countObject != null)
                                    {
                                        if (countObject.GetIntValue() > 0)
                                        {
                                            this.m_slots.Add(new LogicDataSlot(data, countObject.GetIntValue()));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public override void Save(LogicJSONObject root, int villageType)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m", new LogicJSONNumber(1));
            jsonObject.Put("unit_type", new LogicJSONNumber(this.m_productionType));

            if (this.m_slots.Size() > 0)
            {
                LogicJSONArray slotArray = new LogicJSONArray();

                for (int i = 0; i < this.m_slots.Size(); i++)
                {
                    LogicDataSlot slot = this.m_slots[i];
                    LogicJSONObject slotObject = new LogicJSONObject();

                    slotObject.Put("id", new LogicJSONNumber(slot.GetData().GetGlobalID()));
                    slotObject.Put("cnt", new LogicJSONNumber(slot.GetCount()));

                    slotArray.Add(slotObject);
                }

                jsonObject.Put("slots", slotArray);
            }

            root.Put("unit_prod", jsonObject);
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.UNIT_PRODUCTION;
        }
    }
}