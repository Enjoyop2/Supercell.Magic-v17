namespace Supercell.Magic.Logic.Command
{
    using Supercell.Magic.Titan.Debug;

    // Times in microseconds. 60 sub-ticks per second.
    public class LogicCommandRateLimiter
    {
        private long m_commandInterval;
        private long m_burstDuration;
        private long m_usedTime;

        public LogicCommandRateLimiter(int commandsPerSecond, int commandsAtOnce)
        {
            this.SetRate(commandsPerSecond, commandsAtOnce);
        }

        public void SetRate(int commandsPerSecond, int commandsAtOnce)
        {
            this.m_commandInterval = 1000000 / commandsPerSecond;
            this.m_burstDuration = this.m_commandInterval * commandsAtOnce;
        }

        public bool ConsumeToken(int subTick, int count)
        {
            long now = 1000000L * (subTick + 1) / 60;
            long used = now - this.m_burstDuration;

            if (used <= this.m_usedTime)
            {
                used = this.m_usedTime;
            }

            used += this.m_commandInterval * count;

            if (used > now)
            {
                Debugger.Warning("Rate limit exceeded");
                return false;
            }

            this.m_usedTime = used;
            return true;
        }
    }
}
