namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicUnitProductionComponent : LogicComponent
    {
        private LogicTimer m_timer;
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

        public int GetRemainingSeconds()
        {
            if (this.m_timer != null)
            {
                return this.m_timer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public int GetRemainingMS()
        {
            if (this.m_timer != null)
            {
                return this.m_timer.GetRemainingMS(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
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

        /// <summary>v17.360.13 LogicUnitProductionComponent::isWaitingForSpace (0x100B7F9CC)</summary>
        public bool IsWaitingForSpace()
        {
            return this.m_slots.Size() > 0 && this.GetRemainingSeconds() == 0 && this.m_nextProduction > 0;
        }

        /// <summary>v17.360.13 LogicUnitProductionComponent::migrateToNewTraining (0x100B7ECD4). The village trains the units from now on.</summary>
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
                this.m_timer = null;
                this.m_mode = true;
            }
        }

        private bool UnitFinished()
        {
            bool finished = this.m_parent.GetGameObjectManager().UnitFinished(this);
            this.m_nextProduction = finished ? 0 : 2000;
            return finished;
        }

        private int GetBoostMultiplier()
        {
            return this.m_productionType == 0
                ? LogicDataTables.GetGlobals().GetBarracksBoostNewMultiplier()
                : LogicDataTables.GetGlobals().GetSpellFactoryBoostNewMultiplier();
        }

        /// <summary>v17.360.13 LogicUnitProductionComponent::startProducingNextUnit (0x100B7FA40)</summary>
        public void StartProducingNextUnit()
        {
            this.m_timer = null;

            if (this.m_slots.Size() > 0)
            {
                this.m_slots[0].SetCount(this.m_slots[0].GetCount() - 1);

                if (this.m_slots[0].GetCount() == 0)
                {
                    this.m_slots.Remove(0);
                }

                if (this.m_slots.Size() > 0)
                {
                    LogicLevel level = this.m_parent.GetLevel();
                    LogicCombatItemData data = this.GetCurrentlyTrainedUnit();

                    this.m_timer = new LogicTimer();
                    this.m_timer.StartTimer(level.GetCalendar().GetTrainingTime(data, level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data)), level.GetLogicTime(), false, -1);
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

        /// <summary>v17.360.13 LogicUnitProductionComponent::fastForwardTime (0x100B7F05C)</summary>
        public override void FastForwardTime(int secs)
        {
            LogicLevel level = this.m_parent.GetLevel();
            int boostSecs = this.m_parent.GetRemainingBoostTime();

            if (boostSecs >= 1 && !this.m_parent.IsBoostPaused())
            {
                secs += (this.GetBoostMultiplier() - 1) * LogicMath.Min(secs, boostSecs);
            }

            while (secs > 0 && this.m_slots.Size() > 0)
            {
                int remainingSecs = this.m_timer.GetRemainingSeconds(level.GetLogicTime());

                if (remainingSecs > secs)
                {
                    this.m_timer.StartTimer(remainingSecs - secs, level.GetLogicTime(), false, -1);
                    break;
                }

                secs -= remainingSecs;
                this.m_timer.StartTimer(0, level.GetLogicTime(), false, -1);

                if (!this.UnitFinished())
                {
                    break;
                }
            }
        }

        /// <summary>v17.360.13 LogicUnitProductionComponent::tick (0x100B7EB5C)</summary>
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

            if (this.m_timer != null && this.m_parent.GetRemainingBoostTime() >= 1 && !this.m_parent.IsBoostPaused())
            {
                this.m_timer.FastForwardSubticks(4 * this.GetBoostMultiplier() - 4);
            }

            if (this.m_timer == null || this.GetRemainingSeconds() > 0)
            {
                this.m_nextProduction = 0;
                return;
            }

            this.m_nextProduction = LogicMath.Max(this.m_nextProduction - 64, 0);

            if (this.m_nextProduction == 0)
            {
                this.UnitFinished();
            }
        }

        public override void Load(LogicJSONObject root)
        {
            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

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

                if (this.m_slots.Size() > 0)
                {
                    LogicJSONNumber timeObject = jsonObject.GetJSONNumber("t");

                    if (timeObject != null)
                    {
                        this.m_timer = new LogicTimer();
                        this.m_timer.StartTimer(timeObject.GetIntValue(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
                    }
                    else
                    {
                        LogicCombatItemData data = (LogicCombatItemData) this.m_slots[0].GetData();
                        LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
                        int upgLevel = homeOwnerAvatar != null ? homeOwnerAvatar.GetUnitUpgradeLevel(data) : 0;

                        this.m_timer = new LogicTimer();
                        this.m_timer.StartTimer(this.m_parent.GetLevel().GetCalendar().GetTrainingTime(data, upgLevel), this.m_parent.GetLevel().GetLogicTime(), false, -1);
                    }
                }
            }
        }

        public override void Save(LogicJSONObject root, int villageType)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m", new LogicJSONNumber(1));
            jsonObject.Put("unit_type", new LogicJSONNumber(this.m_productionType));

            if (this.m_timer != null)
            {
                jsonObject.Put("t", new LogicJSONNumber(this.m_timer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime())));
            }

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