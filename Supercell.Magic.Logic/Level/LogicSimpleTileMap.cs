namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Util;

    /// <summary>v17.360.13 LogicSimpleTileMap: which tiles of one Builder Base stage are taken, and by how many buildings.</summary>
    public class LogicSimpleTileMap
    {
        private readonly int m_stage;
        private readonly int m_builderHallLevel;
        private readonly int m_width;
        private readonly int m_height;
        private readonly int m_borderSize;

        private readonly LogicBBStageData m_stageData;
        private readonly LogicGameObject[] m_gameObjects;
        private readonly int[] m_buildingCounts;

        private int m_defenseCount;
        private int m_wallCount;
        private int m_trapCount;

        public LogicSimpleTileMap(int stage, int builderHallLevel, int width, int height, int borderSize)
        {
            this.m_stage = stage;
            this.m_builderHallLevel = builderHallLevel;
            this.m_width = width;
            this.m_height = height;
            this.m_borderSize = borderSize;
            this.m_stageData = LogicDataTables.GetBuilderBaseStageData(stage);
            this.m_gameObjects = new LogicGameObject[width * height];
            this.m_buildingCounts = new int[LogicDataTables.GetTable(LogicDataType.BUILDING).GetItemCount()];
        }

        /// <summary>Takes the tiles for the object. Returns false when one of them is taken already or the stage has enough of its kind.</summary>
        public bool AddGameObject(LogicGameObject gameObject, int tileX, int tileY)
        {
            if (this.ExceedsBuildingLimits(gameObject))
            {
                return false;
            }

            LogicGameObjectType type = gameObject.GetGameObjectType();

            int border = type == LogicGameObjectType.BUILDING || type == LogicGameObjectType.TRAP ? this.m_borderSize : 0;
            int width = gameObject.GetWidthInTiles();
            int height = gameObject.GetHeightInTiles();

            if (tileX < border || tileY < border || tileX + width > this.m_width - border || tileY + height > this.m_height - border)
            {
                return false;
            }

            for (int y = tileY; y < tileY + height; y++)
            {
                for (int x = tileX; x < tileX + width; x++)
                {
                    if (this.m_gameObjects[x + this.m_width * y] != null)
                    {
                        return false;
                    }
                }
            }

            for (int y = tileY; y < tileY + height; y++)
            {
                for (int x = tileX; x < tileX + width; x++)
                {
                    this.m_gameObjects[x + this.m_width * y] = gameObject;
                }
            }

            if (type == LogicGameObjectType.TRAP)
            {
                this.m_trapCount += 1;
            }
            else if (type == LogicGameObjectType.BUILDING)
            {
                LogicBuildingData buildingData = ((LogicBuilding) gameObject).GetBuildingData();

                if (buildingData.IsDefenseForBuildingLimits())
                {
                    this.m_defenseCount += 1;
                }
                else if (buildingData.IsWall())
                {
                    this.m_wallCount += 1;
                }
                else
                {
                    this.m_buildingCounts[buildingData.GetInstanceID()] += 1;
                }
            }

            return true;
        }

        public bool ExceedsBuildingLimits(LogicGameObject gameObject)
        {
            if (LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(this.m_builderHallLevel) == 0)
            {
                return false;
            }

            LogicGameObjectData data = gameObject.GetData();

            if (data.GetStage() != -1 && data.GetStage() != this.m_stage)
            {
                return true;
            }

            int maxCount = this.m_stageData.GetMaxBuildingCount(data, this.m_builderHallLevel);

            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.TRAP: return this.m_trapCount >= maxCount;
                case LogicGameObjectType.BUILDING:
                    LogicBuildingData buildingData = (LogicBuildingData) data;

                    if (buildingData.IsDefenseForBuildingLimits())
                    {
                        return this.m_defenseCount >= maxCount;
                    }

                    if (buildingData.IsWall())
                    {
                        return this.m_wallCount >= maxCount;
                    }

                    // Buildings that the stage does not limit have a count of 0.
                    return maxCount > 0 && this.m_buildingCounts[buildingData.GetInstanceID()] >= maxCount;
                default: return false;
            }
        }

        public void Clear()
        {
            this.m_defenseCount = 0;
            this.m_wallCount = 0;
            this.m_trapCount = 0;

            for (int i = 0; i < this.m_buildingCounts.Length; i++)
            {
                this.m_buildingCounts[i] = 0;
            }

            for (int i = 0; i < this.m_gameObjects.Length; i++)
            {
                this.m_gameObjects[i] = null;
            }
        }
    }
}
