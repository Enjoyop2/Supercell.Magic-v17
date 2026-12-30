using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicMoveBuildingEditModeCommand : LogicCommand
	{
		private int i_stage;
		private int i_layoutId;
		private int i_x;
		private int i_y;
		private int i_gameObjectId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_stage = stream.ReadVInt();
			i_layoutId = stream.ReadVInt();
			i_x = stream.ReadVInt();
			i_y = stream.ReadVInt();
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_stage);
			encoder.WriteVInt(i_layoutId);
			encoder.WriteVInt(i_x);
			encoder.WriteVInt(i_y);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.MOVE_BUILDING_EDIT_MODE;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicMoveBuildingEditModeCommand::execute (0x10088D7C8)
			if (i_layoutId < 0 || i_layoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -1;
			}

			switch (i_layoutId)
			{
				case 6:
					return -2;
				case 7:
					return -3;
				case 12:
					return -4;
			}

			if (level.IsLayoutLocked(i_layoutId))
			{
				return -5;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null)
			{
				return -3;
			}

			switch (gameObject.GetGameObjectType())
			{
				case LogicGameObjectType.BUILDING:
				case LogicGameObjectType.TRAP:
				case LogicGameObjectType.DECO:
					break;
				case LogicGameObjectType.OBSTACLE:
					if (!((LogicObstacle)gameObject).IsShoveled())
					{
						return -3;
					}

					break;
				case LogicGameObjectType.HERO_FLAG:
					((LogicHeroFlag)gameObject).SetInitialHero(true, i_layoutId);
					break;
				default:
					return -6;
			}

			if (i_x != -1 || i_y != -1)
			{
				if (!gameObject.GetData().IsEnabledOnStage(i_stage))
				{
					return -7;
				}

				if (!level.IsStageUnlocked(level.GetVillageType(), i_stage))
				{
					return -8;
				}

				if (!LogicGamePlayUtil.IsInGameArea(level, gameObject, new LogicVector2(i_x, i_y)))
				{
					return -9;
				}

				LogicVector2 draft = gameObject.GetPositionLayout(i_layoutId, true);

				if (gameObject.GetVillageType() == 1 &&
					(gameObject.GetStageLayout(i_layoutId, true) != i_stage || draft.m_x < 0 || draft.m_y < 0) &&
					!LogicGamePlayUtil.CanAddToBuilderBaseStage(gameObject.GetData(), 1, level, i_stage, i_layoutId, true, gameObject))
				{
					return -10;
				}
			}

			if (gameObject is LogicBuilding building && building.IsLocked())
			{
				return -24;
			}

			LogicVector2 previousDraft = gameObject.GetPositionLayout(i_layoutId, true);
			int previousX = previousDraft.m_x;
			int previousY = previousDraft.m_y;

			gameObject.SetPositionLayoutXY(i_x, i_y, i_stage, i_layoutId, true);

			if (gameObject.IsWall() && level.GetValue1296() != null)
			{
				LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

				for (int i = 0; i < buildings.Size(); i++)
				{
					LogicBuilding other = (LogicBuilding)buildings[i];

					if (other != gameObject && other.IsWall() && !other.IsInEditModeInventory(i_layoutId) && other.IsGate(i_layoutId, true))
					{
						LogicVector2 position = other.GetPositionLayout(i_layoutId, true);

						if (position.GetDistanceSquaredTo(i_x, i_y) < 2 || position.GetDistanceSquaredTo(previousX, previousY) < 2)
						{
							other.SetGate(i_layoutId, true, false);
							other.GetListener()?.RefreshState();
						}
					}
				}

				LogicBuilding wall = (LogicBuilding)gameObject;

				if (wall.IsGate(i_layoutId, true) && !LogicToggleWallGateCommand.IsGateValid(wall, i_layoutId, true))
				{
					wall.SetGate(i_layoutId, true, false);
					wall.GetListener()?.RefreshState();
				}
			}

			return 0;
		}
	}
}