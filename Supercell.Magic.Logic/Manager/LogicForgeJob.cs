namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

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

        public void StartTimer(int secs, LogicLevel level, bool setEndTimestamp)
        {
            this.m_timer ??= new LogicTimer();
            this.m_timer.StartTimer(secs, level.GetLogicTime(), setEndTimestamp, setEndTimestamp ? level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp() : -1);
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

            this.StartTimer(remainingSeconds, level, false);

            if (remainingSeconds >= 1)
            {
                this.CreateWorkerTarget(level);
                this.LoadWorker(jsonArray.Size() > 3 ? jsonArray.GetJSONNumber(3) : null, level);
            }
        }

        public void Load(LogicJSONObject jsonObject, LogicLevel level)
        {
            LogicJSONNumber dataNumber = jsonObject.GetJSONNumber("fg_id");

            if (dataNumber == null)
            {
                return;
            }

            this.m_data = (LogicForgeData) LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.FORGE);
            this.m_tier = LogicMath.Clamp(LogicJSONHelper.GetInt(jsonObject, "fg_tier", 0), 0, this.m_data.GetTierCount() - 1);
            this.m_timer = LogicTimer.Load(jsonObject, level.GetLogicTime(), "fg_t", "fg_t_end", "fg_ff");

            if (this.GetTimeRemaining(level) >= 1)
            {
                this.CreateWorkerTarget(level);
                this.LoadWorker(jsonObject.GetJSONNumber("fg_wid"), level);
            }
        }

        private void LoadWorker(LogicJSONNumber workerNumber, LogicLevel level)
        {
            if (workerNumber == null || workerNumber.GetIntValue() == -1)
            {
                return;
            }

            if (workerNumber.GetIntValue() != 0)
            {
                this.m_workerTarget.SetWorkerId(workerNumber.GetIntValue());
            }
            else
            {
                this.m_workerTarget.SetTempWorker(true);
            }

            level.GetWorkerManagerById(0).AllocateWorker(this.m_workerTarget);
        }

        public LogicJSONObject Save(LogicLevel level)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_timer != null)
            {
                jsonObject.Put("fg_id", new LogicJSONNumber(this.m_data.GetGlobalID()));
                jsonObject.Put("fg_tier", new LogicJSONNumber(this.m_tier));
                this.m_timer.Save(jsonObject, level.GetLogicTime(), "fg_t", "fg_t_end", "fg_ff");

                if (this.HasWorkerAllocated())
                {
                    jsonObject.Put("fg_wid", new LogicJSONNumber(this.m_workerTarget.IsTempWorker() ? 0 : this.m_workerTarget.GetWorkerId()));
                }
            }

            return jsonObject;
        }

        public void LoadingFinished(LogicLevel level)
        {
            if (this.m_timer != null)
            {
                int craftingTime = this.m_data.GetCraftingTime(this.m_tier, null);

                if (this.GetTimeRemaining(level) > craftingTime)
                {
                    this.StartTimer(craftingTime, level, true);
                }
            }
        }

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
                if (this.m_timer.IsUsingEndTimestamp(level))
                {
                    this.m_timer.AdjustEndSubtick(level);
                }
                else
                {
                    this.StartTimer(LogicMath.Max(0, this.GetTimeRemaining(level) - secs), level, false);
                }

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
