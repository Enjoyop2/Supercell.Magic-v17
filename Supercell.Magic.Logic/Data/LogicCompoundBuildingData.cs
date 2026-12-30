using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicCompoundBuildingData (capital_ruins): the ruin of one or more capital objects.</summary>
	public class LogicCompoundBuildingData : LogicGameObjectData
	{
		private int i_width;
		private int i_height;
		private int i_requiredHallLevel;
		private LogicResourceData m_repairResource;
		private int i_repairCost;
		private int[] ai_value168; // For each tile the index of the object on it, -1 without one.
		private byte[] m_value216; // For each tile the quarters that block the way (bits 0-3), 16 when none does.
		private readonly LogicArrayList<LogicCompoundBuildingObject> m_objects = new LogicArrayList<LogicCompoundBuildingObject>();

		public LogicCompoundBuildingData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCompoundBuildingData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_repairResource = LogicDataTables.GetResourceByName(GetValue("RepairResource", 0), this);
			i_repairCost = LogicMath.Max(GetIntegerValue("RepairCost", 0), 1);
			i_requiredHallLevel = LogicMath.Max(GetIntegerValue("RequiredHallLevel", 0), 1) - 1;
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();

			AddObjects(LogicDataType.CAPITAL_BUILDING, "CapitalBuilding", "BuildingLevel", "BuildingX", "BuildingY");
			AddObjects(LogicDataType.CAPITAL_TRAP, "CapitalTrap", "TrapLevel", "TrapX", "TrapY");
			AddObjects(LogicDataType.CAPITAL_DECO, "CapitalDeco", null, "DecoX", "DecoY");

			// The first object starts at the first tile, or at the second one when a wall goes around all of them.
			LogicGameObjectData wallData = (LogicGameObjectData)LogicDataTables.GetTable(LogicDataType.CAPITAL_BUILDING).GetDataByName(GetValue("SurroundWithWalls", 0), this);
			int border = wallData != null ? 1 : 0;
			int minX = 99999;
			int minY = 99999;

			for (int i = 0; i < m_objects.Size(); i++)
			{
				minX = LogicMath.Min(minX, m_objects[i].GetX());
				minY = LogicMath.Min(minY, m_objects[i].GetY());
			}

			for (int i = 0; i < m_objects.Size(); i++)
			{
				LogicCompoundBuildingObject compoundObject = m_objects[i];

				compoundObject.Move(border - minX, border - minY);
				i_width = LogicMath.Max(i_width, compoundObject.GetX() + compoundObject.GetWidth());
				i_height = LogicMath.Max(i_height, compoundObject.GetY() + compoundObject.GetHeight());
			}

			if (wallData != null)
			{
				SurroundWithWalls(wallData);
			}

			SortObjects();
			FillTiles();
			m_villageType = m_objects[0].GetData().GetVillageType();
		}

		private void AddObjects(LogicDataType type, string nameColumn, string levelColumn, string xColumn, string yColumn)
		{
			LogicDataTable table = LogicDataTables.GetTable(type);

			for (int i = 0, count = GetArraySize(nameColumn); i < count; i++)
			{
				LogicGameObjectData data = (LogicGameObjectData)table.GetDataByName(GetValue(nameColumn, i), this);

				if (data != null)
				{
					int level = levelColumn != null ? GetIntegerValue(levelColumn, i) - 1 : 0;
					m_objects.Add(new LogicCompoundBuildingObject(data, level, GetIntegerValue(xColumn, i), GetIntegerValue(yColumn, i)));
				}
			}
		}

		private void SurroundWithWalls(LogicGameObjectData wallData)
		{
			int level = GetIntegerValue("WallLevel", 0) - 1;

			for (int x = 0; x <= i_width; x++)
			{
				m_objects.Add(new LogicCompoundBuildingObject(wallData, level, x, 0));
				m_objects.Add(new LogicCompoundBuildingObject(wallData, level, x, i_height));
			}

			for (int y = 1; y < i_height; y++)
			{
				m_objects.Add(new LogicCompoundBuildingObject(wallData, level, 0, y));
				m_objects.Add(new LogicCompoundBuildingObject(wallData, level, i_width, y));
			}

			i_width += 1;
			i_height += 1;
		}

		/// <summary>From the top corner of the ruin to the bottom one, which is the order in which a repair creates them.</summary>
		private void SortObjects()
		{
			for (int i = 0; i < m_objects.Size(); i++)
			{
				for (int j = i + 1; j < m_objects.Size(); j++)
				{
					LogicCompoundBuildingObject first = m_objects[i];
					LogicCompoundBuildingObject second = m_objects[j];

					if (second.GetX() + second.GetY() < first.GetX() + first.GetY())
					{
						m_objects[i] = second;
						m_objects[j] = first;
					}
				}
			}
		}

		/// <summary>As the objects would block the way if they stood there themselves. The walls of a ruin block nothing.</summary>
		private void FillTiles()
		{
			ai_value168 = new int[i_width * i_height];
			m_value216 = new byte[i_width * i_height];

			for (int i = 0; i < ai_value168.Length; i++)
			{
				ai_value168[i] = -1;
				m_value216[i] = 16;
			}

			for (int i = 0; i < m_objects.Size(); i++)
			{
				LogicCompoundBuildingObject compoundObject = m_objects[i];
				int edge = LogicCompoundBuildingData.GetPassableSubtilesAtEdge(compoundObject.GetData());

				for (int y = 0; y < compoundObject.GetHeight(); y++)
				{
					for (int x = 0; x < compoundObject.GetWidth(); x++)
					{
						int tileIndex = compoundObject.GetX() + x + i_width * (compoundObject.GetY() + y);

						ai_value168[tileIndex] = i;

						for (int j = 0; j < 4 && edge >= 1; j++)
						{
							int subTileX = 2 * x + (j & 1);
							int subTileY = 2 * y + (j >> 1);

							if (subTileX >= edge && subTileX < 2 * compoundObject.GetWidth() - edge && subTileY >= edge && subTileY < 2 * compoundObject.GetHeight() - edge)
							{
								m_value216[tileIndex] = (byte)(m_value216[tileIndex] & ~16 | 1 << j);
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
					return LogicMath.Max(1, ((LogicBuildingData)data).GetWidth() - ((LogicBuildingData)data).GetBuildingW());
				case LogicDataType.CAPITAL_DECO:
					return ((LogicDecoData)data).IsPassable() ? 0 : ((LogicDecoData)data).GetPassableSubtilesAtEdge();
				default:
					return 0;
			}
		}

		/// <summary>v17.360.13 LogicCompoundBuildingData::getObject (0x100A0F0E8): the object on a tile of the ruin.</summary>
		public LogicCompoundBuildingObject GetObject(int x, int y)
		{
			if (x < 0 || y < 0 || x >= i_width || y >= i_height)
			{
				return null;
			}

			int index = ai_value168[x + i_width * y];

			return index < 0 ? null : m_objects[index];
		}

		public byte GetValue216(int x, int y)
		{
			return m_value216[x + i_width * y];
		}

		public LogicArrayList<LogicCompoundBuildingObject> GetObjects()
		{
			return m_objects;
		}

		public LogicResourceData GetRepairResource()
		{
			return m_repairResource;
		}

		/// <summary>What the clan pays for the repair, in capital resources.</summary>
		public int GetRepairCost()
		{
			return i_repairCost;
		}

		/// <summary>The level of the capital hall that a repair needs.</summary>
		public int GetRequiredHallLevel()
		{
			return i_requiredHallLevel;
		}

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}

		public override bool IsCapitalObject()
		{
			return true;
		}
	}
}