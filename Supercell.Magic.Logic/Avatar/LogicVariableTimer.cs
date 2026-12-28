namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Titan.Math;

    /// <summary>A timer that lives in avatar variables: the sub tick and the timestamp at which it ends and, when it can be paused, the ticks left.</summary>
    public class LogicVariableTimer
    {
        private readonly LogicClientAvatar m_avatar;

        private readonly int m_endSubTickVariable;
        private readonly int m_endTimestampVariable;
        private readonly int m_pausedTicksVariable;

        /// <param name="pausedTicksVariable">-1 for a timer that cannot be paused.</param>
        public LogicVariableTimer(LogicClientAvatar avatar, int endSubTickVariable, int endTimestampVariable, int pausedTicksVariable)
        {
            this.m_avatar = avatar;
            this.m_endSubTickVariable = endSubTickVariable;
            this.m_endTimestampVariable = endTimestampVariable;
            this.m_pausedTicksVariable = pausedTicksVariable;
        }

        public bool IsPaused()
        {
            return this.m_avatar.GetVariableById(this.m_pausedTicksVariable) > 0;
        }

        public int GetSecondsRemaining()
        {
            int remainingTicks = this.m_avatar.GetVariableById(this.m_endSubTickVariable) - this.GetTick();

            return this.IsPaused() || remainingTicks < 1 ? 0 : (int) ((16L * remainingTicks + 999) / 1000);
        }

        public int GetPausedSecondsRemaining()
        {
            return (int) ((16L * this.m_avatar.GetVariableById(this.m_pausedTicksVariable) + 999) / 1000);
        }

        /// <summary>Adds the seconds to those that are left.</summary>
        public void Start(int secs, int passedSecs)
        {
            this.Resume();

            int remainingSecs = this.GetSecondsRemaining() + secs - passedSecs;

            if (remainingSecs < 1)
            {
                this.m_avatar.SetVariableById(this.m_endSubTickVariable, this.GetTick());
            }
            else
            {
                this.SetEnd(LogicVariableTimer.GetTicks(remainingSecs), remainingSecs);
            }
        }

        public int Tick()
        {
            int remainingSecs = this.GetSecondsRemaining();

            if (remainingSecs == 0)
            {
                this.m_avatar.SetVariableById(this.m_endSubTickVariable, 0);
            }

            return remainingSecs;
        }

        public bool Pause()
        {
            int remainingSecs = this.GetSecondsRemaining();

            if (this.m_pausedTicksVariable < 0 || remainingSecs == 0)
            {
                return false;
            }

            this.m_avatar.SetVariableById(this.m_pausedTicksVariable, LogicVariableTimer.GetTicks(remainingSecs));
            return true;
        }

        public bool Resume()
        {
            int pausedTicks = this.m_avatar.GetVariableById(this.m_pausedTicksVariable);

            if (pausedTicks < 1)
            {
                return false;
            }

            this.m_avatar.SetVariableById(this.m_pausedTicksVariable, 0);
            this.SetEnd(pausedTicks, (int) (16L * pausedTicks / 1000));
            return true;
        }

        /// <param name="timestamp">The current time; the timer then ends at its stored timestamp. -1 when unknown.</param>
        public int FastForward(int secs, int timestamp)
        {
            int remainingSecs = this.GetSecondsRemaining() - secs;
            int endSubTick = 0;

            if (remainingSecs > 0)
            {
                int endTimestamp = this.m_avatar.GetVariableById(this.m_endTimestampVariable);

                endSubTick = timestamp < 1 || endTimestamp < 1
                    ? this.m_avatar.GetVariableById(this.m_endSubTickVariable) - LogicVariableTimer.GetTicks(secs)
                    : this.GetTick() + LogicVariableTimer.GetTicks(endTimestamp - timestamp - secs);
            }

            this.m_avatar.SetVariableById(this.m_endSubTickVariable, endSubTick);
            return remainingSecs;
        }

        private static int GetTicks(int secs)
        {
            return (int) (1000L * secs / 16);
        }

        private int GetTick()
        {
            return this.m_avatar.GetLevel().GetLogicTime().GetTick();
        }

        private void SetEnd(int ticks, int secs)
        {
            int timestamp = this.m_avatar.GetLevel().GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp();

            this.m_avatar.SetVariableById(this.m_endSubTickVariable, this.GetTick() + ticks);

            if (timestamp != -1)
            {
                this.m_avatar.SetVariableById(this.m_endTimestampVariable, timestamp + secs);
            }
        }
    }
}
