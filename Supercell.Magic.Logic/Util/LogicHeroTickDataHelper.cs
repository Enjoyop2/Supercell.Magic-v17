namespace Supercell.Magic.Logic.Util
{
    public sealed class LogicHeroTickDataHelper
    {
        private int m_healthTime;
        private int m_clockTowerFastForward;
        private bool m_healthSecondPassed;

        public void Tick(int clockTowerFastForward, int regenerationIntervalMS)
        {
            this.m_clockTowerFastForward = clockTowerFastForward;
            this.m_healthTime += 64;
            this.m_healthSecondPassed = this.m_healthTime > regenerationIntervalMS;

            if (this.m_healthSecondPassed)
            {
                this.m_healthTime -= regenerationIntervalMS;
            }
        }

        public int GetClockTowerFastForward() => this.m_clockTowerFastForward;
        public bool GetHealthSecondPassed() => this.m_healthSecondPassed;
    }
}
