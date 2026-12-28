namespace Supercell.Magic.Logic.Time
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class LogicTimer
    {
        private int m_remainingTime;
        private int m_endTimestamp;
        private int m_fastForward;

        public LogicTimer()
        {
            this.m_endTimestamp = -1;
        }

        public void Destruct()
        {
            this.m_remainingTime = 0;
            this.m_endTimestamp = -1;
            this.m_fastForward = 0;
        }

        public int GetRemainingSeconds(LogicTime time)
        {
                        return LogicTime.GetRemainingTicksInSeconds((long) this.m_remainingTime - time.GetTick() - this.m_fastForward);
        }

        public int GetRemainingMS(LogicTime time)
        {
                        return 16 * (this.m_remainingTime - time.GetTick() - this.m_fastForward);
        }

        public void StartTimer(int totalSecs, LogicTime time, bool setEndTimestamp, int currentTimestamp)
        {
            this.m_remainingTime = LogicTime.GetSecondsInTicks(totalSecs) + time.GetTick();
            this.m_fastForward = 0;

            if (currentTimestamp != -1 && setEndTimestamp)
            {
                this.m_endTimestamp = currentTimestamp + totalSecs;
            }
        }

        public void FastForward(int totalSecs)
        {
            this.m_remainingTime -= LogicTime.GetSecondsInTicks(totalSecs);
        }

        public void FastForwardSubticks(int tick)
        {
            if (tick > 0)
            {
                this.m_remainingTime -= tick;
            }
        }

        public void AdjustEndSubtick(LogicLevel level)
        {
            if (this.m_endTimestamp != -1)
            {
                int currentTime = LogicDataTables.GetGlobals().AdjustEndSubtickUseCurrentTime()
                    ? level.GetGameMode().GetCurrentTime()
                    : level.GetGameMode().GetStartTime();

                if (currentTime != -1)
                {
                    int remainingSecs = this.m_endTimestamp - currentTime;
                    int clamp = LogicDataTables.GetGlobals().GetClampLongTimeStampsToDays();

                    if (clamp * 86400 > 0)
                    {
                        if (remainingSecs > 86400 * clamp)
                        {
                            remainingSecs = 86400 * clamp;
                        }
                        else if (remainingSecs < -86400 * clamp)
                        {
                            remainingSecs = -86400 * clamp;
                        }
                    }

                    this.m_remainingTime = level.GetLogicTime().GetTick() + LogicTime.GetSecondsInTicks(remainingSecs);
                }
            }
        }

        public int GetEndTimestamp()
        {
            return this.m_endTimestamp;
        }

        public void SetEndTimestamp(int endTimestamp)
        {
            if (endTimestamp != -1)
            {
                this.m_endTimestamp = endTimestamp;
            }
        }

        public int GetFastForward()
        {
            return this.m_fastForward;
        }

        /// <summary>Skips time that a boost gives on top of the real time. A sub tick is 16 ms.</summary>
        public void AddSpecialFastForwardedSeconds(int secs)
        {
            this.m_fastForward += (int) (1000L * secs / 16);
        }

        public void SetFastForward(int value)
        {
            this.m_fastForward = value;
        }

        public static void SetLogicTimer(LogicJSONObject jsonObject, LogicTimer timer, LogicLevel level, string key)
        {
            if (timer != null)
            {
                int remainingSeconds = timer.GetRemainingSeconds(level.GetLogicTime());

                if (remainingSeconds > 0)
                {
                    jsonObject.Put(key, new LogicJSONNumber(remainingSeconds));
                }
            }
        }

        public static LogicTimer GetLogicTimer(LogicJSONObject jsonObject, LogicTime time, string key, int maxTime)
        {
            LogicJSONNumber number = (LogicJSONNumber) jsonObject.Get(key);

            if (number != null)
            {
                LogicTimer timer = new LogicTimer();

                int remainingSeconds = LogicMath.Min(number.GetIntValue(), maxTime);
                int tick = time.GetTick();

                timer.m_remainingTime = tick + LogicTime.GetSecondsInTicks(remainingSeconds);

                return timer;
            }

            return null;
        }
    }
}