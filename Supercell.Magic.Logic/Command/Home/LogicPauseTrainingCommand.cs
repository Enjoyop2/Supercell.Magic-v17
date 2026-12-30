using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicPauseTrainingCommand : LogicCommand
	{
		private bool b_paused;
		private int i_index;

		public override void Decode(ByteStream stream)
		{
			b_paused = stream.ReadBoolean();
			i_index = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteBoolean(b_paused);
			encoder.WriteInt(i_index);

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

			LogicUnitProduction unitProduction = level.GetGameObjectManagerAt(0).GetUnitProduction(i_index);

			if (unitProduction == null)
			{
				return -1;
			}

			unitProduction.SetLocked(b_paused);
			return 0;
		}
	}
}