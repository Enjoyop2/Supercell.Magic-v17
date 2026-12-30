namespace Supercell.Magic.Logic.Util
{
	public class LogicEffectTimerManager
	{
		private readonly LogicStatusEffectTimer m_freezeTimer;

		public LogicEffectTimerManager()
		{
			m_freezeTimer = new LogicStatusEffectTimer();
		}

		public void Tick()
		{
			m_freezeTimer.Tick();
		}

		public void Freeze(int time, int delay, int percent)
		{
			m_freezeTimer.Add(percent, time, delay);
		}

		public bool IsFrozen() =>
			m_freezeTimer.GetStrength() > 0;

		public bool IsFullyFrozen() =>
			m_freezeTimer.GetStrength() > 99;

		public int GetFreezePercent() =>
			m_freezeTimer.GetStrength();

		public int GetFreezeTimeTicks() =>
			m_freezeTimer.GetTotalDuration();
	}
}