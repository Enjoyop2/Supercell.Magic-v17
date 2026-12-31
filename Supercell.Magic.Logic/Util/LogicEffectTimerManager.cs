namespace Supercell.Magic.Logic.Util
{
    public class LogicEffectTimerManager
    {
        private readonly LogicStatusEffectTimer m_freezeTimer;

        public LogicEffectTimerManager()
        {
            this.m_freezeTimer = new LogicStatusEffectTimer();
        }

        public void Tick()
        {
            this.m_freezeTimer.Tick();
        }

        public void Clear()
        {
            this.m_freezeTimer.Clear();
        }

        public void Freeze(int time, int delay, int percent)
        {
            this.m_freezeTimer.Add(percent, time, delay);
        }

        public bool IsFrozen()
        {
            return this.m_freezeTimer.GetStrength() > 0;
        }

        public bool IsFullyFrozen()
        {
            return this.m_freezeTimer.GetStrength() > 99;
        }

        public int GetFreezePercent()
        {
            return this.m_freezeTimer.GetStrength();
        }

        public int GetFreezeTimeTicks()
        {
            return this.m_freezeTimer.GetTotalDuration();
        }
    }
}
