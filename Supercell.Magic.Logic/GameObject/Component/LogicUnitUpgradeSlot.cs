namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>One unit being researched in a laboratory or pet house, with its timer.</summary>
    public sealed class LogicUnitUpgradeSlot
    {
        private readonly LogicBuilding m_building;

        private LogicTimer m_timer;
        private LogicCombatItemData m_unit;
        private int m_unitType;

        public LogicUnitUpgradeSlot(LogicBuilding building)
        {
            this.m_building = building;
        }

        public LogicCombatItemData GetUnit()
        {
            return this.m_unit;
        }

        public LogicTimer GetTimer()
        {
            return this.m_timer;
        }

        public void Tick()
        {
            if (this.m_timer != null)
            {
                LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_timer, this.m_building.GetLevel(), this.m_building.GetBuildingData().GetVillageType());

                if (this.m_building.GetRemainingBoostTime() >= 1 && !this.m_building.IsBoostPaused())
                {
                    this.m_timer.SetFastForward(this.m_timer.GetFastForward() + 4 * this.m_building.GetBoostMultiplier() - 4);
                }
            }
        }

        public void Save(LogicJSONObject jsonObject)
        {
            if (this.m_timer != null && this.m_unit != null)
            {
                jsonObject.Put("unit_type", new LogicJSONNumber(this.m_unitType));
                jsonObject.Put("t", new LogicJSONNumber(this.GetRemainingSeconds()));
                jsonObject.Put("id", new LogicJSONNumber(this.m_unit.GetGlobalID()));

                if (this.m_timer.GetEndTimestamp() != -1)
                {
                    jsonObject.Put("t_end", new LogicJSONNumber(this.m_timer.GetEndTimestamp()));
                }

                if (this.m_timer.GetFastForward() > 0)
                {
                    jsonObject.Put("t_ff", new LogicJSONNumber(this.m_timer.GetFastForward()));
                }
            }
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.StopUpgrading();

            if (jsonObject == null)
            {
                return;
            }

            LogicJSONNumber unitTypeObject = jsonObject.GetJSONNumber("unit_type");
            LogicJSONNumber idObject = jsonObject.GetJSONNumber("id");
            LogicJSONNumber timerObject = jsonObject.GetJSONNumber("t");
            LogicJSONNumber timerEndObject = jsonObject.GetJSONNumber("t_end");
            LogicJSONNumber timerFastForwardObject = jsonObject.GetJSONNumber("t_ff");

            this.m_unitType = unitTypeObject != null ? unitTypeObject.GetIntValue() : 0;

            if (idObject == null || timerObject == null)
            {
                return;
            }

            LogicDataType dataType;

            switch (this.m_unitType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    dataType = LogicDataType.CHARACTER;
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    dataType = LogicDataType.SPELL;
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
                    dataType = LogicDataType.PET;
                    break;
                default:
                    return;
            }

            this.m_unit = (LogicCombatItemData) LogicDataTables.GetDataById(idObject.GetIntValue(), dataType);

            if (this.m_unit != null)
            {
                this.m_timer = new LogicTimer();
                this.m_timer.StartTimer(timerObject.GetIntValue(), this.m_building.GetLevel().GetLogicTime(), false, -1);

                if (timerEndObject != null)
                {
                    this.m_timer.SetEndTimestamp(timerEndObject.GetIntValue());
                }

                if (timerFastForwardObject != null)
                {
                    this.m_timer.SetFastForward(timerFastForwardObject.GetIntValue());
                }
            }
        }

        public void StartUpgrading(LogicCombatItemData data)
        {
            LogicLevel level = this.m_building.GetLevel();

            this.m_unit = data;
            this.m_unitType = data.GetCombatItemType();
            this.m_timer = new LogicTimer();
            this.m_timer.StartTimer(this.GetUpgradeTime(), level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
        }

        public void StopUpgrading()
        {
            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

            this.m_unit = null;
            this.m_unitType = 0;
        }

        /// <summary>
        /// v17.360.13 LogicUnitUpgradeSlot::canUpgrade. Does not say whether the slot is free.
        /// </summary>
        public bool CanUpgrade(LogicCombatItemData data)
        {
            if (data == null || data.UseUpgradeLevelByTownHall() || data.IsEnabledBySuperLicence())
            {
                return false;
            }

            if (this.m_building.IsLocked() || this.m_building.IsConstructing() && !this.m_building.IsUpgrading())
            {
                return false;
            }

            bool petHouse = this.m_building.GetBuildingData().IsPetShop();

            switch (data.GetCombatItemType())
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_HERO:
                    return false;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
                    LogicPetData petData = (LogicPetData) data;

                    if (petData.IsSecondaryTroop() || petData.IsDeprecated() || !petHouse)
                    {
                        return false;
                    }

                    break;
                default:
                    if (petHouse || !this.m_building.GetLevel().GetCalendar().IsProductionEnabled(data))
                    {
                        return false;
                    }

                    break;
            }

            if (this.m_building.GetVillageType() != data.GetVillageType())
            {
                return false;
            }

            int upgradeLevel = this.m_building.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(data);

            return upgradeLevel < data.GetUpgradeLevelCount() - 1 &&
                   this.m_building.GetComponentManager().GetMaxUnitProductionBuildingLevel(data.GetProductionHouseData()) >= data.GetRequiredProductionHouseLevel() &&
                   this.m_building.GetUpgradeLevel() >= data.GetRequiredLaboratoryLevel(upgradeLevel + 1);
        }

        public void FastForwardTime(int time)
        {
            if (this.m_timer == null)
            {
                return;
            }

            LogicLevel level = this.m_building.GetLevel();

            if (this.m_timer.GetEndTimestamp() == -1)
            {
                this.m_timer.StartTimer(this.GetRemainingSeconds() - time, level.GetLogicTime(), false, -1);
            }
            else
            {
                this.m_timer.AdjustEndSubtick(level);
            }

            LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(this.m_timer, time, level, this.m_building.GetBuildingData().GetVillageType());

            int boostTime = this.m_building.GetRemainingBoostTime();
            int boostMultiplier = this.m_building.GetBoostMultiplier();

            if (boostTime >= 1 && boostMultiplier >= 2 && !this.m_building.IsBoostPaused())
            {
                this.m_timer.AddSpecialFastForwardedSeconds(LogicMath.Min(time, boostTime) * (boostMultiplier - 1));
            }
        }

        public void LoadingFinished()
        {
            if (this.m_timer == null)
            {
                return;
            }

            LogicLevel level = this.m_building.GetLevel();
            int remainingSecs = this.GetRemainingSeconds();
            int totalSecs = this.GetUpgradeTime();

            if (!LogicDataTables.GetGlobals().ClampUpgradeTimes())
            {
                this.m_timer.StartTimer(LogicMath.Min(remainingSecs, totalSecs), level.GetLogicTime(), false, -1);
            }
            else if (remainingSecs > totalSecs)
            {
                this.m_timer.StartTimer(totalSecs, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
            }
        }

        public int GetRemainingMS()
        {
            return this.m_timer != null ? this.m_timer.GetRemainingMS(this.m_building.GetLevel().GetLogicTime()) : 0;
        }

        public int GetRemainingSeconds()
        {
            return this.m_timer != null ? this.m_timer.GetRemainingSeconds(this.m_building.GetLevel().GetLogicTime()) : 0;
        }

        public int GetUpgradeTime()
        {
            return this.m_unit != null ? this.m_unit.GetUpgradeTime(this.m_building.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(this.m_unit), this.m_building.GetLevel()) : 0;
        }
    }
}
