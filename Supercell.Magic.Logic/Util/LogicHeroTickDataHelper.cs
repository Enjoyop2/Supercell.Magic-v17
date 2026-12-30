using Supercell.Magic.Logic.Level;

namespace Supercell.Magic.Logic.Util
{
	/// <summary>What one tick changes for the heroes of a Hero Hall or hero altar.</summary>
	public sealed class LogicHeroTickDataHelper
	{
		private const int HEAL_TIME_PERCENT_INTERVAL_MS = 1936;

		private int m_healthTime;
		private int m_healTimePercent;
		private int m_healTimePercentAge;

		public int ClockTowerFastForward
		{
			get; private set;
		}
		public bool HealthSecondPassed
		{
			get; private set;
		}

		/// <summary>Asks the calendar only every two seconds how fast heroes heal.</summary>
		public void Tick(LogicLevel level, int clockTowerFastForward, int regenerationIntervalMS)
		{
			this.ClockTowerFastForward = clockTowerFastForward;
			m_healthTime += 64;

			if (m_healTimePercentAge == 0)
			{
				m_healTimePercent = level.GetCalendar().GetHeroHealTimePercent();
			}

			m_healTimePercentAge = m_healTimePercentAge < LogicHeroTickDataHelper.HEAL_TIME_PERCENT_INTERVAL_MS ? m_healTimePercentAge + 64 : 0;
			regenerationIntervalMS = (m_healTimePercent * regenerationIntervalMS + 99) / 100;

			this.HealthSecondPassed = m_healthTime > regenerationIntervalMS;

			if (this.HealthSecondPassed)
			{
				m_healthTime -= regenerationIntervalMS;
			}
		}
	}
}