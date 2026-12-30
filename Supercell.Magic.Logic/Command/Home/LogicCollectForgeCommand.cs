using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicCollectForgeCommand : LogicCommand
	{
		private const int ALL_SLOTS = -1;

		private int i_slot;

		public LogicCollectForgeCommand()
		{
		}

		internal LogicCollectForgeCommand(int slot)
		{
			i_slot = slot;
		}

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
			return LogicCommandType.COLLECT_FORGE;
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

			if (i_slot == LogicCollectForgeCommand.ALL_SLOTS)
			{
				if (!forge.CanCollectAny())
				{
					return -3;
				}

				forge.CollectAll(true);
				return 0;
			}

			if (i_slot < 0 || i_slot > LogicForge.SLOT_COUNT)
			{
				return -2;
			}

			// The native code reads past the last slot here.
			if (i_slot == LogicForge.SLOT_COUNT || !forge.CanCollect(i_slot))
			{
				return -4;
			}

			forge.Collect(i_slot, true);
			return 0;
		}
	}
}