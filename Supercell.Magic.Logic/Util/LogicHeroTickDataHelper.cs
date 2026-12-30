using Supercell.Magic.Logic.Level;

namespace Supercell.Magic.Logic.Util
{
	/// <summary>What one tick changes for the heroes of a Hero Hall or hero altar.</summary>
	public sealed class LogicHeroTickDataHelper
	{
		private const int HEAL_TIME_PERCENT_INTERVAL_MS = 1936;

		private int i_healthTime;
		private int i_healTimePercent;
		private int i_healTimePercentAge;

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
			i_healthTime += 64;

			if (i_healTimePercentAge == 0)
			{
				i_healTimePercent = level.GetCalendar().GetHeroHealTimePercent();
			}

			i_healTimePercentAge = i_healTimePercentAge < LogicHeroTickDataHelper.HEAL_TIME_PERCENT_INTERVAL_MS ? i_healTimePercentAge + 64 : 0;
			regenerationIntervalMS = (i_healTimePercent * regenerationIntervalMS + 99) / 100;

			this.HealthSecondPassed = i_healthTime > regenerationIntervalMS;

			if (this.HealthSecondPassed)
			{
				i_healthTime -= regenerationIntervalMS;
			}
		}
	}
}