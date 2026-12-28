namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Data;
    using System;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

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
            this.m_tileMap = tileMap;
            this.m_pathStartX = -1;
            this.m_pathStartY = -1;

            if (tileMap != null)
            {
                this.m_mapWidth = tileMap.GetSizeX();
                this.m_mapHeight = tileMap.GetSizeY();
            }
            else
            {
                this.m_mapWidth = 3;
                this.m_mapHeight = 4;
            }

            this.m_savedPaths = new LogicSavedPath[LogicPathFinder.SAVED_PATHS];

            for (int i = 0, j = this.m_mapWidth * 4; i < LogicPathFinder.SAVED_PATHS; i++)
            {
                this.m_savedPaths[i] = new LogicSavedPath(j);
            }

            int size = 4 * this.m_mapWidth * this.m_mapHeight;

            this.m_pathState = new int[size];
            this.m_heapBuffer = new int[size];
            this.m_parentBuffer = new int[size];
            this.m_pathBuffer = new int[size];
            this.m_pathCost = new int[size];

            this.m_pathPointOutput = new LogicVector2();

            this.ResetCostStrategyToDefault();
        }

        public void Destruct()
        {
            this.m_tileMap = null;

            for (int i = 0; i < LogicPathFinder.SAVED_PATHS; i++)
            {
                if (this.m_savedPaths[i] != null)
                {
                    this.m_savedPaths[i].Destruct();
                    this.m_savedPaths[i] = null;
                }
            }

            if (this.m_pathPointOutput != null)
            {
                this.m_pathPointOutput.Destruct();
                this.m_pathPointOutput = null;
            }
        }

        public unsafe void AStar(int startTile, int endTile)
        {
            LogicSavedPath savedPath = this.GetSavedPath(startTile, endTile);

            if (savedPath != null)
            {
                this.m_pathLength = savedPath.GetLength();
                savedPath.ExtractPath(this.m_pathBuffer);
                return;
            }

            this.m_pathStartX = endTile % this.m_mapWidth;
            this.m_pathStartY = endTile / this.m_mapWidth;
            this.m_heapLength = 0;

            int mapSize = 4 * this.m_mapHeight * this.m_mapWidth;

            fixed (int* pathState = this.m_pathState)
            fixed (int* pathCost = this.m_pathCost)
            fixed (int* heapBuffer = this.m_heapBuffer)
            {
                for (int i = 0; i < mapSize; i++)
                {
                    pathState[i] = 0;
                    pathCost[i] = 0;
                    heapBuffer[i] = 0x7FFFFFFF;
                }
            }

            this.m_pathLength = 0;
            this.m_pathBuffer[this.m_pathLength++] = startTile;
            this.m_parentBuffer[startTile] = -1;
            this.m_parentBuffer[endTile] = -1;

            this.AStarAddTile(startTile);

            this.m_pathBuffer[0] = this.m_pathBuffer[this.m_pathLength-- - 1];
            this.m_pathState[startTile] = 2;

            if (this.m_heapLength != 0 && this.m_pathLength != 0)
            {
                do
                {
                    int removeSmallest = this.RemoveSmallest();
                    this.m_pathState[removeSmallest] = 2;
                    this.AStarAddTile(removeSmallest);
                } while (this.m_pathState[endTile] != 2 && this.m_heapLength > 0);

                this.m_pathLength = 0;

                if (endTile != -1)
                {
                    int parent = this.m_parentBuffer[endTile];

                    if (parent != -1)
                    {
                        this.m_pathBuffer[this.m_pathLength++] = endTile;

                        for (int i = this.m_parentBuffer[parent]; i != -1; parent = i, i = this.m_parentBuffer[i])
                        {
                            this.m_pathBuffer[this.m_pathLength++] = parent;
                        }
                    }
                }

                this.m_savingPathIndex += 1;

                if (this.m_savingPathIndex >= LogicPathFinder.SAVED_PATHS)
                    this.m_savingPathIndex = 0;

                this.m_savedPaths[this.m_savingPathIndex].StorePath(this.m_pathBuffer, this.m_pathLength, startTile, endTile, this.m_costStrategy);
            }
        }

        public void AStarAddTile(int tileIndex)
        {
            int tileX = tileIndex % this.m_mapWidth;
            int tileY = tileIndex / this.m_mapWidth;

            LogicTile tile = this.m_tileMap.GetTile(tileX, tileY);

            if (tile != null)
            {
                bool jumpable = tile.IsJumpable();
                bool passable1 = jumpable || tile.GetPathFinderCostNoSafetyChecks(0, 0) != 0x7FFFFFFF;
                bool passable2 = jumpable || tile.GetPathFinderCostNoSafetyChecks(1, 0) != 0x7FFFFFFF;
                bool passable3 = jumpable || tile.GetPathFinderCostNoSafetyChecks(0, 1) != 0x7FFFFFFF;
                bool passable4 = jumpable || tile.GetPathFinderCostNoSafetyChecks(1, 1) != 0x7FFFFFFF;

                if (passable1 || passable2)
                {
                    this.AStarAddTile(tileIndex, tileX, tileY - 1, tileIndex - this.m_mapWidth, 100);
                }

                if (passable3 || passable4)
                {
                    this.AStarAddTile(tileIndex, tileX, tileY + 1, tileIndex + this.m_mapWidth, 100);
                }

                if (passable1 || passable3)
                {
                    this.AStarAddTile(tileIndex, tileX - 1, tileY, tileIndex - 1, 100);
                }

                if (passable2 || passable4)
                {
                    this.AStarAddTile(tileIndex, tileX + 1, tileY, tileIndex + 1, 100);
                }

                if (passable1)
                {
                    this.AStarAddTile(tileIndex, tileX - 1, tileY - 1, tileIndex - this.m_mapWidth - 1, 141);
                }

                if (passable3)
                {
                    this.AStarAddTile(tileIndex, tileX - 1, tileY + 1, tileIndex + this.m_mapWidth - 1, 141);
                }

                if (passable2)
                {
                    this.AStarAddTile(tileIndex, tileX + 1, tileY - 1, tileIndex - this.m_mapWidth + 1, 141);
                }

                if (passable4)
                {
                    this.AStarAddTile(tileIndex, tileX + 1, tileY + 1, tileIndex + this.m_mapWidth + 1, 141);
                }
            }
        }

        public bool AStarAddTile(int tileIndex, int tileX, int tileY, int pathIdx, int cost)
        {
            if (tileX >= 0 && tileY >= 0 && this.m_mapWidth > tileX && this.m_mapHeight > tileY)
            {
                int state = this.m_pathState[pathIdx];

                if (state != 2)
                {
                    int pathFinderCost = this.m_tileMap.GetPathFinderCostTile(tileX, tileY);
                    int additionalCost;

                    if (pathFinderCost < (this.m_costStrategyMode && this.m_costStrategy != 18 ? 0x7FFFFFFF : 1))
                    {
                        additionalCost = (this.m_costStrategy * pathFinderCost) >> 8;
                    }
                    else
                    {
                        LogicTile tile = this.m_tileMap.GetTile(tileX, tileY);

                        if (tile == null)
                        {
                            return false;
                        }

                        if (this.m_costStrategy == 18)
                        {
                            if (!tile.HasGate())
                            {
                                return false;
                            }
                        }
                        else if (!tile.IsJumpable() || this.m_costStrategy != 16 && !tile.IsJumpSpellActive())
                        {
                            return false;
                        }

                        additionalCost = 256;
                    }

                    int tileCost = this.m_pathCost[tileIndex] + cost + additionalCost;

                    int tileDistanceX = tileX - this.m_pathStartX;
                    int tileDistanceY = tileY - this.m_pathStartY;

                    if (tileDistanceX < 1)
                    {
                        tileDistanceX = this.m_pathStartX - tileX;
                    }

                    if (tileDistanceY < 1)
                    {
                        tileDistanceY = this.m_pathStartY - tileY;
                    }

                    int pathCost = tileCost + 10 * (tileDistanceX + tileDistanceY);

                    if (state == 1)
                    {
                        if (this.m_pathCost[pathIdx] > pathCost)
                        {
                            this.m_pathCost[pathIdx] = pathCost;
                            this.m_parentBuffer[pathIdx] = tileIndex;
                        }
                    }
                    else if (state == 0)
                    {
                        this.m_pathState[pathIdx] = 1;
                        this.m_pathBuffer[this.m_pathLength++] = pathIdx;
                        this.m_parentBuffer[pathIdx] = tileIndex;
                        this.m_pathCost[pathIdx] = pathCost;

                        this.Add(pathIdx);
                    }

                    return true;
                }
            }

            return false;
        }

        public bool IsCollision(int x, int y)
        {
            if (this.m_tileMap == null)
                return false;

            LogicTile tile = this.m_tileMap.GetTile(x >> 1, y >> 1);

            if (tile != null)
                return !tile.IsPassablePathFinder((x & 1) + 2 * (y & 1));

            return true;
        }

        public void Add(int tileIdx)
        {
            this.m_heapBuffer[this.m_heapLength++] = tileIdx;

            if (this.m_heapLength > 1)
            {
                int idx = this.m_heapLength - 1;

                do
                {
                    int prevHeapIdx = (idx - 1) >> 1;

                    int heap = this.m_heapBuffer[idx];
                    int prevHeap = this.m_heapBuffer[prevHeapIdx];

                    if (this.m_pathCost[heap] >= this.m_pathCost[prevHeap])
                        break;

                    this.m_heapBuffer[idx] = prevHeap;
                    this.m_heapBuffer[prevHeapIdx] = heap;

                    idx = prevHeapIdx;
                } while (idx > 0);
            }
        }

        public int RemoveSmallest()
        {
            if (this.m_heapLength == 0)
                return -1;

            int result = this.m_heapBuffer[0];
            int prevHeap = this.m_heapBuffer[--this.m_heapLength];

            this.m_heapBuffer[0] = prevHeap;

            int idx = 0;
            int nextIdx = 0;

            while (true)
            {
                int idx1 = 2 * idx + 1;
                int idx2 = 2 * idx + 2;

                if (idx2 < this.m_heapLength)
                {
                    if (this.m_pathCost[prevHeap] <= this.m_pathCost[this.m_heapBuffer[idx2]])
                        idx2 = idx;
                    nextIdx = idx2;
                }

                if (idx1 < this.m_heapLength)
                {
                    if (this.m_pathCost[this.m_heapBuffer[nextIdx]] > this.m_pathCost[this.m_heapBuffer[idx1]])
                        nextIdx = idx1;
                }

                if (nextIdx == idx)
                    break;

                this.m_heapBuffer[idx] = this.m_heapBuffer[nextIdx];
                this.m_heapBuffer[nextIdx] = prevHeap;

                idx = nextIdx;
            }

            return result;
        }

        public int GetParent(int index)
        {
            return this.m_parentBuffer[index];
        }

        public LogicTileMap GetTileMap()
        {
            return this.m_tileMap;
        }

        public int GetPathLength()
        {
            return this.m_pathLength;
        }

        public void GetPathPoint(LogicVector2 position, int idx)
        {
            if ((uint) idx >= this.m_pathLength)
            {
                Debugger.Error("illegal path index");
            }

            position.m_x = this.m_pathBuffer[idx] % this.m_mapWidth;
            position.m_y = this.m_pathBuffer[idx] / this.m_mapWidth;
        }

        public void GetPathPointSubTile(LogicVector2 position, int idx)
        {
            if ((uint) idx >= this.m_pathLength)
            {
                Debugger.Error("illegal path index");
            }

            LogicTile tile = this.m_tileMap.GetTile(position.m_x, position.m_y);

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
            int pathLength = this.m_pathLength;
            int tileMapSubWidth = this.m_mapWidth * 2;
            int mapSize = 4 * this.m_mapWidth * this.m_mapHeight;

            for (int i = 0; i < mapSize; i++)
            {
                this.m_parentBuffer[i] = -1;
                this.m_pathCost[i] = -1;
            }

            int pathPoints = 0;

            for (int i = 0; i < pathLength; i++)
            {
                this.GetPathPoint(this.m_pathPointOutput, i);

                LogicTile tile = this.m_tileMap.GetTile(this.m_pathPointOutput.m_x, this.m_pathPointOutput.m_y);

                int pathPointIdx = 4 * this.m_mapWidth * this.m_pathPointOutput.m_y + 2 * this.m_pathPointOutput.m_x;

                if ((this.m_costStrategy == 16 || this.m_costStrategy != 17 && tile.IsJumpSpellActive()) && tile.IsJumpable())
                {
                    pathPoints += 4;
                    this.m_pathCost[pathPointIdx] = 0x7FFFFFFF;
                    this.m_pathCost[pathPointIdx + 1] = 0x7FFFFFFF;
                    this.m_pathCost[pathPointIdx + tileMapSubWidth] = 0x7FFFFFFF;
                    this.m_pathCost[pathPointIdx + tileMapSubWidth + 1] = 0x7FFFFFFF;

                    continue;
                }

                if (tile.GetPathFinderCostNoSafetyChecks(0, 0) != 0x7FFFFFFF)
                {
                    pathPoints += 1;
                    this.m_pathCost[pathPointIdx] = 0x7FFFFFFF;
                }

                if (tile.GetPathFinderCostNoSafetyChecks(1, 0) != 0x7FFFFFFF)
                {
                    pathPoints += 1;
                    this.m_pathCost[pathPointIdx | 1] = 0x7FFFFFFF;
                }

                if (tile.GetPathFinderCostNoSafetyChecks(0, 1) != 0x7FFFFFFF)
                {
                    pathPoints += 1;
                    this.m_pathCost[pathPointIdx + tileMapSubWidth] = 0x7FFFFFFF;
                }

                if (tile.GetPathFinderCostNoSafetyChecks(1, 1) != 0x7FFFFFFF)
                {
                    pathPoints += 1;
                    this.m_pathCost[(pathPointIdx + tileMapSubWidth) | 1] = 0x7FFFFFFF;
                }
            }

            int heapValue = startPosition.m_x + tileMapSubWidth * startPosition.m_y;

            this.m_heapBuffer[0] = heapValue;
            this.m_pathCost[heapValue] = 1;

            for (int i = 0, stackSize = 1; i < pathPoints; i++)
            {
                int stackIdx = stackSize - 1;
                int heap = this.m_heapBuffer[stackSize - 1];

                int minIdx = 0;
                int minCost = 0x7FFFFFFF;

                for (int j = 0; j < stackSize; j++)
                {
                    int heap2 = this.m_heapBuffer[j];

                    if (minCost > this.m_pathCost[heap2])
                    {
                        heap = heap2;
                        minIdx = j;
                        minCost = this.m_pathCost[heap2];
                    }
                }

                int cost = this.m_pathCost[heap];

                if (minIdx < stackIdx)
                {
                    Array.Copy(this.m_heapBuffer, minIdx + 1, this.m_heapBuffer, minIdx, stackIdx - minIdx);
                }

                this.m_heapBuffer[stackSize] = -1;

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

                if (idx1 >= 0 && idx1 < mapSize && this.m_pathCost[idx1] > cost + 100)
                {
                    this.m_pathCost[idx1] = cost + 100;
                    this.m_parentBuffer[idx1] = heap;
                    this.m_heapBuffer[stackIdx++] = idx1;
                }

                if (idx2 >= 0 && idx2 < mapSize && this.m_pathCost[idx2] > cost + 100)
                {
                    this.m_pathCost[idx2] = cost + 100;
                    this.m_parentBuffer[idx2] = heap;
                    this.m_heapBuffer[stackIdx++] = idx2;
                }

                if (idx3 >= 0 && idx3 < mapSize && this.m_pathCost[idx3] > cost + 100)
                {
                    this.m_pathCost[idx3] = cost + 100;
                    this.m_parentBuffer[idx3] = heap;
                    this.m_heapBuffer[stackIdx++] = idx3;
                }

                if (idx4 >= 0 && idx4 < mapSize && this.m_pathCost[idx4] > cost + 100)
                {
                    this.m_pathCost[idx4] = cost + 100;
                    this.m_parentBuffer[idx4] = heap;
                    this.m_heapBuffer[stackIdx++] = idx4;
                }

                idx1 = heap - tileMapSubWidth - 1; // - 1y - 1x
                idx2 = heap - tileMapSubWidth + 1; // - 1y + 1x
                idx3 = heap + tileMapSubWidth - 1; // + 1y - 1x
                idx4 = heap + tileMapSubWidth + 1; // + 1y + 1x

                if (idx1 >= 0 && idx1 < mapSize && this.m_pathCost[idx1] > cost + 141)
                {
                    this.m_pathCost[idx1] = cost + 141;
                    this.m_parentBuffer[idx1] = heap;
                    this.m_heapBuffer[stackIdx++] = idx1;
                }

                if (idx2 >= 0 && idx2 < mapSize && this.m_pathCost[idx2] > cost + 141)
                {
                    this.m_pathCost[idx2] = cost + 141;
                    this.m_parentBuffer[idx2] = heap;
                    this.m_heapBuffer[stackIdx++] = idx2;
                }

                if (idx3 >= 0 && idx3 < mapSize && this.m_pathCost[idx3] > cost + 141)
                {
                    this.m_pathCost[idx3] = cost + 141;
                    this.m_parentBuffer[idx3] = heap;
                    this.m_heapBuffer[stackIdx++] = idx3;
                }

                if (idx4 >= 0 && idx4 < mapSize && this.m_pathCost[idx4] > cost + 141)
                {
                    this.m_pathCost[idx4] = cost + 141;
                    this.m_parentBuffer[idx4] = heap;
                    this.m_heapBuffer[stackIdx++] = idx4;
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
            this.m_lineOfSightClear = false;

            if (this.m_tileMap.IsPassablePathFinder(startPosition.m_x, startPosition.m_y))
            {
                if (!this.IsReachable(endPosition.m_x, endPosition.m_y) && clampPathFinderCost)
                {
                    int distance = LogicMath.Sqrt((endPosition.m_x - startPosition.m_x) * (endPosition.m_x - startPosition.m_x) +
                                                  (endPosition.m_y - startPosition.m_y) * (endPosition.m_y - startPosition.m_y));
                    int lowDistanceX = LogicMath.Clamp(endPosition.m_x - distance, 0, 2 * this.m_mapWidth);
                    int lowDistanceY = LogicMath.Clamp(endPosition.m_y - distance, 0, 2 * this.m_mapHeight);
                    int highDistanceX = LogicMath.Clamp(endPosition.m_x + distance, 0, 2 * this.m_mapWidth);
                    int highDistanceY = LogicMath.Clamp(endPosition.m_y + distance, 0, 2 * this.m_mapHeight);

                    int minX = -1;
                    int minY = -1;
                    int minDistance = 0x7FFFFFFF;

                    while (lowDistanceX < highDistanceX)
                    {
                        int posX = lowDistanceX;

                        for (int posY = lowDistanceY; posY < highDistanceY; posY++)
                        {
                            if (this.IsReachable(posX, posY))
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
                        this.m_pathLength = 0;
                        return;
                    }

                    endPosition.m_x = minX;
                    endPosition.m_y = minY;
                }

                if (this.IsReachable(endPosition.m_x, endPosition.m_y))
                {
                    int startTileIndex = (startPosition.m_x >> 1) + (startPosition.m_y >> 1) * this.m_mapWidth;
                    int endTileIndex = (endPosition.m_x >> 1) + (endPosition.m_y >> 1) * this.m_mapWidth;

                    if (startTileIndex == endTileIndex &&
                        this.IsReachable(startPosition.m_x, startPosition.m_y) &&
                        this.IsReachable(endPosition.m_x, endPosition.m_y) ||
                        this.IsLineOfSightClear(startPosition.m_x, startPosition.m_y, endPosition.m_x, endPosition.m_y,
                                                startOffsetX, startOffsetY, endOffsetX, endOffsetY))
                    {
                        this.m_pathLength = 0;
                        this.m_pathBuffer[this.m_pathLength++] = endTileIndex;
                        this.m_pathBuffer[this.m_pathLength++] = startTileIndex;
                        this.m_lineOfSightClear = true;
                    }
                    else
                    {
                        this.AStar(startTileIndex, endTileIndex);

                        if (this.m_pathLength > 0)
                        {
                            this.m_pathBuffer[this.m_pathLength++] = startTileIndex;
                        }

                        this.PostProcPath(startPosition);
                    }
                }
                else
                {
                    this.m_pathLength = 0;
                }
            }
            else
            {
                this.m_pathLength = 0;
            }
        }

        /// <summary>
        ///     v17.360.13 LogicPathFinder::isLineOfSightClear (0x100E695B8).
        /// </summary>
        public bool IsLineOfSightClear(int xA, int yA, int xB, int yB, int offsetXA, int offsetYA, int offsetXB, int offsetYB)
        {
            if (this.m_value18)
            {
                return this.IsLineOfSightClearAccurate((xA << 8) + offsetXA, (yA << 8) + offsetYA, (xB << 8) + offsetXB, (yB << 8) + offsetYB);
            }

            if (this.IsLineOfSightClearImpl(xA, yA, xB, yB))
            {
                int directionX = this.Sign(xB - xA);
                int directionY = this.Sign(yB - yA);

                return this.IsLineOfSightClearImpl(xA + directionX, yA, xB, yB - directionY) &&
                       this.IsLineOfSightClearImpl(xA, yA + directionY, xB - directionX, yB);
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
                if (this.IsCollision(posX, posY))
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
            this.m_costStrategyMode = enabled;
            this.m_costStrategy = quality;
        }

        public void SetValue18(bool value)
        {
            this.m_value18 = value;
        }

        public void ResetCostStrategyToDefault()
        {
            this.m_costStrategyMode = true;
            this.m_costStrategy = 256;
        }

        public void InvalidateCache()
        {
            for (int i = 0; i < LogicPathFinder.SAVED_PATHS; i++)
            {
                this.m_savedPaths[i].StorePath(null, 0, -1, -1, 0);
            }
        }

        public bool IsLineOfSightClear()
        {
            return this.m_lineOfSightClear;
        }

        public bool IsReachable(int x, int y)
        {
            return this.m_tileMap.GetPathFinderCost(x, y) < (this.m_costStrategyMode ? 0x7FFFFFFF : 1);
        }

        public int Sign(int value)
        {
            return value > 0 ? 1 : value >> 31;
        }

        public LogicSavedPath GetSavedPath(int startTile, int endTile)
        {
            for (int i = 0; i < LogicPathFinder.SAVED_PATHS; i++)
            {
                if (this.m_savedPaths[i].IsEqual(startTile, endTile, this.m_costStrategy))
                {
                    return this.m_savedPaths[i];
                }
            }

            return null;
        }

        public bool IsLineOfSightClearAccurate(int xA, int yA, int xB, int yB)
        {
            if (this.IsLineOfSightClearAccurateImpl(xA, yA, xB, yB))
            {
                int directionX = 64 * this.Sign(xB - xA);
                int directionY = 64 * this.Sign(yB - yA);

                return this.IsLineOfSightClearAccurateImpl(xA + directionX, yA, xB, yB - directionY) &&
                       this.IsLineOfSightClearAccurateImpl(xA, yA + directionY, xB - directionX, yB);
            }

            return false;
        }

        public bool IsLineOfSightClearAccurateImpl(int xA, int yA, int xB, int yB)
        {
            if (this.m_tileMap == null)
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
                LogicTile tile = this.m_tileMap.GetTile(posX >> 1, posY >> 1);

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
