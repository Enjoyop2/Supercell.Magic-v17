using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicMoveMultipleBuildingsEditModeCommand : LogicCommand
	{
		private readonly LogicArrayList<int> m_gameObjectIds;
		private readonly LogicArrayList<int> m_xPositions;
		private readonly LogicArrayList<int> m_yPositions;
		private readonly LogicArrayList<int> m_stages;

		private int i_layoutId;

		public LogicMoveMultipleBuildingsEditModeCommand()
		{
			m_gameObjectIds = new LogicArrayList<int>();
			m_xPositions = new LogicArrayList<int>();
			m_yPositions = new LogicArrayList<int>();
			m_stages = new LogicArrayList<int>();
		}

		public override void Decode(ByteStream stream)
		{
			i_layoutId = stream.ReadVInt();

			for (int i = LogicMath.Min(stream.ReadVInt(), LogicDataTables.GetMaxMovableObjectCount()); i > 0; i--)
			{
				AddNewMove(stream.ReadVInt(), stream.ReadVInt(), stream.ReadVInt(), stream.ReadVInt());
			}

			base.Decode(stream);
		}

		public void AddNewMove(int gameObjectId, int x, int y, int stage)
		{
			m_gameObjectIds.Add(gameObjectId);
			m_xPositions.Add(x);
			m_yPositions.Add(y);
			m_stages.Add(stage);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			int count = LogicMath.Min(m_gameObjectIds.Size(), LogicDataTables.GetMaxMovableObjectCount());

			encoder.WriteVInt(i_layoutId);
			encoder.WriteVInt(count);

			for (int i = 0; i < count; i++)
			{
				encoder.WriteVInt(m_gameObjectIds[i]);
				encoder.WriteVInt(m_xPositions[i]);
				encoder.WriteVInt(m_yPositions[i]);
				encoder.WriteVInt(m_stages[i]);
			}

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.MOVE_MULTIPLE_BUILDINGS_EDIT_MODE;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicMoveMultipleBuildingsEditModeCommand::execute (0x10089346C)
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

			int count = m_gameObjectIds.Size();

			if (count < 1 || count > level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT).Size())
			{
				return -1;
			}

			LogicGameObject[] gameObjects = new LogicGameObject[count];

			for (int i = 0; i < count; i++)
			{
				gameObjects[i] = level.GetGameObjectManager().GetGameObjectByID(m_gameObjectIds[i]);

				switch (gameObjects[i]?.GetGameObjectType())
				{
					case LogicGameObjectType.BUILDING:
					case LogicGameObjectType.TRAP:
					case LogicGameObjectType.DECO:
						break;
					case LogicGameObjectType.OBSTACLE:
						if (!((LogicObstacle)gameObjects[i]).IsShoveled())
						{
							return -1;
						}

						break;
					case LogicGameObjectType.HERO_FLAG:
						((LogicHeroFlag)gameObjects[i]).SetInitialHero(true, i_layoutId);
						break;
					default:
						return -1;
				}
			}

			for (int i = 0; i < count; i++)
			{
				if (IsTakenOff(i))
				{
					continue;
				}

				if (!level.IsStageUnlocked(level.GetVillageType(), m_stages[i]) || OverlapsAnother(gameObjects, i) ||
					!LogicGamePlayUtil.IsInGameArea(level, gameObjects[i], new LogicVector2(m_xPositions[i], m_yPositions[i])))
				{
					return -1;
				}
			}

			bool wallsMoved = false;

			for (int i = 0; i < count; i++)
			{
				int x = m_xPositions[i];
				int y = m_yPositions[i];

				LogicVector2 position = gameObjects[i].GetPositionLayout(i_layoutId, true);

				if (gameObjects[i] is LogicBuilding building && building.IsLocked() &&
					position.m_x != -1 && position.m_y != -1 && position.m_x != x && position.m_y != y)
				{
					continue;
				}

				gameObjects[i].SetPositionLayoutXY(x, y, m_stages[i], i_layoutId, true);
				wallsMoved |= gameObjects[i].IsWall() || gameObjects[i] is LogicDeco deco && deco.GetDecoData().IsPassable();
			}

			if (wallsMoved && level.GetValue1296() != null)
			{
				LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

				for (int i = 0; i < buildings.Size(); i++)
				{
					LogicBuilding building = (LogicBuilding)buildings[i];

					if (building.IsWall() && building.IsGate(i_layoutId, true) && !LogicToggleWallGateCommand.IsGateValid(building, i_layoutId, true))
					{
						building.SetGate(i_layoutId, true, false);
					}
				}
			}

			return 0;
		}

		private bool IsTakenOff(int idx)
		{
			return m_xPositions[idx] == -1 && m_yPositions[idx] == -1;
		}

		private bool OverlapsAnother(LogicGameObject[] gameObjects, int idx)
		{
			int x = m_xPositions[idx];
			int y = m_yPositions[idx];

			for (int i = 0; i < gameObjects.Length; i++)
			{
				if (gameObjects[i] != gameObjects[idx] && !IsTakenOff(i) && m_stages[i] == m_stages[idx] &&
					x < m_xPositions[i] + gameObjects[i].GetWidthInTiles() && x + gameObjects[idx].GetWidthInTiles() > m_xPositions[i] &&
					y < m_yPositions[i] + gameObjects[i].GetHeightInTiles() && y + gameObjects[idx].GetHeightInTiles() > m_yPositions[i])
				{
					return true;
				}
			}

			return false;
		}
	}
}