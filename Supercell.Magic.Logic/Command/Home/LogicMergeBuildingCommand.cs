namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Two buildings become one.</summary>
    public sealed class LogicMergeBuildingCommand : LogicCommand
    {
        private int m_x;
        private int m_gameObjectId1;
        private int m_gameObjectId2;
        private LogicBuildingData m_buildingData;
        private int m_y;
        private int m_stage;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_x = stream.ReadVInt();
            this.m_gameObjectId1 = stream.ReadVInt();
            this.m_gameObjectId2 = stream.ReadVInt();
            this.m_buildingData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING) as LogicBuildingData;
            this.m_y = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_gameObjectId1);
            encoder.WriteVInt(this.m_gameObjectId2);
            ByteStreamHelper.WriteDataReference(encoder, this.m_buildingData);
            encoder.WriteVInt(this.m_y);
            encoder.WriteVInt(this.m_stage);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MERGE_BUILDING;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicMergeBuildingCommand::execute (0x100888A9C)
            if (this.m_gameObjectId1 == this.m_gameObjectId2)
            {
                return -20;
            }

            if (this.m_buildingData == null || level.IsBuildingCapReached(this.m_buildingData, true))
            {
                return -27;
            }

            LogicMergeRequirement mergeRequirement = this.m_buildingData.GetMergeRequirements(0);

            if (mergeRequirement == null)
            {
                return -28;
            }

            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicGameObject gameObject1 = gameObjectManager.GetGameObjectByID(this.m_gameObjectId1);
            LogicGameObject gameObject2 = gameObjectManager.GetGameObjectByID(this.m_gameObjectId2);

            if (!level.IsValidPlaceForBuildingWithIgnoreList(this.m_x, this.m_y, this.m_stage, this.m_buildingData.GetWidth(), this.m_buildingData.GetHeight(),
                                                              new[] { gameObject1, gameObject2 }, 2))
            {
                return -26;
            }

            if (mergeRequirement.Buildings.Size() != 2 || mergeRequirement.BuildingLevels.Size() != 2)
            {
                return -21;
            }

            int result1 = LogicMergeBuildingCommand.IsBuildingMergeable(gameObject1, this.m_buildingData, level);

            if (result1 < 0)
            {
                return result1;
            }

            int result2 = LogicMergeBuildingCommand.IsBuildingMergeable(gameObject2, this.m_buildingData, level);

            if (result2 < 0)
            {
                return result2;
            }

            bool sameBuildings = mergeRequirement.Buildings[0] == mergeRequirement.Buildings[1] && mergeRequirement.BuildingLevels[0] == mergeRequirement.BuildingLevels[1] &&
                                 mergeRequirement.GearUpLevels[0] == mergeRequirement.GearUpLevels[1];

            if (!sameBuildings && result1 + result2 != 3)
            {
                return -22;
            }

            LogicResourceData buildResource = level.GetCalendar().GetBuildingResource(this.m_buildingData, 0);
            int buildCost = level.GetCalendar().GetBuildingCost(this.m_buildingData, 0);
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (!playerAvatar.HasEnoughResources(buildResource, buildCost, true, this, false))
            {
                return -24;
            }

            if ((this.m_buildingData.GetConstructionTime(0, level, 0) > 0 || LogicDataTables.GetGlobals().WorkerForZeroBuilTime()) && !level.HasFreeWorkers(this, -1))
            {
                return -25;
            }

            playerAvatar.CommodityCountChangeHelper(0, buildResource, -buildCost);

            LogicBuilding building = (LogicBuilding) LogicGameObjectFactory.CreateGameObject(this.m_buildingData, level, level.GetVillageType(), this.m_stage);

            building.SetInitialPosition(this.m_x << 9, this.m_y << 9);
            building.SetMergeParameters(this.m_gameObjectId1, this.m_gameObjectId2);
            gameObjectManager.AddGameObject(building, -1);
            building.StartMerging(true);

            building.GetListener()?.RefreshState();
            gameObject1.GetListener()?.RefreshState();
            gameObject2.GetListener()?.RefreshState();

            level.GetGameListener().SetSelectedGO(building);
            level.GetGameListener().MapChanged();
            level.GetGameListener().BuildingUpgradeStarted(building);
            return 0;
        }

        /// <returns>1 or 2: the part of the merged building that this one can be</returns>
        public static int IsBuildingMergeable(LogicGameObject gameObject, LogicBuildingData mergedBuildingData, LogicLevel level)
        {
            // v17.360.13 LogicMergeBuildingCommand::isBuildingMergeable (0x1008888A8)
            if (gameObject == null)
            {
                return -31;
            }

            if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -32;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (!building.GetBuildingData().IsEnabledInVillageType(level.GetVillageType()))
            {
                return -34;
            }

            if (building.IsConstructingAnything())
            {
                return -35;
            }

            if (building.IsCapitalObject())
            {
                return -36;
            }

            LogicMergeRequirement mergeRequirement = mergedBuildingData.GetMergeRequirements(0);

            for (int i = 0; i < 2; i++)
            {
                if (building.GetData() == mergeRequirement.Buildings[i] && building.GetUpgradeLevel() == mergeRequirement.BuildingLevels[i] &&
                    building.GetGearLevel() == mergeRequirement.GearUpLevels[i])
                {
                    return i + 1;
                }
            }

            return -38;
        }

        public LogicBuildingData GetBuildingData()
        {
            return this.m_buildingData;
        }
    }
}
