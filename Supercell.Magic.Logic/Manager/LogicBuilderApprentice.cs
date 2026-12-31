namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicBuilderApprentice : LogicVillagerApprentice
    {
        private const int FORGE_SLOT_FACTOR = 10000;

        private int m_targetId;
        private int m_recurrentTargetId;
        private int m_forgeSlot;
        private int m_recurrentForgeSlot;
        private int m_totalSavedTime;

        private readonly SortedDictionary<int, LogicArrayList<int>> m_jobTimestamps = new SortedDictionary<int, LogicArrayList<int>>();

        public LogicBuilderApprentice(LogicVillagerApprenticeData data) : base(data)
        {
            this.m_forgeSlot = -1;
            this.m_recurrentForgeSlot = -1;
        }

        public override void Load(LogicJSONObject jsonObject, LogicLevel level)
        {
            base.Load(jsonObject, level);

            if (this.m_state != LogicVillagerApprentice.STATE_LOCKED)
            {
                this.m_targetId = LogicJSONHelper.GetInt(jsonObject, "targetId", 0);
                this.m_recurrentTargetId = LogicJSONHelper.GetInt(jsonObject, "recurrentTargetId", 0);
                this.m_forgeSlot = LogicJSONHelper.GetInt(jsonObject, "forgeSlot", -1);
                this.m_recurrentForgeSlot = LogicJSONHelper.GetInt(jsonObject, "recurrentForgeSlot", -1);
            }

            LogicJSONArray timestampArray = jsonObject.GetJSONArray("jobTimestamps");

            for (int i = 0; timestampArray != null && i < timestampArray.Size();)
            {
                int count = timestampArray.GetJSONNumber(i++).GetIntValue();
                int targetId = timestampArray.GetJSONNumber(i++).GetIntValue();
                LogicArrayList<int> timestamps = new LogicArrayList<int>(count);

                for (int j = 0; j < count; j++)
                {
                    timestamps.Add(timestampArray.GetJSONNumber(i++).GetIntValue());
                }

                this.m_jobTimestamps[targetId] = timestamps;
            }

            this.m_totalSavedTime = LogicJSONHelper.GetInt(jsonObject, "m_totalSavedTime", 0);
        }

        public override void Save(LogicJSONObject jsonObject, LogicLevel level)
        {
            base.Save(jsonObject, level);

            jsonObject.Put("targetId", new LogicJSONNumber(this.m_targetId));
            jsonObject.Put("recurrentTargetId", new LogicJSONNumber(this.m_recurrentTargetId));
            jsonObject.Put("forgeSlot", new LogicJSONNumber(this.m_forgeSlot));
            jsonObject.Put("recurrentForgeSlot", new LogicJSONNumber(this.m_recurrentForgeSlot));

            if (this.m_jobTimestamps.Count > 0)
            {
                LogicJSONArray timestampArray = new LogicJSONArray();

                foreach (KeyValuePair<int, LogicArrayList<int>> job in this.m_jobTimestamps)
                {
                    timestampArray.Add(new LogicJSONNumber(job.Value.Size()));
                    timestampArray.Add(new LogicJSONNumber(job.Key));

                    for (int i = 0; i < job.Value.Size(); i++)
                    {
                        timestampArray.Add(new LogicJSONNumber(job.Value[i]));
                    }
                }

                jsonObject.Put("jobTimestamps", timestampArray);
            }

            jsonObject.Put("m_totalSavedTime", new LogicJSONNumber(this.m_totalSavedTime));
        }

        public override void Tick(LogicLevel level)
        {
            if (this.m_targetId != 0 && LogicGamePlayUtil.GetWorkTimeRemaining(level, this.m_targetId, this.m_forgeSlot) == 0)
            {
                this.RemoveJob(level, true);
            }

            if (this.m_jobTimer == null)
            {
                this.RefreshPreviousJobs(level);
            }
            else if (this.GetJobTimeRemaining(level) <= 0)
            {
                this.RemoveJob(level, false);
            }

            if (!this.IsRecurrentUsage())
            {
                this.m_recurrentTargetId = 0;
                this.m_recurrentForgeSlot = -1;
            }
        }

        public override void FastForwardTime(int secs, LogicLevel level)
        {
            if (this.m_jobTimer != null)
            {
                this.StartJobTimer(LogicMath.Max(0, this.GetJobTimeRemaining(level) - secs), level);

                if (this.m_targetId != 0)
                {
                    int remainingSeconds = this.GetJobTimeRemaining(level);

                    // The clock already includes the time jump.
                    this.UpdateLastJobTimestamp(level.GetGameMode().GetCurrentTime() + LogicMath.Max(0, remainingSeconds) - this.m_data.GetBoostTimeSeconds(this.m_level));

                    if (remainingSeconds <= 0)
                    {
                        this.RemoveJob(level, LogicGamePlayUtil.GetWorkTimeRemaining(level, this.m_targetId, this.m_forgeSlot) == 0);
                    }
                }
            }
        }

        public void StartJob(LogicLevel level, int secs, int targetId, int forgeSlot)
        {
            this.m_forgeSlot = forgeSlot;
            this.m_recurrentForgeSlot = forgeSlot;
            this.StartJobTimer(secs, level);
            this.m_targetId = targetId;
            this.m_recurrentTargetId = targetId;
            this.UpdateJobTimestamp(level.GetGameMode().GetCurrentTime());
            this.m_state = LogicVillagerApprentice.STATE_WORKING;
        }

        public void RemoveJob(LogicLevel level, bool targetDone)
        {
            this.m_jobTimer = null;

            if (this.m_state == LogicVillagerApprentice.STATE_WORKING)
            {
                this.m_state = level.GetVillagerApprenticeManager().IsOnCooldown() ? LogicVillagerApprentice.STATE_COOLDOWN : LogicVillagerApprentice.STATE_READY;
            }

            if (this.m_targetId != 0)
            {
                int currentTime = level.GetGameMode().GetCurrentTime();

                if (targetDone)
                {
                    this.m_recurrentTargetId = 0;
                    this.RemoveJobTimestamp(this.m_targetId, currentTime);
                }
                else
                {
                    int lastTimestamp = this.GetLastTimestamp();
                    this.UpdateJobTimestamp(lastTimestamp + this.m_data.GetBoostMultiplier(this.m_level) * (currentTime - lastTimestamp));
                }

                this.m_targetId = 0;
            }

            this.m_forgeSlot = -1;
        }

        public override void ProcessRecurrence(LogicLevel level)
        {
            if (!this.IsRecurrentUsage() || this.m_recurrentTargetId == 0 ||
                LogicGamePlayUtil.GetWorkTimeRemaining(level, this.m_recurrentTargetId, this.m_recurrentForgeSlot) < 1)
            {
                this.SetRecurrentUsage(false);
                return;
            }

            this.StartJob(level, this.m_data.GetBoostTimeSeconds(this.m_level), this.m_recurrentTargetId, this.m_recurrentForgeSlot);
            level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
        }

        public override void ProcessRecurrenceFastForward(LogicLevel level, int secs)
        {
            if (this.m_state == LogicVillagerApprentice.STATE_WORKING)
            {
                this.BoostAllocatedJob(level.GetWorkerManagerById(0).GetWorkerTargets(), level, secs);
                this.BoostAllocatedJob(level.GetWorkerManagerById(0).GetTemporaryWorkerTargets(), level, secs);
            }
        }

        private void BoostAllocatedJob(LogicArrayList<LogicGameObject> workerTargets, LogicLevel level, int secs)
        {
            for (int i = 0; i < workerTargets.Size(); i++)
            {
                LogicGameObject workerTarget = workerTargets[i];

                if (workerTarget == null || workerTarget is LogicBuilding building && building.IsGearing())
                {
                    continue;
                }

                if (this.IsAllocatedJob(workerTarget, level))
                {
                    LogicTimer timer = this.GetUpgradeTimerForTarget(workerTarget, level);
                    int remainingSeconds = this.GetJobTimeRemaining(level);

                    if (timer != null && remainingSeconds >= 1)
                    {
                        timer.AddSpecialFastForwardedSeconds(this.GetBoostMultiplier() * LogicMath.Min(secs, remainingSeconds));
                    }

                    break;
                }
            }
        }

        public int GetBoostMultiplier()
        {
            return this.m_level >= 0 ? this.m_data.GetBoostMultiplier(this.m_level) : 0;
        }

        internal int GetRecurrentTargetId() => this.m_recurrentTargetId;

        public bool IsAllocatedJob(int targetId, int forgeSlot)
        {
            return this.m_targetId == targetId && (forgeSlot == -1 || this.m_forgeSlot == forgeSlot);
        }

        public bool IsAllocatedJob(LogicGameObject gameObject, LogicLevel level)
        {
            int targetId = gameObject.GetGlobalID();
            int forgeSlot = -1;

            if (gameObject.GetGameObjectType() == LogicGameObjectType.VILLAGE_OBJECT)
            {
                LogicVillageObjectData data = ((LogicVillageObject) gameObject).GetVillageObjectData();
                LogicData workData = null;

                if (data.IsForge())
                {
                    forgeSlot = level.GetForge().GetSlot(gameObject);
                    workData = level.GetForge().GetData(forgeSlot);
                }
                else if (data.IsHeroTavern())
                {
                    workData = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent().GetHeroFromWorkerTarget(gameObject);
                }
                else if (data.IsSeasonalDefenseUpgradeObject())
                {
                    workData = level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent().GetLogicModule(gameObject)?.GetData();
                }
                else if (data.IsGuardianUpgradeObject())
                {
                    workData = level.GetGuardianManager().GetGuardianFromWorkerTarget(gameObject);
                }

                if (workData != null)
                {
                    targetId = workData.GetGlobalID();
                }
            }

            return this.IsAllocatedJob(targetId, forgeSlot);
        }

        private LogicTimer GetUpgradeTimerForTarget(LogicGameObject gameObject, LogicLevel level)
        {
            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.VILLAGE_OBJECT:
                    LogicVillageObjectData data = ((LogicVillageObject) gameObject).GetVillageObjectData();
                    LogicTimer timer = null;

                    if (data.IsForge())
                    {
                        timer = level.GetForge().GetCraftTimer(level.GetForge().GetSlot(gameObject));
                    }
                    else if (data.IsHeroTavern())
                    {
                        LogicHeroTavernComponent heroTavernComponent = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
                        timer = heroTavernComponent?.GetTimerForHero(heroTavernComponent.GetHeroFromWorkerTarget(gameObject));
                    }
                    else if (data.IsSeasonalDefenseUpgradeObject())
                    {
                        timer = level.GetGameObjectManager().GetSeasonalDefenseBuilding()?.GetSeasonalDefenseComponent().GetLogicModule(gameObject)?.GetUpgradeTimer();
                    }
                    else if (data.IsGuardianUpgradeObject())
                    {
                        timer = level.GetGuardianManager().GetUpgradeTimer(level.GetGuardianManager().GetGuardianFromWorkerTarget(gameObject));
                    }

                    return timer ?? ((LogicVillageObject) gameObject).GetConstructionTimer();
                case LogicGameObjectType.BUILDING:
                    return ((LogicBuilding) gameObject).GetConstructionTimer() ?? gameObject.GetWeaponComponent()?.GetUpgradeTimer();
                case LogicGameObjectType.TRAP:
                    return ((LogicTrap) gameObject).GetConstructionTimer();
                default:
                    return null;
            }
        }

        protected override void RefreshPreviousJobs(LogicLevel level)
        {
            if (this.m_jobTimestamps.Count == 0 || this.m_state == LogicVillagerApprentice.STATE_LOCKED)
            {
                return;
            }

            if (this.IsRecurrentUsage() && LogicGamePlayUtil.GetWorkTimeRemaining(level, this.m_recurrentTargetId, this.m_recurrentForgeSlot) == 0)
            {
                this.m_recurrentTargetId = 0;
                this.m_recurrentForgeSlot = -1;
                this.SetRecurrentUsage(false);
            }

            int[] jobKeys = new int[this.m_jobTimestamps.Count];
            this.m_jobTimestamps.Keys.CopyTo(jobKeys, 0);

            for (int i = 0; i < jobKeys.Length; i++)
            {
                this.m_forgeSlot = this.m_recurrentForgeSlot;

                int targetId = this.m_forgeSlot != -1 ? jobKeys[i] - LogicBuilderApprentice.FORGE_SLOT_FACTOR * this.m_forgeSlot : jobKeys[i];

                if (LogicGamePlayUtil.GetWorkTimeRemaining(level, targetId, this.m_forgeSlot) == 0)
                {
                    this.RemoveJobTimestamp(targetId, level.GetGameMode().GetCurrentTime());
                }
            }
        }

        private int GetJobKey(int targetId)
        {
            return this.m_forgeSlot >= 0 ? targetId + LogicBuilderApprentice.FORGE_SLOT_FACTOR * this.m_forgeSlot : targetId;
        }

        private int GetLastTimestamp()
        {
            return this.m_jobTimestamps.TryGetValue(this.GetJobKey(this.m_targetId), out LogicArrayList<int> timestamps) ? timestamps[timestamps.Size() - 1] : 0;
        }

        private void UpdateJobTimestamp(int timestamp)
        {
            if (!this.m_jobTimestamps.TryGetValue(this.GetJobKey(this.m_targetId), out LogicArrayList<int> timestamps))
            {
                timestamps = new LogicArrayList<int>();
                this.m_jobTimestamps.Add(this.GetJobKey(this.m_targetId), timestamps);
            }

            timestamps.Add(timestamp);
        }

        private void RemoveJobTimestamp(int targetId, int currentTime)
        {
            if (this.m_jobTimestamps.TryGetValue(this.GetJobKey(targetId), out LogicArrayList<int> timestamps))
            {
                for (int i = 0; i + 1 < timestamps.Size(); i += 2)
                {
                    this.m_totalSavedTime += timestamps[i + 1] - timestamps[i];
                }

                if (timestamps.Size() % 2 == 1)
                {
                    this.m_totalSavedTime += this.m_data.GetBoostMultiplier(this.m_level) * (currentTime - timestamps[timestamps.Size() - 1]);
                }

                this.m_jobTimestamps.Remove(this.GetJobKey(targetId));
            }
        }

        private void UpdateLastJobTimestamp(int timestamp)
        {
            if (this.m_jobTimestamps.TryGetValue(this.GetJobKey(this.m_targetId), out LogicArrayList<int> timestamps) && timestamps.Size() % 2 == 1)
            {
                timestamps[timestamps.Size() - 1] = timestamp;
            }
        }
    }
}
