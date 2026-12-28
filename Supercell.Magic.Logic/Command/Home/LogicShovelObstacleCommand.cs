namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    /// <summary>Uses a shovel. The player can move the obstacle from now on.</summary>
    public sealed class LogicShovelObstacleCommand : LogicCommand
    {
        private int m_layoutId;
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_layoutId = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_layoutId);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SHOVEL_OBSTACLE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicShovelObstacleCommand::execute (0x10090C424)
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -1;
            }

            if (gameObject.IsCapitalObject())
            {
                return -2;
            }

            if (gameObject.GetGameObjectType() != LogicGameObjectType.OBSTACLE)
            {
                return -3;
            }

            LogicObstacle obstacle = (LogicObstacle) gameObject;

            if (obstacle.IsShoveled())
            {
                return -4;
            }

            LogicObstacleData obstacleData = obstacle.GetObstacleData();

            if (obstacleData.IsTallGrass() || obstacleData.IsLegacyLootCart() || obstacleData.IsTombstone())
            {
                return -5;
            }

            if (LogicShovelObstacleCommand.HasTooManyShoveledObstacles(level))
            {
                return -6;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicBoosterData boosterData = LogicDataTables.GetMoveObstacleBoosterData();

            if (!playerAvatar.HasEnoughBoosters(boosterData, 1, true, level))
            {
                return -11;
            }

            playerAvatar.CommodityCountChangeHelper(0, boosterData, -1);
            playerAvatar.GetChangeListener().Slot864(boosterData, 10, obstacleData.GetGlobalID(), 0, 1, playerAvatar.GetBoosterCount(boosterData), level.GetVillageType());
            obstacle.SetShoveled();

            for (int i = 0; i < 4; i++)
            {
                // The two war layouts have no obstacles.
                if (i != 1)
                {
                    int tileX = obstacle.GetTileX();
                    int tileY = obstacle.GetTileY();

                    obstacle.SetPositionLayoutXY(tileX, tileY, level.GetCurrentStage(), i, false);
                    obstacle.SetPositionLayoutXY(this.m_layoutId == i ? tileX : -1, this.m_layoutId == i ? tileY : -1, level.GetCurrentStage(), i, true);
                }
            }

            return 0;
        }

        public static bool HasTooManyShoveledObstacles(LogicLevel level)
        {
            // v17.360.13 LogicShovelObstacleCommand::hasTooManyShoveledObstacles (0x10090C77C)
            LogicArrayList<LogicGameObject> obstacles = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.OBSTACLE);
            int count = 0;

            for (int i = 0; i < obstacles.Size(); i++)
            {
                if (((LogicObstacle) obstacles[i]).IsShoveled())
                {
                    count += 1;
                }
            }

            return count >= LogicDataTables.GetGlobals().GetShoveledObstacleMaxCount();
        }
    }
}
