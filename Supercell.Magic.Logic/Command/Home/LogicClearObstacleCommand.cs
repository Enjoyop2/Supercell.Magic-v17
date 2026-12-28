namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicClearObstacleCommand : LogicCommand
    {
        private int m_gameObjectId;

        public LogicClearObstacleCommand()
        {
            // LogicClearObstacleCommand.
        }

        public LogicClearObstacleCommand(int gameObjectId)
        {
            this.m_gameObjectId = gameObjectId;
        }

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicClearObstacleCommand::decode (0x100860274)
            base.Decode(stream);
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLEAR_OBSTACLE;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicClearObstacleCommand::execute. Clearing takes no builder.
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE)
            {
                return -2;
            }

            LogicObstacle obstacle = (LogicObstacle) gameObject;
            LogicObstacleData obstacleData = obstacle.GetObstacleData();

            if (obstacleData.GetVillageType() != level.GetVillageType())
            {
                return -32;
            }

            if (!obstacle.CanStartClearing())
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (obstacle.GetVillageType() == 1 && obstacleData.GetClearCost() > 0 &&
                playerAvatar.GetVillage2TownHallLevel() < LogicDataTables.GetGlobals().GetMinVillage2TownHallLevelForDestructObstacle())
            {
                return 0;
            }

            LogicResourceData clearResourceData = obstacleData.GetClearResourceData();
            int clearCost = obstacleData.GetClearCost();

            if (!playerAvatar.HasEnoughResources(clearResourceData, clearCost, true, this, false))
            {
                return -3;
            }

            playerAvatar.CommodityCountChangeHelper(0, clearResourceData, -clearCost);
            obstacle.StartClearing();

            if (obstacle.IsTombstone() && obstacle.GetTombGroup() != 2)
            {
                int tombGroup = obstacle.GetTombGroup();
                LogicArrayList<LogicGameObject> gameObjects = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.OBSTACLE);

                for (int i = 0; i < gameObjects.Size(); i++)
                {
                    LogicObstacle tombstone = (LogicObstacle) gameObjects[i];

                    if (tombstone.IsTombstone() && tombstone.GetTombGroup() == tombGroup)
                    {
                        tombstone.StartClearing();
                    }
                }
            }

            return 0;
        }

        public int GetGameObjectId()
        {
            return this.m_gameObjectId;
        }
    }
}