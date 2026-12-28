namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicMoveVillageEditModeCommand : LogicCommand
    {
        private int m_y;
        private int m_layoutId;
        private int m_stage;
        private int m_rotation;
        private int m_x;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_y = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
            this.m_rotation = stream.ReadVInt();
            this.m_x = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_y);
            encoder.WriteVInt(this.m_layoutId);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteVInt(this.m_rotation);
            encoder.WriteVInt(this.m_x);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MOVE_VILLAGE_EDIT_MODE;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicMoveVillageEditModeCommand::execute (0x100895504). Every map and every object is square.
            if (this.m_layoutId < 0 || this.m_layoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -10;
            }

            switch (this.m_layoutId)
            {
                case 6: return -5;
                case 7: return -6;
                case 12: return -8;
            }

            if (this.m_x < -1 || this.m_x > 1 || this.m_y < -1 || this.m_y > 1)
            {
                return -11;
            }

            if (!level.IsStageUnlocked(level.GetVillageType(), this.m_stage))
            {
                return -13;
            }

            LogicArrayList<LogicGameObject> gameObjects = new LogicArrayList<LogicGameObject>();
            LogicArrayList<LogicGameObject> staticObjects = new LogicArrayList<LogicGameObject>();
            LogicGameObjectFilter filter = this.CreateFilter(level, staticObjects);

            level.GetGameObjectManager().GetGameObjects(gameObjects, filter);
            filter.Destruct();

            int turns = this.m_rotation % 4;
            LogicVector2[] positions = new LogicVector2[gameObjects.Size()];

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                LogicVector2 position = gameObject.GetPositionLayout(this.m_layoutId, true);

                if (position.m_x == -1 && position.m_y == -1 || gameObject.GetStageLayout(this.m_layoutId, true) != this.m_stage)
                {
                    continue;
                }

                int x = position.m_x + this.m_x;
                int y = position.m_y + this.m_y;

                for (int j = 0; j < turns; j++)
                {
                    int previousX = x;

                    x = level.GetWidthInTiles(level.GetVillageType()) - (gameObject.GetWidthInTiles() + y);
                    y = previousX;
                }

                if (!level.IsAllowedPositionForObject(gameObject, x, y))
                {
                    return -1;
                }

                if ((this.m_layoutId == 0 || this.m_layoutId == 2 || this.m_layoutId == 3) &&
                    LogicMoveVillageEditModeCommand.Overlaps(staticObjects, x, y, gameObject.GetWidthInTiles(), gameObject.GetHeightInTiles()))
                {
                    return -1;
                }

                if (level.GetValue1296() != null)
                {
                    LogicArrayList<LogicGameObject> ruins = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.COMPOUND_BUILDING);

                    for (int j = 0; j < ruins.Size(); j++)
                    {
                        if (LogicGamePlayUtil.ObjectsOverlap(x, y, gameObject.GetWidthInTiles(), gameObject.GetHeightInTiles(), ruins[j], ruins[j].GetTileX(), ruins[j].GetTileY()))
                        {
                            return -1;
                        }
                    }
                }

                positions[i] = new LogicVector2(x, y);
            }

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (positions[i] == null)
                {
                    continue;
                }

                if (turns > 0)
                {
                    this.Turn(gameObjects[i], turns);
                }

                gameObjects[i].SetPositionLayoutXY(positions[i].m_x, positions[i].m_y, this.m_stage, this.m_layoutId, true);
            }

            return 0;
        }

        private LogicGameObjectFilter CreateFilter(LogicLevel level, LogicArrayList<LogicGameObject> staticObjects)
        {
            LogicGameObjectFilter filter = new LogicGameObjectFilter();

            filter.AddGameObjectType(LogicGameObjectType.BUILDING);
            filter.AddGameObjectType(LogicGameObjectType.TRAP);
            filter.AddGameObjectType(LogicGameObjectType.DECO);
            filter.AddGameObjectType(LogicGameObjectType.HERO_FLAG);
            filter.AddGameObjectType(LogicGameObjectType.OBSTACLE);

            LogicArrayList<LogicGameObject> obstacles = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.OBSTACLE);
            LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

            for (int i = 0; i < obstacles.Size(); i++)
            {
                if (!((LogicObstacle) obstacles[i]).IsShoveled())
                {
                    filter.AddIgnoreObject(obstacles[i]);

                    if (obstacles[i].GetStage() == this.m_stage)
                    {
                        staticObjects.Add(obstacles[i]);
                    }
                }
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                if (((LogicBuilding) buildings[i]).IsLocked())
                {
                    filter.AddIgnoreObject(buildings[i]);

                    if (buildings[i].GetStage() == this.m_stage)
                    {
                        staticObjects.Add(buildings[i]);
                    }
                }
            }

            return filter;
        }

        private static bool Overlaps(LogicArrayList<LogicGameObject> staticObjects, int x, int y, int width, int height)
        {
            for (int i = 0; i < staticObjects.Size(); i++)
            {
                LogicGameObject staticObject = staticObjects[i];

                int staticX = staticObject.GetTileX();
                int staticY = staticObject.GetTileY();

                if (staticX != -1 && staticY != -1 &&
                    x < staticX + staticObject.GetWidthInTiles() && x + width > staticX &&
                    y < staticY + staticObject.GetHeightInTiles() && y + height > staticY)
                {
                    return true;
                }
            }

            return false;
        }

        private void Turn(LogicGameObject gameObject, int turns)
        {
            if (gameObject is LogicTrap trap)
            {
                int directionCount = trap.GetTrapData().GetDirectionCount();

                if (directionCount > 0 && directionCount % 4 == 0)
                {
                    trap.SetDirection(this.m_layoutId, true, (trap.GetDirection(this.m_layoutId, true) + directionCount / 4 * turns) % directionCount);
                }
            }
            else if (gameObject is LogicBuilding building)
            {
                int aimRotateStep = building.GetBuildingData().GetAimRotateStep();

                if (aimRotateStep > 0 && 90 % aimRotateStep == 0)
                {
                    building.GetCombatComponent(false)?.ToggleAimAngle(90 * turns, this.m_layoutId, true);
                }
            }
        }
    }
}
