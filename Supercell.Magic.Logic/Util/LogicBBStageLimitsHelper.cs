using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Util
{
	/// <summary>v17.360.13 LogicBBStageLimitsHelper: counts down what still fits on one Builder Base stage.</summary>
	public class LogicBBStageLimitsHelper
	{
		private int
			i_remainingTraps,
			i_remainingDefenses;
		private readonly int
			m_builderHallLevel,
			m_stage;

		private readonly int[] m_remainingBuildings;

		private readonly LogicBBStageData m_stageData;

		public LogicBBStageLimitsHelper(LogicBBStageData stageData, int builderHallLevel)
		{
			m_stageData = stageData;
			m_builderHallLevel = builderHallLevel;
			m_stage = stageData.GetInstanceID();
			m_remainingBuildings = new int[LogicDataTables.GetTable(LogicDataType.BUILDING).GetItemCount()];
			Reset();
		}

		public void Reset()
		{
			i_remainingTraps = m_stageData.GetMaxTrapCount(m_builderHallLevel);
			i_remainingDefenses = m_stageData.GetMaxDefenseCount(m_builderHallLevel);

			for (int i = 0; i < m_stageData.GetBuildings().Size(); i++)
			{
				LogicBuildingData buildingData = m_stageData.GetBuildings()[i];
				m_remainingBuildings[buildingData.GetInstanceID()] = m_stageData.GetMaxBuildingCount(buildingData, m_builderHallLevel);
			}
		}

		public bool CanAddBuilding(LogicGameObjectData data)
		{
			if (data.GetStage() != -1)
			{
				return data.GetStage() == m_stage;
			}

			switch (data.GetDataType())
			{
				case LogicDataType.BUILDING:
					return GetRemainingBuildingCount((LogicBuildingData)data) > 0;
				case LogicDataType.TRAP:
					return i_remainingTraps > 0;
				default:
					return true;
			}
		}

		public bool AddBuilding(LogicGameObjectData data)
		{
			if (!CanAddBuilding(data))
			{
				return false;
			}

			ChangeRemainingCount(data, -1);
			return true;
		}

		public void RemoveBuilding(LogicGameObjectData data)
		{
			ChangeRemainingCount(data, 1);
		}

		private void ChangeRemainingCount(LogicGameObjectData data, int count)
		{
			if (data.GetStage() == m_stage)
			{
				return;
			}

			if (data.GetDataType() == LogicDataType.TRAP)
			{
				i_remainingTraps += count;
			}
			else if (data is LogicBuildingData buildingData)
			{
				if (buildingData.IsDefenseForBuildingLimits())
				{
					i_remainingDefenses += count;
				}
				else
				{
					m_remainingBuildings[data.GetInstanceID()] += count;
				}
			}
		}

		private int GetRemainingBuildingCount(LogicBuildingData data) =>
			data.IsDefenseForBuildingLimits() ? i_remainingDefenses : m_remainingBuildings[data.GetInstanceID()];
	}
}