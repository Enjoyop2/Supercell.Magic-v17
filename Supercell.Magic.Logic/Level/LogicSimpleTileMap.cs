using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Util;

namespace Supercell.Magic.Logic.Level
{
	/// <summary>v17.360.13 LogicSimpleTileMap: which tiles of one Builder Base stage are taken, and by how many buildings.</summary>
	public class LogicSimpleTileMap
	{
		private readonly int m_stage;
		private readonly int m_builderHallLevel;
		private readonly int m_width;
		private readonly int m_height;
		private readonly int m_borderSize;

		private readonly LogicBBStageData m_stageData;
		private readonly LogicGameObject[] m_gameObjects;
		private readonly int[] m_buildingCounts;

		private int i_defenseCount;
		private int i_wallCount;
		private int i_trapCount;

		public LogicSimpleTileMap(int stage, int builderHallLevel, int width, int height, int borderSize)
		{
			m_stage = stage;
			m_builderHallLevel = builderHallLevel;
			m_width = width;
			m_height = height;
			m_borderSize = borderSize;
			m_stageData = LogicDataTables.GetBuilderBaseStageData(stage);
			m_gameObjects = new LogicGameObject[width * height];
			m_buildingCounts = new int[LogicDataTables.GetTable(LogicDataType.BUILDING).GetItemCount()];
		}

		/// <summary>Takes the tiles for the object. Returns false when one of them is taken already or the stage has enough of its kind.</summary>
		public bool AddGameObject(LogicGameObject gameObject, int tileX, int tileY)
		{
			if (ExceedsBuildingLimits(gameObject))
			{
				return false;
			}

			LogicGameObjectType type = gameObject.GetGameObjectType();

			int border = type == LogicGameObjectType.BUILDING || type == LogicGameObjectType.TRAP ? m_borderSize : 0;
			int width = gameObject.GetWidthInTiles();
			int height = gameObject.GetHeightInTiles();

			if (tileX < border || tileY < border || tileX + width > m_width - border || tileY + height > m_height - border)
			{
				return false;
			}

			for (int y = tileY; y < tileY + height; y++)
			{
				for (int x = tileX; x < tileX + width; x++)
				{
					if (m_gameObjects[x + m_width * y] != null)
					{
						return false;
					}
				}
			}

			for (int y = tileY; y < tileY + height; y++)
			{
				for (int x = tileX; x < tileX + width; x++)
				{
					m_gameObjects[x + m_width * y] = gameObject;
				}
			}

			if (type == LogicGameObjectType.TRAP)
			{
				i_trapCount += 1;
			}
			else if (type == LogicGameObjectType.BUILDING)
			{
				LogicBuildingData buildingData = ((LogicBuilding)gameObject).GetBuildingData();

				if (buildingData.IsDefenseForBuildingLimits())
				{
					i_defenseCount += 1;
				}
				else if (buildingData.IsWall())
				{
					i_wallCount += 1;
				}
				else
				{
					m_buildingCounts[buildingData.GetInstanceID()] += 1;
				}
			}

			return true;
		}

		public bool ExceedsBuildingLimits(LogicGameObject gameObject)
		{
			if (LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(m_builderHallLevel) == 0)
			{
				return false;
			}

			LogicGameObjectData data = gameObject.GetData();

			if (data.GetStage() != -1 && data.GetStage() != m_stage)
			{
				return true;
			}

			int maxCount = m_stageData.GetMaxBuildingCount(data, m_builderHallLevel);

			switch (gameObject.GetGameObjectType())
			{
				case LogicGameObjectType.TRAP:
					return i_trapCount >= maxCount;
				case LogicGameObjectType.BUILDING:
					LogicBuildingData buildingData = (LogicBuildingData)data;

					if (buildingData.IsDefenseForBuildingLimits())
					{
						return i_defenseCount >= maxCount;
					}

					if (buildingData.IsWall())
					{
						return i_wallCount >= maxCount;
					}

					// Buildings that the stage does not limit have a count of 0.
					return maxCount > 0 && m_buildingCounts[buildingData.GetInstanceID()] >= maxCount;
				default:
					return false;
			}
		}

		public void Clear()
		{
			i_defenseCount = 0;
			i_wallCount = 0;
			i_trapCount = 0;

			for (int i = 0; i < m_buildingCounts.Length; i++)
			{
				m_buildingCounts[i] = 0;
			}

			for (int i = 0; i < m_gameObjects.Length; i++)
			{
				m_gameObjects[i] = null;
			}
		}
	}
}