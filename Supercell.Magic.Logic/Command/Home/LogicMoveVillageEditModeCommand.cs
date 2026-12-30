using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicMoveVillageEditModeCommand : LogicCommand
	{
		private int i_y;
		private int i_layoutId;
		private int i_stage;
		private int i_rotation;
		private int i_x;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_y = stream.ReadVInt();
			i_layoutId = stream.ReadVInt();
			i_stage = stream.ReadVInt();
			i_rotation = stream.ReadVInt();
			i_x = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_y);
			encoder.WriteVInt(i_layoutId);
			encoder.WriteVInt(i_stage);
			encoder.WriteVInt(i_rotation);
			encoder.WriteVInt(i_x);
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
			if (i_layoutId < 0 || i_layoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -10;
			}

			switch (i_layoutId)
			{
				case 6:
					return -5;
				case 7:
					return -6;
				case 12:
					return -8;
			}

			if (i_x < -1 || i_x > 1 || i_y < -1 || i_y > 1)
			{
				return -11;
			}

			if (!level.IsStageUnlocked(level.GetVillageType(), i_stage))
			{
				return -13;
			}

			LogicArrayList<LogicGameObject> gameObjects = new LogicArrayList<LogicGameObject>();
			LogicArrayList<LogicGameObject> staticObjects = new LogicArrayList<LogicGameObject>();
			LogicGameObjectFilter filter = CreateFilter(level, staticObjects);

			level.GetGameObjectManager().GetGameObjects(gameObjects, filter);
			filter.Destruct();

			int turns = i_rotation % 4;
			LogicVector2[] positions = new LogicVector2[gameObjects.Size()];

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicGameObject gameObject = gameObjects[i];
				LogicVector2 position = gameObject.GetPositionLayout(i_layoutId, true);

				if (position.m_x == -1 && position.m_y == -1 || gameObject.GetStageLayout(i_layoutId, true) != i_stage)
				{
					continue;
				}

				int x = position.m_x + i_x;
				int y = position.m_y + i_y;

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

				if ((i_layoutId == 0 || i_layoutId == 2 || i_layoutId == 3) &&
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
					Turn(gameObjects[i], turns);
				}

				gameObjects[i].SetPositionLayoutXY(positions[i].m_x, positions[i].m_y, i_stage, i_layoutId, true);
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
				if (!((LogicObstacle)obstacles[i]).IsShoveled())
				{
					filter.AddIgnoreObject(obstacles[i]);

					if (obstacles[i].GetStage() == i_stage)
					{
						staticObjects.Add(obstacles[i]);
					}
				}
			}

			for (int i = 0; i < buildings.Size(); i++)
			{
				if (((LogicBuilding)buildings[i]).IsLocked())
				{
					filter.AddIgnoreObject(buildings[i]);

					if (buildings[i].GetStage() == i_stage)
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
					trap.SetDirection(i_layoutId, true, (trap.GetDirection(i_layoutId, true) + directionCount / 4 * turns) % directionCount);
				}
			}
			else if (gameObject is LogicBuilding building)
			{
				int aimRotateStep = building.GetBuildingData().GetAimRotateStep();

				if (aimRotateStep > 0 && 90 % aimRotateStep == 0)
				{
					building.GetCombatComponent(false)?.ToggleAimAngle(90 * turns, i_layoutId, true);
				}
			}
		}
	}
}