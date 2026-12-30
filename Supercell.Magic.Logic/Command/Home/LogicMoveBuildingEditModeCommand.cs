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
		private int m_stage;
		private int m_layoutId;
		private int m_x;
		private int m_y;
		private int m_gameObjectId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_stage = stream.ReadVInt();
			m_layoutId = stream.ReadVInt();
			m_x = stream.ReadVInt();
			m_y = stream.ReadVInt();
			m_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_stage);
			encoder.WriteVInt(m_layoutId);
			encoder.WriteVInt(m_x);
			encoder.WriteVInt(m_y);
			encoder.WriteVInt(m_gameObjectId);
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
			if (m_layoutId < 0 || m_layoutId >= LogicLevel.LAYOUT_COUNT)
			{
				return -1;
			}

			switch (m_layoutId)
			{
				case 6:
					return -2;
				case 7:
					return -3;
				case 12:
					return -4;
			}

			if (level.IsLayoutLocked(m_layoutId))
			{
				return -5;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(m_gameObjectId);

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
					((LogicHeroFlag)gameObject).SetInitialHero(true, m_layoutId);
					break;
				default:
					return -6;
			}

			if (m_x != -1 || m_y != -1)
			{
				if (!gameObject.GetData().IsEnabledOnStage(m_stage))
				{
					return -7;
				}

				if (!level.IsStageUnlocked(level.GetVillageType(), m_stage))
				{
					return -8;
				}

				if (!LogicGamePlayUtil.IsInGameArea(level, gameObject, new LogicVector2(m_x, m_y)))
				{
					return -9;
				}

				LogicVector2 draft = gameObject.GetPositionLayout(m_layoutId, true);

				if (gameObject.GetVillageType() == 1 &&
					(gameObject.GetStageLayout(m_layoutId, true) != m_stage || draft.m_x < 0 || draft.m_y < 0) &&
					!LogicGamePlayUtil.CanAddToBuilderBaseStage(gameObject.GetData(), 1, level, m_stage, m_layoutId, true, gameObject))
				{
					return -10;
				}
			}

			if (gameObject is LogicBuilding building && building.IsLocked())
			{
				return -24;
			}

			LogicVector2 previousDraft = gameObject.GetPositionLayout(m_layoutId, true);
			int previousX = previousDraft.m_x;
			int previousY = previousDraft.m_y;

			gameObject.SetPositionLayoutXY(m_x, m_y, m_stage, m_layoutId, true);

			if (gameObject.IsWall() && level.GetValue1296() != null)
			{
				LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

				for (int i = 0; i < buildings.Size(); i++)
				{
					LogicBuilding other = (LogicBuilding)buildings[i];

					if (other != gameObject && other.IsWall() && !other.IsInEditModeInventory(m_layoutId) && other.IsGate(m_layoutId, true))
					{
						LogicVector2 position = other.GetPositionLayout(m_layoutId, true);

						if (position.GetDistanceSquaredTo(m_x, m_y) < 2 || position.GetDistanceSquaredTo(previousX, previousY) < 2)
						{
							other.SetGate(m_layoutId, true, false);
							other.GetListener()?.RefreshState();
						}
					}
				}

				LogicBuilding wall = (LogicBuilding)gameObject;

				if (wall.IsGate(m_layoutId, true) && !LogicToggleWallGateCommand.IsGateValid(wall, m_layoutId, true))
				{
					wall.SetGate(m_layoutId, true, false);
					wall.GetListener()?.RefreshState();
				}
			}

			return 0;
		}
	}
}