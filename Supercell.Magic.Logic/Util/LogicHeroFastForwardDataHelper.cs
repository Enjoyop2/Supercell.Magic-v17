namespace Supercell.Magic.Logic.Util
{
    public sealed class LogicHeroFastForwardDataHelper
    {
        private int m_seconds;
        private int m_healthSeconds;
        private int m_clockTowerSeconds;

        public int GetSeconds() => this.m_seconds;
        public void SetSeconds(int value) => this.m_seconds = value;
        public int GetHealthSeconds() => this.m_healthSeconds;
        public void SetHealthSeconds(int value) => this.m_healthSeconds = value;
        public int GetClockTowerSeconds() => this.m_clockTowerSeconds;
        public void SetClockTowerSeconds(int value) => this.m_clockTowerSeconds = value;
    }
}
