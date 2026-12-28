namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicUpgradeMultipleBuildingsCommand : LogicCommand
    {
        private readonly LogicArrayList<int> m_gameObjectIds;

        private int m_costType;

        public LogicUpgradeMultipleBuildingsCommand()
        {
            this.m_gameObjectIds = new LogicArrayList<int>(300);
        }

        public override void Decode(ByteStream stream)
        {
            this.m_costType = stream.ReadInt();

            int count = stream.ReadInt();

            if (count > 300)
            {
                count = 300;
            }

            for (int i = 0; i < count; i++)
            {
                this.m_gameObjectIds.Add(stream.ReadInt());
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_costType);

            int count = this.m_gameObjectIds.Size();

            if (count > 300)
            {
                count = 300;
            }

            encoder.WriteInt(count);

            for (int i = 0; i < count; i++)
            {
                encoder.WriteInt(this.m_gameObjectIds[i]);
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_MULTIPLE_BUILDINGS;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpgradeMultipleBuildingsCommand::execute
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicArrayList<LogicBuilding> buildings = new LogicArrayList<LogicBuilding>();
            LogicData costData = null;

            // The client neither expects a wall twice nor checks the sum for an overflow. The server has to,
            // because a changed client could get walls for free that way.
            long cost = 0;
            int limitedUpgradeCount = 0;
            int allowUpgradesLeft = -1;

            for (int i = 0; i < this.m_gameObjectIds.Size(); i++)
            {
                LogicGameObject gameObject = gameObjectManager.GetGameObjectByID(this.m_gameObjectIds[i]);

                if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
                {
                    continue;
                }

                LogicBuilding building = (LogicBuilding) gameObject;
                LogicBuildingData buildingData = building.GetBuildingData();

                if (!building.IsWall())
                {
                    return -78;
                }

                if (!building.CanUpgrade(false) || buildings.IndexOf(building) != -1)
                {
                    continue;
                }

                int nextUpgradeLevel = building.GetUpgradeLevel() + 1;

                if (buildingData.GetAmountCanBeUpgraded(nextUpgradeLevel) != 0)
                {
                    limitedUpgradeCount += 1;

                    if (allowUpgradesLeft == -1)
                    {
                        allowUpgradesLeft = gameObjectManager.GetAvailableBuildingUpgradeCount(building);
                    }
                }

                LogicData buildingCostData;

                if (this.m_costType == 2)
                {
                    buildingCostData = buildingData.GetStartUpgradeBooster();
                    cost += buildingData.GetStartUpgradeBoosterCost(nextUpgradeLevel);
                }
                else
                {
                    buildingCostData = this.m_costType == 1 ? buildingData.GetAltBuildResource(nextUpgradeLevel) : buildingData.GetBuildResource(nextUpgradeLevel);
                    cost += buildingData.GetBuildCost(nextUpgradeLevel, level);
                }

                if (costData != null && costData != buildingCostData)
                {
                    return this.m_costType == 2 ? -4 : -3;
                }

                costData = buildingCostData;
                buildings.Add(building);
            }

            if (limitedUpgradeCount > 0 && limitedUpgradeCount > allowUpgradesLeft)
            {
                return -1;
            }

            if (costData == null || cost == 0)
            {
                return this.m_costType == 2 ? -7 : -6;
            }

            if (cost > int.MaxValue)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            bool enough = this.m_costType == 2
                ? playerAvatar.HasEnoughBoosters((LogicBoosterData) costData, (int) cost, false, level)
                : playerAvatar.HasEnoughResources((LogicResourceData) costData, (int) cost, true, this, false);

            if (!enough)
            {
                return -2;
            }

            if (!level.HasFreeWorkers(this, -1))
            {
                return -8;
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (buildings[i].CanUpgrade(false))
                {
                    buildings[i].StartUpgrading(true, false);
                }
            }

            playerAvatar.CommodityCountChangeHelper(0, costData, (int) -cost);
            return 0;
        }

        public LogicArrayList<int> GetGameObjectIds()
        {
            return this.m_gameObjectIds;
        }
    }
}