namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicMoveMultipleBuildingsCommand : LogicCommand
    {
        private LogicArrayList<int> m_xPositions;
        private LogicArrayList<int> m_yPositions;
        private LogicArrayList<int> m_gameObjectIds;
        private LogicArrayList<int> m_stages;

        public LogicMoveMultipleBuildingsCommand()
        {
            this.m_xPositions = new LogicArrayList<int>();
            this.m_yPositions = new LogicArrayList<int>();
            this.m_gameObjectIds = new LogicArrayList<int>();
            this.m_stages = new LogicArrayList<int>();
        }

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicMoveMultipleBuildingsCommand::decode (0x100891360)
            int size = LogicMath.Min(stream.ReadVInt(), LogicDataTables.GetMaxMovableObjectCount());

            for (int i = size; i > 0; i--)
            {
                this.m_xPositions.Add(stream.ReadVInt());
                this.m_yPositions.Add(stream.ReadVInt());
                this.m_gameObjectIds.Add(stream.ReadVInt());
                this.m_stages.Add(stream.ReadByte());
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            int size = LogicMath.Min(this.m_gameObjectIds.Size(), LogicDataTables.GetMaxMovableObjectCount());

            encoder.WriteVInt(size);

            for (int i = 0; i < size; i++)
            {
                encoder.WriteVInt(this.m_xPositions[i]);
                encoder.WriteVInt(this.m_yPositions[i]);
                encoder.WriteVInt(this.m_gameObjectIds[i]);
                encoder.WriteByte((byte) (i < this.m_stages.Size() ? this.m_stages[i] : 0));
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MOVE_MULTIPLE_BUILDING;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_xPositions = null;
            this.m_yPositions = null;
            this.m_gameObjectIds = null;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicMoveMultipleBuildingsCommand::validate and apply
            int count = this.m_gameObjectIds.Size();

            if (count <= 0 || this.m_xPositions.Size() != count || this.m_yPositions.Size() != count ||
                count > level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT).Size())
            {
                return -1;
            }

            LogicGameObject[] gameObjects = new LogicGameObject[count];

            for (int i = 0; i < count; i++)
            {
                LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectIds[i]);

                if (gameObject == null || !gameObject.GetData().IsEnabledOnStage(this.m_stages[i]) ||
                    !level.IsStageUnlocked(level.GetVillageType(), this.m_stages[i]))
                {
                    return -1;
                }

                LogicGameObjectType type = gameObject.GetGameObjectType();

                if (type != LogicGameObjectType.BUILDING && type != LogicGameObjectType.TRAP && type != LogicGameObjectType.DECO &&
                    type != LogicGameObjectType.HERO_FLAG &&
                    !(type == LogicGameObjectType.OBSTACLE && ((LogicObstacle) gameObject).IsShoveled()))
                {
                    return -1;
                }

                gameObjects[i] = gameObject;
            }

            const int stageSize = LogicLevel.TILEMAP_SIZE_X * LogicLevel.TILEMAP_SIZE_Y;

            bool[] occupied = new bool[LogicLevel.STAGE_COUNT * stageSize];
            int[] previousWidths = new int[LogicLevel.STAGE_COUNT * stageSize];

            for (int i = 0; i < count; i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                LogicGameObjectType type = gameObject.GetGameObjectType();

                int x = this.m_xPositions[i];
                int y = this.m_yPositions[i];
                int width = gameObject.GetWidthInTiles();
                int height = gameObject.GetHeightInTiles();

                if ((type == LogicGameObjectType.DECO || type == LogicGameObjectType.OBSTACLE) && x == -1 && y == -1)
                {
                    continue;
                }

                if (x < 0 || y < 0 || x + width > LogicLevel.TILEMAP_SIZE_X || y + height > LogicLevel.TILEMAP_SIZE_Y)
                {
                    return -1;
                }

                if (LogicGamePlayUtil.TriggersCooldown(gameObject) && gameObject.GetTileX() >= 0 && gameObject.GetTileY() >= 0)
                {
                    previousWidths[gameObject.GetTileX() + LogicLevel.TILEMAP_SIZE_X * gameObject.GetTileY() + stageSize * gameObject.GetStage()] = width;
                }

                for (int j = 0; j < width; j++)
                {
                    for (int k = 0; k < height; k++)
                    {
                        int tile = x + j + LogicLevel.TILEMAP_SIZE_X * (y + k) + stageSize * this.m_stages[i];

                        if (occupied[tile])
                        {
                            return -1;
                        }

                        occupied[tile] = true;
                    }
                }
            }

            for (int i = 0; i < count; i++)
            {
                LogicGameObject gameObject = gameObjects[i];
                LogicGameObjectType type = gameObject.GetGameObjectType();

                int width = gameObject.GetWidthInTiles();
                int height = gameObject.GetHeightInTiles();

                if (type == LogicGameObjectType.DECO || type == LogicGameObjectType.OBSTACLE)
                {
                    if (!level.IsValidPlaceForDecorationWithIgnoreList(this.m_xPositions[i], this.m_yPositions[i], this.m_stages[i], width, height, gameObjects, count))
                    {
                        this.m_xPositions[i] = -1;
                        this.m_yPositions[i] = -1;
                    }
                }
                else if (!level.IsValidPlaceForBuildingWithIgnoreList(this.m_xPositions[i], this.m_yPositions[i], this.m_stages[i], width, height, gameObjects, count))
                {
                    return -1;
                }
            }

            if (level.GetVillageType() == 1 && !this.FitsStageLimits(level, gameObjects))
            {
                return -1;
            }

            bool layoutChanged = false;

            for (int i = 0; i < count; i++)
            {
                int x = this.m_xPositions[i];
                int y = this.m_yPositions[i];

                // A building that takes the place of one of the same size leaves the layout as it was.
                layoutChanged |= LogicGamePlayUtil.TriggersCooldown(gameObjects[i]) &&
                                 previousWidths[x + LogicLevel.TILEMAP_SIZE_X * y + stageSize * this.m_stages[i]] != gameObjects[i].GetWidthInTiles();
                gameObjects[i].SetPositionXY(x << 9, y << 9, this.m_stages[i]);
            }

            for (int i = 0; i < count; i++)
            {
                int width = gameObjects[i].GetWidthInTiles();
                int height = gameObjects[i].GetHeightInTiles();

                for (int j = 0; j < width; j++)
                {
                    for (int k = 0; k < height; k++)
                    {
                        LogicObstacle tallGrass = level.GetTileMap(this.m_stages[i]).GetTile(this.m_xPositions[i] + j, this.m_yPositions[i] + k)?.GetTallGrass();

                        if (tallGrass != null)
                        {
                            level.GetGameObjectManager().RemoveGameObject(tallGrass);
                        }
                    }
                }
            }

            if (level.GetValue1296() != null)
            {
                int layoutId = level.GetLayoutIndex();
                LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicBuilding building = (LogicBuilding) buildings[i];

                    if (building.IsWall() && building.IsGate(layoutId, false) && !LogicToggleWallGateCommand.IsGateValid(building, layoutId, false))
                    {
                        building.SetGate(layoutId, false, false);
                        building.GetListener()?.RefreshState();
                    }
                }
            }

            if (layoutChanged)
            {
                level.SetLayoutCooldown(level.GetActiveLayout(level.GetVillageType()), level.GetActiveLayout(level.GetVillageType()));
            }

            return 0;
        }

        /// <summary>Counts the Builder Base stages again as they are after the move, when it involves more than one of them.</summary>
        private bool FitsStageLimits(LogicLevel level, LogicGameObject[] movedObjects)
        {
            LogicBBStageLimitsHelper[] limits = new LogicBBStageLimitsHelper[LogicLevel.STAGE_COUNT];
            int stageCount = 0;

            for (int i = 0; i < movedObjects.Length; i++)
            {
                LogicGameObjectType type = movedObjects[i].GetGameObjectType();

                if (type == LogicGameObjectType.DECO || type == LogicGameObjectType.OBSTACLE)
                {
                    continue;
                }

                foreach (int stage in new[] { movedObjects[i].GetStage(), this.m_stages[i] })
                {
                    if (limits[stage] == null)
                    {
                        limits[stage] = new LogicBBStageLimitsHelper(LogicDataTables.GetBuilderBaseStageData(stage),
                                                                     level.GetHomeOwnerAvatar().GetVillage2TownHallLevel());
                        stageCount += 1;
                    }
                }
            }

            if (stageCount < 2)
            {
                return true;
            }

            foreach (LogicGameObjectType type in new[] { LogicGameObjectType.BUILDING, LogicGameObjectType.TRAP })
            {
                LogicArrayList<LogicGameObject> gameObjects = level.GetGameObjectManager().GetGameObjects(type);

                for (int i = 0; i < gameObjects.Size(); i++)
                {
                    if (!limits[gameObjects[i].GetStage()].AddBuilding(gameObjects[i].GetData()))
                    {
                        return false;
                    }
                }
            }

            for (int i = 0; i < movedObjects.Length; i++)
            {
                limits[movedObjects[i].GetStage()].RemoveBuilding(movedObjects[i].GetData());
            }

            for (int i = 0; i < movedObjects.Length; i++)
            {
                if (!limits[this.m_stages[i]].AddBuilding(movedObjects[i].GetData()))
                {
                    return false;
                }
            }

            return true;
        }

        public void AddNewMove(int gameObjectId, int x, int y, int stage = 0)
        {
            if (this.m_gameObjectIds.Size() < LogicDataTables.GetMaxMovableObjectCount())
            {
                this.m_gameObjectIds.Add(gameObjectId);
                this.m_xPositions.Add(x);
                this.m_yPositions.Add(y);
                this.m_stages.Add(stage);
            }
        }
    }
}