namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicSwapBuildingEditModeCommand : LogicCommand
    {
        private int m_gameObject1;
        private int m_gameObject2;
        private int m_layoutId;

        public LogicSwapBuildingEditModeCommand()
        {
            // LogicSwapBuildingEditModeCommand.
        }

        public LogicSwapBuildingEditModeCommand(int layoutId, int gameObject1, int gameObject2)
        {
            this.m_layoutId = layoutId;
            this.m_gameObject1 = gameObject1;
            this.m_gameObject2 = gameObject2;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_gameObject1 = stream.ReadVInt();
            this.m_gameObject2 = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_gameObject1);
            encoder.WriteVInt(this.m_gameObject2);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SWAP_BUILDING_EDIT_MODE;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSwapBuildingEditModeCommand::execute (0x10092C38C)
            if (!LogicDataTables.GetGlobals().UseSwapBuildings())
            {
                return -99;
            }

            if (this.m_layoutId < 0 || this.m_layoutId >= LogicLevel.LAYOUT_COUNT)
            {
                return -20;
            }

            switch (this.m_layoutId)
            {
                case 6: return -21;
                case 7: return -22;
                case 12: return -23;
            }

            if (this.m_gameObject1 == this.m_gameObject2)
            {
                return -98;
            }

            LogicGameObject gameObject1 = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObject1);
            LogicGameObject gameObject2 = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObject2);

            if (gameObject1 == null)
            {
                return -1;
            }

            if (gameObject2 == null)
            {
                return -2;
            }

            switch (gameObject1.GetGameObjectType())
            {
                case LogicGameObjectType.BUILDING:
                case LogicGameObjectType.TRAP:
                case LogicGameObjectType.DECO:
                case LogicGameObjectType.HERO_FLAG:
                    break;
                case LogicGameObjectType.OBSTACLE:
                    if (!((LogicObstacle) gameObject1).IsShoveled())
                    {
                        return -13;
                    }

                    break;
                default:
                    return -3;
            }

            switch (gameObject2.GetGameObjectType())
            {
                case LogicGameObjectType.BUILDING:
                case LogicGameObjectType.TRAP:
                case LogicGameObjectType.DECO:
                case LogicGameObjectType.HERO_FLAG:
                    break;
                case LogicGameObjectType.OBSTACLE:
                    if (!((LogicObstacle) gameObject2).IsShoveled())
                    {
                        return -14;
                    }

                    break;
                default:
                    return -4;
            }

            if (gameObject1.GetWidthInTiles() != gameObject2.GetWidthInTiles() || gameObject1.GetHeightInTiles() != gameObject2.GetHeightInTiles())
            {
                return -5;
            }

            LogicBuilding building1 = gameObject1 as LogicBuilding;
            LogicBuilding building2 = gameObject2 as LogicBuilding;

            if (building1 != null && building1.IsLocked())
            {
                return -6;
            }

            if (building2 != null && building2.IsLocked())
            {
                return -8;
            }

            LogicVector2 position1 = gameObject1.GetPositionLayout(this.m_layoutId, true);
            LogicVector2 position2 = gameObject2.GetPositionLayout(this.m_layoutId, true);

            int x1 = position1.m_x;
            int y1 = position1.m_y;
            int x2 = position2.m_x;
            int y2 = position2.m_y;
            int stage1 = gameObject1.GetStageLayout(this.m_layoutId, true);
            int stage2 = gameObject2.GetStageLayout(this.m_layoutId, true);

            if (stage1 != stage2 &&
                (!LogicGamePlayUtil.CanAddToBuilderBaseStage(gameObject1.GetData(), 1, level, stage2, this.m_layoutId, true, gameObject2) ||
                 !LogicGamePlayUtil.CanAddToBuilderBaseStage(gameObject2.GetData(), 1, level, stage1, this.m_layoutId, true, gameObject1)))
            {
                return -13;
            }

            if (!level.IsAllowedPositionForObject(gameObject1, x2, y2))
            {
                return -10;
            }

            if (!level.IsAllowedPositionForObject(gameObject2, x1, y1))
            {
                return -11;
            }

            if ((building1 != null && building1.IsWall()) != (building2 != null && building2.IsWall()))
            {
                return -12;
            }

            gameObject1.SetPositionLayoutXY(x2, y2, stage2, this.m_layoutId, true);
            gameObject2.SetPositionLayoutXY(x1, y1, stage1, this.m_layoutId, true);

            if (building1 != null && building1.IsWall() && level.GetValue1296() != null)
            {
                // Only one of the walls was a gate, and it does not stand between two walls any more.
                LogicBuilding gate = building1.IsGate(this.m_layoutId, true) ? building1 : building2;
                LogicBuilding other = gate == building1 ? building2 : building1;

                if (gate.IsGate(this.m_layoutId, true) && !other.IsGate(this.m_layoutId, true) && !LogicToggleWallGateCommand.IsGateValid(gate, this.m_layoutId, true))
                {
                    gate.SetGate(this.m_layoutId, true, false);
                }
            }

            return 0;
        }
    }
}
