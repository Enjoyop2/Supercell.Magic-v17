namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Turns a wall of the Clan Capital into a gate, or back into a wall.</summary>
    public sealed class LogicToggleWallGateCommand : LogicCommand
    {
        private bool m_draft;
        private int m_gameObjectId;
        private int m_layoutId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_draft = stream.ReadBoolean();
            this.m_gameObjectId = stream.ReadVInt();
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_draft);
            encoder.WriteVInt(this.m_gameObjectId);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TOGGLE_WALL_GATE;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return this.m_draft;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicToggleWallGateCommand::execute (0x10093D818)
            if (level.GetValue1296() == null)
            {
                return -2;
            }

            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
            {
                return -3;
            }

            LogicBuilding building = (LogicBuilding) gameObject;

            if (!building.IsWall())
            {
                return -4;
            }

            if (building.IsGate(this.m_layoutId, this.m_draft))
            {
                building.SetGate(this.m_layoutId, this.m_draft, false);
            }
            else if (LogicToggleWallGateCommand.IsGateValid(building, this.m_layoutId, this.m_draft))
            {
                building.SetGate(this.m_layoutId, this.m_draft, true);
            }
            else
            {
                return -5;
            }

            building.GetListener()?.RefreshState();
            level.GetGameListener().RefreshRoads();
            return 0;
        }

        /// <summary>A gate needs a wall on two opposite sides, no wall on the other two and no other gate next to it.</summary>
        public static bool IsGateValid(LogicBuilding building, int layoutId, bool draft)
        {
            // v17.360.13 LogicToggleWallGateCommand::isGateValid (0x10093D948)
            if (draft && building.IsInEditModeInventory(layoutId))
            {
                return false;
            }

            LogicVector2 position = building.GetPositionLayout(layoutId, draft);
            LogicArrayList<LogicGameObject> buildings = building.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
            bool left = false;
            bool right = false;
            bool top = false;
            bool bottom = false;

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding other = (LogicBuilding) buildings[i];

                if (other == building || !other.IsWall())
                {
                    continue;
                }

                LogicVector2 otherPosition = other.GetPositionLayout(layoutId, draft);
                int distanceX = otherPosition.m_x - position.m_x;
                int distanceY = otherPosition.m_y - position.m_y;

                if (LogicMath.Abs(distanceX) + LogicMath.Abs(distanceY) != 1)
                {
                    continue;
                }

                if (other.IsGate(layoutId, draft))
                {
                    return false;
                }

                left |= distanceX == -1;
                right |= distanceX == 1;
                top |= distanceY == -1;
                bottom |= distanceY == 1;
            }

            return top && bottom && !left && !right || left && right && !top && !bottom;
        }
    }
}
