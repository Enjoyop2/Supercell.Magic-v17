namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>
    ///     v17.360.13 LogicLayoutMigrator: moves a Builder Base that was saved with one map to the stages that its Builder Hall allows.
    /// </summary>
    public class LogicLayoutMigrator
    {
        private const int OUTPOST = 1000078;
        private const int REINFORCEMENT_CAMP = 1000049;
        private const int ARCHER_TOWER = 1000048;
        private const int WALL = 1000033;

        /// <summary>The obstacles that the second stage opens with, and how many of each.</summary>
        private static readonly int[] SECOND_STAGE_OBSTACLES =
        {
            8000091, 8000092, 8000093, 8000094, 8000095, 8000096, 8000097, 8000098, 8000099, 8000100, 8000101, 8000102, 8000105, 8000106, 8000107
        };

        private static readonly int[] SECOND_STAGE_OBSTACLE_COUNTS = {5, 4, 4, 8, 6, 8, 5, 4, 2, 5, 5, 8, 2, 1, 2};

        private readonly LogicLevel m_level;
        private readonly LogicGameObjectManager m_gameObjectManager;
        private readonly LogicRandom m_random;

        private readonly LogicArrayList<LogicGameObject> m_buildings;
        private readonly LogicArrayList<LogicGameObject> m_heroFlags;
        private readonly LogicArrayList<LogicGameObject> m_traps;
        private readonly LogicArrayList<LogicGameObject> m_decos;
        private readonly LogicArrayList<LogicGameObject> m_obstacles;

        private LogicBuilding m_builderHall;
        private int m_maxStage;
        private LogicSimpleTileMap[] m_tileMaps;

        public LogicLayoutMigrator(LogicLevel level)
        {
            this.m_level = level;
            this.m_gameObjectManager = level.GetGameObjectManagerAt(1);
            this.m_random = new LogicRandom(0);
            this.m_buildings = new LogicArrayList<LogicGameObject>();
            this.m_heroFlags = new LogicArrayList<LogicGameObject>();
            this.m_traps = new LogicArrayList<LogicGameObject>();
            this.m_decos = new LogicArrayList<LogicGameObject>();
            this.m_obstacles = new LogicArrayList<LogicGameObject>();
            this.m_maxStage = -1;
        }

        public void MigrateLayouts(LogicAvatar avatar)
        {
            this.m_builderHall = this.m_gameObjectManager.GetTownHall();

            if (this.m_builderHall == null)
            {
                return;
            }

            this.InitObjects();
            this.InitStages();

            if (avatar != null && avatar.IsClientAvatar())
            {
                this.m_random.SetIteratedRandomSeed(((LogicClientAvatar) avatar).GetId().HashCode());
            }

            // The provider of ready-made layouts (LogicMigrationLayoutProvider) has none, so a base that cannot be moved is placed anew.
            if (!this.TryMovingVillage())
            {
                this.PlaceLockedBuildings(0, 0);
            }

            this.PlaceOrRemove(this.m_buildings);
            this.PlaceOrRemove(this.m_traps);
            this.PlaceOrRemove(this.m_heroFlags);

            for (int i = 0; i < this.m_decos.Size(); i++)
            {
                this.m_decos[i].SetPositionXY(-1 << 9, -1 << 9, 0);
            }

            this.PlaceObstacles();

            if (this.m_maxStage > 0)
            {
                LogicWorkerManager workerManager = this.m_level.GetWorkerManagerById(1);
                LogicGameObject workerTarget = workerManager.GetWorkerTarget(this.m_builderHall);

                if (workerTarget != null && workerManager.GetFreeWorkers() > 0)
                {
                    workerManager.DeallocateWorker(workerTarget);
                    workerManager.AllocateWorker(workerTarget);
                }
            }
        }

        private void InitObjects()
        {
            this.InitObjects(LogicGameObjectType.BUILDING, this.m_buildings);
            this.InitObjects(LogicGameObjectType.TRAP, this.m_traps);
            this.InitObjects(LogicGameObjectType.DECO, this.m_decos);
            this.InitObjects(LogicGameObjectType.HERO_FLAG, this.m_heroFlags);
            this.InitObjects(LogicGameObjectType.OBSTACLE, this.m_obstacles);
            this.PlaceUnplacedObjects();

            this.m_maxStage = LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(this.m_builderHall.GetUpgradeLevel());
            this.m_tileMaps = new LogicSimpleTileMap[this.m_maxStage + 1];

            for (int i = 0; i <= this.m_maxStage; i++)
            {
                this.m_tileMaps[i] = new LogicSimpleTileMap(i, this.m_builderHall.GetUpgradeLevel(), LogicLevel.VILLAGE2_TILEMAP_SIZE_X, LogicLevel.VILLAGE2_TILEMAP_SIZE_Y, 3);
            }
        }

        private void InitObjects(LogicGameObjectType type, LogicArrayList<LogicGameObject> list)
        {
            LogicArrayList<LogicGameObject> gameObjects = this.m_gameObjectManager.GetGameObjects(type);

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                list.Add(gameObjects[i]);
                LogicV2HomeDataCommand.ResetPositionInOtherLayouts(gameObjects[i]);
            }
        }

        /// <summary>Everything that waits for a place in the Builder Base gets one now.</summary>
        private void PlaceUnplacedObjects()
        {
            LogicArrayList<LogicDataSlot> unplacedObjects = this.m_level.GetUnplacedBuildings();

            for (int i = 0; unplacedObjects != null && i < unplacedObjects.Size(); i++)
            {
                LogicDataSlot slot = unplacedObjects[i];

                if (!(slot.GetData() is LogicGameObjectData data) || data.GetVillageType() != 1)
                {
                    continue;
                }

                LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, this.m_level, 1);

                switch (gameObject.GetGameObjectType())
                {
                    case LogicGameObjectType.BUILDING:
                        ((LogicBuilding) gameObject).SetUpgradeLevel(slot.GetCount());
                        this.m_buildings.Add(gameObject);
                        break;
                    case LogicGameObjectType.OBSTACLE:
                        ((LogicObstacle) gameObject).SetShoveled();
                        this.m_obstacles.Add(gameObject);
                        break;
                    case LogicGameObjectType.TRAP:
                        ((LogicTrap) gameObject).SetUpgradeLevel(slot.GetCount());
                        this.m_traps.Add(gameObject);
                        break;
                    case LogicGameObjectType.DECO:
                        this.m_decos.Add(gameObject);
                        break;
                    case LogicGameObjectType.HERO_FLAG:
                        this.m_heroFlags.Add(gameObject);
                        break;
                    default:
                        gameObject.Destruct();
                        continue;
                }

                this.m_gameObjectManager.AddGameObject(gameObject, -1);
                unplacedObjects.Remove(i--);
            }
        }

        private void InitStages()
        {
            for (int stage = this.m_level.GetMaxUnlockedStage(1) + 1; stage <= this.m_maxStage; stage++)
            {
                this.m_level.SetMaxUnlockedStage(stage);

                if (stage == 1)
                {
                    this.AddBuildingsToSecondStage(LogicLayoutMigrator.OUTPOST, 1);
                    this.AddBuildingsToSecondStage(LogicLayoutMigrator.REINFORCEMENT_CAMP, 1);
                    this.AddBuildingsToSecondStage(LogicLayoutMigrator.ARCHER_TOWER, 3);
                    this.AddBuildingsToSecondStage(LogicLayoutMigrator.WALL, 110);

                    for (int i = 0; i < LogicLayoutMigrator.SECOND_STAGE_OBSTACLES.Length; i++)
                    {
                        for (int j = 0; j < LogicLayoutMigrator.SECOND_STAGE_OBSTACLE_COUNTS[i]; j++)
                        {
                            this.m_obstacles.Add(this.CreateOnSecondStage(LogicLayoutMigrator.SECOND_STAGE_OBSTACLES[i]));
                        }
                    }
                }

                this.m_gameObjectManager.AddVillageObjects();
                this.m_level.GetTileMap(stage).UpdateRoomIndices();
            }
        }

        /// <summary>Adds as many of these buildings as the village lacks.</summary>
        private void AddBuildingsToSecondStage(int globalId, int count)
        {
            for (int i = 0, size = this.m_buildings.Size(); i < size; i++)
            {
                if (this.m_buildings[i].GetData().GetGlobalID() == globalId)
                {
                    count -= 1;
                }
            }

            for (int i = 0; i < count; i++)
            {
                this.m_buildings.Add(this.CreateOnSecondStage(globalId));
            }
        }

        private LogicGameObject CreateOnSecondStage(int globalId)
        {
            LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject((LogicGameObjectData) LogicDataTables.GetDataById(globalId), this.m_level, 1, 1);
            this.m_gameObjectManager.AddGameObject(gameObject, -1);
            return gameObject;
        }

        /// <summary>Tries to keep the shape of a base with one stage: first centered as a whole, then centered on the Builder Hall.</summary>
        private bool TryMovingVillage()
        {
            if (this.m_maxStage != 0)
            {
                return false;
            }

            int minX = LogicLevel.VILLAGE2_TILEMAP_SIZE_X;
            int minY = LogicLevel.VILLAGE2_TILEMAP_SIZE_Y;
            int maxX = 0;
            int maxY = 0;

            for (int i = 0; i < this.m_buildings.Size() + this.m_traps.Size(); i++)
            {
                LogicGameObject gameObject = i < this.m_buildings.Size() ? this.m_buildings[i] : this.m_traps[i - this.m_buildings.Size()];

                if (!LogicLayoutMigrator.IsLockedBuilding(gameObject))
                {
                    minX = LogicMath.Min(minX, gameObject.GetTileX());
                    minY = LogicMath.Min(minY, gameObject.GetTileY());
                    maxX = LogicMath.Max(maxX, gameObject.GetTileX() + gameObject.GetWidthInTiles());
                    maxY = LogicMath.Max(maxY, gameObject.GetTileY() + gameObject.GetHeightInTiles());
                }
            }

            // Three tiles on each side stay free.
            int width = maxX - minX;
            int height = maxY - minY;

            if (width >= 1 && width <= 34 && height >= 1 && height <= 34 &&
                this.TryMovingVillage(((LogicLevel.VILLAGE2_TILEMAP_SIZE_X - width) >> 1) - minX, ((LogicLevel.VILLAGE2_TILEMAP_SIZE_Y - height) >> 1) - minY, 0))
            {
                return true;
            }

            return this.TryMovingVillage((LogicLevel.VILLAGE2_TILEMAP_SIZE_X - this.m_builderHall.GetWidthInTiles()) / 2 - this.m_builderHall.GetTileX(),
                                         (LogicLevel.VILLAGE2_TILEMAP_SIZE_Y - this.m_builderHall.GetHeightInTiles()) / 2 - this.m_builderHall.GetTileY(), 4);
        }

        /// <summary>Moves everything by this distance. The objects that did not fit are left in the lists.</summary>
        private bool TryMovingVillage(int moveX, int moveY, int maxFailCount)
        {
            int failCount = 0;

            for (int i = 0; i < this.m_buildings.Size() + this.m_traps.Size(); i++)
            {
                LogicGameObject gameObject = i < this.m_buildings.Size() ? this.m_buildings[i] : this.m_traps[i - this.m_buildings.Size()];

                if (!LogicLayoutMigrator.IsLockedBuilding(gameObject) && !this.AddToTileMap(gameObject, moveX, moveY) && ++failCount > maxFailCount)
                {
                    this.ClearTileMaps();
                    return false;
                }
            }

            // Without the clearing they would not fit next to themselves; the second round goes from the last object to the first one.
            this.ClearTileMaps();
            this.MoveObjects(this.m_buildings, moveX, moveY);
            this.MoveObjects(this.m_traps, moveX, moveY);
            this.PlaceLockedBuildings(moveX, moveY);
            this.MoveObjects(this.m_decos, moveX, moveY);
            this.MoveObjects(this.m_heroFlags, moveX, moveY);
            this.MoveObjects(this.m_obstacles, moveX, moveY);

            return true;
        }

        private void MoveObjects(LogicArrayList<LogicGameObject> gameObjects, int moveX, int moveY)
        {
            for (int i = gameObjects.Size() - 1; i >= 0; i--)
            {
                LogicGameObject gameObject = gameObjects[i];

                if (LogicLayoutMigrator.IsLockedBuilding(gameObject) || LogicLayoutMigrator.IsStored(gameObject) || !this.AddToTileMap(gameObject, moveX, moveY))
                {
                    continue;
                }

                gameObject.SetPositionXY((gameObject.GetTileX() + moveX) << 9, (gameObject.GetTileY() + moveY) << 9, gameObject.GetStage());
                gameObjects.Remove(i);
            }
        }

        private bool AddToTileMap(LogicGameObject gameObject, int moveX, int moveY)
        {
            return this.m_tileMaps[gameObject.GetStage()].AddGameObject(gameObject, gameObject.GetTileX() + moveX, gameObject.GetTileY() + moveY);
        }

        private void ClearTileMaps()
        {
            for (int i = 0; i <= this.m_maxStage; i++)
            {
                this.m_tileMaps[i].Clear();
            }
        }

        /// <summary>Ruins stay as close to their place as the buildable area allows.</summary>
        private void PlaceLockedBuildings(int moveX, int moveY)
        {
            for (int i = this.m_buildings.Size() - 1; i >= 0; i--)
            {
                LogicGameObject building = this.m_buildings[i];

                if (!LogicLayoutMigrator.IsLockedBuilding(building))
                {
                    continue;
                }

                int tileX = LogicMath.Clamp(building.GetTileX() + moveX, 3, LogicLevel.VILLAGE2_TILEMAP_SIZE_X - 3 - building.GetWidthInTiles());
                int tileY = LogicMath.Clamp(building.GetTileY() + moveY, 3, LogicLevel.VILLAGE2_TILEMAP_SIZE_Y - 3 - building.GetHeightInTiles());

                if (this.m_tileMaps[building.GetStage()].AddGameObject(building, tileX, tileY))
                {
                    building.SetPositionXY(tileX << 9, tileY << 9, building.GetStage());
                }
                else if (!this.PlaceGameObjectIfAnyFreeSpaceExists(building))
                {
                    this.m_gameObjectManager.RemoveGameObject(building);
                }

                this.m_buildings.Remove(i);
            }
        }

        private void PlaceOrRemove(LogicArrayList<LogicGameObject> gameObjects)
        {
            LogicLayoutMigrator.SortByWidth(gameObjects);

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (!this.PlaceGameObjectIfAnyFreeSpaceExists(gameObjects[i]))
                {
                    this.m_gameObjectManager.RemoveGameObject(gameObjects[i]);
                }
            }
        }

        /// <summary>Obstacles stay where they are, move out of the way, or are stored when there is no room.</summary>
        private void PlaceObstacles()
        {
            LogicArrayList<LogicGameObject> obstacles = new LogicArrayList<LogicGameObject>();

            for (int i = this.m_obstacles.Size() - 1; i >= 0; i--)
            {
                LogicObstacle obstacle = (LogicObstacle) this.m_obstacles[i];

                if (obstacle.IsShoveled())
                {
                    obstacle.SetPositionXY(-1 << 9, -1 << 9, 0);
                }
                else if (!this.AddToTileMap(obstacle, 0, 0))
                {
                    if (obstacle.GetObstacleData().IsTombstone() || obstacle.GetObstacleData().IsTallGrass())
                    {
                        this.m_gameObjectManager.RemoveGameObject(obstacle);
                    }
                    else
                    {
                        obstacles.Add(obstacle);
                    }
                }
            }

            LogicLayoutMigrator.SortByWidth(obstacles);

            for (int i = 0; i < obstacles.Size(); i++)
            {
                if (!this.PlaceGameObjectIfAnyFreeSpaceExists(obstacles[i]))
                {
                    ((LogicObstacle) obstacles[i]).SetShoveled();
                    obstacles[i].SetPositionXY(-1 << 9, -1 << 9, 0);
                }
            }
        }

        /// <summary>Starts at a random tile and takes the first place with enough room, row by row.</summary>
        private bool PlaceGameObjectIfAnyFreeSpaceExists(LogicGameObject gameObject)
        {
            int stage = 0;

            if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
            {
                stage = LogicMath.Clamp(((LogicObstacle) gameObject).GetObstacleData().GetRespawnStage(), 0, this.m_maxStage);
            }
            else
            {
                while (stage <= this.m_maxStage && this.m_tileMaps[stage].ExceedsBuildingLimits(gameObject))
                {
                    stage += 1;
                }

                if (stage > this.m_maxStage)
                {
                    Debugger.Warning("Warning: " + gameObject.GetData().GetName() + " does not fit to any stage");
                    return false;
                }
            }

            int y = this.m_random.Rand(LogicLevel.VILLAGE2_TILEMAP_SIZE_Y);
            int x = this.m_random.Rand(LogicLevel.VILLAGE2_TILEMAP_SIZE_X);

            for (int i = 0; i < LogicLevel.VILLAGE2_TILEMAP_SIZE_X * LogicLevel.VILLAGE2_TILEMAP_SIZE_Y; i++)
            {
                if (this.m_tileMaps[stage].AddGameObject(gameObject, x, y))
                {
                    gameObject.SetPositionXY(x << 9, y << 9, stage);
                    return true;
                }

                if (x + 1 + gameObject.GetWidthInTiles() <= LogicLevel.VILLAGE2_TILEMAP_SIZE_X)
                {
                    x += 1;
                }
                else
                {
                    x = 0;
                    y = y + 1 + gameObject.GetHeightInTiles() <= LogicLevel.VILLAGE2_TILEMAP_SIZE_Y ? y + 1 : 0;
                }
            }

            return false;
        }

        private static bool IsLockedBuilding(LogicGameObject gameObject)
        {
            return gameObject is LogicBuilding building && building.GetBuildingData().IsLocked() && building.IsLocked();
        }

        /// <summary>Whether the object is in the inventory instead of on the map.</summary>
        private static bool IsStored(LogicGameObject gameObject)
        {
            switch (gameObject.GetGameObjectType())
            {
                case LogicGameObjectType.DECO:
                case LogicGameObjectType.HERO_FLAG:
                    return gameObject.GetTileX() == -1 && gameObject.GetTileY() == -1;
                case LogicGameObjectType.OBSTACLE:
                    return ((LogicObstacle) gameObject).IsShoveled() && gameObject.GetTileX() == -1 && gameObject.GetTileY() == -1;
                default:
                    return false;
            }
        }

        /// <summary>The widest objects first; objects of the same width keep their order.</summary>
        private static void SortByWidth(LogicArrayList<LogicGameObject> gameObjects)
        {
            for (int i = 1; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                int index = i;

                for (; index > 0 && gameObjects[index - 1].GetWidthInTiles() < gameObject.GetWidthInTiles(); index--)
                {
                    gameObjects[index] = gameObjects[index - 1];
                }

                gameObjects[index] = gameObject;
            }
        }
    }
}
