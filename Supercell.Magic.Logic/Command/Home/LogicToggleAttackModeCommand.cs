using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicToggleAttackModeCommand : LogicCommand
	{
		private int i_gameObjectId;
		private int i_layout;

		private bool b_draftMode;
		private bool b_updateListener;

		public LogicToggleAttackModeCommand()
		{
			// LogicToggleAttackModeCommand.
		}

		public LogicToggleAttackModeCommand(int gameObjectId, int layout, bool draftMode, bool updateListener)
		{
			i_gameObjectId = gameObjectId;
			i_layout = layout;
			b_draftMode = draftMode;
			b_updateListener = updateListener;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_layout = stream.ReadVInt();
			b_updateListener = stream.ReadBoolean();
			i_gameObjectId = stream.ReadVInt();
			b_draftMode = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_layout);
			encoder.WriteBoolean(b_updateListener);
			encoder.WriteVInt(i_gameObjectId);
			encoder.WriteBoolean(b_draftMode);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.TOGGLE_ATTACK_MODE;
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
			if (i_layout < 0 || i_layout >= LogicLevel.LAYOUT_COUNT)
			{
				return -2;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject != null)
			{
				if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					LogicBuilding building = (LogicBuilding)gameObject;
					LogicBuildingData buildingData = building.GetBuildingData();

					if (buildingData.GetGearUpBuildingData() == null || building.GetGearLevel() != 0)
					{
						if (building.GetAttackerItemData().HasAlternativeAttackMode())
						{
							LogicCombatComponent combatComponent = building.GetCombatComponent(false);

							if (combatComponent != null)
							{
								combatComponent.ToggleAttackMode(i_layout, b_draftMode);

								if (b_updateListener)
								{
								}

								return 0;
							}
						}

						return -1;
					}

					return -95;
				}

				if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
				{
					LogicTrap trap = (LogicTrap)gameObject;

					if (trap.HasAirMode())
					{
						trap.ToggleAirMode(i_layout, b_draftMode);

						if (b_updateListener)
						{
						}

						return 0;
					}
				}
			}

			return -1;
		}
	}
}