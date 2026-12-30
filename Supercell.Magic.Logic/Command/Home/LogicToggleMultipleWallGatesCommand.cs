using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Chooses the walls of the Clan Capital that are gates. All others become walls.</summary>
	public sealed class LogicToggleMultipleWallGatesCommand : LogicCommand
	{
		private int i_layoutId;
		private bool b_draft;
		private LogicArrayList<int> m_gates;

		public override void Decode(ByteStream stream)
		{
			i_layoutId = stream.ReadInt();

			b_draft = stream.ReadBoolean();

			int count = LogicMath.Min(stream.ReadInt(), 100);

			m_gates = new LogicArrayList<int>();

			for (int i = 0; i < count; i++)
			{
				m_gates.Add(stream.ReadInt());
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_layoutId);

			encoder.WriteBoolean(b_draft);

			encoder.WriteInt(m_gates.Size());

			for (int i = 0; i < m_gates.Size(); i++)
			{
				encoder.WriteInt(m_gates[i]);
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

			if (m_gates.Size() > 150)
			{
				return -3;
			}

			LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
			LogicArrayList<LogicBuilding> changedWalls = new LogicArrayList<LogicBuilding>();

			for (int i = 0; i < buildings.Size(); i++)
			{
				LogicBuilding building = (LogicBuilding)buildings[i];

				if (building.IsWall() && m_gates.IndexOf(building.GetGlobalID()) != -1 != building.IsGate(i_layoutId, b_draft))
				{
					changedWalls.Add(building);
				}
			}

			for (int i = 0; i < changedWalls.Size(); i++)
			{
				changedWalls[i].SetGate(i_layoutId, b_draft, !changedWalls[i].IsGate(i_layoutId, b_draft));
			}

			for (int i = 0; i < changedWalls.Size(); i++)
			{
				LogicBuilding wall = changedWalls[i];

				if (wall.IsGate(i_layoutId, b_draft) && !LogicToggleWallGateCommand.IsGateValid(wall, i_layoutId, b_draft))
				{
					wall.SetGate(i_layoutId, b_draft, false);
				}

				wall.GetListener()?.RefreshState();
			}

			level.GetGameListener().RefreshRoads();
			return 0;
		}
	}
}