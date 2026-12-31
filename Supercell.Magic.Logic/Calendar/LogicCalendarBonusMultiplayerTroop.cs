namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;

    public class LogicCalendarBonusMultiplayerTroop
    {
        private readonly LogicCombatItemData m_data;
        private readonly int m_count;
        private readonly int m_minTownHallLevel;
        private readonly int m_maxTownHallLevel;

        public LogicCalendarBonusMultiplayerTroop(LogicCombatItemData data, int count, int minTownHallLevel, int maxTownHallLevel)
        {
            this.m_data = data;
            this.m_count = count;
            this.m_minTownHallLevel = minTownHallLevel;
            this.m_maxTownHallLevel = maxTownHallLevel;
        }

        public LogicCombatItemData GetData()
        {
            return this.m_data;
        }

        public int GetCount()
        {
            return this.m_count;
        }

        public int GetMinTownHallLevel()
        {
            return this.m_minTownHallLevel;
        }

        public int GetMaxTownHallLevel()
        {
            return this.m_maxTownHallLevel;
        }
    }
}
