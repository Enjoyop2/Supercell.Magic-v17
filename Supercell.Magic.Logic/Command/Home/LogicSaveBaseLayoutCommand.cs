namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSaveBaseLayoutCommand : LogicCommand
    {
        private int m_layoutId;
        private int m_state;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_state = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_state);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SAVE_BASE_LAYOUT;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if ((uint) this.m_layoutId > 13)
            {
                return -13;
            }

            switch (this.m_layoutId)
            {
                case 6: return -10;
                case 7: return -11;
                case 12: return -21;
                case 13: return -22;
            }

            if (level.IsLayoutLocked(this.m_layoutId))
            {
                return -12;
            }

            LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

            if (this.m_layoutId == level.GetActiveLayout(level.GetVillageType()))
            {
                LogicMoveMultipleBuildingsCommand moveCommand = new LogicMoveMultipleBuildingsCommand();

                for (int i = 0; i < layoutComponents.Size(); i++)
                {
                    LogicGameObject gameObject = layoutComponents[i].GetParent();
                    LogicVector2 draftPosition = gameObject.GetPositionLayout(this.m_layoutId, true);

                    int draftStage = gameObject.GetStageLayout(this.m_layoutId, true);

                    if (gameObject.GetTileX() != draftPosition.m_x || gameObject.GetTileY() != draftPosition.m_y || gameObject.GetStage() != draftStage)
                    {
                        moveCommand.AddNewMove(gameObject.GetGlobalID(), draftPosition.m_x, draftPosition.m_y, draftStage);
                    }
                }

                int result = moveCommand.Execute(level);
                moveCommand.Destruct();

                return result != 0 ? -1 : 0;
            }

            const int stageSize = LogicLevel.TILEMAP_SIZE_X * LogicLevel.TILEMAP_SIZE_Y;

            bool[] occupied = new bool[LogicLevel.STAGE_COUNT * stageSize];
            int[] previousWidths = new int[LogicLevel.STAGE_COUNT * stageSize];

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();

                if (this.m_state == 1 && gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
                {
                    continue;
                }

                LogicVector2 position = gameObject.GetPositionLayout(this.m_layoutId, true);

                if (LogicGamePlayUtil.TriggersCooldown(gameObject))
                {
                    LogicVector2 previousPosition = gameObject.GetPositionLayout(this.m_layoutId, false);

                    if (LogicGamePlayUtil.IsInGameArea(level, gameObject, previousPosition))
                    {
                        int previousTile = previousPosition.m_x + LogicLevel.TILEMAP_SIZE_X * previousPosition.m_y;
                        previousWidths[previousTile + stageSize * gameObject.GetStageLayout(this.m_layoutId, false)] = gameObject.GetWidthInTiles();
                    }
                }

                if (position.m_x == -1 && position.m_y == -1)
                {
                    continue;
                }

                int stage = gameObject.GetStageLayout(this.m_layoutId, true);
                bool canBePlaced = LogicGamePlayUtil.IsInGameArea(level, gameObject, position);

                if (canBePlaced)
                {
                    for (int j = 0; j < gameObject.GetWidthInTiles(); j++)
                    {
                        for (int k = 0; k < gameObject.GetHeightInTiles(); k++)
                        {
                            int tile = position.m_x + j + LogicLevel.TILEMAP_SIZE_X * (position.m_y + k) + stageSize * stage;

                            canBePlaced &= !occupied[tile];
                            occupied[tile] = true;
                        }
                    }
                }

                if (!canBePlaced)
                {
                    if (this.m_layoutId == level.GetWarLayout())
                    {
                        return -1;
                    }

                    gameObject.SetPositionLayoutXY(-1, -1, this.m_layoutId, true);
                }
            }

            bool layoutChanged = false;

            for (int i = 0; i < layoutComponents.Size(); i++)
            {
                LogicGameObject gameObject = layoutComponents[i].GetParent();

                if (this.m_state == 1 && gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE)
                {
                    continue;
                }

                LogicVector2 position = gameObject.GetPositionLayout(this.m_layoutId, true);
                int stage = gameObject.GetStageLayout(this.m_layoutId, true);

                layoutChanged |= LogicGamePlayUtil.TriggersCooldown(gameObject) && LogicGamePlayUtil.IsInGameArea(level, gameObject, position) &&
                                 previousWidths[position.m_x + LogicLevel.TILEMAP_SIZE_X * position.m_y + stageSize * stage] != gameObject.GetWidthInTiles();
                gameObject.SetPositionLayoutXY(position.m_x, position.m_y, stage, this.m_layoutId, false);
                (gameObject as LogicBuilding)?.GetBuildingVariantComponent()?.ClearDraft(this.m_layoutId);
            }

            int villageType = level.GetVillageType();

            if ((villageType == 1 || level.GetCapitalDistrict() != null) && this.m_layoutId == level.GetDefensiveLayout() &&
                !LogicGamePlayUtil.IsValidLayout(level, villageType, this.m_layoutId, true))
            {
                level.SetDefensiveLayout(level.GetActiveLayout(villageType));
            }

            if (layoutChanged)
            {
                level.SetLayoutCooldown(this.m_layoutId, this.m_layoutId);
                level.LayoutEdited(this.m_layoutId);
            }

            if (villageType == 0 && this.m_layoutId == level.GetSelectedDefensiveLayout() && level.GetGameObjectManagerAt(0).IsLayoutValidForLegends(this.m_layoutId))
            {
                level.SaveLayout(this.m_layoutId, 12);

                if (layoutChanged)
                {
                    level.CopyLayoutCooldown(12, this.m_layoutId);
                }

                LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

                if (playerAvatar != null && playerAvatar.GetLeagueTier() != LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER).GetItemCount() - 1)
                {
                    level.SaveLayout(this.m_layoutId, 13);
                }
            }

            return 0;
        }
    }
}