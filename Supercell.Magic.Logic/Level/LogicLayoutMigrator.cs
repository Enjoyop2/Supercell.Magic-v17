using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Command.Server;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Logic.Worker;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Level
{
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

		private static readonly int[] SECOND_STAGE_OBSTACLE_COUNTS = { 5, 4, 4, 8, 6, 8, 5, 4, 2, 5, 5, 8, 2, 1, 2 };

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
			m_level = level;
			m_gameObjectManager = level.GetGameObjectManagerAt(1);
			m_random = new LogicRandom(0);
			m_buildings = new LogicArrayList<LogicGameObject>();
			m_heroFlags = new LogicArrayList<LogicGameObject>();
			m_traps = new LogicArrayList<LogicGameObject>();
			m_decos = new LogicArrayList<LogicGameObject>();
			m_obstacles = new LogicArrayList<LogicGameObject>();
			m_maxStage = -1;
		}

		public void MigrateLayouts(LogicAvatar avatar)
		{
			m_builderHall = m_gameObjectManager.GetTownHall();

			if (m_builderHall == null)
			{
				return;
			}

			InitObjects();
			InitStages();

			if (avatar != null && avatar.IsClientAvatar())
			{
				m_random.SetIteratedRandomSeed(((LogicClientAvatar)avatar).GetId().HashCode());
			}

			// The provider of ready-made layouts (LogicMigrationLayoutProvider) has none, so a base that cannot be moved is placed anew.
			if (!TryMovingVillage())
			{
				PlaceLockedBuildings(0, 0);
			}

			PlaceOrRemove(m_buildings);
			PlaceOrRemove(m_traps);
			PlaceOrRemove(m_heroFlags);

			for (int i = 0; i < m_decos.Size(); i++)
			{
				m_decos[i].SetPositionXY(-1 << 9, -1 << 9, 0);
			}

			PlaceObstacles();

			if (m_maxStage > 0)
			{
				LogicWorkerManager workerManager = m_level.GetWorkerManagerById(1);
				LogicGameObject workerTarget = workerManager.GetWorkerTarget(m_builderHall);

				if (workerTarget != null && workerManager.GetFreeWorkers() > 0)
				{
					workerManager.DeallocateWorker(workerTarget);
					workerManager.AllocateWorker(workerTarget);
				}
			}
		}

		private void InitObjects()
		{
			InitObjects(LogicGameObjectType.BUILDING, m_buildings);
			InitObjects(LogicGameObjectType.TRAP, m_traps);
			InitObjects(LogicGameObjectType.DECO, m_decos);
			InitObjects(LogicGameObjectType.HERO_FLAG, m_heroFlags);
			InitObjects(LogicGameObjectType.OBSTACLE, m_obstacles);
			PlaceUnplacedObjects();

			m_maxStage = LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(m_builderHall.GetUpgradeLevel());
			m_tileMaps = new LogicSimpleTileMap[m_maxStage + 1];

			for (int i = 0; i <= m_maxStage; i++)
			{
				m_tileMaps[i] = new LogicSimpleTileMap(i, m_builderHall.GetUpgradeLevel(), LogicLevel.VILLAGE2_TILEMAP_SIZE_X, LogicLevel.VILLAGE2_TILEMAP_SIZE_Y, 3);
			}
		}

		private void InitObjects(LogicGameObjectType type, LogicArrayList<LogicGameObject> list)
		{
			LogicArrayList<LogicGameObject> gameObjects = m_gameObjectManager.GetGameObjects(type);

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				list.Add(gameObjects[i]);
				LogicV2HomeDataCommand.ResetPositionInOtherLayouts(gameObjects[i]);
			}
		}

		/// <summary>Everything that waits for a place in the Builder Base gets one now.</summary>
		private void PlaceUnplacedObjects()
		{
			LogicArrayList<LogicDataSlot> unplacedObjects = m_level.GetUnplacedBuildings();

			for (int i = 0; unplacedObjects != null && i < unplacedObjects.Size(); i++)
			{
				LogicDataSlot slot = unplacedObjects[i];

				if (!(slot.GetData() is LogicGameObjectData data) || data.GetVillageType() != 1)
				{
					continue;
				}

				LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, m_level, 1);

				switch (gameObject.GetGameObjectType())
				{
					case LogicGameObjectType.BUILDING:
						((LogicBuilding)gameObject).SetUpgradeLevel(slot.GetCount());
						m_buildings.Add(gameObject);
						break;
					case LogicGameObjectType.OBSTACLE:
						((LogicObstacle)gameObject).SetShoveled();
						m_obstacles.Add(gameObject);
						break;
					case LogicGameObjectType.TRAP:
						((LogicTrap)gameObject).SetUpgradeLevel(slot.GetCount());
						m_traps.Add(gameObject);
						break;
					case LogicGameObjectType.DECO:
						m_decos.Add(gameObject);
						break;
					case LogicGameObjectType.HERO_FLAG:
						m_heroFlags.Add(gameObject);
						break;
					default:
						gameObject.Destruct();
						continue;
				}

				m_gameObjectManager.AddGameObject(gameObject, -1);
				unplacedObjects.Remove(i--);
			}
		}

		private void InitStages()
		{
			for (int stage = m_level.GetMaxUnlockedStage(1) + 1; stage <= m_maxStage; stage++)
			{
				m_level.SetMaxUnlockedStage(stage);

				if (stage == 1)
				{
					AddBuildingsToSecondStage(LogicLayoutMigrator.OUTPOST, 1);
					AddBuildingsToSecondStage(LogicLayoutMigrator.REINFORCEMENT_CAMP, 1);
					AddBuildingsToSecondStage(LogicLayoutMigrator.ARCHER_TOWER, 3);
					AddBuildingsToSecondStage(LogicLayoutMigrator.WALL, 110);

					for (int i = 0; i < LogicLayoutMigrator.SECOND_STAGE_OBSTACLES.Length; i++)
					{
						for (int j = 0; j < LogicLayoutMigrator.SECOND_STAGE_OBSTACLE_COUNTS[i]; j++)
						{
							m_obstacles.Add(CreateOnSecondStage(LogicLayoutMigrator.SECOND_STAGE_OBSTACLES[i]));
						}
					}
				}

				m_gameObjectManager.AddVillageObjects();
				m_level.GetTileMap(stage).UpdateRoomIndices();
			}
		}

		/// <summary>Adds as many of these buildings as the village lacks.</summary>
		private void AddBuildingsToSecondStage(int globalId, int count)
		{
			for (int i = 0, size = m_buildings.Size(); i < size; i++)
			{
				if (m_buildings[i].GetData().GetGlobalID() == globalId)
				{
					count -= 1;
				}
			}

			for (int i = 0; i < count; i++)
			{
				m_buildings.Add(CreateOnSecondStage(globalId));
			}
		}

		private LogicGameObject CreateOnSecondStage(int globalId)
		{
			LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject((LogicGameObjectData)LogicDataTables.GetDataById(globalId), m_level, 1, 1);
			m_gameObjectManager.AddGameObject(gameObject, -1);
			return gameObject;
		}

		/// <summary>Tries to keep the shape of a base with one stage: first centered as a whole, then centered on the Builder Hall.</summary>
		private bool TryMovingVillage()
		{
			if (m_maxStage != 0)
			{
				return false;
			}

			int minX = LogicLevel.VILLAGE2_TILEMAP_SIZE_X;
			int minY = LogicLevel.VILLAGE2_TILEMAP_SIZE_Y;
			int maxX = 0;
			int maxY = 0;

			for (int i = 0; i < m_buildings.Size() + m_traps.Size(); i++)
			{
				LogicGameObject gameObject = i < m_buildings.Size() ? m_buildings[i] : m_traps[i - m_buildings.Size()];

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
				TryMovingVillage(((LogicLevel.VILLAGE2_TILEMAP_SIZE_X - width) >> 1) - minX, ((LogicLevel.VILLAGE2_TILEMAP_SIZE_Y - height) >> 1) - minY, 0))
			{
				return true;
			}

			return TryMovingVillage((LogicLevel.VILLAGE2_TILEMAP_SIZE_X - m_builderHall.GetWidthInTiles()) / 2 - m_builderHall.GetTileX(),
										 (LogicLevel.VILLAGE2_TILEMAP_SIZE_Y - m_builderHall.GetHeightInTiles()) / 2 - m_builderHall.GetTileY(), 4);
		}

		/// <summary>Moves everything by this distance. The objects that did not fit are left in the lists.</summary>
		private bool TryMovingVillage(int moveX, int moveY, int maxFailCount)
		{
			int failCount = 0;

			for (int i = 0; i < m_buildings.Size() + m_traps.Size(); i++)
			{
				LogicGameObject gameObject = i < m_buildings.Size() ? m_buildings[i] : m_traps[i - m_buildings.Size()];

				if (!LogicLayoutMigrator.IsLockedBuilding(gameObject) && !AddToTileMap(gameObject, moveX, moveY) && ++failCount > maxFailCount)
				{
					ClearTileMaps();
					return false;
				}
			}

			// Without the clearing they would not fit next to themselves; the second round goes from the last object to the first one.
			ClearTileMaps();
			MoveObjects(m_buildings, moveX, moveY);
			MoveObjects(m_traps, moveX, moveY);
			PlaceLockedBuildings(moveX, moveY);
			MoveObjects(m_decos, moveX, moveY);
			MoveObjects(m_heroFlags, moveX, moveY);
			MoveObjects(m_obstacles, moveX, moveY);

			return true;
		}

		private void MoveObjects(LogicArrayList<LogicGameObject> gameObjects, int moveX, int moveY)
		{
			for (int i = gameObjects.Size() - 1; i >= 0; i--)
			{
				LogicGameObject gameObject = gameObjects[i];

				if (LogicLayoutMigrator.IsLockedBuilding(gameObject) || LogicLayoutMigrator.IsStored(gameObject) || !AddToTileMap(gameObject, moveX, moveY))
				{
					continue;
				}

				gameObject.SetPositionXY((gameObject.GetTileX() + moveX) << 9, (gameObject.GetTileY() + moveY) << 9, gameObject.GetStage());
				gameObjects.Remove(i);
			}
		}

		private bool AddToTileMap(LogicGameObject gameObject, int moveX, int moveY)
		{
			return m_tileMaps[gameObject.GetStage()].AddGameObject(gameObject, gameObject.GetTileX() + moveX, gameObject.GetTileY() + moveY);
		}

		private void ClearTileMaps()
		{
			for (int i = 0; i <= m_maxStage; i++)
			{
				m_tileMaps[i].Clear();
			}
		}

		/// <summary>Ruins stay as close to their place as the buildable area allows.</summary>
		private void PlaceLockedBuildings(int moveX, int moveY)
		{
			for (int i = m_buildings.Size() - 1; i >= 0; i--)
			{
				LogicGameObject building = m_buildings[i];

				if (!LogicLayoutMigrator.IsLockedBuilding(building))
				{
					continue;
				}

				int tileX = LogicMath.Clamp(building.GetTileX() + moveX, 3, LogicLevel.VILLAGE2_TILEMAP_SIZE_X - 3 - building.GetWidthInTiles());
				int tileY = LogicMath.Clamp(building.GetTileY() + moveY, 3, LogicLevel.VILLAGE2_TILEMAP_SIZE_Y - 3 - building.GetHeightInTiles());

				if (m_tileMaps[building.GetStage()].AddGameObject(building, tileX, tileY))
				{
					building.SetPositionXY(tileX << 9, tileY << 9, building.GetStage());
				}
				else if (!PlaceGameObjectIfAnyFreeSpaceExists(building))
				{
					m_gameObjectManager.RemoveGameObject(building);
				}

				m_buildings.Remove(i);
			}
		}

		private void PlaceOrRemove(LogicArrayList<LogicGameObject> gameObjects)
		{
			LogicLayoutMigrator.SortByWidth(gameObjects);

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				if (!PlaceGameObjectIfAnyFreeSpaceExists(gameObjects[i]))
				{
					m_gameObjectManager.RemoveGameObject(gameObjects[i]);
				}
			}
		}

		/// <summary>Obstacles stay where they are, move out of the way, or are stored when there is no room.</summary>
		private void PlaceObstacles()
		{
			LogicArrayList<LogicGameObject> obstacles = new LogicArrayList<LogicGameObject>();

			for (int i = m_obstacles.Size() - 1; i >= 0; i--)
			{
				LogicObstacle obstacle = (LogicObstacle)m_obstacles[i];

				if (obstacle.IsShoveled())
				{
					obstacle.SetPositionXY(-1 << 9, -1 << 9, 0);
				}
				else if (!AddToTileMap(obstacle, 0, 0))
				{
					if (obstacle.GetObstacleData().IsTombstone() || obstacle.GetObstacleData().IsTallGrass())
					{
						m_gameObjectManager.RemoveGameObject(obstacle);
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
				if (!PlaceGameObjectIfAnyFreeSpaceExists(obstacles[i]))
				{
					((LogicObstacle)obstacles[i]).SetShoveled();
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
				stage = LogicMath.Clamp(((LogicObstacle)gameObject).GetObstacleData().GetRespawnStage(), 0, m_maxStage);
			}
			else
			{
				while (stage <= m_maxStage && m_tileMaps[stage].ExceedsBuildingLimits(gameObject))
				{
					stage += 1;
				}

				if (stage > m_maxStage)
				{
					Debugger.Warning("Warning: " + gameObject.GetData().GetName() + " does not fit to any stage");
					return false;
				}
			}

			int y = m_random.Rand(LogicLevel.VILLAGE2_TILEMAP_SIZE_Y);
			int x = m_random.Rand(LogicLevel.VILLAGE2_TILEMAP_SIZE_X);

			for (int i = 0; i < LogicLevel.VILLAGE2_TILEMAP_SIZE_X * LogicLevel.VILLAGE2_TILEMAP_SIZE_Y; i++)
			{
				if (m_tileMaps[stage].AddGameObject(gameObject, x, y))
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
					return ((LogicObstacle)gameObject).IsShoveled() && gameObject.GetTileX() == -1 && gameObject.GetTileY() == -1;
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