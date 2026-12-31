namespace Supercell.Magic.Logic.Level
{
    using System;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    // Game objects of one type, sorted by the cells they cover.
    public class LogicBattleGridLayer
    {
        public const int CELL_SIZE = 2048;

        private readonly int m_width;
        private readonly int m_height;
        private readonly int[] m_cellStarts;
        private readonly int[] m_cellCounts;

        private LogicGameObject[] m_gameObjects;
        private int m_gameObjectCount;

        public LogicBattleGridLayer(int width, int height)
        {
            this.m_width = width;
            this.m_height = height;
            this.m_cellStarts = new int[width * height];
            this.m_cellCounts = new int[width * height];
            this.m_gameObjects = Array.Empty<LogicGameObject>();
        }

        public int GetGameObjectCount()
        {
            return this.m_gameObjectCount;
        }

        public int GetCellStart(int cell)
        {
            return this.m_cellStarts[cell];
        }

        public int GetCellCount(int cell)
        {
            return this.m_cellCounts[cell];
        }

        public LogicGameObject GetGameObject(int index)
        {
            return this.m_gameObjects[index];
        }

        public int GetColumn(int x)
        {
            return LogicMath.Min(LogicMath.Max(x, 0) / CELL_SIZE, this.m_width - 1);
        }

        public int GetRow(int y)
        {
            return LogicMath.Min(LogicMath.Max(y, 0) / CELL_SIZE, this.m_height - 1);
        }

        public int GetCell(int x, int y)
        {
            return this.GetColumn(x) + this.m_width * this.GetRow(y);
        }

        public void Build(LogicArrayList<LogicGameObject> gameObjects, int stage)
        {
            Array.Clear(this.m_cellCounts, 0, this.m_cellCounts.Length);

            this.m_gameObjectCount = gameObjects.Size();
            this.AddToCells(gameObjects, stage, false);

            int count = 0;

            for (int i = 0; i < this.m_cellCounts.Length; i++)
            {
                this.m_cellStarts[i] = count;
                count += this.m_cellCounts[i];
                this.m_cellCounts[i] = 0;
            }

            if (this.m_gameObjects.Length < count)
            {
                this.m_gameObjects = new LogicGameObject[count];
            }

            this.AddToCells(gameObjects, stage, true);
        }

        private void AddToCells(LogicArrayList<LogicGameObject> gameObjects, int stage, bool fill)
        {
            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];

                if (gameObject.GetStage() != stage ||
                    gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER && (gameObject.GetX() < 0 || gameObject.GetY() < 0))
                {
                    continue;
                }

                int size = LogicMath.Max(gameObject.GetWidthInTiles(), 1);
                int startColumn = this.GetColumn(gameObject.GetX());
                int startRow = this.GetRow(gameObject.GetY());
                int endColumn = size == 1 ? startColumn : this.GetColumn(gameObject.GetX() + (size << 9) - 1);
                int endRow = size == 1 ? startRow : this.GetRow(gameObject.GetY() + (size << 9) - 1);

                for (int row = startRow; row <= endRow; row++)
                {
                    for (int column = startColumn; column <= endColumn; column++)
                    {
                        int cell = column + this.m_width * row;

                        if (fill)
                        {
                            this.m_gameObjects[this.m_cellStarts[cell] + this.m_cellCounts[cell]] = gameObject;
                        }

                        this.m_cellCounts[cell] += 1;
                    }
                }
            }
        }

        // The last game object of the cell takes the free place.
        public bool Remove(LogicGameObject gameObject)
        {
            int size = gameObject.GetWidthInTiles();
            bool removed = false;

            if (size <= 1)
            {
                removed = this.RemoveFromCell(gameObject, this.GetCell(gameObject.GetX(), gameObject.GetY()));
            }
            else
            {
                int endX = (gameObject.GetX() + (size << 9) - 1) / CELL_SIZE;
                int endY = (gameObject.GetY() + (size << 9) - 1) / CELL_SIZE;

                for (int y = gameObject.GetY() / CELL_SIZE; y <= endY; y++)
                {
                    for (int x = gameObject.GetX() / CELL_SIZE; x <= endX; x++)
                    {
                        removed |= this.RemoveFromCell(gameObject, x + this.m_width * y);
                    }
                }
            }

            if (removed)
            {
                this.m_gameObjectCount -= 1;
            }

            return removed;
        }

        private bool RemoveFromCell(LogicGameObject gameObject, int cell)
        {
            if (cell < 0 || cell >= this.m_cellCounts.Length)
            {
                return false;
            }

            int start = this.m_cellStarts[cell];
            int last = start + this.m_cellCounts[cell] - 1;

            for (int i = start; i <= last; i++)
            {
                if (this.m_gameObjects[i] == gameObject)
                {
                    this.m_gameObjects[i] = this.m_gameObjects[last];
                    this.m_gameObjects[last] = null;
                    this.m_cellCounts[cell] -= 1;

                    return true;
                }
            }

            return false;
        }
    }
}
