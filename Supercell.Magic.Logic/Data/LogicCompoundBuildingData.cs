namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicCompoundBuildingData (capital_ruins): the ruin of one or more capital objects.</summary>
    public class LogicCompoundBuildingData : LogicGameObjectData
    {
        private int m_width;
        private int m_height;
        private int m_requiredHallLevel;
        private LogicResourceData m_repairResource;
        private int m_repairCost;
        private int[] m_value168; // For each tile the index of the object on it, -1 without one.
        private byte[] m_value216; // For each tile the quarters that block the way (bits 0-3), 16 when none does.
        private readonly LogicArrayList<LogicCompoundBuildingObject> m_objects = new LogicArrayList<LogicCompoundBuildingObject>();

        public LogicCompoundBuildingData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicCompoundBuildingData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_repairResource = LogicDataTables.GetResourceByName(this.GetValue("RepairResource", 0), this);
            this.m_repairCost = LogicMath.Max(this.GetIntegerValue("RepairCost", 0), 1);
            this.m_requiredHallLevel = LogicMath.Max(this.GetIntegerValue("RequiredHallLevel", 0), 1) - 1;
        }

        public override void CreateReferences2()
        {
            base.CreateReferences2();

            this.AddObjects(LogicDataType.CAPITAL_BUILDING, "CapitalBuilding", "BuildingLevel", "BuildingX", "BuildingY");
            this.AddObjects(LogicDataType.CAPITAL_TRAP, "CapitalTrap", "TrapLevel", "TrapX", "TrapY");
            this.AddObjects(LogicDataType.CAPITAL_DECO, "CapitalDeco", null, "DecoX", "DecoY");

            // The first object starts at the first tile, or at the second one when a wall goes around all of them.
            LogicGameObjectData wallData = (LogicGameObjectData) LogicDataTables.GetTable(LogicDataType.CAPITAL_BUILDING).GetDataByName(this.GetValue("SurroundWithWalls", 0), this);
            int border = wallData != null ? 1 : 0;
            int minX = 99999;
            int minY = 99999;

            for (int i = 0; i < this.m_objects.Size(); i++)
            {
                minX = LogicMath.Min(minX, this.m_objects[i].GetX());
                minY = LogicMath.Min(minY, this.m_objects[i].GetY());
            }

            for (int i = 0; i < this.m_objects.Size(); i++)
            {
                LogicCompoundBuildingObject compoundObject = this.m_objects[i];

                compoundObject.Move(border - minX, border - minY);
                this.m_width = LogicMath.Max(this.m_width, compoundObject.GetX() + compoundObject.GetWidth());
                this.m_height = LogicMath.Max(this.m_height, compoundObject.GetY() + compoundObject.GetHeight());
            }

            if (wallData != null)
            {
                this.SurroundWithWalls(wallData);
            }

            this.SortObjects();
            this.FillTiles();
            this.m_villageType = this.m_objects[0].GetData().GetVillageType();
        }

        private void AddObjects(LogicDataType type, string nameColumn, string levelColumn, string xColumn, string yColumn)
        {
            LogicDataTable table = LogicDataTables.GetTable(type);

            for (int i = 0, count = this.GetArraySize(nameColumn); i < count; i++)
            {
                LogicGameObjectData data = (LogicGameObjectData) table.GetDataByName(this.GetValue(nameColumn, i), this);

                if (data != null)
                {
                    int level = levelColumn != null ? this.GetIntegerValue(levelColumn, i) - 1 : 0;
                    this.m_objects.Add(new LogicCompoundBuildingObject(data, level, this.GetIntegerValue(xColumn, i), this.GetIntegerValue(yColumn, i)));
                }
            }
        }

        private void SurroundWithWalls(LogicGameObjectData wallData)
        {
            int level = this.GetIntegerValue("WallLevel", 0) - 1;

            for (int x = 0; x <= this.m_width; x++)
            {
                this.m_objects.Add(new LogicCompoundBuildingObject(wallData, level, x, 0));
                this.m_objects.Add(new LogicCompoundBuildingObject(wallData, level, x, this.m_height));
            }

            for (int y = 1; y < this.m_height; y++)
            {
                this.m_objects.Add(new LogicCompoundBuildingObject(wallData, level, 0, y));
                this.m_objects.Add(new LogicCompoundBuildingObject(wallData, level, this.m_width, y));
            }

            this.m_width += 1;
            this.m_height += 1;
        }

        /// <summary>From the top corner of the ruin to the bottom one, which is the order in which a repair creates them.</summary>
        private void SortObjects()
        {
            for (int i = 0; i < this.m_objects.Size(); i++)
            {
                for (int j = i + 1; j < this.m_objects.Size(); j++)
                {
                    LogicCompoundBuildingObject first = this.m_objects[i];
                    LogicCompoundBuildingObject second = this.m_objects[j];

                    if (second.GetX() + second.GetY() < first.GetX() + first.GetY())
                    {
                        this.m_objects[i] = second;
                        this.m_objects[j] = first;
                    }
                }
            }
        }

        /// <summary>As the objects would block the way if they stood there themselves. The walls of a ruin block nothing.</summary>
        private void FillTiles()
        {
            this.m_value168 = new int[this.m_width * this.m_height];
            this.m_value216 = new byte[this.m_width * this.m_height];

            for (int i = 0; i < this.m_value168.Length; i++)
            {
                this.m_value168[i] = -1;
                this.m_value216[i] = 16;
            }

            for (int i = 0; i < this.m_objects.Size(); i++)
            {
                LogicCompoundBuildingObject compoundObject = this.m_objects[i];
                int edge = LogicCompoundBuildingData.GetPassableSubtilesAtEdge(compoundObject.GetData());

                for (int y = 0; y < compoundObject.GetHeight(); y++)
                {
                    for (int x = 0; x < compoundObject.GetWidth(); x++)
                    {
                        int tileIndex = compoundObject.GetX() + x + this.m_width * (compoundObject.GetY() + y);

                        this.m_value168[tileIndex] = i;

                        for (int j = 0; j < 4 && edge >= 1; j++)
                        {
                            int subTileX = 2 * x + (j & 1);
                            int subTileY = 2 * y + (j >> 1);

                            if (subTileX >= edge && subTileX < 2 * compoundObject.GetWidth() - edge && subTileY >= edge && subTileY < 2 * compoundObject.GetHeight() - edge)
                            {
                                this.m_value216[tileIndex] = (byte) (this.m_value216[tileIndex] & ~16 | 1 << j);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>0 for an object that blocks nothing.</summary>
        private static int GetPassableSubtilesAtEdge(LogicGameObjectData data)
        {
            switch (data.GetDataType())
            {
                case LogicDataType.CAPITAL_BUILDING:
                    return LogicMath.Max(1, ((LogicBuildingData) data).GetWidth() - ((LogicBuildingData) data).GetBuildingW());
                case LogicDataType.CAPITAL_DECO:
                    return ((LogicDecoData) data).IsPassable() ? 0 : ((LogicDecoData) data).GetPassableSubtilesAtEdge();
                default:
                    return 0;
            }
        }

        /// <summary>v17.360.13 LogicCompoundBuildingData::getObject (0x100A0F0E8): the object on a tile of the ruin.</summary>
        public LogicCompoundBuildingObject GetObject(int x, int y)
        {
            if (x < 0 || y < 0 || x >= this.m_width || y >= this.m_height)
            {
                return null;
            }

            int index = this.m_value168[x + this.m_width * y];

            return index < 0 ? null : this.m_objects[index];
        }

        public byte GetValue216(int x, int y)
        {
            return this.m_value216[x + this.m_width * y];
        }

        public LogicArrayList<LogicCompoundBuildingObject> GetObjects()
        {
            return this.m_objects;
        }

        public LogicResourceData GetRepairResource()
        {
            return this.m_repairResource;
        }

        /// <summary>What the clan pays for the repair, in capital resources.</summary>
        public int GetRepairCost()
        {
            return this.m_repairCost;
        }

        /// <summary>The level of the capital hall that a repair needs.</summary>
        public int GetRequiredHallLevel()
        {
            return this.m_requiredHallLevel;
        }

        public int GetWidth()
        {
            return this.m_width;
        }

        public int GetHeight()
        {
            return this.m_height;
        }

        public override bool IsCapitalObject()
        {
            return true;
        }
    }
}
