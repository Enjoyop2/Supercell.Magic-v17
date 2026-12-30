using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Gives a spell tower another one of its weapons in one layout.</summary>
	public sealed class LogicSelectWeaponModeCommand : LogicCommand
	{
		private int i_gameObjectId;
		private int i_layout;
		private int i_weaponMode;
		private bool b_draftMode;

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicSelectWeaponModeCommand::decode (0x1008DA3D0)
			base.Decode(stream);
			i_weaponMode = stream.ReadVInt();
			b_draftMode = stream.ReadBoolean();
			i_layout = stream.ReadVInt();
			i_gameObjectId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_weaponMode);
			encoder.WriteBoolean(b_draftMode);
			encoder.WriteVInt(i_layout);
			encoder.WriteVInt(i_gameObjectId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_WEAPON_MODE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSelectWeaponModeCommand::execute (0x1008DA238)
			if (i_layout < 0 || i_layout >= LogicLevel.LAYOUT_COUNT)
			{
				return -4;
			}

			LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(i_gameObjectId);

			if (gameObject == null || gameObject.GetGameObjectType() != LogicGameObjectType.BUILDING)
			{
				return -1;
			}

			LogicBuilding building = (LogicBuilding)gameObject;

			if (building.GetBuildingData().GetGearUpBuildingData() != null && building.GetGearLevel() == 0)
			{
				return -95;
			}

			if (i_weaponMode < 0 || i_weaponMode > building.GetUpgradeLevel())
			{
				return -2;
			}

			if (building.GetWeaponMode(i_layout, b_draftMode) < 1)
			{
				return -3;
			}

			building.SetWeaponMode(i_weaponMode, i_layout, b_draftMode);
			building.GetListener().RefreshState();

			return 0;
		}
	}
}