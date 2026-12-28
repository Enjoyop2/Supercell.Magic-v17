namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>
    ///     v17.360.13 LogicWeaponComponent: the weapon of a high town hall or a spell tower, with its own upgrade levels.
    /// </summary>
    public class LogicWeaponComponent : LogicComponent
    {
        private readonly LogicWeaponData m_weaponData;
        private LogicTimer m_upgradeTimer;
        private int m_weaponLevel;
        private int m_value36 = -1; // what the clan has paid for the next level in the Clan Capital, -1 for no upgrade

        public LogicWeaponComponent(LogicGameObject gameObject, LogicWeaponData data) : base(gameObject)
        {
            this.m_weaponData = data;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.DestructUpgradeTimer();
        }

        private void DestructUpgradeTimer()
        {
            if (this.m_upgradeTimer != null)
            {
                this.m_upgradeTimer.Destruct();
                this.m_upgradeTimer = null;
            }
        }

        public static string GetModeVariableName(int layoutId, bool draftMode)
        {
            switch (layoutId)
            {
                case 0: return draftMode ? "attack_mode_draft_weapon" : "attack_mode_weapon";
                case 1: return draftMode ? "attack_mode_draft_war_weapon" : "attack_mode_war_weapon";
                case 2: return draftMode ? "attack_mode_d2_weapon" : "attack_mode2_weapon";
                case 3: return draftMode ? "attack_mode_d3_weapon" : "attack_mode3_weapon";
                case 4: return draftMode ? "attack_mode_d4_weapon" : "attack_mode4_weapon";
                case 5: return draftMode ? "attack_mode_d5_weapon" : "attack_mode5_weapon";
                case 6: return draftMode ? "attack_mode_dchal_weapon" : "attack_mode_chal_weapon";
                case 7: return draftMode ? "attack_mode_draft_arrw_weapon" : "attack_mode_arrw_weapon";
                case 8: return draftMode ? "attack_mode_d8_weapon" : "attack_mode8_weapon";
                case 9: return draftMode ? "attack_mode_d9_weapon" : "attack_mode9_weapon";
                case 10: return draftMode ? "attack_mode_d10_weapon" : "attack_mode10_weapon";
                case 11: return draftMode ? "attack_mode_d11_weapon" : "attack_mode11_weapon";
                case 12: return draftMode ? "attack_mode_leg_d_weapon" : "attack_mode_leg_weapon";
                default:
                    Debugger.Error("Layout index out of bounds");
                    return "attack_mode_weapon";
            }
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.WEAPON;
        }

        public LogicWeaponData GetWeaponData()
        {
            return this.m_weaponData;
        }

        public int GetWeaponLevel()
        {
            return this.m_weaponLevel;
        }

        public int GetValue36()
        {
            return this.m_value36;
        }

        /// <summary>What the clan pays for the next level.</summary>
        public int GetTotalCapitalUpgradeCost()
        {
            return this.m_weaponData.GetComponentData(this.m_weaponLevel + 1).GetUpgradeCost(this.m_parent.GetLevel(), this.m_weaponData, this.m_weaponLevel + 1);
        }

        public void SetWeaponLevel(int level)
        {
            this.m_weaponLevel = LogicMath.Clamp(level, 0, this.m_weaponData.GetUpgradeLevelCount() - 1);
        }

        public override void Tick()
        {
            if (this.m_upgradeTimer != null)
            {
                LogicLevel level = this.m_parent.GetLevel();

                LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_upgradeTimer, level, this.m_parent.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_upgradeTimer, level, this.m_parent.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_upgradeTimer, level, this.m_parent.GetGlobalID(), this.m_parent.GetVillageType(), -1);

                if (this.m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) <= 0)
                {
                    this.FinishUpgrade(false, true);
                }
            }
        }

        public LogicWeaponComponentData GetWeaponComponentData()
        {
            return this.m_weaponData.GetComponentData(this.m_weaponLevel);
        }

        public bool IsUpgrading()
        {
            return this.m_upgradeTimer != null || this.m_value36 >= 0;
        }

        public LogicTimer GetUpgradeTimer()
        {
            return this.m_upgradeTimer;
        }

        public int GetRemainingUpgradeTime()
        {
            return this.m_upgradeTimer != null ? this.m_upgradeTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()) : 0;
        }

        public bool IsMaxUpgradeLevel()
        {
            return this.m_weaponLevel >= this.m_weaponData.GetUpgradeLevelCount() - 1;
        }

        public bool CanUpgrade()
        {
            return !this.IsUpgrading() && !this.IsMaxUpgradeLevel() && !this.m_weaponData.CopyOwnerUpgradeLevel();
        }

        public void StartUpgrade(bool updateListener)
        {
            this.DestructUpgradeTimer();

            this.m_value36 = -1;

            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_parent.IsCapitalObject())
            {
                this.m_value36 = 0;
                this.m_parent.OnWeaponUpgradeStarted();
                level.GetActionsTracker().StartedUpgrade(this.m_weaponData);
                return;
            }

            int upgradeTime = this.m_weaponData.GetComponentData(this.m_weaponLevel + 1).GetUpgradeTime(level, this.m_weaponData, this.m_weaponLevel + 1);

            if (upgradeTime < 1)
            {
                this.FinishUpgrade(false, updateListener);
                level.GetActionsTracker().StartedUpgrade(this.m_weaponData);
                return;
            }

            level.GetWorkerManagerById(this.m_parent.GetVillageType()).AllocateWorker(this.m_parent);

            this.m_upgradeTimer = new LogicTimer();
            this.m_upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
            this.m_parent.OnWeaponUpgradeStarted();
            level.GetActionsTracker().StartedUpgrade(this.m_weaponData);
        }

        public void FinishUpgrade(bool ignoreState, bool updateListener)
        {
            if (!this.IsUpgrading())
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (!level.IsInHomeState() && (!ignoreState || LogicDataTables.GetGlobals().CompleteConstructionOnlyHome()))
            {
                return;
            }

            if (homeOwnerAvatar == null || !homeOwnerAvatar.IsClientAvatar())
            {
                return;
            }

            if (this.m_upgradeTimer != null)
            {
                this.DestructUpgradeTimer();
                level.GetWorkerManagerById(this.m_parent.GetVillageType()).DeallocateWorker(this.m_parent);
            }

            this.m_value36 = -1;
            this.SetWeaponLevel(this.m_weaponLevel + 1);
            this.m_parent.OnWeaponUpgradeFinished();
            this.m_parent.GetListener()?.RefreshState();

            int upgradeTime = this.GetWeaponComponentData().GetUpgradeTime(level, this.m_weaponData, this.m_weaponLevel);
            this.m_parent.XpGainHelper(LogicGamePlayUtil.TimeToExp(upgradeTime), homeOwnerAvatar, updateListener && !ignoreState);
            level.UpgradeCompleted(this.m_weaponData, this.m_weaponLevel, false);
        }

        public void CancelUpgrade()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (!this.IsUpgrading() || !homeOwnerAvatar.IsClientAvatar())
            {
                return;
            }

            this.DestructUpgradeTimer();

            LogicWeaponComponentData componentData = this.m_weaponData.GetComponentData(this.m_weaponLevel + 1);
            int upgradeCost = componentData.GetUpgradeCost(level, this.m_weaponData, this.m_weaponLevel + 1);

            homeOwnerAvatar.CommodityCountChangeHelper(0, componentData.GetUpgradeResource(),
                                                       LogicMath.Max(upgradeCost * LogicDataTables.GetGlobals().GetBuildCancelMultiplier() / 100, 0));

            level.GetWorkerManagerById(this.m_parent.GetVillageType()).DeallocateWorker(this.m_parent);
            this.m_parent.OnWeaponUpgradeFinished();
            this.m_parent.GetListener()?.RefreshState();
        }

        public bool SpeedUpUpgrading(int costType)
        {
            if (this.m_upgradeTimer == null)
            {
                return false;
            }

            LogicLevel level = this.m_parent.GetLevel();
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(this.GetRemainingUpgradeTime(), 0, this.m_parent.GetVillageType());

            if (costType == 1)
            {
                int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(this.m_parent.GetData(), playerAvatar, boosterCost);

                if (boosterData == null)
                {
                    return false;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
            }
            else
            {
                if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, level))
                {
                    return false;
                }

                playerAvatar.UseDiamonds(speedUpCost);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(0, this.m_weaponData.GetGlobalID(), this.m_weaponLevel + 2, speedUpCost, this.m_parent.GetVillageType());
            }

            this.FinishUpgrade(false, true);
            return true;
        }

        public override void FastForwardTime(int time)
        {
            if (this.m_upgradeTimer == null)
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_upgradeTimer.GetEndTimestamp() == -1)
            {
                int remainingTime = this.m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime());

                if (remainingTime <= time)
                {
                    this.FinishUpgrade(true, true);
                    return;
                }

                this.m_upgradeTimer.StartTimer(remainingTime - time, level.GetLogicTime(), false, -1);
            }
            else
            {
                this.m_upgradeTimer.AdjustEndSubtick(level);

                if (this.m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) == 0)
                {
                    this.FinishUpgrade(true, true);
                    return;
                }
            }

            LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(this.m_upgradeTimer, time, level, this.m_parent.GetVillageType());
            LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_upgradeTimer, time, level, this.m_parent.GetVillageType());
            LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_upgradeTimer, time, level, this.m_parent.GetGlobalID(), this.m_parent.GetVillageType(), -1);
        }

        public override void LoadingFinished()
        {
            if (!this.IsUpgrading())
            {
                return;
            }

            if (this.m_upgradeTimer == null)
            {
                if (this.m_value36 >= this.GetTotalCapitalUpgradeCost())
                {
                    this.FinishUpgrade(false, false);

                    if (!this.IsUpgrading())
                    {
                        return;
                    }
                }
            }
            else if (LogicDataTables.GetGlobals().ClampBuildingTimes())
            {
                LogicLevel level = this.m_parent.GetLevel();
                int upgradeTime = this.m_weaponData.GetComponentData(this.m_weaponLevel + 1).GetUpgradeTime(level, this.m_weaponData, this.m_weaponLevel + 1);

                if (this.m_upgradeTimer.GetRemainingSeconds(level.GetLogicTime()) > upgradeTime)
                {
                    this.m_upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                }
            }

            this.m_parent.OnWeaponUpgradeStarted();
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            this.SaveToSnapshot(jsonObject, 0);

            if (this.m_upgradeTimer != null)
            {
                if (this.m_upgradeTimer.GetEndTimestamp() != -1)
                {
                    jsonObject.Put("wp_upg_t_end", new LogicJSONNumber(this.m_upgradeTimer.GetEndTimestamp()));
                }

                if (this.m_upgradeTimer.GetFastForward() > 0)
                {
                    jsonObject.Put("wp_upg_ff", new LogicJSONNumber(this.m_upgradeTimer.GetFastForward()));
                }
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            jsonObject.Put("wp_lvl", new LogicJSONNumber(this.m_weaponLevel));

            if (this.m_parent.IsCapitalObject())
            {
                if (this.m_value36 >= 0)
                {
                    jsonObject.Put("ccc", new LogicJSONNumber(this.m_value36));
                }
            }
            else if (this.m_upgradeTimer != null)
            {
                jsonObject.Put("wp_upg_t", new LogicJSONNumber(this.m_upgradeTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime())));
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            this.LoadFromSnapshot(jsonObject);
            this.DestructUpgradeTimer();

            this.m_value36 = -1;

            if (this.IsMaxUpgradeLevel() || this.m_weaponData.CopyOwnerUpgradeLevel())
            {
                return;
            }

            if (this.m_parent.IsCapitalObject())
            {
                this.m_value36 = LogicJSONHelper.GetInt(jsonObject, "ccc", -1);
                return;
            }

            LogicJSONNumber timerObject = jsonObject.GetJSONNumber("wp_upg_t");

            if (timerObject == null)
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();
            int upgradeTime = this.m_weaponData.GetComponentData(this.m_weaponLevel + 1).GetUpgradeTime(level, this.m_weaponData, this.m_weaponLevel + 1);

            this.m_upgradeTimer = new LogicTimer();
            this.m_upgradeTimer.StartTimer(LogicMath.Clamp(timerObject.GetIntValue(), 0, upgradeTime), level.GetLogicTime(), false, -1);

            LogicJSONNumber endObject = jsonObject.GetJSONNumber("wp_upg_t_end");

            if (endObject != null)
            {
                this.m_upgradeTimer.SetEndTimestamp(endObject.GetIntValue());
            }

            LogicJSONNumber fastForwardObject = jsonObject.GetJSONNumber("wp_upg_ff");

            if (fastForwardObject != null)
            {
                this.m_upgradeTimer.SetFastForward(fastForwardObject.GetIntValue());
            }

            this.m_parent.SetWorkerId(LogicJSONHelper.GetInt(jsonObject, "worker_id", 0));
            this.m_parent.SetTempWorker(LogicJSONHelper.GetBool(jsonObject, "temp_worker"));
            level.GetWorkerManagerById(this.m_parent.GetVillageType()).AllocateWorker(this.m_parent);
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.SetWeaponLevel(jsonObject.GetJSONNumber("wp_lvl")?.GetIntValue() ?? 0);
        }
    }
}
