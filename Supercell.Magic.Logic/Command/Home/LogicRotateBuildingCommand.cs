using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicRotateBuildingCommand : LogicCommand
	{
		private bool b_updateListener;
		private int i_angle;
		private int i_layout;
		private int i_baseLayout;
		private bool b_draftLayout;
		private int i_gameObjectId;
		private bool b_baseDraftLayout;

		public LogicRotateBuildingCommand()
		{
			// LogicRotateBuildingCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			b_updateListener = stream.ReadBoolean();
			i_angle = stream.ReadVInt();
			i_layout = stream.ReadVInt();
			i_baseLayout = stream.ReadVInt();
			b_draftLayout = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
			b_baseDraftLayout = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_updateListener);
			encoder.WriteVInt(i_angle);
			encoder.WriteVInt(i_layout);
			encoder.WriteVInt(i_baseLayout);
			encoder.WriteBoolean(b_draftLayout);
			encoder.WriteVInt(i_gameObjectId);
			encoder.WriteBoolean(b_baseDraftLayout);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ROTATE_BUILDING;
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
			// v17.360.13 LogicRotateBuildingCommand::execute
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null)
			{
				return -1;
			}

			if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				LogicBuilding building = (LogicBuilding)gameObject;
				LogicCombatComponent combatComponent = building.GetCombatComponent(false);

				if (combatComponent == null || combatComponent.GetAttackerItemData().GetTargetingConeAngle() == 0)
				{
					return -1;
				}

				int currentAngle = combatComponent.GetAimAngle(i_layout, b_draftLayout);
				int rotateStep = building.GetBuildingData().GetAimRotateStep();

				if (i_baseLayout != -1)
				{
					combatComponent.ToggleAimAngle(combatComponent.GetAimAngle(i_baseLayout, b_baseDraftLayout) - currentAngle, i_layout, b_draftLayout);
				}
				else if (i_angle < 0)
				{
					combatComponent.ToggleAimAngle(rotateStep, i_layout, b_draftLayout);
				}
				else
				{
					if (rotateStep > 0 && i_angle % rotateStep != 0)
					{
						return -10;
					}

					combatComponent.ToggleAimAngle(i_angle - currentAngle, i_layout, b_draftLayout);
				}

				return 0;
			}

			if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
			{
				LogicTrap trap = (LogicTrap)gameObject;
				int directionCount = trap.GetTrapData().GetDirectionCount();

				if (directionCount < 1)
				{
					return -21;
				}

				if (i_baseLayout != -1)
				{
					trap.SetDirection(i_layout, b_draftLayout, trap.GetDirection(i_baseLayout, b_baseDraftLayout));
				}
				else if (i_angle < 0)
				{
					trap.ToggleDirection(i_layout, b_draftLayout);
				}
				else
				{
					if (i_angle >= directionCount)
					{
						return -22;
					}

					trap.SetDirection(i_layout, b_draftLayout, i_angle);
				}

				return 0;
			}

			return -1;
		}
	}
}