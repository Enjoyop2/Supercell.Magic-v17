namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSwapBuildingCommand : LogicCommand
    {
        private int m_gameObject2;
        private int m_gameObject1;

        public LogicSwapBuildingCommand()
        {
            // LogicSwapBuildingCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_gameObject2 = stream.ReadVInt();
            this.m_gameObject1 = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_gameObject2);
            encoder.WriteVInt(this.m_gameObject1);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SWAP_BUILDING;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSwapBuildingCommand::execute
            if (!LogicDataTables.GetGlobals().UseSwapBuildings())
            {
                return -99;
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

            if (gameObject1.GetStage() != gameObject2.GetStage() &&
                (!LogicGamePlayUtil.CanAddToBuilderBaseStage(gameObject1.GetData(), 1, level, gameObject2.GetStage(), level.GetActiveLayout(1), false, gameObject2) ||
                 !LogicGamePlayUtil.CanAddToBuilderBaseStage(gameObject2.GetData(), 1, level, gameObject1.GetStage(), level.GetActiveLayout(1), false, gameObject1)))
            {
                return -10;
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

            int x1 = gameObject1.GetX();
            int y1 = gameObject1.GetY();
            int x2 = gameObject2.GetX();
            int y2 = gameObject2.GetY();
            int stage1 = gameObject1.GetStage();
            int stage2 = gameObject2.GetStage();

            if (!level.IsAllowedPositionForObject(gameObject1, x2 >> 9, y2 >> 9))
            {
                return -10;
            }

            if (!level.IsAllowedPositionForObject(gameObject2, x1 >> 9, y1 >> 9))
            {
                return -11;
            }

            if ((building1 != null && building1.IsWall()) != (building2 != null && building2.IsWall()))
            {
                return -12;
            }

            gameObject1.SetPositionXY(x2, y2, stage2);
            gameObject2.SetPositionXY(x1, y1, stage1);

            if (building1 != null && building1.IsWall() && level.GetValue1296() != null)
            {
                // Only one of the walls was a gate, and it does not stand between two walls any more.
                LogicBuilding gate = building1.IsGate(level.GetLayoutIndex(), false) ? building1 : building2;
                LogicBuilding other = gate == building1 ? building2 : building1;

                if (gate.IsGate(level.GetLayoutIndex(), false) && !other.IsGate(level.GetLayoutIndex(), false) && !LogicToggleWallGateCommand.IsGateValid(gate, level.GetLayoutIndex(), false))
                {
                    gate.SetGate(level.GetLayoutIndex(), false, false);
                }
            }

            if (LogicGamePlayUtil.TriggersCooldown(gameObject1) != LogicGamePlayUtil.TriggersCooldown(gameObject2))
            {
                int layout = level.GetActiveLayout(level.GetVillageType());
                level.SetLayoutCooldown(layout, layout);
            }

            return 0;
        }
    }
}