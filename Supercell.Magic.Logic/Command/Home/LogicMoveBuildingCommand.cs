namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicMoveBuildingCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private int m_stage;
        private int m_gameObjectId;

        public LogicMoveBuildingCommand()
        {
            // LogicMoveBuildingCommand.
        }

        public LogicMoveBuildingCommand(int gameObjectId, int x, int y, int stage = 0)
        {
            this.m_x = x;
            this.m_y = y;
            this.m_stage = stage;
            this.m_gameObjectId = gameObjectId;
        }

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicMoveBuildingCommand::decode (0x10088c6e4)
            base.Decode(stream);
            this.m_x = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteVInt(this.m_y);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MOVE_BUILDING;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicMoveBuildingCommand::execute
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -2;
            }

            LogicGameObjectType gameObjectType = gameObject.GetGameObjectType();

            if (gameObjectType != LogicGameObjectType.BUILDING && gameObjectType != LogicGameObjectType.TRAP && gameObjectType != LogicGameObjectType.DECO &&
                gameObjectType != LogicGameObjectType.OBSTACLE && gameObjectType != LogicGameObjectType.HERO_FLAG)
            {
                return -1;
            }

            int villageType = level.GetVillageType();

            if (gameObjectType == LogicGameObjectType.HERO_FLAG)
            {
                ((LogicHeroFlag) gameObject).SetInitialHero(false, level.GetActiveLayout(villageType));
            }

            if (gameObject.GetTileX() == this.m_x && gameObject.GetTileY() == this.m_y && gameObject.GetStage() == this.m_stage)
            {
                return -10;
            }

            LogicGameObjectData data = gameObject.GetData();

            if (!data.IsEnabledInVillageType(villageType) || !data.IsEnabledOnStage(this.m_stage))
            {
                return -5;
            }

            if (!level.IsStageUnlocked(villageType, this.m_stage))
            {
                return -6;
            }

            int width = gameObject.GetWidthInTiles();
            int height = gameObject.GetHeightInTiles();
            bool validPlace;

            if (gameObjectType == LogicGameObjectType.OBSTACLE)
            {
                if (!((LogicObstacle) gameObject).IsShoveled())
                {
                    return -4;
                }

                validPlace = level.IsValidPlaceForDecoration(this.m_x, this.m_y, this.m_stage, width, height, gameObject);
            }
            else if (gameObjectType == LogicGameObjectType.DECO)
            {
                validPlace = level.IsValidPlaceForDecoration(this.m_x, this.m_y, this.m_stage, width, height, gameObject);
            }
            else
            {
                validPlace = level.IsValidPlaceForBuilding(this.m_x, this.m_y, this.m_stage, width, height, gameObject);
            }

            if (!validPlace)
            {
                return -3;
            }

            if (villageType == 1 && (gameObject.GetStage() != this.m_stage || gameObject.GetTileX() < 0 || gameObject.GetTileY() < 0) &&
                !LogicGamePlayUtil.CanAddToBuilderBaseStage(data, 1, level, this.m_stage, level.GetActiveLayout(1), false, gameObject))
            {
                return -33;
            }

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    LogicObstacle tallGrass = level.GetTileMap(this.m_stage).GetTile(this.m_x + i, this.m_y + j)?.GetTallGrass();

                    if (tallGrass != null)
                    {
                        level.GetGameObjectManager().RemoveGameObject(tallGrass);
                    }
                }
            }

            int previousX = gameObject.GetTileX();
            int previousY = gameObject.GetTileY();

            gameObject.SetPositionXY(this.m_x << 9, this.m_y << 9, this.m_stage);

            if (gameObject.IsWall() && level.GetValue1296() != null)
            {
                int layoutId = level.GetLayoutIndex();
                LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding other = (LogicBuilding) buildings[i];

                    if (other != gameObject && other.IsWall() && other.IsGate(layoutId, false))
                    {
                        LogicVector2 position = other.GetPositionLayout(layoutId, false);

                        if (position.GetDistanceSquaredTo(this.m_x, this.m_y) < 2 || position.GetDistanceSquaredTo(previousX, previousY) < 2)
                        {
                            other.SetGate(layoutId, false, false);
                            other.GetListener()?.RefreshState();
                        }
                    }
                }

                LogicBuilding wall = (LogicBuilding) gameObject;

                if (wall.IsGate(layoutId, false) && !LogicToggleWallGateCommand.IsGateValid(wall, layoutId, false))
                {
                    wall.SetGate(layoutId, false, false);
                    wall.GetListener()?.RefreshState();
                }
            }

            if (LogicGamePlayUtil.TriggersCooldown(gameObject))
            {
                level.SetLayoutCooldown(level.GetActiveLayout(villageType), level.GetActiveLayout(villageType));
            }

            return 0;
        }
    }
}