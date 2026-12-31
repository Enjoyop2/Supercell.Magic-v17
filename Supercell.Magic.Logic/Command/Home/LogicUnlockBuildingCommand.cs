namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUnlockBuildingCommand : LogicCommand
    {
        private int m_gameObjectId;

        public LogicUnlockBuildingCommand()
        {
            // LogicUnlockBuildingCommand.
        }

        public LogicUnlockBuildingCommand(int gameObjectId)
        {
            this.m_gameObjectId = gameObjectId;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_gameObjectId = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_gameObjectId);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UNLOCK_BUILDING;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -2;
            }

            if (gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING || gameObject.IsCapitalObject())
            {
                return -1;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (!building.IsLocked() || building.GetUpgradeLevel() != 0 || !building.CanUnlock(true))
            {
                return -1;
            }

            LogicBuildingData buildingData = building.GetBuildingData();
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicResourceData buildResource = level.GetCalendar().GetBuildingResource(buildingData, 0);
            int buildCost = level.GetCalendar().GetBuildingCost(buildingData, 0);

            if (!playerAvatar.HasEnoughResources(buildResource, buildCost, true, this, false))
            {
                return -1;
            }

            if (buildingData.GetConstructionTime(0, level, 0) != 0 && !level.HasFreeWorkers(this, -1))
            {
                return -1;
            }

            playerAvatar.CommodityCountChangeHelper(0, buildResource, -buildCost);
            building.StartConstructing(true);
            building.GetListener().RefreshState();
            level.GetActionsTracker().RefreshStatus();

            if (buildingData.IsAllianceCastle())
            {
                building.GetBunkerComponent().SetMode(1);
            }

            return 0;
        }

        public int GetGameObjectId()
        {
            return this.m_gameObjectId;
        }
    }
}