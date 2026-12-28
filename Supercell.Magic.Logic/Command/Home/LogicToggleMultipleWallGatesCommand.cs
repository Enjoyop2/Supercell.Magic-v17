namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Chooses the walls of the Clan Capital that are gates. All others become walls.</summary>
    public sealed class LogicToggleMultipleWallGatesCommand : LogicCommand
    {
        private int m_layoutId;
        private bool m_draft;
        private LogicArrayList<int> m_gates;

        public override void Decode(ByteStream stream)
        {
            this.m_layoutId = stream.ReadInt();

            this.m_draft = stream.ReadBoolean();

            int count = LogicMath.Min(stream.ReadInt(), 100);

            this.m_gates = new LogicArrayList<int>();

            for (int i = 0; i < count; i++)
            {
                this.m_gates.Add(stream.ReadInt());
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_layoutId);

            encoder.WriteBoolean(this.m_draft);

            encoder.WriteInt(this.m_gates.Size());

            for (int i = 0; i < this.m_gates.Size(); i++)
            {
                encoder.WriteInt(this.m_gates[i]);
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TOGGLE_MULTIPLE_WALL_GATES;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicToggleMultipleWallGatesCommand::execute (0x10093C354)
            if (level.GetValue1296() == null)
            {
                return -2;
            }

            if (this.m_gates.Size() > 150)
            {
                return -3;
            }

            LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicBuilding> changedWalls = new LogicArrayList<LogicBuilding>();

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];

                if (building.IsWall() && this.m_gates.IndexOf(building.GetGlobalID()) != -1 != building.IsGate(this.m_layoutId, this.m_draft))
                {
                    changedWalls.Add(building);
                }
            }

            for (int i = 0; i < changedWalls.Size(); i++)
            {
                changedWalls[i].SetGate(this.m_layoutId, this.m_draft, !changedWalls[i].IsGate(this.m_layoutId, this.m_draft));
            }

            for (int i = 0; i < changedWalls.Size(); i++)
            {
                LogicBuilding wall = changedWalls[i];

                if (wall.IsGate(this.m_layoutId, this.m_draft) && !LogicToggleWallGateCommand.IsGateValid(wall, this.m_layoutId, this.m_draft))
                {
                    wall.SetGate(this.m_layoutId, this.m_draft, false);
                }

                wall.GetListener()?.RefreshState();
            }

            level.GetGameListener().RefreshRoads();
            return 0;
        }
    }
}
