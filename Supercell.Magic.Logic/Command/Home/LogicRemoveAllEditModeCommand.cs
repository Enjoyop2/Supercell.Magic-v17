using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicRemoveAllEditModeCommand : LogicCommand
	{
		private int i_stage;
		private int i_layoutId;

		public LogicRemoveAllEditModeCommand()
		{
			// LogicRemoveAllEditModeCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_stage = stream.ReadVInt();
			i_layoutId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_stage);
			encoder.WriteVInt(i_layoutId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REMOVE_ALL_EDIT_MODE;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicRemoveAllEditModeCommand::execute (0x1008AA200)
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

			if (!level.IsStageUnlocked(level.GetVillageType(), i_stage))
			{
				return -5;
			}

			LogicArrayList<LogicComponent> layoutComponents = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);

			for (int i = 0; i < layoutComponents.Size(); i++)
			{
				LogicGameObject gameObject = layoutComponents[i].GetParent();
				LogicVector2 position = gameObject.GetPositionLayout(i_layoutId, true);

				if (gameObject is LogicBuilding building && building.IsLocked() || gameObject is LogicObstacle obstacle && !obstacle.IsShoveled() ||
					gameObject.GetStageLayout(i_layoutId, true) != i_stage || position.m_x < 0 || position.m_y < 0)
				{
					continue;
				}

				gameObject.SetPositionLayoutXY(-1, -1, 0, i_layoutId, true);
			}

			return 0;
		}
	}
}