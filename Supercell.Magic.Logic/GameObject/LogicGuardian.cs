namespace Supercell.Magic.Logic.GameObject
{
    using System;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Listener;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicGuardian
    {
        private readonly LogicLevel m_level;
        private readonly LogicGuardianData m_guardian;
        private readonly LogicGameObject m_workerTarget;
        private LogicTimer m_upgradeTimer;
        private int m_upgradeLevel;
        private int m_version = 1;
        private bool m_seasonPassStampGrantedForUpgrade;

        public LogicGuardian(LogicLevel level, LogicGuardianData guardian, LogicGameObject housing)
        {
            this.m_level = level;
            this.m_guardian = guardian;
            this.m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetVillageObjectByName("GuardianUpgradeObject", null), level, 0);
            if (housing != null)
                this.m_workerTarget.SetPosition(housing.GetPosition());
        }

        internal LogicGameObject GetWorkerTarget() => this.m_workerTarget;
        internal LogicTimer GetUpgradeTimer() => this.m_upgradeTimer;
        public LogicGuardianData GetData() => this.m_guardian;
        public int GetUpgradeLevel() => this.m_upgradeLevel;
        public bool IsUpgrading() => this.m_upgradeTimer != null;
        public int GetRemainingUpgradeSeconds() => this.m_upgradeTimer?.GetRemainingSeconds(this.m_level.GetLogicTime()) ?? 0;

        public void Destruct()
        {
            if (this.m_upgradeTimer != null)
                this.m_level.GetWorkerManagerById(0).DeallocateWorker(this.m_workerTarget);
            this.m_upgradeTimer?.Destruct();
            this.m_workerTarget.Destruct();
        }

        private int GetDiscountedValue(int value, bool time)
        {
            var calendar = this.m_level.GetCalendar();
            var events = calendar.GetActiveCalendarEvents();
            LogicCalendarEventGameObjectDiscount selected = null;
            for (int i = 0; i < events.Size(); i++)
            {
                if (events[i] is LogicCalendarEventGameObjectDiscount candidate &&
                    (selected == null || candidate.GetDiscountPriority() > selected.GetDiscountPriority() ||
                     candidate.GetDiscountPriority() == selected.GetDiscountPriority() && candidate.GetId() > selected.GetId()))
                    selected = candidate;
            }
            var config = selected?.GetGameObjectDiscountConfig(this.m_guardian, this.m_upgradeLevel);
            int discount = time ? calendar.GetBuilderUpgradeTimeDiscount() : 0;
            if (config != null)
                discount = CompoundDiscount(discount, time ? config.GetDiscountPercentageTime() : config.GetDiscountPercentageCost());
            var avatar = this.m_level.GetHomeOwnerAvatar();
            if (avatar == null)
                return value;
            discount = CompoundDiscount(discount, avatar.GetVariableById(37));
            discount = CompoundDiscount(discount, avatar.GetVariableById(128));
            if (discount <= 0)
                return value;
            value -= (int)((long)value * Math.Min(100, discount) / 100);
            if (time && value > 1200)
                return value > 86400 ? value / 3600 * 3600 : value / 600 * 600;
            return value;
        }

        private static int CompoundDiscount(int discount, int perk)
        {
            int combined = (perk - 100) * (100 - discount) + 10000;
            return (combined + (combined < 0 ? -50 : 50)) / 100;
        }

        public int GetUpgradeTime()
        {
            var data = this.m_guardian.GetUpgradeData();
            int i = this.m_upgradeLevel;
            int seconds = data.GetUpgradeTimeDays(i) * 86400 + data.GetUpgradeTimeHours(i) * 3600 +
                          data.GetUpgradeTimeMinutes(i) * 60 + data.GetUpgradeTimeSeconds(i);
            return data.GetUpgradeType() == "Building" ? this.GetDiscountedValue(seconds, true) : seconds;
        }

        public void StartUpgrading()
        {
            this.m_level.GetWorkerManagerById(0).AllocateWorker(this.m_workerTarget);
            this.m_upgradeTimer = new LogicTimer();
            this.m_upgradeTimer.StartTimer(this.GetUpgradeTime(), this.m_level.GetLogicTime(), true,
                this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
            this.m_level.GetGameObjectManagerAt(0).GetTownHall()?.GetListener()?.RefreshState();
            this.m_level.GetGameListener()?.GuardianWorkerAllocated(this.m_workerTarget);
            this.m_level.GetHomeOwnerAvatarChangeListener().UpgradeStarted(this.m_guardian.GetGlobalID(), this.m_upgradeLevel);
            this.m_level.GetActionsTracker().StartedUpgrade(this.m_guardian, !this.m_seasonPassStampGrantedForUpgrade);
            this.m_seasonPassStampGrantedForUpgrade = true;
        }

        public void CancelUpgrade()
        {
            if (this.m_upgradeTimer == null)
                return;
            this.m_level.GetWorkerManagerById(0).DeallocateWorker(this.m_workerTarget);
            this.m_upgradeTimer.Destruct();
            this.m_upgradeTimer = null;
            var upgrade = this.m_guardian.GetUpgradeData();
            var owner = this.m_level.GetHomeOwnerAvatar();
            int cost = this.GetDiscountedValue(upgrade.GetUpgradeCost(this.m_upgradeLevel), false);
            owner.CommodityCountChangeHelper(0, upgrade.GetUpgradeResource(this.m_upgradeLevel),
                cost * LogicDataTables.GetGlobals().GetBuildCancelMultiplier() / 100);
            this.m_level.GetGameObjectManagerAt(0).GetTownHall()?.GetListener()?.RefreshState();
            owner.GetChangeListener()?.GuardianUpgradeCancelled(this.m_guardian.GetGlobalID(), this.m_upgradeLevel);
            this.m_level.GetGameListener()?.GuardianWorkerReleased(this.m_workerTarget);
        }

        public void FinishUpgrading()
        {
            if (this.m_upgradeTimer == null)
                return;
            ++this.m_upgradeLevel;
            this.m_seasonPassStampGrantedForUpgrade = false;
            this.m_level.GetWorkerManagerById(0).DeallocateWorker(this.m_workerTarget);
            this.m_upgradeTimer.Destruct();
            this.m_upgradeTimer = null;
            var hall = this.m_level.GetGameObjectManagerAt(0).GetTownHall();
            hall?.GetListener()?.RefreshState();
            this.m_level.GetHomeOwnerAvatar()?.GetChangeListener()?.GuardianUpgraded(hall?.GetGlobalID() ?? 0, hall?.GetData().GetGlobalID() ?? 0,
                this.m_guardian.GetGlobalID(), this.m_upgradeLevel, this.m_guardian, this.m_upgradeLevel - 1, this.m_upgradeLevel);
            this.m_level.UpgradeCompleted(this.m_guardian, this.m_upgradeLevel, false);
            this.m_level.GetGameListener()?.GuardianWorkerReleased(this.m_workerTarget);
            this.m_level.GetActionsTracker().FinishedUpgrade(this.m_guardian, this.m_upgradeLevel);
        }

        public void Tick()
        {
            if (this.m_upgradeTimer == null)
                return;
            LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_upgradeTimer, this.m_level, 0);
            LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_upgradeTimer, this.m_level, 0);
            LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_upgradeTimer, this.m_level, this.m_guardian.GetGlobalID(), 0, -1);
            if (this.GetRemainingUpgradeSeconds() <= 0)
                this.FinishUpgrading();
        }

        public void FastForwardTime(int seconds)
        {
            if (this.m_upgradeTimer == null)
                return;
            if (this.m_upgradeTimer.IsUsingEndTimestamp(this.m_level))
                this.m_upgradeTimer.AdjustEndSubtick(this.m_level);
            else
                this.m_upgradeTimer.StartTimer(Math.Max(0, this.GetRemainingUpgradeSeconds() - seconds), this.m_level.GetLogicTime(), false, -1);
            if (this.GetRemainingUpgradeSeconds() == 0)
            {
                if (!LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
                    this.FinishUpgrading();
                return;
            }
            LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(this.m_upgradeTimer, seconds, this.m_level, 0);
            LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_upgradeTimer, seconds, this.m_level, 0);
            LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_upgradeTimer, seconds, this.m_level, this.m_guardian.GetGlobalID(), 0, -1);
        }

        public void LoadingFinished(LogicGameObject housing)
        {
            if (housing != null)
                this.m_workerTarget.SetPosition(housing.GetPosition());
            if (this.m_upgradeTimer != null)
            {
                int maximum = this.GetUpgradeTime();
                if (this.GetRemainingUpgradeSeconds() > maximum)
                    this.m_upgradeTimer.StartTimer(maximum, this.m_level.GetLogicTime(), true, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                this.m_version = 1;
            }
        }

        public LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            json.Put("m_pGuardian", new LogicJSONNumber(this.m_guardian.GetGlobalID()));
            json.Put("m_pGuardianUpgradeLevel", new LogicJSONNumber(this.m_upgradeLevel));
            json.Put("m_version", new LogicJSONNumber(this.m_version));
            json.Put("m_seasonPassStampGrantedForUpgrade", new LogicJSONBoolean(this.m_seasonPassStampGrantedForUpgrade));
            if (this.m_workerTarget.IsTempWorker() || this.m_workerTarget.GetWorkerId() != 0)
                json.Put("worker_id", new LogicJSONNumber(this.m_workerTarget.IsTempWorker() ? 0 : this.m_workerTarget.GetWorkerId()));
            if (this.m_upgradeTimer != null)
            {
                json.Put("upg_t", new LogicJSONNumber(this.GetRemainingUpgradeSeconds()));
                if (this.m_upgradeTimer.GetEndTimestamp() != -1)
                    json.Put("upg_end", new LogicJSONNumber(this.m_upgradeTimer.GetEndTimestamp()));
                if (this.m_upgradeTimer.GetFastForward() > 0)
                    json.Put("upg_ff", new LogicJSONNumber(this.m_upgradeTimer.GetFastForward()));
            }
            return json;
        }

        public void Load(LogicJSONObject json)
        {
            this.m_upgradeLevel = json.GetJSONNumber("m_pGuardianUpgradeLevel")?.GetIntValue() ?? 0;
            this.m_version = json.GetJSONNumber("m_version")?.GetIntValue() ?? 0;
            this.m_seasonPassStampGrantedForUpgrade = json.GetJSONBoolean("m_seasonPassStampGrantedForUpgrade")?.IsTrue() ?? false;
            this.m_upgradeTimer = LogicTimer.Load(json, this.m_level.GetLogicTime(), "upg_t", "upg_end", "upg_ff");
            if (this.m_upgradeTimer != null)
            {
                int workerId = json.GetJSONNumber("worker_id")?.GetIntValue() ?? 0;
                this.m_workerTarget.SetWorkerId(workerId);
                this.m_workerTarget.SetTempWorker(workerId == 0);
                this.m_level.GetWorkerManagerById(0).AllocateWorker(this.m_workerTarget);
            }
        }
    }
}
