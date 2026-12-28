namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Level;

    /// <summary>What one tick changes for the heroes of a Hero Hall or hero altar.</summary>
    public sealed class LogicHeroTickDataHelper
    {
        private const int HEAL_TIME_PERCENT_INTERVAL_MS = 1936;

        private int m_healthTime;
        private int m_healTimePercent;
        private int m_healTimePercentAge;

        public int ClockTowerFastForward { get; private set; }
        public bool HealthSecondPassed { get; private set; }

        /// <summary>Asks the calendar only every two seconds how fast heroes heal.</summary>
        public void Tick(LogicLevel level, int clockTowerFastForward, int regenerationIntervalMS)
        {
            this.ClockTowerFastForward = clockTowerFastForward;
            this.m_healthTime += 64;

            if (this.m_healTimePercentAge == 0)
            {
                this.m_healTimePercent = level.GetCalendar().GetHeroHealTimePercent();
            }

            this.m_healTimePercentAge = this.m_healTimePercentAge < LogicHeroTickDataHelper.HEAL_TIME_PERCENT_INTERVAL_MS ? this.m_healTimePercentAge + 64 : 0;
            regenerationIntervalMS = (this.m_healTimePercent * regenerationIntervalMS + 99) / 100;

            this.HealthSecondPassed = this.m_healthTime > regenerationIntervalMS;

            if (this.HealthSecondPassed)
            {
                this.m_healthTime -= regenerationIntervalMS;
            }
        }
    }
}
