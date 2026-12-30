using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Level
{
	/// <summary>The tiles on which an attacker may put units when the village marks them itself.</summary>
	public class LogicDeployArea
	{
		private static readonly int[] NEIGHBOUR_OFFSETS_X = { -1, 1, 0, 0, -1, -1, 1, 1 };
		private static readonly int[] NEIGHBOUR_OFFSETS_Y = { 0, 0, -1, 1, -1, 1, -1, 1 };

		private readonly int[] m_value0; // per tile: 1 deployable, 2 next to a building, 3 blocked; above the low two bits the area number, or for 2 and 3 the count of buildings around
		private readonly sbyte[] m_value8; // per tile: -1 without a wall, else the count of deployable neighbours; bit 6 for a deco that blocks a single tile
		private readonly LogicLevel m_level;
		private readonly int m_width;
		private readonly int m_height;
		private int m_value32 = 1; // the next area number
		private readonly bool m_value37;
		private LogicCompoundArea m_value40;
		private bool b_value48; // only the marked tiles, whatever stands on them
		private readonly LogicArrayList<int> m_value56; // open tiles of a fill: the tile above bit 12, the area number below
		private readonly bool[] m_value72; // per tile: already in the list of open tiles

		public LogicDeployArea(LogicLevel level)
		{
			m_level = level;
			m_width = level.GetWidth() >> 9;
			m_height = level.GetHeight() >> 9;

			int tileCount = m_width * m_height;

			m_value0 = new int[tileCount];
			m_value8 = new sbyte[tileCount];
			m_value56 = new LogicArrayList<int>(tileCount);
			m_value72 = new bool[tileCount];
			m_value37 = level.GetState() == 2 || level.GetState() == 5 || level.IsCapitalScout();

			for (int i = 0; i < tileCount; i++)
			{
				m_value8[i] = -1;
			}
		}

		public void Init(LogicCompoundArea area, bool value48)
		{
			m_value40 = area;
			b_value48 = value48;
			Init();
		}

		public void Init()
		{
			if (!b_value48)
			{
				LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManagerAt(m_level.GetVillageType());

				InitBuildings(gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING));
				InitBuildings(gameObjectManager.GetGameObjects(LogicGameObjectType.HERO_FLAG));
				InitDecos(gameObjectManager.GetGameObjects(LogicGameObjectType.DECO));
				InitDecos(gameObjectManager.GetGameObjects(LogicGameObjectType.OBSTACLE));
				InitFillArea();

				return;
			}

			for (int i = 0; i < m_value0.Length; i++)
			{
				m_value0[i] = 3;
			}

			for (int i = 0; i < m_value40.Size(); i++)
			{
				LogicRect rect = m_value40[i];

				int startX = LogicMath.Max(rect.GetStartX(), 0);
				int startY = LogicMath.Max(rect.GetStartY(), 0);
				int endX = LogicMath.Min(rect.GetEndX(), m_width);
				int endY = LogicMath.Min(rect.GetEndY(), m_height);

				for (int y = startY; y < endY; y++)
				{
					for (int x = startX; x < endX; x++)
					{
						int tileIndex = x + m_width * y;
						m_value0[tileIndex] = m_value0[tileIndex] & ~3 | 1;
					}
				}
			}
		}

		private void InitBuildings(LogicArrayList<LogicGameObject> gameObjects)
		{
			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = gameObjects[i];

				if (!gameObject.ShouldDestruct() && (!m_value37 || gameObject.IsAlive()) && !gameObject.IsHidden())
				{
					AddBuilding(gameObject);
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
				int endX = LogicMath.Min(tileX - edge + gameObject.GetWidthInTiles(), m_width);
				int endY = LogicMath.Min(tileY - edge + gameObject.GetHeightInTiles(), m_height);

				for (int y = startY; y < endY; y++)
				{
					for (int x = startX; x < endX; x++)
					{
						int tileIndex = x + m_width * y;
						m_value0[tileIndex] = (m_value0[tileIndex] & 3) != 0 ? m_value0[tileIndex] | 3 : 3;
					}
				}

				if (gameObject.PassableSubtilesAtEdge() == 0 && endX == startX + 1 && endY == startY + 1)
				{
					m_value8[startX + m_width * startY] = 64;
				}
			}
		}

		public void InitFillArea()
		{
			if (m_value40 == null)
			{
				for (int i = 0; i < m_value0.Length; i++)
				{
					if (m_value0[i] == 0)
					{
						m_value0[i] = 1;
					}
				}

				return;
			}

			for (int i = 0; i < m_value40.Size(); i++)
			{
				LogicRect rect = m_value40[i];

				for (int y = LogicMath.Max(rect.GetStartY(), 0); y < LogicMath.Min(rect.GetEndY(), m_height); y++)
				{
					for (int x = LogicMath.Max(rect.GetStartX(), 0); x < LogicMath.Min(rect.GetEndX(), m_width); x++)
					{
						int tileIndex = x + m_width * y;
						int value = m_value0[tileIndex];

						if ((value & 3) == 0)
						{
							if (value <= 0)
							{
								value = 4 * m_value32++;
							}

							m_value0[tileIndex] = value | 1;
						}
					}
				}
			}

			int areaIndex = m_value32;

			for (int i = 0; i < m_value40.Size(); i++)
			{
				LogicRect rect = m_value40[i];

				for (int y = LogicMath.Max(rect.GetStartY(), 0); y < LogicMath.Min(rect.GetEndY(), m_height); y++)
				{
					for (int x = LogicMath.Max(rect.GetStartX(), 0); x < LogicMath.Min(rect.GetEndX(), m_width); x++)
					{
						FillNeighbours(x + m_width * y, x, y, areaIndex);
					}
				}
			}

			Fill();
		}

		public void Fill()
		{
			for (int i = 0; i < m_value56.Size(); i++)
			{
				int tileIndex = (m_value56[i] >> 12) & 0x7FFFF;
				int areaIndex = m_value56[i] & 0xFFF;
				int state = m_value0[tileIndex];

				if (state >= 4)
				{
					m_value0[tileIndex] = state & 0x7FFFFFFC | 1;
					FillNeighbours(tileIndex, tileIndex % m_width, tileIndex / m_width, areaIndex);
				}
				else
				{
					m_value0[tileIndex] = (4 * areaIndex) | 1;
					FillNeighbours(tileIndex, tileIndex % m_width, tileIndex / m_width, areaIndex + 1);

					if (areaIndex >= m_value32)
					{
						m_value32 = areaIndex + 1;
					}
				}
			}

			m_value56.Clear();

			for (int i = 0; i < m_value72.Length; i++)
			{
				m_value72[i] = false;
			}

			FillWalls();
		}

		public bool CanDeploy(int x, int y)
		{
			return x >= 0 && y >= 0 && m_width > x && m_height > y && (m_value0[x + m_width * y] & 3) == 1;
		}

		public void FillNeighbours(int tileIndex, int x, int y, int areaIndex)
		{
			for (int i = 0; i < LogicDeployArea.NEIGHBOUR_OFFSETS_X.Length; i++)
			{
				int offsetX = LogicDeployArea.NEIGHBOUR_OFFSETS_X[i];
				int offsetY = LogicDeployArea.NEIGHBOUR_OFFSETS_Y[i];

				if (x + offsetX >= 0 && y + offsetY >= 0 && x + offsetX < m_width && y + offsetY < m_height)
				{
					int neighbourIndex = tileIndex + offsetX + m_width * offsetY;

					if (!m_value72[neighbourIndex] && (m_value0[neighbourIndex] & 3) == 0)
					{
						m_value56.Add(((neighbourIndex & 0x7FFFF) << 12) | areaIndex);
						m_value72[neighbourIndex] = true;
					}
				}
			}
		}

		public void OnBuildingMadeVisible(LogicGameObject gameObject)
		{
			AddBuilding(gameObject);
		}

		public void AddBuilding(LogicGameObject gameObject)
		{
			int tileX = gameObject.GetTileX();
			int tileY = gameObject.GetTileY();

			if (gameObject.IsWall())
			{
				int tileIndex = tileX + m_width * tileY;

				m_value0[tileIndex] = (m_value0[tileIndex] & 2) != 0 ? m_value0[tileIndex] | 3 : 3;
				m_value8[tileIndex] = 0;

				return;
			}

			int margin = ((LogicBuildingData)gameObject.GetData()).IsHidden() ? 0 : LogicDataTables.GetGlobals().GetCapitalBuildingNoDeployMargin();
			int buildingEndX = tileX + gameObject.GetWidthInTiles();
			int buildingEndY = tileY + gameObject.GetHeightInTiles();
			int startX = LogicMath.Max(tileX - margin, 0);
			int startY = LogicMath.Max(tileY - margin, 0);
			int endX = LogicMath.Min(buildingEndX + margin, m_width);
			int endY = LogicMath.Min(buildingEndY + margin, m_height);

			for (int y = startY; y < endY; y++)
			{
				for (int x = startX; x < endX; x++)
				{
					int tileIndex = x + m_width * y;
					int value = m_value0[tileIndex];
					int state = value & 3;

					if (x >= tileX && x < buildingEndX && y >= tileY && y < buildingEndY)
					{
						m_value0[tileIndex] = state >= 2 ? value | 3 : 3;
					}
					else if (state == 3)
					{
						m_value0[tileIndex] = (value | 3) + 4;
					}
					else
					{
						m_value0[tileIndex] = state == 2 ? (value & ~3) + 6 : 6;
					}
				}
			}
		}

		public void OnGameObjectDestroyed(LogicGameObject gameObject)
		{
			if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING || b_value48)
			{
				return;
			}

			int tileX = gameObject.GetTileX();
			int tileY = gameObject.GetTileY();

			if (gameObject.IsWall())
			{
				int tileIndex = tileX + m_width * tileY;

				m_value0[tileIndex] = m_value0[tileIndex] <= 3 ? 0 : m_value0[tileIndex] & 0x7FFFFFFC | 2;
				m_value8[tileIndex] = -1;
			}
			else
			{
				int margin = ((LogicBuildingData)gameObject.GetData()).IsHidden() ? 0 : LogicDataTables.GetGlobals().GetCapitalBuildingNoDeployMargin();
				int buildingEndX = tileX + gameObject.GetWidthInTiles();
				int buildingEndY = tileY + gameObject.GetHeightInTiles();
				int startX = LogicMath.Max(tileX - margin, 0);
				int startY = LogicMath.Max(tileY - margin, 0);
				int endX = LogicMath.Min(buildingEndX + margin, m_width);
				int endY = LogicMath.Min(buildingEndY + margin, m_height);

				for (int y = startY; y < endY; y++)
				{
					for (int x = startX; x < endX; x++)
					{
						int tileIndex = x + m_width * y;
						int value = m_value0[tileIndex];

						if (x >= tileX && x < buildingEndX && y >= tileY && y < buildingEndY)
						{
							m_value0[tileIndex] = value <= 3 ? 0 : value & 0x7FFFFFFC | 2;
						}
						else if ((value & 2) != 0)
						{
							m_value0[tileIndex] = value > 7 ? value - 4 : (value & 3) == 2 ? 0 : 3;
						}
					}
				}
			}

			int areaIndex = m_value32;

			for (int y = 0, tileIndex = 0; y < m_height; y++)
			{
				for (int x = 0; x < m_width; x++, tileIndex++)
				{
					if ((m_value0[tileIndex] & 3) == 1)
					{
						FillNeighbours(tileIndex, x, y, areaIndex);
					}
				}
			}

			Fill();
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
						int tileIndex = gameObject.GetTileX() + i + m_width * (gameObject.GetTileY() + j);
						int state = m_value0[tileIndex];

						m_value0[tileIndex] = state <= 3 ? 0 : state & 0x7FFFFFFC | 2;
						m_value8[tileIndex] = -1;
					}
				}

				int areaIndex = m_value32;

				for (int y = 0, tileIndex = 0; y < m_height; y++)
				{
					for (int x = 0; x < m_width; x++, tileIndex++)
					{
						if ((m_value0[tileIndex] & 3) == 1)
						{
							FillNeighbours(tileIndex, x, y, areaIndex);
						}
					}
				}

				Fill();
			}
		}

		public void OnMapChanged()
		{
			if (!m_value37)
			{
				for (int i = 0; i < m_value0.Length; i++)
				{
					m_value0[i] = (m_value0[i] & 3) == 1 ? m_value0[i] & ~3 : 0;
					m_value8[i] = -1;
				}

				Init();
			}
		}

		public void FillWalls()
		{
			int tileCount = m_value0.Length;

			for (int i = 0; i < tileCount; i++)
			{
				if (m_value8[i] >= 0 && (m_value0[i] & 3) != 1)
				{
					int x = i % m_width;
					int y = i / m_width;
					int value = 0;

					if (m_value8[i] >= 0x40)
					{
						value = x >= m_width - 1 || x < 1 ? 65 : 64;

						if (y < 1 || y >= m_height - 1)
						{
							value += 1;
						}
					}

					if (x >= 1 && (m_value0[i - 1] & 3) == 1)
					{
						value += 1;
					}

					if (x < m_width - 1 && (m_value0[i + 1] & 3) == 1)
					{
						value += 1;
					}

					if (y >= 1 && (m_value0[i - m_width] & 3) == 1)
					{
						value += 1;
					}

					if (y < m_height - 1 && (m_value0[i + m_width] & 3) == 1)
					{
						value += 1;
					}

					m_value8[i] = (sbyte)value;

					if ((value & 0x1F) >= 3)
					{
						m_value56.Add(i);
					}
				}
			}

			while (m_value56.Size() != 0)
			{
				int tileIndex = m_value56[m_value56.Size() - 1];

				m_value56.Remove(m_value56.Size() - 1);
				m_value0[tileIndex] = m_value0[tileIndex] & ~3 | 1;

				for (int i = 0; i < 4; i++)
				{
					int neighbourIndex = tileIndex + LogicDeployArea.NEIGHBOUR_OFFSETS_X[i] + m_width * LogicDeployArea.NEIGHBOUR_OFFSETS_Y[i];

					if (neighbourIndex >= 0 && neighbourIndex < tileCount && m_value8[neighbourIndex] >= 0)
					{
						m_value8[neighbourIndex] += 1;

						if ((m_value8[neighbourIndex] & 0x1F) == 3)
						{
							m_value56.Add(neighbourIndex);
						}
					}
				}

				m_value8[tileIndex] &= 0x43;
			}
		}
	}
}