using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpForgeCommand : LogicCommand
	{
		private int i_slot;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_slot = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_slot);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SPEED_UP_FORGE;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			LogicForge forge = level.GetForge();

			if (!forge.IsUnlocked())
			{
				return -1;
			}

			if (i_slot < 1 || i_slot >= LogicForge.SLOT_COUNT)
			{
				return -2;
			}

			return forge.SpeedUpForge(i_slot, 0) ? 0 : -3;
		}
	}
}