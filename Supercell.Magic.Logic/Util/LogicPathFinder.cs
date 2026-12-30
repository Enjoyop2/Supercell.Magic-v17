using System;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Util
{
	public sealed class LogicPathFinder
	{
		public const int SAVED_PATHS = 30;

		private bool m_costStrategyMode;
		private bool m_lineOfSightClear;
		private bool m_value18; // the line of sight starts and ends at the exact positions, not at the sub tiles

		private readonly int m_mapWidth;
		private readonly int m_mapHeight;
		private int m_costStrategy;
		private int m_pathLength;
		private int m_pathStartX;
		private int m_pathStartY;
		private int m_heapLength;
		private int m_savingPathIndex;

		private readonly int[] m_pathState;
		private readonly int[] m_parentBuffer;
		private readonly int[] m_pathBuffer;
		private readonly int[] m_heapBuffer;
		private readonly int[] m_pathCost;

		private LogicVector2 m_pathPointOutput;
		private readonly LogicSavedPath[] m_savedPaths;
		private LogicTileMap m_tileMap;

		public LogicPathFinder(LogicTileMap tileMap)
		{
			m_tileMap = tileMap;
			m_pathStartX = -1;
			m_pathStartY = -1;

			if (tileMap != null)
			{
				m_mapWidth = tileMap.GetSizeX();
				m_mapHeight = tileMap.GetSizeY();
			}
			else
			{
				m_mapWidth = 3;
				m_mapHeight = 4;
			}

			m_savedPaths = new LogicSavedPath[LogicPathFinder.SAVED_PATHS];

			for (int i = 0, j = m_mapWidth * 4; i < LogicPathFinder.SAVED_PATHS; i++)
			{
				m_savedPaths[i] = new LogicSavedPath(j);
			}

			int size = 4 * m_mapWidth * m_mapHeight;

			m_pathState = new int[size];
			m_heapBuffer = new int[size];
			m_parentBuffer = new int[size];
			m_pathBuffer = new int[size];
			m_pathCost = new int[size];

			m_pathPointOutput = new LogicVector2();

			ResetCostStrategyToDefault();
		}

		public void Destruct()
		{
			m_tileMap = null;

			for (int i = 0; i < LogicPathFinder.SAVED_PATHS; i++)
			{
				if (m_savedPaths[i] != null)
				{
					m_savedPaths[i].Destruct();
					m_savedPaths[i] = null;
				}
			}

			if (m_pathPointOutput != null)
			{
				m_pathPointOutput.Destruct();
				m_pathPointOutput = null;
			}
		}

		public unsafe void AStar(int startTile, int endTile)
		{
			LogicSavedPath savedPath = GetSavedPath(startTile, endTile);

			if (savedPath != null)
			{
				m_pathLength = savedPath.GetLength();
				savedPath.ExtractPath(m_pathBuffer);
				return;
			}

			m_pathStartX = endTile % m_mapWidth;
			m_pathStartY = endTile / m_mapWidth;
			m_heapLength = 0;

			int mapSize = 4 * m_mapHeight * m_mapWidth;

			fixed (int* pathState = m_pathState)
			fixed (int* pathCost = m_pathCost)
			fixed (int* heapBuffer = m_heapBuffer)
			{
				for (int i = 0; i < mapSize; i++)
				{
					pathState[i] = 0;
					pathCost[i] = 0;
					heapBuffer[i] = 0x7FFFFFFF;
				}
			}

			m_pathLength = 0;
			m_pathBuffer[m_pathLength++] = startTile;
			m_parentBuffer[startTile] = -1;
			m_parentBuffer[endTile] = -1;

			AStarAddTile(startTile);

			m_pathBuffer[0] = m_pathBuffer[m_pathLength-- - 1];
			m_pathState[startTile] = 2;

			if (m_heapLength != 0 && m_pathLength != 0)
			{
				do
				{
					int removeSmallest = RemoveSmallest();
					m_pathState[removeSmallest] = 2;
					AStarAddTile(removeSmallest);
				} while (m_pathState[endTile] != 2 && m_heapLength > 0);

				m_pathLength = 0;

				if (endTile != -1)
				{
					int parent = m_parentBuffer[endTile];

					if (parent != -1)
					{
						m_pathBuffer[m_pathLength++] = endTile;

						for (int i = m_parentBuffer[parent]; i != -1; parent = i, i = m_parentBuffer[i])
						{
							m_pathBuffer[m_pathLength++] = parent;
						}
					}
				}

				m_savingPathIndex += 1;

				if (m_savingPathIndex >= LogicPathFinder.SAVED_PATHS)
					m_savingPathIndex = 0;

				m_savedPaths[m_savingPathIndex].StorePath(m_pathBuffer, m_pathLength, startTile, endTile, m_costStrategy);
			}
		}

		public void AStarAddTile(int tileIndex)
		{
			int tileX = tileIndex % m_mapWidth;
			int tileY = tileIndex / m_mapWidth;

			LogicTile tile = m_tileMap.GetTile(tileX, tileY);

			if (tile != null)
			{
				bool jumpable = tile.IsJumpable();
				bool passable1 = jumpable || tile.GetPathFinderCostNoSafetyChecks(0, 0) != 0x7FFFFFFF;
				bool passable2 = jumpable || tile.GetPathFinderCostNoSafetyChecks(1, 0) != 0x7FFFFFFF;
				bool passable3 = jumpable || tile.GetPathFinderCostNoSafetyChecks(0, 1) != 0x7FFFFFFF;
				bool passable4 = jumpable || tile.GetPathFinderCostNoSafetyChecks(1, 1) != 0x7FFFFFFF;

				if (passable1 || passable2)
				{
					AStarAddTile(tileIndex, tileX, tileY - 1, tileIndex - m_mapWidth, 100);
				}

				if (passable3 || passable4)
				{
					AStarAddTile(tileIndex, tileX, tileY + 1, tileIndex + m_mapWidth, 100);
				}

				if (passable1 || passable3)
				{
					AStarAddTile(tileIndex, tileX - 1, tileY, tileIndex - 1, 100);
				}

				if (passable2 || passable4)
				{
					AStarAddTile(tileIndex, tileX + 1, tileY, tileIndex + 1, 100);
				}

				if (passable1)
				{
					AStarAddTile(tileIndex, tileX - 1, tileY - 1, tileIndex - m_mapWidth - 1, 141);
				}

				if (passable3)
				{
					AStarAddTile(tileIndex, tileX - 1, tileY + 1, tileIndex + m_mapWidth - 1, 141);
				}

				if (passable2)
				{
					AStarAddTile(tileIndex, tileX + 1, tileY - 1, tileIndex - m_mapWidth + 1, 141);
				}

				if (passable4)
				{
					AStarAddTile(tileIndex, tileX + 1, tileY + 1, tileIndex + m_mapWidth + 1, 141);
				}
			}
		}

		public bool AStarAddTile(int tileIndex, int tileX, int tileY, int pathIdx, int cost)
		{
			if (tileX >= 0 && tileY >= 0 && m_mapWidth > tileX && m_mapHeight > tileY)
			{
				int state = m_pathState[pathIdx];

				if (state != 2)
				{
					int pathFinderCost = m_tileMap.GetPathFinderCostTile(tileX, tileY);
					int additionalCost;

					if (pathFinderCost < (m_costStrategyMode && m_costStrategy != 18 ? 0x7FFFFFFF : 1))
					{
						additionalCost = (m_costStrategy * pathFinderCost) >> 8;
					}
					else
					{
						LogicTile tile = m_tileMap.GetTile(tileX, tileY);

						if (tile == null)
						{
							return false;
						}

						if (m_costStrategy == 18)
						{
							if (!tile.HasGate())
							{
								return false;
							}
						}
						else if (!tile.IsJumpable() || m_costStrategy != 16 && !tile.IsJumpSpellActive())
						{
							return false;
						}

						additionalCost = 256;
					}

					int tileCost = m_pathCost[tileIndex] + cost + additionalCost;

					int tileDistanceX = tileX - m_pathStartX;
					int tileDistanceY = tileY - m_pathStartY;

					if (tileDistanceX < 1)
					{
						tileDistanceX = m_pathStartX - tileX;
					}

					if (tileDistanceY < 1)
					{
						tileDistanceY = m_pathStartY - tileY;
					}

					int pathCost = tileCost + 10 * (tileDistanceX + tileDistanceY);

					if (state == 1)
					{
						if (m_pathCost[pathIdx] > pathCost)
						{
							m_pathCost[pathIdx] = pathCost;
							m_parentBuffer[pathIdx] = tileIndex;
						}
					}
					else if (state == 0)
					{
						m_pathState[pathIdx] = 1;
						m_pathBuffer[m_pathLength++] = pathIdx;
						m_parentBuffer[pathIdx] = tileIndex;
						m_pathCost[pathIdx] = pathCost;

						Add(pathIdx);
					}

					return true;
				}
			}

			return false;
		}

		public bool IsCollision(int x, int y)
		{
			if (m_tileMap == null)
				return false;

			LogicTile tile = m_tileMap.GetTile(x >> 1, y >> 1);

			if (tile != null)
				return !tile.IsPassablePathFinder((x & 1) + 2 * (y & 1));

			return true;
		}

		public void Add(int tileIdx)
		{
			m_heapBuffer[m_heapLength++] = tileIdx;

			if (m_heapLength > 1)
			{
				int idx = m_heapLength - 1;

				do
				{
					int prevHeapIdx = (idx - 1) >> 1;

					int heap = m_heapBuffer[idx];
					int prevHeap = m_heapBuffer[prevHeapIdx];

					if (m_pathCost[heap] >= m_pathCost[prevHeap])
						break;

					m_heapBuffer[idx] = prevHeap;
					m_heapBuffer[prevHeapIdx] = heap;

					idx = prevHeapIdx;
				} while (idx > 0);
			}
		}

		public int RemoveSmallest()
		{
			if (m_heapLength == 0)
				return -1;

			int result = m_heapBuffer[0];
			int prevHeap = m_heapBuffer[--m_heapLength];

			m_heapBuffer[0] = prevHeap;

			int idx = 0;
			int nextIdx = 0;

			while (true)
			{
				int idx1 = 2 * idx + 1;
				int idx2 = 2 * idx + 2;

				if (idx2 < m_heapLength)
				{
					if (m_pathCost[prevHeap] <= m_pathCost[m_heapBuffer[idx2]])
						idx2 = idx;
					nextIdx = idx2;
				}

				if (idx1 < m_heapLength)
				{
					if (m_pathCost[m_heapBuffer[nextIdx]] > m_pathCost[m_heapBuffer[idx1]])
						nextIdx = idx1;
				}

				if (nextIdx == idx)
					break;

				m_heapBuffer[idx] = m_heapBuffer[nextIdx];
				m_heapBuffer[nextIdx] = prevHeap;

				idx = nextIdx;
			}

			return result;
		}

		public int GetParent(int index)
		{
			return m_parentBuffer[index];
		}

		public LogicTileMap GetTileMap()
		{
			return m_tileMap;
		}

		public int GetPathLength()
		{
			return m_pathLength;
		}

		public void GetPathPoint(LogicVector2 position, int idx)
		{
			if ((uint)idx >= m_pathLength)
			{
				Debugger.Error("illegal path index");
			}

			position.m_x = m_pathBuffer[idx] % m_mapWidth;
			position.m_y = m_pathBuffer[idx] / m_mapWidth;
		}

		public void GetPathPointSubTile(LogicVector2 position, int idx)
		{
			if ((uint)idx >= m_pathLength)
			{
				Debugger.Error("illegal path index");
			}

			LogicTile tile = m_tileMap.GetTile(position.m_x, position.m_y);

			position.m_x *= 2;
			position.m_y *= 2;

			if (tile.IsPassablePathFinder(3))
			{
				if (tile.IsPassablePathFinder(2))
				{
					if (tile.IsPassablePathFinder(1))
					{
						++position.m_x;
					}
				}

				++position.m_y;
			}
		}

		public void PostProcPath(LogicVector2 startPosition)
		{
			int pathLength = m_pathLength;
			int tileMapSubWidth = m_mapWidth * 2;
			int mapSize = 4 * m_mapWidth * m_mapHeight;

			for (int i = 0; i < mapSize; i++)
			{
				m_parentBuffer[i] = -1;
				m_pathCost[i] = -1;
			}

			int pathPoints = 0;

			for (int i = 0; i < pathLength; i++)
			{
				GetPathPoint(m_pathPointOutput, i);

				LogicTile tile = m_tileMap.GetTile(m_pathPointOutput.m_x, m_pathPointOutput.m_y);

				int pathPointIdx = 4 * m_mapWidth * m_pathPointOutput.m_y + 2 * m_pathPointOutput.m_x;

				if ((m_costStrategy == 16 || m_costStrategy != 17 && tile.IsJumpSpellActive()) && tile.IsJumpable())
				{
					pathPoints += 4;
					m_pathCost[pathPointIdx] = 0x7FFFFFFF;
					m_pathCost[pathPointIdx + 1] = 0x7FFFFFFF;
					m_pathCost[pathPointIdx + tileMapSubWidth] = 0x7FFFFFFF;
					m_pathCost[pathPointIdx + tileMapSubWidth + 1] = 0x7FFFFFFF;

					continue;
				}

				if (tile.GetPathFinderCostNoSafetyChecks(0, 0) != 0x7FFFFFFF)
				{
					pathPoints += 1;
					m_pathCost[pathPointIdx] = 0x7FFFFFFF;
				}

				if (tile.GetPathFinderCostNoSafetyChecks(1, 0) != 0x7FFFFFFF)
				{
					pathPoints += 1;
					m_pathCost[pathPointIdx | 1] = 0x7FFFFFFF;
				}

				if (tile.GetPathFinderCostNoSafetyChecks(0, 1) != 0x7FFFFFFF)
				{
					pathPoints += 1;
					m_pathCost[pathPointIdx + tileMapSubWidth] = 0x7FFFFFFF;
				}

				if (tile.GetPathFinderCostNoSafetyChecks(1, 1) != 0x7FFFFFFF)
				{
					pathPoints += 1;
					m_pathCost[(pathPointIdx + tileMapSubWidth) | 1] = 0x7FFFFFFF;
				}
			}

			int heapValue = startPosition.m_x + tileMapSubWidth * startPosition.m_y;

			m_heapBuffer[0] = heapValue;
			m_pathCost[heapValue] = 1;

			for (int i = 0, stackSize = 1; i < pathPoints; i++)
			{
				int stackIdx = stackSize - 1;
				int heap = m_heapBuffer[stackSize - 1];

				int minIdx = 0;
				int minCost = 0x7FFFFFFF;

				for (int j = 0; j < stackSize; j++)
				{
					int heap2 = m_heapBuffer[j];

					if (minCost > m_pathCost[heap2])
					{
						heap = heap2;
						minIdx = j;
						minCost = m_pathCost[heap2];
					}
				}

				int cost = m_pathCost[heap];

				if (minIdx < stackIdx)
				{
					Array.Copy(m_heapBuffer, minIdx + 1, m_heapBuffer, minIdx, stackIdx - minIdx);
				}

				m_heapBuffer[stackSize] = -1;

				if (stackSize > 4096)
				{
					Debugger.Warning("LPFNew stack grew too large!");
					stackSize = stackIdx;
					continue;
				}

				int idx1 = heap - tileMapSubWidth; // - 1y
				int idx2 = heap + tileMapSubWidth; // + 1y
				int idx3 = heap - 1; // - 1x
				int idx4 = heap + 1; // + 1x

				if (idx1 >= 0 && idx1 < mapSize && m_pathCost[idx1] > cost + 100)
				{
					m_pathCost[idx1] = cost + 100;
					m_parentBuffer[idx1] = heap;
					m_heapBuffer[stackIdx++] = idx1;
				}

				if (idx2 >= 0 && idx2 < mapSize && m_pathCost[idx2] > cost + 100)
				{
					m_pathCost[idx2] = cost + 100;
					m_parentBuffer[idx2] = heap;
					m_heapBuffer[stackIdx++] = idx2;
				}

				if (idx3 >= 0 && idx3 < mapSize && m_pathCost[idx3] > cost + 100)
				{
					m_pathCost[idx3] = cost + 100;
					m_parentBuffer[idx3] = heap;
					m_heapBuffer[stackIdx++] = idx3;
				}

				if (idx4 >= 0 && idx4 < mapSize && m_pathCost[idx4] > cost + 100)
				{
					m_pathCost[idx4] = cost + 100;
					m_parentBuffer[idx4] = heap;
					m_heapBuffer[stackIdx++] = idx4;
				}

				idx1 = heap - tileMapSubWidth - 1; // - 1y - 1x
				idx2 = heap - tileMapSubWidth + 1; // - 1y + 1x
				idx3 = heap + tileMapSubWidth - 1; // + 1y - 1x
				idx4 = heap + tileMapSubWidth + 1; // + 1y + 1x

				if (idx1 >= 0 && idx1 < mapSize && m_pathCost[idx1] > cost + 141)
				{
					m_pathCost[idx1] = cost + 141;
					m_parentBuffer[idx1] = heap;
					m_heapBuffer[stackIdx++] = idx1;
				}

				if (idx2 >= 0 && idx2 < mapSize && m_pathCost[idx2] > cost + 141)
				{
					m_pathCost[idx2] = cost + 141;
					m_parentBuffer[idx2] = heap;
					m_heapBuffer[stackIdx++] = idx2;
				}

				if (idx3 >= 0 && idx3 < mapSize && m_pathCost[idx3] > cost + 141)
				{
					m_pathCost[idx3] = cost + 141;
					m_parentBuffer[idx3] = heap;
					m_heapBuffer[stackIdx++] = idx3;
				}

				if (idx4 >= 0 && idx4 < mapSize && m_pathCost[idx4] > cost + 141)
				{
					m_pathCost[idx4] = cost + 141;
					m_parentBuffer[idx4] = heap;
					m_heapBuffer[stackIdx++] = idx4;
				}

				if (stackIdx <= 0)
					break;

				stackSize = stackIdx;
			}
		}

		/// <summary>
		///     v17.360.13 LogicPathFinder::findPath (0x100E692F4). The positions are sub tiles, the offsets are the places in these sub tiles.
		/// </summary>
		public void FindPath(LogicVector2 startPosition, LogicVector2 endPosition, int startOffsetX, int startOffsetY, int endOffsetX, int endOffsetY,
							 bool clampPathFinderCost)
		{
			m_lineOfSightClear = false;

			if (m_tileMap.IsPassablePathFinder(startPosition.m_x, startPosition.m_y))
			{
				if (!IsReachable(endPosition.m_x, endPosition.m_y) && clampPathFinderCost)
				{
					int distance = LogicMath.Sqrt((endPosition.m_x - startPosition.m_x) * (endPosition.m_x - startPosition.m_x) +
												  (endPosition.m_y - startPosition.m_y) * (endPosition.m_y - startPosition.m_y));
					int lowDistanceX = LogicMath.Clamp(endPosition.m_x - distance, 0, 2 * m_mapWidth);
					int lowDistanceY = LogicMath.Clamp(endPosition.m_y - distance, 0, 2 * m_mapHeight);
					int highDistanceX = LogicMath.Clamp(endPosition.m_x + distance, 0, 2 * m_mapWidth);
					int highDistanceY = LogicMath.Clamp(endPosition.m_y + distance, 0, 2 * m_mapHeight);

					int minX = -1;
					int minY = -1;
					int minDistance = 0x7FFFFFFF;

					while (lowDistanceX < highDistanceX)
					{
						int posX = lowDistanceX;

						for (int posY = lowDistanceY; posY < highDistanceY; posY++)
						{
							if (IsReachable(posX, posY))
							{
								int pointDistance = (posX - endPosition.m_x) * (posX - endPosition.m_x) +
													(posY - endPosition.m_y) * (posY - endPosition.m_y);

								if (pointDistance < minDistance)
								{
									minX = posX;
									minY = posY;
									minDistance = pointDistance;
								}
							}
						}

						++lowDistanceX;
					}

					if (minX == -1)
					{
						m_pathLength = 0;
						return;
					}

					endPosition.m_x = minX;
					endPosition.m_y = minY;
				}

				if (IsReachable(endPosition.m_x, endPosition.m_y))
				{
					int startTileIndex = (startPosition.m_x >> 1) + (startPosition.m_y >> 1) * m_mapWidth;
					int endTileIndex = (endPosition.m_x >> 1) + (endPosition.m_y >> 1) * m_mapWidth;

					if (startTileIndex == endTileIndex &&
						IsReachable(startPosition.m_x, startPosition.m_y) &&
						IsReachable(endPosition.m_x, endPosition.m_y) ||
						IsLineOfSightClear(startPosition.m_x, startPosition.m_y, endPosition.m_x, endPosition.m_y,
												startOffsetX, startOffsetY, endOffsetX, endOffsetY))
					{
						m_pathLength = 0;
						m_pathBuffer[m_pathLength++] = endTileIndex;
						m_pathBuffer[m_pathLength++] = startTileIndex;
						m_lineOfSightClear = true;
					}
					else
					{
						AStar(startTileIndex, endTileIndex);

						if (m_pathLength > 0)
						{
							m_pathBuffer[m_pathLength++] = startTileIndex;
						}

						PostProcPath(startPosition);
					}
				}
				else
				{
					m_pathLength = 0;
				}
			}
			else
			{
				m_pathLength = 0;
			}
		}

		/// <summary>
		///     v17.360.13 LogicPathFinder::isLineOfSightClear (0x100E695B8).
		/// </summary>
		public bool IsLineOfSightClear(int xA, int yA, int xB, int yB, int offsetXA, int offsetYA, int offsetXB, int offsetYB)
		{
			if (m_value18)
			{
				return IsLineOfSightClearAccurate((xA << 8) + offsetXA, (yA << 8) + offsetYA, (xB << 8) + offsetXB, (yB << 8) + offsetYB);
			}

			if (IsLineOfSightClearImpl(xA, yA, xB, yB))
			{
				int directionX = Sign(xB - xA);
				int directionY = Sign(yB - yA);

				return IsLineOfSightClearImpl(xA + directionX, yA, xB, yB - directionY) &&
					   IsLineOfSightClearImpl(xA, yA + directionY, xB - directionX, yB);
			}

			return false;
		}

		public bool IsLineOfSightClearImpl(int xA, int yA, int xB, int yB)
		{
			int directionX = xB > xA ? 1 : -1;
			int directionY = yB > yA ? 1 : -1;

			int distanceX = LogicMath.Abs(xB - xA);
			int distanceY = LogicMath.Abs(yB - yA);
			int direction = distanceX - distanceY;

			int subTileDistanceX = distanceX * 2;
			int subTileDistanceY = distanceY * 2;

			for (int i = distanceX + distanceY, posX = xA, posY = yA; i >= 0; i--)
			{
				if (IsCollision(posX, posY))
				{
					return false;
				}

				if (direction > 0)
				{
					direction -= subTileDistanceY;
					posX += directionX;
				}
				else
				{
					direction += subTileDistanceX;
					posY += directionY;
				}
			}

			return true;
		}

		public void SetCostStrategy(bool enabled, int quality)
		{
			m_costStrategyMode = enabled;
			m_costStrategy = quality;
		}

		public void SetValue18(bool value)
		{
			m_value18 = value;
		}

		public void ResetCostStrategyToDefault()
		{
			m_costStrategyMode = true;
			m_costStrategy = 256;
		}

		public void InvalidateCache()
		{
			for (int i = 0; i < LogicPathFinder.SAVED_PATHS; i++)
			{
				m_savedPaths[i].StorePath(null, 0, -1, -1, 0);
			}
		}

		public bool IsLineOfSightClear()
		{
			return m_lineOfSightClear;
		}

		public bool IsReachable(int x, int y)
		{
			return m_tileMap.GetPathFinderCost(x, y) < (m_costStrategyMode ? 0x7FFFFFFF : 1);
		}

		public int Sign(int value)
		{
			return value > 0 ? 1 : value >> 31;
		}

		public LogicSavedPath GetSavedPath(int startTile, int endTile)
		{
			for (int i = 0; i < LogicPathFinder.SAVED_PATHS; i++)
			{
				if (m_savedPaths[i].IsEqual(startTile, endTile, m_costStrategy))
				{
					return m_savedPaths[i];
				}
			}

			return null;
		}

		public bool IsLineOfSightClearAccurate(int xA, int yA, int xB, int yB)
		{
			if (IsLineOfSightClearAccurateImpl(xA, yA, xB, yB))
			{
				int directionX = 64 * Sign(xB - xA);
				int directionY = 64 * Sign(yB - yA);

				return IsLineOfSightClearAccurateImpl(xA + directionX, yA, xB, yB - directionY) &&
					   IsLineOfSightClearAccurateImpl(xA, yA + directionY, xB - directionX, yB);
			}

			return false;
		}

		public bool IsLineOfSightClearAccurateImpl(int xA, int yA, int xB, int yB)
		{
			if (m_tileMap == null)
			{
				return true;
			}

			int directionX = xB > xA ? 1 : -1;
			int directionY = yB > yA ? 1 : -1;

			int distanceX = LogicMath.Abs(xB - xA);
			int distanceY = LogicMath.Abs(yB - yA);

			int posX = xA >> 8;
			int posY = yA >> 8;

			int offsetX = (10000 * (xA & 0xFF)) >> 8;
			int offsetY = (10000 * (yA & 0xFF)) >> 8;

			if (xB >= xA)
			{
				offsetX = 10000 - offsetX;
			}

			if (yB >= yA)
			{
				offsetY = 10000 - offsetY;
			}

			int direction = offsetY * distanceX - distanceY * offsetX;

			for (int i = LogicMath.Abs(posX - (xB >> 8)) + LogicMath.Abs(posY - (yB >> 8)); i >= 0; i--)
			{
				LogicTile tile = m_tileMap.GetTile(posX >> 1, posY >> 1);

				if (tile == null || !tile.GetSubtilePassable((posX & 1) | (2 * (posY & 1))))
				{
					return false;
				}

				if (direction > 0)
				{
					direction -= 10000 * distanceY;
					posX += directionX;
				}
				else
				{
					direction += 10000 * distanceX;
					posY += directionY;
				}
			}

			return true;
		}
	}
}