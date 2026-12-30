using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Turns a wall of the Clan Capital into a gate, or back into a wall.</summary>
	public sealed class LogicToggleWallGateCommand : LogicCommand
	{
		private bool b_draft;
		private int i_gameObjectId;
		private int i_layoutId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_draft = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
			i_layoutId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_draft);
			encoder.WriteVInt(i_gameObjectId);
			encoder.WriteVInt(i_layoutId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_WALL_GATE;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return b_draft;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicToggleWallGateCommand::execute (0x10093D818)
			if (level.GetValue1296() == null)
			{
				return -2;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -3;
			}

			LogicBuilding building = (LogicBuilding)gameObject;

			if (!building.IsWall())
			{
				return -4;
			}

			if (building.IsGate(i_layoutId, b_draft))
			{
				building.SetGate(i_layoutId, b_draft, false);
			}
			else if (LogicToggleWallGateCommand.IsGateValid(building, i_layoutId, b_draft))
			{
				building.SetGate(i_layoutId, b_draft, true);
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
				LogicBuilding other = (LogicBuilding)buildings[i];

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