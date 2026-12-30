using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicPauseTrainingCommand : LogicCommand
	{
		private bool m_paused;
		private int m_index;

		public override void Decode(ByteStream stream)
		{
			m_paused = stream.ReadBoolean();
			m_index = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(m_paused);
			encoder.WriteInt(m_index);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.PAUSE_TRAINING;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicPauseTrainingCommand::execute (0x10089B104)
			if (level.GetVillageType() != 0)
			{
				return -32;
			}

			LogicUnitProduction unitProduction = level.GetGameObjectManagerAt(0).GetUnitProduction(m_index);

			if (unitProduction == null)
			{
				return -1;
			}

			unitProduction.SetLocked(m_paused);
			return 0;
		}
	}
}