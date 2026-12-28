namespace Supercell.Magic.Logic.Command
{
    using Supercell.Magic.Titan.Debug;

    /// <summary>Limits how many commands run per second. Times are microseconds, and 60 sub ticks count as a second.</summary>
    public class LogicCommandRateLimiter
    {
        // The time that a command costs.
        private long m_value0;
        // The time that may be saved up, for commands that come at once.
        private long m_value8;
        // The time that is used up.
        private long m_value16;

        public LogicCommandRateLimiter(int commandsPerSecond, int commandsAtOnce)
        {
            this.SetRate(commandsPerSecond, commandsAtOnce);
        }

        /// <summary>v17.360.13 LogicCommandRateLimiter::setRate (0x10086E938)</summary>
        public void SetRate(int commandsPerSecond, int commandsAtOnce)
        {
            this.m_value0 = 1000000 / commandsPerSecond;
            this.m_value8 = this.m_value0 * commandsAtOnce;
        }

        /// <summary>Returns false when there are too many commands. v17.360.13 LogicCommandRateLimiter::consumeToken (0x10086E974).</summary>
        public bool ConsumeToken(int subTick, int count)
        {
            long now = 1000000L * (subTick + 1) / 60;
            long used = now - this.m_value8;

            if (used <= this.m_value16)
            {
                used = this.m_value16;
            }

            used += this.m_value0 * count;

            if (used > now)
            {
                Debugger.Warning("Rate limit exceeded");
                return false;
            }

            this.m_value16 = used;
            return true;
        }
    }
}
