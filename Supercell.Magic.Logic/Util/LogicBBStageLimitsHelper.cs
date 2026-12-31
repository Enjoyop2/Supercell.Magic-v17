namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;

    public class LogicBBStageLimitsHelper
    {
        private readonly LogicBBStageData m_stageData;
        private readonly int m_builderHallLevel;
        private readonly int m_stage;
        private readonly int[] m_remainingBuildings;

        private int m_remainingTraps;
        private int m_remainingDefenses;

        public LogicBBStageLimitsHelper(LogicBBStageData stageData, int builderHallLevel)
        {
            this.m_stageData = stageData;
            this.m_builderHallLevel = builderHallLevel;
            this.m_stage = stageData.GetInstanceID();
            this.m_remainingBuildings = new int[LogicDataTables.GetTable(LogicDataType.BUILDING).GetItemCount()];
            this.Reset();
        }

        public void Reset()
        {
            this.m_remainingTraps = this.m_stageData.GetMaxTrapCount(this.m_builderHallLevel);
            this.m_remainingDefenses = this.m_stageData.GetMaxDefenseCount(this.m_builderHallLevel);

            for (int i = 0; i < this.m_stageData.GetBuildings().Size(); i++)
            {
                LogicBuildingData buildingData = this.m_stageData.GetBuildings()[i];
                this.m_remainingBuildings[buildingData.GetInstanceID()] = this.m_stageData.GetMaxBuildingCount(buildingData, this.m_builderHallLevel);
            }
        }

        public bool CanAddBuilding(LogicGameObjectData data)
        {
            if (data.GetStage() != -1)
            {
                return data.GetStage() == this.m_stage;
            }

            switch (data.GetDataType())
            {
                case LogicDataType.BUILDING: return this.GetRemainingBuildingCount(data) > 0;
                case LogicDataType.TRAP: return this.m_remainingTraps > 0;
                default: return true;
            }
        }

        public bool AddBuilding(LogicGameObjectData data)
        {
            if (!this.CanAddBuilding(data))
            {
                return false;
            }

            this.ChangeRemainingCount(data, -1);
            return true;
        }

        public void RemoveBuilding(LogicGameObjectData data)
        {
            this.ChangeRemainingCount(data, 1);
        }

        private void ChangeRemainingCount(LogicGameObjectData data, int count)
        {
            if (data.GetStage() == this.m_stage)
            {
                return;
            }

            if (data.GetDataType() == LogicDataType.TRAP)
            {
                this.m_remainingTraps += count;
            }
            else if (data is LogicBuildingData buildingData)
            {
                if (buildingData.IsDefenseForBuildingLimits())
                {
                    this.m_remainingDefenses += count;
                }
                else
                {
                    this.m_remainingBuildings[data.GetInstanceID()] += count;
                }
            }
        }

        public int GetRemainingBuildingCount(LogicGameObjectData data)
        {
            if (data.GetStage() == this.m_stage)
                return 1;
            if (data is LogicBuildingData building)
                return building.IsDefenseForBuildingLimits() ? this.m_remainingDefenses : this.m_remainingBuildings[data.GetInstanceID()];
            return data.GetDataType() == LogicDataType.TRAP ? this.m_remainingTraps : 0;
        }
    }
}
