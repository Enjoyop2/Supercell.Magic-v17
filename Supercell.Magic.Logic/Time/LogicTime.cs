namespace Supercell.Magic.Logic.Time
{
    public class LogicTime
    {
        private int m_tick;
        private int m_fullTick;

        public void IncreaseTick()
        {
            ++this.m_tick;

            if ((this.m_tick & 3) == 0)
            {
                ++this.m_fullTick;
            }
        }

        // Test before incrementing the tick.
        public bool IsFullTick()
        {
            return ((this.m_tick + 1) & 3) == 0;
        }

        public int GetTick()
        {
            return this.m_tick;
        }

        public int GetFullTick()
        {
            return this.m_fullTick;
        }

        public int GetTotalMS()
        {
            return this.m_fullTick << 6;
        }

        // One tick is 16 ms.
        public static int GetSecondsInTicks(int time)
        {
            return (int) (1000L * time / 16);
        }

        public static int GetMSInTicks(int time)
        {
            return time / 16;
        }

        public static int GetTicksInSeconds(int tick)
        {
            return (int) (16L * tick / 1000);
        }

        public static int GetRemainingTicksInSeconds(long remainingTicks)
        {
            return remainingTicks < 1 ? 0 : (int) ((16 * remainingTicks + 999) / 1000);
        }

        // Cooldowns use full ticks of 64 ms.
        public static int GetCooldownSecondsInTicks(int time)
        {
            return (int) (1000L * time / 64);
        }

        public static int GetCooldownTicksInSeconds(int time)
        {
            return (int) (64L * time / 1000);
        }
    }
}
