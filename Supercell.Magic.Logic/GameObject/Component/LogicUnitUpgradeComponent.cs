namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicUnitUpgradeComponent : LogicComponent
    {
        private readonly LogicUnitUpgradeSlot m_upgradeSlot;
        private readonly LogicUnitUpgradeSlot m_temporaryUpgradeSlot;

        public LogicUnitUpgradeComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_upgradeSlot = new LogicUnitUpgradeSlot((LogicBuilding) gameObject);
            this.m_temporaryUpgradeSlot = new LogicUnitUpgradeSlot((LogicBuilding) gameObject);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_upgradeSlot.StopUpgrading();
            this.m_temporaryUpgradeSlot.StopUpgrading();
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.UNIT_UPGRADE;
        }

        public LogicUnitUpgradeSlot GetUpgradeSlot()
        {
            return this.m_upgradeSlot;
        }

        /// <summary>The slot of the temporary researcher: only in the home village laboratory.</summary>
        public LogicUnitUpgradeSlot GetTemporaryUpgradeSlot()
        {
            if (this.m_parent.GetVillageType() != 0 || ((LogicBuilding) this.m_parent).GetBuildingData().IsPetShop())
            {
                return null;
            }

            return this.m_temporaryUpgradeSlot;
        }

        public override void Tick()
        {
            this.Tick(this.m_upgradeSlot);
            this.Tick(this.m_temporaryUpgradeSlot);
        }

        private void Tick(LogicUnitUpgradeSlot slot)
        {
            if (slot.GetUnit() != null)
            {
                LogicLevel level = this.m_parent.GetLevel();

                slot.Tick();
                LogicGamePlayUtil.ApplyResearchBoostToTimer(slot.GetTimer(), level, this.m_parent.GetVillageType());
                LogicGamePlayUtil.ApplyResearcherApprenticeBoostToTimer(slot.GetTimer(), level, slot.GetUnit().GetGlobalID(), this.m_parent.GetVillageType());

                if (slot.GetRemainingSeconds() <= 0)
                {
                    this.FinishUpgrading(slot, true);
                }
            }
        }

        public void FinishUpgrading(bool tick)
        {
            this.FinishUpgrading(this.m_upgradeSlot, tick);
        }

        private void FinishUpgrading(LogicUnitUpgradeSlot slot, bool tick)
        {
            LogicCombatItemData unit = slot.GetUnit();

            if (unit == null)
            {
                Debugger.Warning("LogicUnitUpgradeComponent::finishUpgrading called and upgrade slot is empty");
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            homeOwnerAvatar.CommodityCountChangeHelper(1, unit, 1);

            if (unit.GetVillageType() == 1 && unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
            {
                level.GetGameObjectManagerAt(1).RefreshArmyCampSize();
            }

            if (unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
            {
                homeOwnerAvatar.SetUpgradingPet(null);
            }

            slot.StopUpgrading();
            level.GetActionsTracker().FinishedUpgrade(unit, homeOwnerAvatar.GetUnitUpgradeLevel(unit));

            if (level.GetState() == 1)
            {
                level.GetGameListener().UnitUpgradeCompleted(unit, homeOwnerAvatar.GetUnitUpgradeLevel(unit), tick);
            }
            else
            {
                level.UpgradeCompleted(unit, homeOwnerAvatar.GetUnitUpgradeLevel(unit), false);
            }
        }

        // v17.360.13 LogicUnitUpgradeComponent::cancelUpgrade (0x100B83660).
        internal void CancelUpgrade()
        {
            LogicCombatItemData unit = this.m_upgradeSlot.GetUnit();
            if (unit != null)
            {
                LogicLevel level = this.m_parent.GetLevel();
                LogicAvatar avatar = level.GetHomeOwnerAvatar();
                int upgrade = avatar.GetUnitUpgradeLevel(unit);
                avatar.CommodityCountChangeHelper(0, unit.GetUpgradeResource(upgrade), unit.GetUpgradeCost(upgrade, level));
                if (unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
                    avatar.SetUpgradingPet(null);
            }

            this.m_upgradeSlot.StopUpgrading();
        }

        public void AbortUpgrade()
        {
            this.m_upgradeSlot.StopUpgrading();
        }

        public int GetRemainingSeconds()
        {
            return this.m_upgradeSlot.GetRemainingSeconds();
        }

        public int GetRemainingMS()
        {
            return this.m_upgradeSlot.GetRemainingMS();
        }

        public int GetTotalSeconds()
        {
            return this.m_upgradeSlot.GetUpgradeTime();
        }

        public LogicCombatItemData GetCurrentlyUpgradedUnit()
        {
            return this.m_upgradeSlot.GetUnit();
        }

        public override void Save(LogicJSONObject root, int villageType)
        {
            if (this.m_upgradeSlot.GetUnit() != null)
            {
                LogicJSONObject jsonObject = new LogicJSONObject();
                this.m_upgradeSlot.Save(jsonObject);
                root.Put("unit_upg", jsonObject);
            }

            if (this.m_temporaryUpgradeSlot.GetUnit() != null)
            {
                LogicJSONObject jsonObject = new LogicJSONObject();
                this.m_temporaryUpgradeSlot.Save(jsonObject);
                root.Put("temp_upg", jsonObject);
            }
        }

        public override void Load(LogicJSONObject root)
        {
            this.m_upgradeSlot.Load(root.GetJSONObject("unit_upg"));
            this.m_temporaryUpgradeSlot.Load(root.GetJSONObject("temp_upg"));
        }

        public override void LoadingFinished()
        {
            this.m_upgradeSlot.LoadingFinished();
            this.m_temporaryUpgradeSlot.LoadingFinished();

            LogicCombatItemData unit = this.m_upgradeSlot.GetUnit();

            if (unit != null && unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
            {
                this.m_parent.GetLevel().GetHomeOwnerAvatar().SetUpgradingPet(unit);
            }
        }

        public override void FastForwardTime(int time)
        {
            this.FastForwardTime(this.m_upgradeSlot, time);
            this.FastForwardTime(this.m_temporaryUpgradeSlot, time);
        }

        private void FastForwardTime(LogicUnitUpgradeSlot slot, int time)
        {
            LogicLevel level = this.m_parent.GetLevel();

            slot.FastForwardTime(time);
            LogicGamePlayUtil.ApplyResearchBoostToTimerFastForward(slot.GetTimer(), time, level, this.m_parent.GetVillageType());

            if (slot.GetUnit() != null)
            {
                LogicGamePlayUtil.ApplyResearcherApprenticeBoostToTimerFastForward(slot.GetTimer(), time, level, slot.GetUnit().GetGlobalID(), this.m_parent.GetVillageType());
            }
        }

        public bool SpeedUp(int costType)
        {
            return this.SpeedUp(this.m_upgradeSlot, costType);
        }

        public bool SpeedUpTemp(int costType)
        {
            return this.SpeedUp(this.m_temporaryUpgradeSlot, costType);
        }

        private bool SpeedUp(LogicUnitUpgradeSlot slot, int costType)
        {
            LogicCombatItemData unit = slot.GetUnit();
            LogicLevel level = this.m_parent.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (unit == null || !homeOwnerAvatar.IsClientAvatar())
            {
                return false;
            }

            LogicClientAvatar clientAvatar = (LogicClientAvatar) homeOwnerAvatar;
            int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(slot.GetRemainingSeconds(), 0, this.m_parent.GetVillageType());

            if (costType == 1)
            {
                int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(unit, clientAvatar, boosterCost);

                if (boosterData == null)
                {
                    return false;
                }

                clientAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
            }
            else
            {
                if (!clientAvatar.HasEnoughDiamonds(speedUpCost, true, level))
                {
                    return false;
                }

                clientAvatar.UseDiamonds(speedUpCost);
                clientAvatar.GetChangeListener().DiamondPurchaseMade(4, unit.GetGlobalID(), clientAvatar.GetUnitUpgradeLevel(unit) + 1, speedUpCost, level.GetVillageType());
            }

            this.FinishUpgrading(slot, true);

            return true;
        }

        public void FinishTempUpgrading(bool tick)
        {
            this.FinishUpgrading(this.m_temporaryUpgradeSlot, tick);
        }

        public void StartTempUpgrading(LogicCombatItemData data)
        {
            if (this.m_temporaryUpgradeSlot.GetUnit() == null && this.m_temporaryUpgradeSlot.CanUpgrade(data))
            {
                this.m_temporaryUpgradeSlot.StartUpgrading(data);
                this.m_parent.GetLevel().GetActionsTracker().StartedLabUpgrade(data);

                if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
                {
                    this.m_parent.GetLevel().GetHomeOwnerAvatar().SetUpgradingPet(data);
                }
            }
        }

        public void StartUpgrading(LogicCombatItemData data)
        {
            if (this.m_upgradeSlot.GetUnit() == null && this.m_upgradeSlot.CanUpgrade(data))
            {
                this.m_upgradeSlot.StartUpgrading(data);
                this.m_parent.GetLevel().GetActionsTracker().StartedLabUpgrade(data);

                if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
                {
                    this.m_parent.GetLevel().GetHomeOwnerAvatar().SetUpgradingPet(data);
                }
            }
        }
    }
}
