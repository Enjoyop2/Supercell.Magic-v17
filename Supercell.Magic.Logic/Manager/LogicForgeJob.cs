namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicForgeJob: one slot of the forge.</summary>
    public class LogicForgeJob
    {
        private LogicForgeData m_data;
        private LogicTimer m_timer;
        private LogicGameObject m_workerTarget;
        private int m_tier;
        private readonly int m_slot;

        public LogicForgeJob(int slot)
        {
            this.m_slot = slot;
        }

        public LogicForgeData GetData()
        {
            return this.m_data;
        }

        public void SetData(LogicForgeData data)
        {
            this.m_data = data;
        }

        public int GetTier()
        {
            return this.m_tier;
        }

        public void SetTier(int tier)
        {
            this.m_tier = tier;
        }

        public int GetSlot()
        {
            return this.m_slot;
        }

        public int GetVillageType()
        {
            return 0;
        }

        public LogicGameObject GetWorkerTarget()
        {
            return this.m_workerTarget;
        }

        public bool HasTimer()
        {
            return this.m_timer != null;
        }

        public LogicTimer GetTimer()
        {
            return this.m_timer;
        }

        public int GetTimeRemaining(LogicLevel level)
        {
            return this.m_timer != null ? this.m_timer.GetRemainingSeconds(level.GetLogicTime()) : 0;
        }

        public void StartTimer(int secs, LogicLevel level)
        {
            this.m_timer ??= new LogicTimer();
            this.m_timer.StartTimer(secs, level.GetLogicTime(), false, -1);
        }

        public void RemoveTimer()
        {
            if (this.m_timer != null)
            {
                this.m_timer.Destruct();
                this.m_timer = null;
            }

            this.m_data = null;
        }

        public bool CanCollect(LogicLevel level)
        {
            return this.m_timer != null && this.m_timer.GetRemainingSeconds(level.GetLogicTime()) < 1;
        }

        /// <summary>The object that the builder of this slot works at. It stands where the forge stands.</summary>
        public LogicGameObject CreateWorkerTarget(LogicLevel level)
        {
            if (this.m_workerTarget == null)
            {
                this.m_workerTarget = LogicGameObjectFactory.CreateGameObject(LogicDataTables.GetForgeVillageObjectData(), level, 0);

                LogicVillageObject forge = level.GetGameObjectManagerAt(0).GetForge();

                if (forge != null)
                {
                    this.m_workerTarget.SetPosition(forge.GetPosition());
                }
            }

            return this.m_workerTarget;
        }

        public void Load(LogicJSONArray jsonArray, LogicLevel level)
        {
            if (jsonArray.Size() == 0)
            {
                return;
            }

            this.m_data = (LogicForgeData) LogicDataTables.GetDataById(jsonArray.GetJSONNumber(0).GetIntValue(), LogicDataType.FORGE);
            this.m_tier = LogicMath.Clamp(jsonArray.GetJSONNumber(1).GetIntValue(), 0, this.m_data.GetTierCount() - 1);

            int remainingSeconds = LogicMath.Min(jsonArray.GetJSONNumber(2).GetIntValue(), this.m_data.GetCraftingTime(this.m_tier, null));

            this.StartTimer(remainingSeconds, level);

            if (remainingSeconds >= 1)
            {
                this.CreateWorkerTarget(level);

                if (jsonArray.Size() > 3)
                {
                    int workerId = jsonArray.GetJSONNumber(3).GetIntValue();

                    if (workerId != 0)
                    {
                        this.m_workerTarget.SetWorkerId(workerId);
                    }
                    else
                    {
                        this.m_workerTarget.SetTempWorker(true);
                    }

                    level.GetWorkerManagerById(0).AllocateWorker(this.m_workerTarget);
                }
            }
        }

        public LogicJSONArray Save(LogicLevel level)
        {
            LogicJSONArray jsonArray = new LogicJSONArray(4);

            if (this.m_timer != null)
            {
                jsonArray.Add(new LogicJSONNumber(this.m_data.GetGlobalID()));
                jsonArray.Add(new LogicJSONNumber(this.m_tier));
                jsonArray.Add(new LogicJSONNumber(this.GetTimeRemaining(level)));

                if (this.HasWorkerAllocated())
                {
                    jsonArray.Add(new LogicJSONNumber(this.m_workerTarget.IsTempWorker() ? 0 : this.m_workerTarget.GetWorkerId()));
                }
            }

            return jsonArray;
        }

        /// <summary>Lets the builder go when the job is done. What was made waits in the slot.</summary>
        public void Tick(LogicLevel level)
        {
            if (this.m_timer != null && this.HasWorkerAllocated())
            {
                LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_timer, level, this.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_timer, level, this.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_timer, level, this.m_data.GetGlobalID(), 0, this.m_slot);

                if (this.m_timer.GetRemainingSeconds(level.GetLogicTime()) <= 0)
                {
                    level.GetWorkerManagerById(this.m_workerTarget.GetVillageType()).DeallocateWorker(this.m_workerTarget);
                    level.GetGameObjectManager().GetForge()?.GetListener()?.RefreshState();
                }
            }
        }

        public void FastForwardTime(int secs, LogicLevel level)
        {
            if (this.m_timer != null)
            {
                this.StartTimer(LogicMath.Max(0, this.GetTimeRemaining(level) - secs), level);

                if (this.HasWorkerAllocated())
                {
                    LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(this.m_timer, secs, level, this.GetVillageType());
                    LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_timer, secs, level, this.GetVillageType());
                    LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_timer, secs, level, this.m_data.GetGlobalID(), 0, this.m_slot);
                }
            }
        }

        public bool HasWorkerAllocated()
        {
            return this.m_workerTarget != null && (this.m_workerTarget.GetWorkerId() != 0 || this.m_workerTarget.IsTempWorker());
        }
    }
}
