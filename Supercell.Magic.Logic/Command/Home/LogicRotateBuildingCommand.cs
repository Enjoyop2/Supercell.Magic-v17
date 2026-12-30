using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicRotateBuildingCommand : LogicCommand
	{
		private bool m_updateListener;
		private int m_angle;
		private int m_layout;
		private int m_baseLayout;
		private bool m_draftLayout;
		private int m_gameObjectId;
		private bool m_baseDraftLayout;

		public LogicRotateBuildingCommand()
		{
			// LogicRotateBuildingCommand.
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_updateListener = stream.ReadBoolean();
			m_angle = stream.ReadVInt();
			m_layout = stream.ReadVInt();
			m_baseLayout = stream.ReadVInt();
			m_draftLayout = stream.ReadBoolean();
			m_gameObjectId = stream.ReadVInt();
			m_baseDraftLayout = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_updateListener);
			encoder.WriteVInt(m_angle);
			encoder.WriteVInt(m_layout);
			encoder.WriteVInt(m_baseLayout);
			encoder.WriteBoolean(m_draftLayout);
			encoder.WriteVInt(m_gameObjectId);
			encoder.WriteBoolean(m_baseDraftLayout);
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
			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(m_gameObjectId);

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

				int currentAngle = combatComponent.GetAimAngle(m_layout, m_draftLayout);
				int rotateStep = building.GetBuildingData().GetAimRotateStep();

				if (m_baseLayout != -1)
				{
					combatComponent.ToggleAimAngle(combatComponent.GetAimAngle(m_baseLayout, m_baseDraftLayout) - currentAngle, m_layout, m_draftLayout);
				}
				else if (m_angle < 0)
				{
					combatComponent.ToggleAimAngle(rotateStep, m_layout, m_draftLayout);
				}
				else
				{
					if (rotateStep > 0 && m_angle % rotateStep != 0)
					{
						return -10;
					}

					combatComponent.ToggleAimAngle(m_angle - currentAngle, m_layout, m_draftLayout);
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

				if (m_baseLayout != -1)
				{
					trap.SetDirection(m_layout, m_draftLayout, trap.GetDirection(m_baseLayout, m_baseDraftLayout));
				}
				else if (m_angle < 0)
				{
					trap.ToggleDirection(m_layout, m_draftLayout);
				}
				else
				{
					if (m_angle >= directionCount)
					{
						return -22;
					}

					trap.SetDirection(m_layout, m_draftLayout, m_angle);
				}

				return 0;
			}

			return -1;
		}
	}
}