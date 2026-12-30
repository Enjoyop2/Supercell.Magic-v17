using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSpeedUpForgeCommand : LogicCommand
	{
		private int m_slot;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_slot = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_slot);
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

			if (m_slot < 1 || m_slot >= LogicForge.SLOT_COUNT)
			{
				return -2;
			}

			return forge.SpeedUpForge(m_slot, 0) ? 0 : -3;
		}
	}
}