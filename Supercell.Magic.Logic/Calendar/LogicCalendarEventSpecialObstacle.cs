namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventSpecialObstacle : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 15;

        private readonly LogicArrayList<LogicSpecialObstacleSpawnData> m_obstacles = new LogicArrayList<LogicSpecialObstacleSpawnData>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_obstacles.Clear();

            LogicJSONArray obstacleArray = jsonObject.GetJSONArray("obstacles");

            for (int i = 0; obstacleArray != null && i < obstacleArray.Size(); i++)
            {
                LogicJSONObject obstacleObject = obstacleArray.GetJSONObject(i);

                if (LogicJSONHelper.GetLogicData(obstacleObject, "obstacle") is LogicObstacleData obstacleData)
                {
                    int appearancePeriodHours = LogicJSONHelper.GetInt(obstacleObject, "appearancePeriodHours", 0);
                    int maxCount = LogicJSONHelper.GetInt(obstacleObject, "maxCount", 0);

                    if (appearancePeriodHours <= 0)
                    {
                        appearancePeriodHours = obstacleData.GetAppearancePeriodHours();
                    }

                    this.m_obstacles.Add(new LogicSpecialObstacleSpawnData(obstacleData, appearancePeriodHours >= 1 ? appearancePeriodHours : 168,
                                                                           maxCount > 0 ? maxCount : obstacleData.GetVillage2RespawnCount()));
                }
            }

            if (this.m_obstacles.Size() == 0)
            {
                this.RaiseError("No obstacles specified");
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_obstacles.Size() > 0)
            {
                LogicJSONArray obstacleArray = new LogicJSONArray(this.m_obstacles.Size());

                for (int i = 0; i < this.m_obstacles.Size(); i++)
                {
                    LogicSpecialObstacleSpawnData spawnData = this.m_obstacles[i];
                    LogicJSONObject obstacleObject = new LogicJSONObject();

                    LogicJSONHelper.SetLogicData(obstacleObject, "obstacle", spawnData.GetObstacle());
                    obstacleObject.Put("appearancePeriodHours", new LogicJSONNumber(spawnData.GetAppearancePeriodHours()));
                    obstacleObject.Put("maxCount", new LogicJSONNumber(spawnData.GetMaxCount()));
                    obstacleArray.Add(obstacleObject);
                }

                jsonObject.Put("obstacles", obstacleArray);
            }

            return jsonObject;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventSpecialObstacle.EVENT_TYPE;
        }

        public override bool HasEventEntry()
        {
            return this.SupportsVisibleTime();
        }

        public override bool SupportsVisibleTime()
        {
            return this.GetSCFile() != null;
        }

        public LogicArrayList<LogicSpecialObstacleSpawnData> GetObstacles()
        {
            return this.m_obstacles;
        }
    }
}
