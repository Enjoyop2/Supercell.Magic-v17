using System.Runtime.CompilerServices;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Level
{
	public sealed class LogicTile
	{
		private byte m_passableFlag;
		private readonly byte m_tileX;
		private readonly byte m_tileY;

		private short m_roomIndex;
		private int m_pathFinderCost;

		private LogicArrayList<LogicGameObject> m_gameObjects;

		public LogicTile(byte tileX, byte tileY)
		{
			m_gameObjects = new LogicArrayList<LogicGameObject>(4);
			m_tileX = tileX;
			m_tileY = tileY;
			m_passableFlag = 16;
			m_roomIndex = -1;
		}

		public void Destruct()
		{
			m_gameObjects = null;
			m_passableFlag = 16;
		}

		public void AddGameObject(LogicGameObject gameObject)
		{
			m_gameObjects.Add(gameObject);

			if (!gameObject.IsPassable(m_tileX - gameObject.GetTileX(), m_tileY - gameObject.GetTileY()))
			{
				m_passableFlag &= 0xEF;
			}

			RefreshSubTiles();
		}

		public bool IsPassablePathFinder(int x, int y)
		{
			return ((uint)x | (uint)y) <= 1 && ((1 << (x + 2 * y)) & m_passableFlag) == 0;
		}

		public bool IsPassablePathFinder(int pos)
		{
			return ((1 << pos) & m_passableFlag) == 0;
		}

		public bool IsBuildable(LogicGameObject gameObject)
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				LogicGameObject go = m_gameObjects[i];

				if (go != gameObject)
				{
					if (!go.IsPassable() || go.IsUnbuildable())
					{
						return false;
					}
				}
			}

			return true;
		}

		public bool IsBuildableWithIgnoreList(LogicGameObject[] gameObjects, int count)
		{
			for (int i = 0, index = -1; i < m_gameObjects.Size(); i++, index = -1)
			{
				LogicGameObject go = m_gameObjects[i];

				for (int j = 0; j < count; j++)
				{
					if (gameObjects[j] == go)
					{
						index = j;
						break;
					}
				}

				if (index == -1)
				{
					if (!m_gameObjects[i].IsPassable() || m_gameObjects[i].IsUnbuildable())
					{
						return false;
					}
				}
			}

			return true;
		}

		public bool RemoveGameObject(LogicGameObject gameObject)
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				if (m_gameObjects[i].GetGlobalID() == gameObject.GetGlobalID())
				{
					m_gameObjects.Remove(i);
					RefreshPassableFlag();
					return true;
				}
			}

			return false;
		}

		public LogicObstacle GetTallGrass()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = m_gameObjects[i];

				if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
				{
					LogicObstacle obstacle = (LogicObstacle)m_gameObjects[i];

					if (obstacle.GetObstacleData().IsTallGrass())
					{
						return obstacle;
					}
				}
			}

			return null;
		}

		public LogicGameObject GetGameObject(int idx)
		{
			return m_gameObjects[idx];
		}

		public int GetGameObjectCount()
		{
			return m_gameObjects.Size();
		}

		public bool IsFullyNotPassable()
		{
			return (m_passableFlag & 0xF) == 0xF;
		}

		public short GetRoomIdx()
		{
			return m_roomIndex;
		}

		public void SetRoomIdx(short index)
		{
			m_roomIndex = index;
		}

		public int GetPathFinderCost(int x, int y)
		{
			if (m_pathFinderCost <= 0)
			{
				if (((uint)x | (uint)y) <= 1)
				{
					if ((m_passableFlag & (1 << (x + 2 * y))) == 0)
						return 0;
				}

				return 0x7FFFFFFF;
			}

			return m_pathFinderCost;
		}

		public int GetPathFinderCostNoSafetyChecks(int x, int y)
		{
			if (m_pathFinderCost <= 0)
			{
				if ((m_passableFlag & (1 << (x + 2 * y))) == 0)
					return 0;
				return 0x7FFFFFFF;
			}

			return m_pathFinderCost;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public int GetPathFinderCost()
		{
			if (m_pathFinderCost <= 0)
			{
				if (!IsFullyNotPassable())
					return 0;
				return 0x7FFFFFFF;
			}

			return m_pathFinderCost;
		}

		public void RefreshSubTiles()
		{
			m_passableFlag &= 0xF0;
			m_pathFinderCost = 0;

			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = m_gameObjects[i];

				m_pathFinderCost = LogicMath.Max(m_pathFinderCost, gameObject.PathFinderCost());

				if (!gameObject.IsPassable(m_tileX - gameObject.GetTileX(), m_tileY - gameObject.GetTileY()))
				{
					if (gameObject.IsWall())
					{
						m_passableFlag |= 0xF;
					}
					else if (gameObject.GetGameObjectType() == LogicGameObjectType.COMPOUND_BUILDING)
					{
						m_passableFlag |= ((LogicCompoundBuilding)gameObject).GetCompoundBuildingData().GetValue216(m_tileX - gameObject.GetTileX(), m_tileY - gameObject.GetTileY());
					}
					else
					{
						int width = gameObject.GetWidthInTiles();
						int height = gameObject.GetHeightInTiles();
						int edge = gameObject.PassableSubtilesAtEdge();

						int startX = 2 * (m_tileX - gameObject.GetTileX());
						int startY = 2 * (m_tileY - gameObject.GetTileY());
						int endX = 2 * width - edge;
						int endY = 2 * height - edge;

						for (int j = 0; j < 2; j++)
						{
							int offset = j;
							int x = startX + j;

							for (int k = 0; k < 2; k++)
							{
								int y = startY + k;

								if (y < endY && x < endX && x >= edge && y >= edge)
								{
									m_passableFlag |= (byte)(1 << offset);
								}

								offset += 2;
							}
						}
					}
				}
			}
		}

		public void RefreshPassableFlag()
		{
			byte passableFlag = (byte)(m_passableFlag | 0x10);

			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = m_gameObjects[i];

				if (!gameObject.IsPassable(m_tileX - gameObject.GetTileX(), m_tileY - gameObject.GetTileY()))
				{
					passableFlag = (byte)(m_passableFlag & 0xEF);
					break;
				}
			}

			m_passableFlag = passableFlag;
			RefreshSubTiles();
		}

		public byte GetPassableFlag()
		{
			return (byte)((m_passableFlag >> 4) & 1);
		}

		public int GetX()
		{
			return m_tileX;
		}

		public int GetY()
		{
			return m_tileY;
		}

		public bool IsPassableFlag()
		{
			return (m_passableFlag & 16) >> 4 != 0;
		}

		public bool HasWall()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = m_gameObjects[i];

				if (gameObject.IsWall() && gameObject.IsAlive())
				{
					return true;
				}
			}

			return false;
		}

		public bool IsFullyPassable()
		{
			return (m_passableFlag & 0xF) == 0;
		}

		public bool IsJumpSpellActive()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				if (m_gameObjects[i].GetSpellTimer() > 0)
				{
					return true;
				}
			}

			return false;
		}

		public LogicGameObject GetWall()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				if (m_gameObjects[i].IsWall())
				{
					return m_gameObjects[i];
				}
			}

			return null;
		}

		/// <summary>v17.360.13 LogicTile::hasGate (0x100BD0454): a living wall that is a gate in the layout in use. Only a district has gates.</summary>
		public bool HasGate()
		{
			LogicGameObject wall = GetWall();

			if (wall == null || !wall.IsAlive() || wall.GetLevel().GetValue1296() == null)
			{
				return false;
			}

			return ((LogicBuilding)wall).IsGate(wall.GetLevel().GetLayoutIndex(), false);
		}

		/// <summary>v17.360.13 LogicTile::isWater (0x100BD013C): only the first obstacle of the tile counts.</summary>
		public bool IsWater()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				if (m_gameObjects[i].GetGameObjectType() == LogicGameObjectType.OBSTACLE)
				{
					return ((LogicObstacle)m_gameObjects[i]).GetObstacleData().IsWater();
				}
			}

			return false;
		}

		public bool HasBuilding()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = m_gameObjects[i];

				if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING && gameObject.IsAlive())
				{
					return true;
				}
			}

			return false;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool GetSubtilePassable(int subTile)
		{
			return ((1 << subTile) & m_passableFlag) == 0;
		}

		public bool IsPassable()
		{
			return (m_passableFlag & 0x10) != 0;
		}

		public bool IsJumpable()
		{
			for (int i = 0; i < m_gameObjects.Size(); i++)
			{
				if (m_gameObjects[i].IsJumpable())
				{
					return true;
				}
			}

			return false;
		}
	}
}