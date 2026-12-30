using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetCurrentVillageCommand : LogicCommand
	{
		private int i_villageType;

		public LogicSetCurrentVillageCommand()
		{
			// LogicSetCurrentVillageCommand.
		}

		public LogicSetCurrentVillageCommand(int villageType)
		{
			i_villageType = villageType;
		}

		public override void Decode(ByteStream stream)
		{
			// v17.360.13 LogicSetCurrentVillageCommand::decode (0x1008ea774)
			base.Decode(stream);
			i_villageType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_villageType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_CURRENT_VILLAGE;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			if (i_villageType >= 0)
			{
				if (i_villageType <= 1)
				{
					if (i_villageType != level.GetVillageType())
					{
						if (level.GetGameObjectManagerAt(1).GetTownHall() == null)
						{
							// ship was not found!.
						}

						return ChangeVillage(level, false);
					}

					return -3;
				}

				return -2;
			}

			return -1;
		}

		public int ChangeVillage(LogicLevel level, bool force)
		{
			if (i_villageType != 0 && !force)
			{
				LogicVillageObject ship = level.GetGameObjectManagerAt(0).GetShipyard();

				if (ship == null || ship.GetUpgradeLevel() <= 0)
				{
					return -23;
				}
			}

			if (level.GetGameObjectManagerAt(1).GetTownHall() != null)
			{
				level.SetCurrentStage(i_villageType == 1 ? level.GetValue944() : 0);
				level.SetCurrentVillageType(i_villageType);
				level.SaveCurrentVillageType();
				level.GetGameObjectManager().RespawnObstacles();
			}

			return 0;
		}
	}
}