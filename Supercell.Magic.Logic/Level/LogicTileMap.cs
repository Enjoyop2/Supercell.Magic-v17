namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.GameObject.Component;
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicTileMap
    {
        private LogicDeployArea m_deployArea;
        private bool m_roomIndicesDirty;

        private readonly int m_sizeX;
        private readonly int m_sizeY;

        private LogicTile[] m_tiles;
        private LogicPathFinder m_pathFinder;

        private int[] m_openNodes;

        public LogicTileMap(int x, int y)
        {
            this.m_sizeX = x;
            this.m_sizeY = y;
            this.m_tiles = new LogicTile[x * y];

            for (int i = 0; i < this.m_tiles.Length; i++)
            {
                this.m_tiles[i] = new LogicTile((byte) (i % x), (byte) (i / x));
            }
        }

        public void Destruct()
        {
            if (this.m_tiles != null)
            {
                for (int i = 0; i < this.m_tiles.Length; i++)
                {
                    if (this.m_tiles[i] != null)
                    {
                        this.m_tiles[i].Destruct();
                        this.m_tiles[i] = null;
                    }
                }

                this.m_tiles = null;
            }

            this.m_openNodes = null;
        }

        public int GetSizeX()
        {
            return this.m_sizeX;
        }

        public int GetSizeY()
        {
            return this.m_sizeY;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public LogicTile GetTile(int x, int y)
        {
            if (this.m_sizeX > (uint) x && this.m_sizeY > (uint) y)
                return this.m_tiles[x + this.m_sizeX * y];
            return null;
        }

        public LogicPathFinder GetPathFinder()
        {
            if (this.m_pathFinder == null)
            {
                this.m_pathFinder = new LogicPathFinder(this);
            }

            return this.m_pathFinder;
        }

        public int GetPathFinderCost(int x, int y)
        {
            LogicTile tile = this.GetTile(x / 2, y / 2);

            if (tile != null)
                return tile.GetPathFinderCost(x % 2, y % 2);
            return 0x7FFFFFFF;
        }
        
        public int GetPathFinderCostTile(int tileX, int tileY)
        {
            LogicTile tile = this.GetTile(tileX, tileY);

            if (tile != null)
                return tile.GetPathFinderCost();
            return 0x7FFFFFFF;
        }

        public void AddGameObject(LogicGameObject gameObject)
        {
            this.AddGameObject(gameObject, gameObject.GetTileX(), gameObject.GetTileY());
        }

        public void AddGameObject(LogicGameObject gameObject, int tileX, int tileY)
        {
            if (gameObject.IsStaticObject())
            {
                if (tileX >= 0 && tileY >= 0)
                {
                    int sizeX = gameObject.GetWidthInTiles();
                    int sizeY = gameObject.GetHeightInTiles();
                    LogicCompoundBuildingData ruinData = gameObject.GetGameObjectType() == LogicGameObjectType.COMPOUND_BUILDING ? (LogicCompoundBuildingData) gameObject.GetData() : null;

                    for (int i = 0; i < sizeY; i++)
                    {
                        int tileIndex = tileX + this.m_sizeX * (tileY + i);

                        for (int j = 0; j < sizeX && tileIndex + j < this.m_tiles.Length; j++)
                        {
                            if (ruinData == null || ruinData.GetObject(j, i) != null)
                            {
                                this.m_tiles[tileIndex + j].AddGameObject(gameObject);
                            }
                        }
                    }

                    if (!gameObject.IsPassable())
                    {
                        this.m_roomIndicesDirty = true;
                    }
                }
            }
        }

        public void GameObjectMoved(LogicGameObject gameObject, int prevTileX, int prevTileY)
        {
            if (gameObject.IsStaticObject())
            {
                int prevTileIndex = prevTileX + this.m_sizeX * prevTileY;
                int tileIndex = gameObject.GetTileX() + this.m_sizeX * gameObject.GetTileY();

                if (prevTileIndex != tileIndex)
                {
                    if (prevTileIndex >= 0)
                    {
                        int sizeX = gameObject.GetWidthInTiles();
                        int sizeY = gameObject.GetHeightInTiles();

                        for (int i = 0; i < sizeY; i++, prevTileIndex += this.m_sizeX)
                        {
                            for (int j = 0; j < sizeX && prevTileIndex + j < this.m_tiles.Length; j++)
                            {
                                this.m_tiles[prevTileIndex + j].RemoveGameObject(gameObject);
                            }
                        }
                    }

                    this.AddGameObject(gameObject, gameObject.GetTileX(), gameObject.GetTileY());
                }

                if (!gameObject.IsPassable())
                {
                    this.m_roomIndicesDirty = true;
                }
            }
        }

        public void RemoveGameObject(LogicGameObject gameObject)
        {
            if (gameObject.IsStaticObject())
            {
                int tileX = gameObject.GetTileX();
                int tileY = gameObject.GetTileY();

                if (tileX >= 0 && tileY >= 0)
                {
                    int sizeX = gameObject.GetWidthInTiles();
                    int sizeY = gameObject.GetHeightInTiles();
                    bool removed = false;

                    for (int i = 0; i < sizeY; i++)
                    {
                        int tileIndex = tileX + this.m_sizeX * (tileY + i);

                        for (int j = 0; j < sizeX && tileIndex + j < this.m_tiles.Length; j++)
                        {
                            removed |= this.m_tiles[tileIndex + j].RemoveGameObject(gameObject);
                        }
                    }

                    if (removed && !gameObject.IsPassable())
                    {
                        this.m_roomIndicesDirty = true;
                    }
                }
            }
        }

        public void RemoveAllGameObjects()
        {
            for (int i = 0; i < this.m_tiles.Length; i++)
            {
                while (this.m_tiles[i].GetGameObjectCount() > 0)
                {
                    this.m_tiles[i].RemoveGameObject(this.m_tiles[i].GetGameObject(0));
                }
            }
        }

        public void RefreshPassable(LogicGameObject gameObject)
        {
            if (gameObject.IsStaticObject())
            {
                int tileX = gameObject.GetTileX();
                int tileY = gameObject.GetTileY();

                if (tileX >= 0 && tileY >= 0)
                {
                    int sizeX = gameObject.GetWidthInTiles();
                    int sizeY = gameObject.GetHeightInTiles();

                    for (int i = 0; i < sizeY; i++)
                    {
                        int tileIndex = tileX + this.m_sizeX * (tileY + i);

                        for (int j = 0; j < sizeX && tileIndex + j < this.m_tiles.Length; j++)
                        {
                            this.m_tiles[tileIndex + j].RefreshPassableFlag();
                        }
                    }

                    this.m_roomIndicesDirty = true;
                }
            }
        }

        public void UpdateRoomIndices()
        {
            if (this.m_roomIndicesDirty)
            {
                int tileCount = this.m_tiles.Length;
                short roomIdx = 1;

                // Land separated by water.
                if (this.m_deployArea != null)
                {
                    for (int i = 0; i < tileCount; i++)
                    {
                        LogicTile tile = this.m_tiles[i];
                        tile.SetRoomIdx(tile.IsFullyNotPassable() && tile.HasWater() && !tile.IsJumpSpellActive() ? (short) -1 : (short) 0);
                    }

                    for (int i = 0; i < tileCount; i++)
                    {
                        if (this.m_tiles[i].GetRoomIdx() == 0)
                        {
                            this.FillRoom(i, roomIdx++);
                        }
                    }

                    for (int i = 0; i < tileCount; i++)
                    {
                        this.m_tiles[i].SetValue6(this.m_tiles[i].GetRoomIdx());
                    }

                    roomIdx = 1;
                }

                for (int i = 0; i < tileCount; i++)
                {
                    LogicTile tile = this.m_tiles[i];
                    tile.SetRoomIdx(tile.IsFullyNotPassable() && !tile.IsJumpSpellActive() ? (short) -1 : (short) 0);
                }

                for (int i = 0; i < tileCount; i++)
                {
                    if (this.m_tiles[i].GetRoomIdx() == 0)
                    {
                        this.FillRoom(i, roomIdx++);
                    }
                }

                this.m_roomIndicesDirty = false;
            }
        }

        public void FillRoom(int tileIndex, short roomIdx)
        {
            if (this.m_tiles[tileIndex].GetRoomIdx() == 0)
            {
                int fillCount = 1;
                int tileCount = this.m_sizeX * this.m_sizeY;

                if (this.m_openNodes == null)
                {
                    this.m_openNodes = new int[tileCount];
                }

                this.m_openNodes[0] = tileIndex;

                for (int i = 0; i < fillCount; i++)
                {
                    int openNode = this.m_openNodes[i];

                    if (this.m_tiles[openNode].GetRoomIdx() == 0)
                    {
                        int openNodeY = openNode / this.m_sizeX;
                        int openNodeX = openNode % this.m_sizeX;
                        int openNodeIdx = openNodeY * this.m_sizeX;

                        int openNodeStart = openNode - 1;
                        int openNodeEnd = openNode + 1;
                        int openNodeEndX = openNodeX + 1;

                        LogicTile tile;

                        do
                        {
                            if (openNodeX-- <= 0)
                                break;
                            tile = this.m_tiles[openNodeStart--];
                        } while (tile.GetRoomIdx() == 0);

                        while (openNodeEndX < this.m_sizeX)
                        {
                            if (this.m_tiles[openNodeEnd++].GetRoomIdx() != 0)
                            {
                                break;
                            }

                            openNodeEndX += 1;
                        }

                        if (openNodeX <= openNodeEndX)
                        {
                            int tileX = openNodeX;

                            do
                            {
                                if (tileX >= 0 && tileX < this.m_sizeX)
                                {
                                    if (tileX > openNodeX && tileX < openNodeEndX)
                                    {
                                        this.m_tiles[tileX + openNodeIdx].SetRoomIdx(roomIdx);
                                    }

                                    if (openNodeY > 0)
                                    {
                                        if (this.m_tiles[tileX + openNodeIdx - this.m_sizeX].GetRoomIdx() == 0)
                                        {
                                            this.m_openNodes[fillCount++] = tileX + openNodeIdx - this.m_sizeX;
                                        }
                                    }

                                    if (openNodeY < this.m_sizeY - 1)
                                    {
                                        if (this.m_tiles[tileX + openNodeIdx + this.m_sizeX].GetRoomIdx() == 0)
                                        {
                                            this.m_openNodes[fillCount++] = tileX + openNodeIdx + this.m_sizeX;
                                        }
                                    }
                                }
                            } while (tileX++ < openNodeEndX);
                        }
                    }
                }

                if (fillCount > tileCount)
                {
                    Debugger.Error("LogicTileMap::fillRoom - open nodes array overflowed.");
                }
            }
        }

        public bool IsPassablePathFinder(int x, int y)
        {
            LogicTile tile = this.GetTile(x / 2, y / 2);

            if (tile != null)
            {
                return tile.IsPassablePathFinder(x % 2, y % 2);
            }

            return false;
        }

        public bool IsValidAttackPos(int x, int y)
        {
            if (this.m_deployArea != null)
            {
                return this.m_deployArea.CanDeploy(x, y);
            }

            if (x < 0 || y < 0 || this.m_sizeX <= x || this.m_sizeY <= y)
            {
                return false;
            }

            for (int i = -1; i < 2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    LogicTile tile = this.GetTile(x + i, y + j);

                    if (tile != null)
                    {
                        for (int k = 0; k < tile.GetGameObjectCount(); k++)
                        {
                            LogicGameObject gameObject = tile.GetGameObject(k);

                            if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
                            {
                                if (!((LogicBuilding) gameObject).GetBuildingData().IsHidden())
                                {
                                    return false;
                                }
                            }
                            else if (gameObject.GetGameObjectType() == LogicGameObjectType.HERO_FLAG)
                            {
                                return false;
                            }
                            else if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE && gameObject.PassableSubtilesAtEdge() == 0 && !gameObject.IsPassable())
                            {
                                return false;
                            }
                        }
                    }
                }
            }

            return true;
        }

        public bool GetNearestPassablePosition(int x, int y, LogicVector2 output, int radius)
        {
            return this.GetNearestPassablePosition(x, y, output, radius, null);
        }

        public bool GetNearestPassablePosition(int x, int y, LogicVector2 output, int radius, LogicVector2 ignoredPosition)
        {
            int minDistance = -1;

            int startSubTileX = (x - radius) >> 8;
            int startSubTileY = (y - radius) >> 8;
            int endSubTileX = (x + radius) >> 8;
            int endSubTileY = (y + radius) >> 8;

            for (int subTileX = startSubTileX; subTileX <= endSubTileX; subTileX++)
            {
                int posX = subTileX << 8;

                for (int subTileY = startSubTileY; subTileY <= endSubTileY; subTileY++)
                {
                    int posY = subTileY << 8;

                    if (this.IsPassablePathFinder(subTileX, subTileY) &&
                        (ignoredPosition == null || posX != ignoredPosition.m_x || posY != ignoredPosition.m_y))
                    {
                        int distance = LogicMath.Max(LogicMath.Abs(x - posX), LogicMath.Abs(y - posY));

                        if (minDistance < 0 || distance < minDistance)
                        {
                            minDistance = distance;
                            output.m_x = posX;
                            output.m_y = posY;
                        }
                    }
                }
            }

            return minDistance >= 0;
        }

        public bool LineBlockedByWall(int startX, int startY, int endX, int endY)
        {
            int distanceX = endX - startX;
            int distanceY = endY - startY;
            int absDistanceX = LogicMath.Abs(distanceX);
            int absDistanceY = LogicMath.Abs(distanceY);
            int stepX = distanceX > 0 ? 256 : -256;
            int stepY = distanceY > 0 ? 256 : -256;
            int count;

            if (absDistanceY < absDistanceX)
            {
                stepY = (distanceY << 8) / absDistanceX;
                count = distanceX / stepX;
            }
            else if (absDistanceX < absDistanceY)
            {
                stepX = (distanceX << 8) / absDistanceY;
                count = distanceY / stepY;
            }
            else
            {
                count = distanceX / stepX;
            }

            for (int i = 0, x = startX, y = startY; i <= count; i++, x += stepX, y += stepY)
            {
                LogicTile tile = i < count ? this.GetTile(x >> 9, y >> 9) : this.GetTile(endX >> 9, endY >> 9);

                if (tile != null)
                {
                    if (tile.IsJumpable() && !tile.IsJumpSpellActive())
                    {
                        return true;
                    }

                    LogicGameObject wall = tile.GetWall();

                    if (wall != null && wall.IsAlive() && wall.GetSpellTimer() < 1)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool FindFirstPassableOnLine(int startX, int startY, int endX, int endY, int radius, LogicVector2 output)
        {
            int distanceX = endX - startX;
            int distanceY = endY - startY;
            int absDistanceX = LogicMath.Abs(distanceX);
            int absDistanceY = LogicMath.Abs(distanceY);
            int stepX = distanceX > 0 ? 64 : -64;
            int stepY = distanceY > 0 ? 64 : -64;
            int count;

            if (absDistanceY < absDistanceX)
            {
                stepY = (distanceY << 6) / absDistanceX;
                count = distanceX / stepX;
            }
            else if (absDistanceX < absDistanceY)
            {
                stepX = (distanceX << 6) / absDistanceY;
                count = distanceY / stepY;
            }
            else
            {
                count = distanceX / stepX;
            }

            int x = startX;
            int y = startY;

            for (int i = 0, length = 0; i < count; i++)
            {
                if (this.IsPassablePathFinder(x >> 8, y >> 8))
                {
                    output.m_x = x;
                    output.m_y = y;

                    return true;
                }

                length += stepX * stepX + stepY * stepY;

                if (length > radius * radius)
                {
                    return false;
                }

                x += stepX;
                y += stepY;
            }

            if (this.IsPassablePathFinder(endX >> 8, endY >> 8))
            {
                output.m_x = endX;
                output.m_y = endY;

                return true;
            }

            return false;
        }

        public void FindLastPassableOnLine(int startX, int startY, int endX, int endY, bool throughWalls, LogicVector2 output)
        {
            int distanceX = endX - startX;
            int distanceY = endY - startY;
            int absDistanceX = LogicMath.Abs(distanceX);
            int absDistanceY = LogicMath.Abs(distanceY);
            int stepX = distanceX > 0 ? 64 : -64;
            int stepY = distanceY > 0 ? 64 : -64;
            int count;

            if (absDistanceY < absDistanceX)
            {
                stepY = (distanceY << 6) / absDistanceX;
                count = distanceX / stepX;
            }
            else if (absDistanceX < absDistanceY)
            {
                stepX = (distanceX << 6) / absDistanceY;
                count = distanceY / stepY;
            }
            else
            {
                count = distanceX / stepX;
            }

            output.m_x = startX;
            output.m_y = startY;

            if (count == 0)
            {
                if (throughWalls && this.GetTile(endX >> 9, endY >> 9)?.GetWall() != null || this.IsPassablePathFinder(endX >> 8, endY >> 8))
                {
                    output.m_x = endX;
                    output.m_y = endY;
                }

                return;
            }

            for (int i = 0, x = startX + stepX, y = startY + stepY; i < count; i++, x += stepX, y += stepY)
            {
                if (!(throughWalls && this.GetTile(x >> 9, y >> 9)?.GetWall() != null) && !this.IsPassablePathFinder(x >> 8, y >> 8))
                {
                    break;
                }

                output.m_x = x;
                output.m_y = y;
            }
        }

        public LogicGameObject FindFirstBuildingOnLine(int startX, int startY, int endX, int endY, LogicVector2 output, bool canJump)
        {
            int distanceX = endX - startX;
            int distanceY = endY - startY;
            int absDistanceX = LogicMath.Abs(distanceX);
            int absDistanceY = LogicMath.Abs(distanceY);
            int stepX = distanceX > 0 ? 32 : -32;
            int stepY = distanceY > 0 ? 32 : -32;
            int count;

            if (absDistanceY < absDistanceX)
            {
                stepY = 32 * distanceY / absDistanceX;
                count = distanceX / stepX;
            }
            else if (absDistanceX < absDistanceY)
            {
                stepX = 32 * distanceX / absDistanceY;
                count = distanceY / stepY;
            }
            else
            {
                count = distanceX / stepX;
            }

            LogicGameObject jumpedWall = null;
            int jumpedWallX = -1;
            int jumpedWallY = -1;
            int prevTileX = -1;
            int prevTileY = -1;

            for (int i = 0, x = startX + stepX, y = startY + stepY; i < count; i++, x += stepX, y += stepY)
            {
                int tileX = x >> 9;
                int tileY = y >> 9;

                if (tileX == prevTileX && tileY == prevTileY)
                {
                    continue;
                }

                prevTileX = tileX;
                prevTileY = tileY;

                LogicTile tile = this.GetTile(tileX, tileY);

                if (tile == null || tile.IsFullyPassable())
                {
                    jumpedWall = null;
                    continue;
                }

                for (int j = 0; j < tile.GetGameObjectCount(); j++)
                {
                    LogicGameObject gameObject = tile.GetGameObject(j);

                    if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING || !gameObject.IsAlive())
                    {
                        continue;
                    }

                    if (canJump)
                    {
                        if (gameObject.IsWall() && gameObject.GetSpellTimer() >= 1)
                        {
                            if (jumpedWall == null)
                            {
                                jumpedWall = gameObject;
                                jumpedWallX = x - stepX;
                                jumpedWallY = y - stepY;
                            }

                            continue;
                        }

                        if (jumpedWall != null)
                        {
                            if (this.IsPassablePathFinder(x >> 8, y >> 8))
                            {
                                output.m_x = x;
                                output.m_y = y;

                                return gameObject;
                            }

                            output.m_x = jumpedWallX;
                            output.m_y = jumpedWallY;

                            return jumpedWall;
                        }
                    }

                    output.m_x = x - stepX;
                    output.m_y = y - stepY;

                    return gameObject;
                }
            }

            output.m_x = endX;
            output.m_y = endY;

            return null;
        }

        public LogicDeployArea GetDeployArea()
        {
            return this.m_deployArea;
        }

        public void SetDeployArea(LogicDeployArea deployArea)
        {
            this.m_deployArea = deployArea;
        }

        public void OnGameObjectDestroyed(LogicGameObject gameObject)
        {
            this.m_pathFinder?.InvalidateCache();
            this.m_deployArea?.OnGameObjectDestroyed(gameObject);
        }

        public void OnMapChanged()
        {
            this.m_deployArea?.OnMapChanged();
        }
    }
}
