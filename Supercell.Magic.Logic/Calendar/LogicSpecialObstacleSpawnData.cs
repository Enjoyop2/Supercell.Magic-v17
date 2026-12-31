namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;

    public class LogicSpecialObstacleSpawnData
    {
        private readonly LogicObstacleData m_obstacle;
        private readonly int m_appearancePeriodHours;
        private readonly int m_maxCount;

        public LogicSpecialObstacleSpawnData(LogicObstacleData obstacle, int appearancePeriodHours, int maxCount)
        {
            this.m_obstacle = obstacle;
            this.m_appearancePeriodHours = appearancePeriodHours;
            this.m_maxCount = maxCount;
        }

        public LogicObstacleData GetObstacle()
        {
            return this.m_obstacle;
        }

        public int GetAppearancePeriodHours()
        {
            return this.m_appearancePeriodHours;
        }

        public int GetMaxCount()
        {
            return this.m_maxCount;
        }
    }
}
