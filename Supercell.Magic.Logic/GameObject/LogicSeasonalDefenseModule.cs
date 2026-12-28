namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicSeasonalDefenseModule: one part of a seasonal defense with its level and its upgrade.</summary>
    public class LogicSeasonalDefenseModule
    {
        private readonly LogicGameObject m_parent;

        private LogicDataSlot m_slot;
        private LogicTimer m_upgradeTimer;

        // The builder stands at an object of its own, so that several modules of the platform could be upgraded at once.
        private LogicGameObject m_workerTarget;

        public LogicSeasonalDefenseModule(LogicGameObject parent)
        {
            this.m_parent = parent;
        }

        public LogicSeasonalDefenseModule(LogicGameObject parent, LogicSeasonalDefenseModuleData data, int level) : this(parent)
        {
            this.m_slot = new LogicDataSlot(data, level);
            this.m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetSeasonalDefenseUpgradeObject(), parent.GetLevel(), parent.GetVillageType());
            this.m_workerTarget.SetPosition(parent.GetPosition());

            parent.GetSpecialAbilityComponent().AddSpecialAbility(data.GetSpecialAbility(), 0);
        }

        public void Destruct()
        {
            this.DestructUpgradeTimer();

            if (this.m_workerTarget != null)
            {
                this.m_parent.GetLevel().GetWorkerManagerById(this.m_parent.GetVillageType()).RemoveGameObjectReference(this.m_workerTarget);
            }

            if (this.m_slot != null)
            {
                this.m_parent.GetSpecialAbilityComponent()?.RemoveSpecialAbility(this.GetData().GetSpecialAbility());
                this.m_slot = null;
            }

            if (this.m_workerTarget != null)
            {
                this.m_workerTarget.Destruct();
                this.m_workerTarget = null;
            }
        }

        private void DestructUpgradeTimer()
        {
            if (this.m_upgradeTimer != null)
            {
                this.m_upgradeTimer.Destruct();
                this.m_upgradeTimer = null;
            }
        }

        public LogicSeasonalDefenseModuleData GetData()
        {
            return (LogicSeasonalDefenseModuleData) this.m_slot.GetData();
        }

        public LogicGameObject GetWorkerTarget()
        {
            return this.m_workerTarget;
        }

        public int GetLevel()
        {
            return this.m_slot.GetCount();
        }

        internal void DebugSetLevel(int level)
        {
            this.m_slot.SetCount(level);
            this.RefreshAbilityLevel();
        }

        public int GetNextLevel()
        {
            return LogicMath.Min(this.GetLevel() + 1, this.GetData().GetLevelCount() - 1);
        }

        public bool IsAtMaxLevel()
        {
            return this.GetLevel() >= this.GetData().GetLevelCount() - 1;
        }

        public bool IsUpgrading()
        {
            return this.m_upgradeTimer != null;
        }

        public LogicTimer GetUpgradeTimer()
        {
            return this.m_upgradeTimer;
        }

        public int GetRemainingUpgradeSeconds()
        {
            return this.m_upgradeTimer != null ? this.m_upgradeTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime()) : 0;
        }

        /// <summary>The time of one level with the discounts of today. They look at the level that comes next.</summary>
        public int GetTotalSecondsForUpgrade(int level)
        {
            // v17.360.13 LogicSeasonalDefenseModule::getTotalSecondsForUpgrade (0x100B23D2C)
            return LogicGamePlayUtil.CalcBuildingTimeWithDiscounts(this.GetData().GetBuildTime(level), this.m_parent.GetLevel(),
                                                                  this.m_parent.GetData(), this.GetNextLevel());
        }

        public void SetActive(bool active)
        {
            this.m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(this.GetData().GetSpecialAbility())?.SetActivatedFromGameSystem(active);
        }

        public void RefreshAbilityLevel()
        {
            // v17.360.13 LogicSeasonalDefenseModule::refreshAbilityLevel (0x100B238F0)
            LogicSpecialAbility specialAbility = this.m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(this.GetData().GetSpecialAbility());

            if (specialAbility != null)
            {
                specialAbility.SetLevel(this.GetLevel());
                bool active = specialAbility.IsActive();
                specialAbility.SetActivatedFromGameSystem(false);
                specialAbility.SetActivatedFromGameSystem(active);
            }
        }

        public void StartUpgrading()
        {
            // v17.360.13 LogicSeasonalDefenseModule::startUpgrading (0x100B23958)
            LogicLevel level = this.m_parent.GetLevel();

            this.m_upgradeTimer = new LogicTimer();
            this.m_upgradeTimer.StartTimer(this.GetTotalSecondsForUpgrade(this.GetNextLevel()), level.GetLogicTime(), true,
                                           level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
            level.GetWorkerManagerById(this.m_parent.GetVillageType()).AllocateWorker(this.m_workerTarget);
        }

        public void FinishUpgrading()
        {
            this.m_slot.SetCount(this.GetNextLevel());
            this.RefreshAbilityLevel();
            this.CancelUpgrading();
        }

        public void CancelUpgrading()
        {
            this.m_parent.GetLevel().GetWorkerManagerById(this.m_parent.GetVillageType()).DeallocateWorker(this.m_workerTarget);
            this.DestructUpgradeTimer();
        }

        public void Tick()
        {
            if (this.m_upgradeTimer != null)
            {
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_upgradeTimer, this.m_parent.GetLevel(), this.m_parent.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_upgradeTimer, this.m_parent.GetLevel(), this.GetData().GetGlobalID(), this.m_parent.GetVillageType(), -1);

                if (this.GetRemainingUpgradeSeconds() <= 0)
                {
                    this.m_parent.GetSeasonalDefenseComponent().FinishUpgrading(this.GetData(), true);
                }
            }
        }

        public void FastForward(int secs)
        {
            if (this.m_upgradeTimer == null)
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_upgradeTimer.GetEndTimestamp() == -1)
            {
                int remainingTime = this.GetRemainingUpgradeSeconds();

                if (remainingTime > secs)
                {
                    this.m_upgradeTimer.StartTimer(remainingTime - secs, level.GetLogicTime(), false, -1);
                    LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_upgradeTimer, secs, level, this.m_parent.GetVillageType());
                    LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_upgradeTimer, secs, level, this.GetData().GetGlobalID(), this.m_parent.GetVillageType(), -1);
                    return;
                }
            }
            else
            {
                this.m_upgradeTimer.AdjustEndSubtick(level);

                if (this.GetRemainingUpgradeSeconds() != 0)
                {
                    LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_upgradeTimer, secs, level, this.m_parent.GetVillageType());
                    LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_upgradeTimer, secs, level, this.GetData().GetGlobalID(), this.m_parent.GetVillageType(), -1);
                    return;
                }
            }

            if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
            {
                this.m_upgradeTimer.StartTimer(0, level.GetLogicTime(), false, -1);
            }
            else
            {
                this.m_parent.GetSeasonalDefenseComponent().FinishUpgrading(this.GetData(), false);
            }
        }

        public void LoadingFinished()
        {
            this.m_parent.GetSpecialAbilityComponent()?.AddSpecialAbility(this.GetData().GetSpecialAbility(), 0);

            if (this.m_upgradeTimer != null)
            {
                LogicLevel level = this.m_parent.GetLevel();
                int upgradeTime = this.GetTotalSecondsForUpgrade(this.GetNextLevel());

                if (this.GetRemainingUpgradeSeconds() > upgradeTime)
                {
                    this.m_upgradeTimer.StartTimer(upgradeTime, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                }
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = this.SaveToSnapshot();

            if (this.m_workerTarget != null && (this.m_workerTarget.GetWorkerId() != 0 || this.m_workerTarget.IsTempWorker()))
            {
                LogicJSONObject workerObject = new LogicJSONObject();
                workerObject.Put("worker_id", new LogicJSONNumber(this.m_workerTarget.IsTempWorker() ? 0 : this.m_workerTarget.GetWorkerId()));
                jsonObject.Put("m_pWorkerTarget", workerObject);
            }

            if (this.m_upgradeTimer != null)
            {
                LogicJSONObject timerObject = new LogicJSONObject();
                timerObject.Put("t", new LogicJSONNumber(this.GetRemainingUpgradeSeconds()));

                if (this.m_upgradeTimer.GetEndTimestamp() != -1)
                {
                    timerObject.Put("t_end", new LogicJSONNumber(this.m_upgradeTimer.GetEndTimestamp()));
                }

                if (this.m_upgradeTimer.GetFastForward() >= 1)
                {
                    timerObject.Put("t_ff", new LogicJSONNumber(this.m_upgradeTimer.GetFastForward()));
                }

                jsonObject.Put("m_pUpgradeTimer", timerObject);
            }

            return jsonObject;
        }

        public LogicJSONObject SaveToSnapshot()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            LogicJSONObject slotObject = new LogicJSONObject();

            this.m_slot.WriteToJSON(slotObject);
            jsonObject.Put("slot", slotObject);

            return jsonObject;
        }

        /// <summary>LogicSeasonalDefenseModule::loadSnapShot (0x100B242A0) reads only the slot.</summary>
        public void LoadFromSnapshot(LogicJSONObject jsonObject)
        {
            this.m_slot = new LogicDataSlot(null, 0);
            this.m_slot.ReadFromJSON(jsonObject.GetJSONObject("slot"));
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.LoadFromSnapshot(jsonObject);
            this.LoadCustom(jsonObject);
        }

        private void LoadCustom(LogicJSONObject jsonObject)
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicJSONObject workerObject = jsonObject.GetJSONObject("m_pWorkerTarget");
            LogicJSONObject timerObject = jsonObject.GetJSONObject("m_pUpgradeTimer");

            this.m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetSeasonalDefenseUpgradeObject(), level, this.m_parent.GetVillageType());
            this.m_workerTarget.SetPosition(this.m_parent.GetPosition());

            if (workerObject != null)
            {
                int workerId = LogicJSONHelper.GetInt(workerObject, "worker_id", 0);

                this.m_workerTarget.SetWorkerId(workerId);
                this.m_workerTarget.SetTempWorker(workerId == 0);

                level.GetWorkerManagerById(this.m_parent.GetVillageType()).AllocateWorker(this.m_workerTarget);
            }

            if (timerObject != null)
            {
                this.m_upgradeTimer = new LogicTimer();
                this.m_upgradeTimer.StartTimer(LogicJSONHelper.GetInt(timerObject, "t", 0), level.GetLogicTime(), false, -1);
                this.m_upgradeTimer.SetEndTimestamp(LogicJSONHelper.GetInt(timerObject, "t_end", -1));
                this.m_upgradeTimer.SetFastForward(LogicJSONHelper.GetInt(timerObject, "t_ff", 0));
            }
        }
    }
}
