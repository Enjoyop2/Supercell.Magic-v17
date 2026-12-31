namespace Supercell.Magic.Logic.Level
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicDeployArea
    {
        private static readonly int[] NEIGHBOUR_OFFSETS_X = { -1, 1, 0, 0, -1, -1, 1, 1 };
        private static readonly int[] NEIGHBOUR_OFFSETS_Y = { 0, 0, -1, 1, -1, 1, -1, 1 };

        private readonly int[] m_tileFlags; // 1 deployable, 2 adjacent, 3 blocked. Upper bits hold area ID or building count.
        private readonly sbyte[] m_wallNeighbours; // -1 without a wall. Bit 6 marks a blocking decoration.
        private readonly LogicLevel m_level;
        private readonly int m_width;
        private readonly int m_height;
        private int m_nextAreaIndex = 1;
        private readonly bool m_ignoreDeadObjects;
        private LogicCompoundArea m_compoundArea;
        private bool m_markedTilesOnly;
        private readonly LogicArrayList<int> m_openTiles; // Flood fill stores the area ID in the low 12 bits.
        private readonly bool[] m_inOpenList;

        public LogicDeployArea(LogicLevel level)
        {
            this.m_level = level;
            this.m_width = level.GetWidth() >> 9;
            this.m_height = level.GetHeight() >> 9;

            int tileCount = this.m_width * this.m_height;

            this.m_tileFlags = new int[tileCount];
            this.m_wallNeighbours = new sbyte[tileCount];
            this.m_openTiles = new LogicArrayList<int>(tileCount);
            this.m_inOpenList = new bool[tileCount];
            this.m_ignoreDeadObjects = level.GetState() == 2 || level.GetState() == 5 || level.IsCapitalScout();

            for (int i = 0; i < tileCount; i++)
            {
                this.m_wallNeighbours[i] = -1;
            }
        }

        public void Init(LogicCompoundArea area, bool markedTilesOnly)
        {
            this.m_compoundArea = area;
            this.m_markedTilesOnly = markedTilesOnly;
            this.Init();
        }

        public void Init()
        {
            if (!this.m_markedTilesOnly)
            {
                LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(this.m_level.GetVillageType());

                this.InitBuildings(gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING));
                this.InitBuildings(gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG));
                this.InitDecos(gameObjectManager.GetGameObjects(LogicGameObjectType.DECO));
                this.InitDecos(gameObjectManager.GetGameObjects(LogicGameObjectType.OBSTACLE));
                this.InitFillArea();

                return;
            }

            for (int i = 0; i < this.m_tileFlags.Length; i++)
            {
                this.m_tileFlags[i] = 3;
            }

            for (int i = 0; i < this.m_compoundArea.Size(); i++)
            {
                LogicRect rect = this.m_compoundArea[i];

                int startX = LogicMath.Max(rect.GetStartX(), 0);
                int startY = LogicMath.Max(rect.GetStartY(), 0);
                int endX = LogicMath.Min(rect.GetEndX(), this.m_width);
                int endY = LogicMath.Min(rect.GetEndY(), this.m_height);

                for (int y = startY; y < endY; y++)
                {
                    for (int x = startX; x < endX; x++)
                    {
                        int tileIndex = x + this.m_width * y;
                        this.m_tileFlags[tileIndex] = this.m_tileFlags[tileIndex] & ~3 | 1;
                    }
                }
            }
        }

        private void InitBuildings(LogicArrayList<LogicGameObject> gameObjects)
        {
            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];

                if (!gameObject.ShouldDestruct() && (!this.m_ignoreDeadObjects || gameObject.IsAlive()) && !gameObject.IsHidden())
                {
                    this.AddBuilding(gameObject);
                }
            }
        }

        public void InitDecos(LogicArrayList<LogicGameObject> gameObjects)
        {
            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];

                if (gameObject.ShouldDestruct() || gameObject.IsPassable())
                {
                    continue;
                }

                int tileX = gameObject.GetTileX();
                int tileY = gameObject.GetTileY();

                if (tileX == -1 && tileY == -1)
                {
                    continue;
                }

                int edge = (gameObject.PassableSubtilesAtEdge() + 1) / 2;
                int startX = LogicMath.Max(tileX + edge, 0);
                int startY = LogicMath.Max(tileY + edge, 0);
                int endX = LogicMath.Min(tileX - edge + gameObject.GetWidthInTiles(), this.m_width);
                int endY = LogicMath.Min(tileY - edge + gameObject.GetHeightInTiles(), this.m_height);

                for (int y = startY; y < endY; y++)
                {
                    for (int x = startX; x < endX; x++)
                    {
                        int tileIndex = x + this.m_width * y;
                        this.m_tileFlags[tileIndex] = (this.m_tileFlags[tileIndex] & 3) != 0 ? this.m_tileFlags[tileIndex] | 3 : 3;
                    }
                }

                if (gameObject.PassableSubtilesAtEdge() == 0 && endX == startX + 1 && endY == startY + 1)
                {
                    this.m_wallNeighbours[startX + this.m_width * startY] = 64;
                }
            }
        }

        public void InitFillArea()
        {
            if (this.m_compoundArea == null)
            {
                for (int i = 0; i < this.m_tileFlags.Length; i++)
                {
                    if (this.m_tileFlags[i] == 0)
                    {
                        this.m_tileFlags[i] = 1;
                    }
                }

                return;
            }

            for (int i = 0; i < this.m_compoundArea.Size(); i++)
            {
                LogicRect rect = this.m_compoundArea[i];

                for (int y = LogicMath.Max(rect.GetStartY(), 0); y < LogicMath.Min(rect.GetEndY(), this.m_height); y++)
                {
                    for (int x = LogicMath.Max(rect.GetStartX(), 0); x < LogicMath.Min(rect.GetEndX(), this.m_width); x++)
                    {
                        int tileIndex = x + this.m_width * y;
                        int value = this.m_tileFlags[tileIndex];

                        if ((value & 3) == 0)
                        {
                            if (value <= 0)
                            {
                                value = 4 * this.m_nextAreaIndex++;
                            }

                            this.m_tileFlags[tileIndex] = value | 1;
                        }
                    }
                }
            }

            int areaIndex = this.m_nextAreaIndex;

            for (int i = 0; i < this.m_compoundArea.Size(); i++)
            {
                LogicRect rect = this.m_compoundArea[i];

                for (int y = LogicMath.Max(rect.GetStartY(), 0); y < LogicMath.Min(rect.GetEndY(), this.m_height); y++)
                {
                    for (int x = LogicMath.Max(rect.GetStartX(), 0); x < LogicMath.Min(rect.GetEndX(), this.m_width); x++)
                    {
                        this.FillNeighbours(x + this.m_width * y, x, y, areaIndex);
                    }
                }
            }

            this.Fill();
        }

        public void Fill()
        {
            for (int i = 0; i < this.m_openTiles.Size(); i++)
            {
                int tileIndex = (this.m_openTiles[i] >> 12) & 0x7FFFF;
                int areaIndex = this.m_openTiles[i] & 0xFFF;
                int state = this.m_tileFlags[tileIndex];

                if (state >= 4)
                {
                    this.m_tileFlags[tileIndex] = state & 0x7FFFFFFC | 1;
                    this.FillNeighbours(tileIndex, tileIndex % this.m_width, tileIndex / this.m_width, areaIndex);
                }
                else
                {
                    this.m_tileFlags[tileIndex] = (4 * areaIndex) | 1;
                    this.FillNeighbours(tileIndex, tileIndex % this.m_width, tileIndex / this.m_width, areaIndex + 1);

                    if (areaIndex >= this.m_nextAreaIndex)
                    {
                        this.m_nextAreaIndex = areaIndex + 1;
                    }
                }
            }

            this.m_openTiles.Clear();

            for (int i = 0; i < this.m_inOpenList.Length; i++)
            {
                this.m_inOpenList[i] = false;
            }

            this.FillWalls();
        }

        public bool CanDeploy(int x, int y)
        {
            return x >= 0 && y >= 0 && this.m_width > x && this.m_height > y && (this.m_tileFlags[x + this.m_width * y] & 3) == 1;
        }

        public void FillNeighbours(int tileIndex, int x, int y, int areaIndex)
        {
            for (int i = 0; i < LogicDeployArea.NEIGHBOUR_OFFSETS_X.Length; i++)
            {
                int offsetX = LogicDeployArea.NEIGHBOUR_OFFSETS_X[i];
                int offsetY = LogicDeployArea.NEIGHBOUR_OFFSETS_Y[i];

                if (x + offsetX >= 0 && y + offsetY >= 0 && x + offsetX < this.m_width && y + offsetY < this.m_height)
                {
                    int neighbourIndex = tileIndex + offsetX + this.m_width * offsetY;

                    if (!this.m_inOpenList[neighbourIndex] && (this.m_tileFlags[neighbourIndex] & 3) == 0)
                    {
                        this.m_openTiles.Add(((neighbourIndex & 0x7FFFF) << 12) | areaIndex);
                        this.m_inOpenList[neighbourIndex] = true;
                    }
                }
            }
        }

        public void OnBuildingMadeVisible(LogicGameObject gameObject)
        {
            this.AddBuilding(gameObject);
        }

        public void AddBuilding(LogicGameObject gameObject)
        {
            int tileX = gameObject.GetTileX();
            int tileY = gameObject.GetTileY();

            if (gameObject.IsWall())
            {
                int tileIndex = tileX + this.m_width * tileY;

                this.m_tileFlags[tileIndex] = (this.m_tileFlags[tileIndex] & 2) != 0 ? this.m_tileFlags[tileIndex] | 3 : 3;
                this.m_wallNeighbours[tileIndex] = 0;

                return;
            }

            int margin = ((LogicBuildingData) gameObject.GetData()).IsHidden() ? 0 : LogicDataTables.GetGlobals().GetCapitalBuildingNoDeployMargin();
            int buildingEndX = tileX + gameObject.GetWidthInTiles();
            int buildingEndY = tileY + gameObject.GetHeightInTiles();
            int startX = LogicMath.Max(tileX - margin, 0);
            int startY = LogicMath.Max(tileY - margin, 0);
            int endX = LogicMath.Min(buildingEndX + margin, this.m_width);
            int endY = LogicMath.Min(buildingEndY + margin, this.m_height);

            for (int y = startY; y < endY; y++)
            {
                for (int x = startX; x < endX; x++)
                {
                    int tileIndex = x + this.m_width * y;
                    int value = this.m_tileFlags[tileIndex];
                    int state = value & 3;

                    if (x >= tileX && x < buildingEndX && y >= tileY && y < buildingEndY)
                    {
                        this.m_tileFlags[tileIndex] = state >= 2 ? value | 3 : 3;
                    }
                    else if (state == 3)
                    {
                        this.m_tileFlags[tileIndex] = (value | 3) + 4;
                    }
                    else
                    {
                        this.m_tileFlags[tileIndex] = state == 2 ? (value & ~3) + 6 : 6;
                    }
                }
            }
        }

        public void OnGameObjectDestroyed(LogicGameObject gameObject)
        {
            if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING || this.m_markedTilesOnly)
            {
                return;
            }

            int tileX = gameObject.GetTileX();
            int tileY = gameObject.GetTileY();

            if (gameObject.IsWall())
            {
                int tileIndex = tileX + this.m_width * tileY;

                this.m_tileFlags[tileIndex] = this.m_tileFlags[tileIndex] <= 3 ? 0 : this.m_tileFlags[tileIndex] & 0x7FFFFFFC | 2;
                this.m_wallNeighbours[tileIndex] = -1;
            }
            else
            {
                int margin = ((LogicBuildingData) gameObject.GetData()).IsHidden() ? 0 : LogicDataTables.GetGlobals().GetCapitalBuildingNoDeployMargin();
                int buildingEndX = tileX + gameObject.GetWidthInTiles();
                int buildingEndY = tileY + gameObject.GetHeightInTiles();
                int startX = LogicMath.Max(tileX - margin, 0);
                int startY = LogicMath.Max(tileY - margin, 0);
                int endX = LogicMath.Min(buildingEndX + margin, this.m_width);
                int endY = LogicMath.Min(buildingEndY + margin, this.m_height);

                for (int y = startY; y < endY; y++)
                {
                    for (int x = startX; x < endX; x++)
                    {
                        int tileIndex = x + this.m_width * y;
                        int value = this.m_tileFlags[tileIndex];

                        if (x >= tileX && x < buildingEndX && y >= tileY && y < buildingEndY)
                        {
                            this.m_tileFlags[tileIndex] = value <= 3 ? 0 : value & 0x7FFFFFFC | 2;
                        }
                        else if ((value & 2) != 0)
                        {
                            this.m_tileFlags[tileIndex] = value > 7 ? value - 4 : (value & 3) == 2 ? 0 : 3;
                        }
                    }
                }
            }

            int areaIndex = this.m_nextAreaIndex;

            for (int y = 0, tileIndex = 0; y < this.m_height; y++)
            {
                for (int x = 0; x < this.m_width; x++, tileIndex++)
                {
                    if ((this.m_tileFlags[tileIndex] & 3) == 1)
                    {
                        this.FillNeighbours(tileIndex, x, y, areaIndex);
                    }
                }
            }

            this.Fill();
        }

        public void OnGameObjectMadePassable(LogicGameObject gameObject)
        {
            if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE || gameObject.IsWall())
            {
                int width = gameObject.GetWidthInTiles();
                int height = gameObject.GetHeightInTiles();

                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        int tileIndex = gameObject.GetTileX() + i + this.m_width * (gameObject.GetTileY() + j);
                        int state = this.m_tileFlags[tileIndex];

                        if ((state & 3) == 3)
                        {
                            this.m_tileFlags[tileIndex] = state <= 3 ? 0 : state & 0x7FFFFFFC | 2;
                            this.m_wallNeighbours[tileIndex] = -1;
                        }
                    }
                }

                int areaIndex = this.m_nextAreaIndex;

                for (int y = 0, tileIndex = 0; y < this.m_height; y++)
                {
                    for (int x = 0; x < this.m_width; x++, tileIndex++)
                    {
                        if ((this.m_tileFlags[tileIndex] & 3) == 1)
                        {
                            this.FillNeighbours(tileIndex, x, y, areaIndex);
                        }
                    }
                }

                this.Fill();
            }
        }

        public void OnMapChanged()
        {
            if (!this.m_ignoreDeadObjects)
            {
                for (int i = 0; i < this.m_tileFlags.Length; i++)
                {
                    this.m_tileFlags[i] = (this.m_tileFlags[i] & 3) == 1 ? this.m_tileFlags[i] & ~3 : 0;
                    this.m_wallNeighbours[i] = -1;
                }

                this.Init();
            }
        }

        public void FillWalls()
        {
            int tileCount = this.m_tileFlags.Length;

            for (int i = 0; i < tileCount; i++)
            {
                if (this.m_wallNeighbours[i] >= 0 && (this.m_tileFlags[i] & 3) != 1)
                {
                    int x = i % this.m_width;
                    int y = i / this.m_width;
                    int value = 0;

                    if (this.m_wallNeighbours[i] >= 0x40)
                    {
                        value = x >= this.m_width - 1 || x < 1 ? 65 : 64;

                        if (y < 1 || y >= this.m_height - 1)
                        {
                            value += 1;
                        }
                    }

                    if (x >= 1 && (this.m_tileFlags[i - 1] & 3) == 1)
                    {
                        value += 1;
                    }

                    if (x < this.m_width - 1 && (this.m_tileFlags[i + 1] & 3) == 1)
                    {
                        value += 1;
                    }

                    if (y >= 1 && (this.m_tileFlags[i - this.m_width] & 3) == 1)
                    {
                        value += 1;
                    }

                    if (y < this.m_height - 1 && (this.m_tileFlags[i + this.m_width] & 3) == 1)
                    {
                        value += 1;
                    }

                    this.m_wallNeighbours[i] = (sbyte) value;

                    if ((value & 0x1F) >= 3)
                    {
                        this.m_openTiles.Add(i);
                    }
                }
            }

            while (this.m_openTiles.Size() != 0)
            {
                int tileIndex = this.m_openTiles[this.m_openTiles.Size() - 1];

                this.m_openTiles.Remove(this.m_openTiles.Size() - 1);
                this.m_tileFlags[tileIndex] = this.m_tileFlags[tileIndex] & ~3 | 1;

                for (int i = 0; i < 4; i++)
                {
                    int neighbourIndex = tileIndex + LogicDeployArea.NEIGHBOUR_OFFSETS_X[i] + this.m_width * LogicDeployArea.NEIGHBOUR_OFFSETS_Y[i];

                    if (neighbourIndex >= 0 && neighbourIndex < tileCount && this.m_wallNeighbours[neighbourIndex] >= 0)
                    {
                        this.m_wallNeighbours[neighbourIndex] += 1;

                        if ((this.m_wallNeighbours[neighbourIndex] & 0x1F) == 3)
                        {
                            this.m_openTiles.Add(neighbourIndex);
                        }
                    }
                }

                this.m_wallNeighbours[tileIndex] &= 0x43;
            }
        }
    }
}
