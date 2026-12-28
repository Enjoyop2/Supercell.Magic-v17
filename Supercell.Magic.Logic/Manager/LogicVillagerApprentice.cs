namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicVillagerApprentice: an apprentice with its level and its current job.</summary>
    public class LogicVillagerApprentice
    {
        public const int STATE_LOCKED = 0;
        public const int STATE_READY = 1;
        public const int STATE_WORKING = 2;
        public const int STATE_COOLDOWN = 3;

        protected LogicVillagerApprenticeData m_data;
        protected LogicTimer m_jobTimer;
        protected int m_state;
        protected int m_level;

        private bool m_recurrentUsage;
        private bool m_seen;

        public LogicVillagerApprentice(LogicVillagerApprenticeData data)
        {
            this.m_data = data;
            this.m_level = -1;
        }

        public LogicVillagerApprenticeData GetData()
        {
            return this.m_data;
        }

        public int GetState()
        {
            return this.m_state;
        }

        public void SetState(int state)
        {
            this.m_state = state;
        }

        public int GetLevel()
        {
            return this.m_level;
        }

        public void SetLevel(int level)
        {
            this.m_level = level;
        }

        public bool IsSeen()
        {
            return this.m_seen;
        }

        public void SetSeen(bool seen)
        {
            this.m_seen = seen;
        }

        public int GetJobTimeRemaining(LogicLevel level)
        {
            return this.m_jobTimer != null ? this.m_jobTimer.GetRemainingSeconds(level.GetLogicTime()) : 0;
        }

        public virtual void Load(LogicJSONObject jsonObject, LogicLevel level)
        {
            this.m_data = (LogicVillagerApprenticeData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "dataId", 0), LogicDataType.VILLAGER_APPRENTICE) ?? this.m_data;
            this.m_level = LogicMath.Clamp(LogicJSONHelper.GetInt(jsonObject, "level", -1), -1, this.m_data.GetLevelCount() - 1);
            this.m_state = LogicJSONHelper.GetInt(jsonObject, "state", 0);

            if (this.m_level >= 0)
            {
                int remainingSeconds = LogicMath.Min(LogicJSONHelper.GetInt(jsonObject, "timer", 0), this.m_data.GetBoostTimeSeconds(this.m_level));

                this.StartJobTimer(remainingSeconds, level);
            }

            this.m_recurrentUsage = LogicJSONHelper.GetBool(jsonObject, "recurrentUsage");
            this.m_seen = LogicJSONHelper.GetBool(jsonObject, "seen");
        }

        public virtual void Save(LogicJSONObject jsonObject, LogicLevel level)
        {
            if (this.m_jobTimer != null)
            {
                jsonObject.Put("timer", new LogicJSONNumber(this.GetJobTimeRemaining(level)));
            }

            jsonObject.Put("dataId", new LogicJSONNumber(this.m_data.GetGlobalID()));
            jsonObject.Put("level", new LogicJSONNumber(this.m_level));
            jsonObject.Put("state", new LogicJSONNumber(this.m_state));
            jsonObject.Put("recurrentUsage", new LogicJSONBoolean(this.m_recurrentUsage));
            jsonObject.Put("seen", new LogicJSONBoolean(this.m_seen));
        }

        public bool IsRecurrentUsage()
        {
            return this.m_recurrentUsage;
        }

        public void SetRecurrentUsage(bool recurrentUsage)
        {
            this.m_recurrentUsage = recurrentUsage;
        }

        public virtual void Tick(LogicLevel level)
        {
        }

        public virtual void FastForwardTime(int secs, LogicLevel level)
        {
        }

        /// <summary>After the rest an apprentice can begin the same job again by itself.</summary>
        public virtual void ProcessRecurrence(LogicLevel level)
        {
        }

        /// <summary>Gives the target of a job that began again during the jump the time it saved.</summary>
        public virtual void ProcessRecurrenceFastForward(LogicLevel level, int secs)
        {
        }

        protected virtual void RefreshPreviousJobs(LogicLevel level)
        {
        }

        protected void StartJobTimer(int secs, LogicLevel level)
        {
            if (this.m_jobTimer == null)
            {
                this.m_jobTimer = new LogicTimer();
            }

            this.m_jobTimer.StartTimer(secs, level.GetLogicTime(), false, -1);
        }
    }
}
